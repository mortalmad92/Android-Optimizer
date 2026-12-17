using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Controls.Primitives;
using System.Windows.Threading;
using System.Net;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Globalization;
using System.Threading;

partial class App {
 static string repo="mortalmad92/Android-Optimizer-2.3";
 const string sha="03970B47FA3FA4115287C1ED1A47226BBEE4D7AF467ABF42B31DDCDBAC02722A";
 static string hash(string f){using(var a=SHA256.Create())using(var s=File.OpenRead(f))return BitConverter.ToString(a.ComputeHash(s)).Replace("-","");}
 static string toolDir{get{return Path.Combine(data,"platform-37.0.4");}}
 static void extract(string f){
 if(hash(f)!=sha)throw new Exception(T("Контрольна сума не збігається","Checksum mismatch"));
 var dest=toolDir+".tmp"+Guid.NewGuid().ToString("N");Directory.CreateDirectory(dest);
 using(var a=ZipFile.OpenRead(f))foreach(string n in new[]{"adb.exe","AdbWinApi.dll","AdbWinUsbApi.dll"})a.GetEntry("platform-tools/"+n).ExtractToFile(Path.Combine(dest,n));
 if(Directory.Exists(toolDir))throw new Exception("ADB 37.0.4");
 Directory.Move(dest,toolDir);}
 static void detect(){
 if(Directory.Exists(toolDir)){
 var files=new[]{"adb.exe","AdbWinApi.dll","AdbWinUsbApi.dll"};
 var hashes=new[]{"850DE62FF164027A78F23F4FF3E38B1C0B697D84B3271E72F27C345AAC02BB5A","440711D973A1BEC0AA50BA6CC9092C6B20FCC9CABBD96774630EF1EAA3F93E9F","FBDD4B8E9646DF7C8BFBEFAE742727FEB0EC23A364C33885DE62DAB86AF902A5"};
 for(int i=0;i<files.Length;i++){string f=Path.Combine(toolDir,files[i]);if(!File.Exists(f)||hash(f)!=hashes[i])throw new Exception("ADB integrity check failed");}
 }
 adb=new[]{Path.Combine(toolDir,"adb.exe"),Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),@"Android\Sdk\platform-tools\adb.exe"),Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),@"ClockworkMod\Universal Adb Driver\adb.exe")}.FirstOrDefault(File.Exists);
 toolInfo=adb==null?T("ADB відсутній","ADB not installed"):call("version").Split('\n')[0];}
 static WebClient client(){var c=new WebClient();c.Headers["User-Agent"]="AndroidOptimizer/3.0";return c;}
 static void install(){
 string f=Path.Combine(data,Guid.NewGuid().ToString("N")+".zip");try{
 using(var c=client())c.DownloadFile("https://dl.google.com/android/repository/platform-tools_r37.0.4-win.zip",f);
 extract(f);detect();ready=connected=capable=false;feedback=toolInfo;
 }finally{if(File.Exists(f))File.Delete(f);}}
 static void releases(){
 try{using(var c=client()){
 string tag=find(c.DownloadString("https://api.github.com/repos/"+repo+"/releases/latest"),"\"tag_name\"\\s*:\\s*\"([\\w.-]+)\"","");
 Version v;if(Version.TryParse(tag.TrimStart('V','v'),out v))update=(v>new Version(3,0,0,0)?T("Доступна версія ","Available version "):T("Немає новішого випуску. Останній ","No newer release. Latest "))+tag;
 else update=T("Випуск GitHub ","GitHub release ")+tag;
 }}catch(WebException e){var h=e.Response as HttpWebResponse;update=h!=null&&h.StatusCode==HttpStatusCode.NotFound?T("GitHub не показує публічного випуску.","No public release found on GitHub."):T("Сервіс недоступний","Service unavailable");}}
 static bool address(string a){
 var m=Regex.Match(a,@"\A(\d{1,3})\.(\d{1,3})\.(\d{1,3})\.(\d{1,3}):([1-9]\d{0,4})\z");
 if(!m.Success)return false;int[] n=m.Groups.Cast<Group>().Skip(1).Select(g=>int.Parse(g.Value)).ToArray();
 return n.Take(4).All(i=>i<=255)&&n[4]<=65535&&(n[0]==10||n[0]==192&&n[1]==168||n[0]==172&&n[1]>=16&&n[1]<=31);}
 static void pair(string a,string code){
 if(!address(a)||!Regex.IsMatch(code,@"\A\d{6}\z"))throw new Exception(T("Потрібні локальна IPv4-адреса, порт і 6 цифр.","Use local IPv4, port and six digits."));
 var r=call("pair "+a,40,code);if(!r.Contains("Successfully paired"))throw new Exception(T("Перевір версію ADB, код і порт сполучення.","Check ADB version, code and pairing port."));
 feedback=T("Сполучено. Тепер укажи порт підключення.","Paired. Now enter the connection port.");}
 static void connect(string a){
 if(!address(a))throw new Exception("IPv4:port");
 var r=call("connect "+a);if(!r.Contains("connected to "+a))throw new Exception(T("Перевір порт підключення та ADB.","Check the connection port and ADB."));
 wifi=a;scan();}
 static List<double[]> samples=new List<double[]>();static long cpu,lastIdle;
 static string battery="",disk="",audit="",dns="",snapshotText="",frameInfo="",dnsMode="",dnsHost="";
 static string[] optional={"com.google.android.videos","com.google.android.apps.youtube.music","com.google.android.apps.magazines","com.google.android.apps.books","com.miui.compass","com.samsung.android.app.tips","com.microsoft.office.officehubrow"};
 static Dictionary<string,string> games=new Dictionary<string,string>();
 static List<string> apps=new List<string>();
 static void readGuard(){if(!connected||!validSerial(serial)||sh("getprop ro.product.model")!=model)throw new Exception(noDevice());}
 static double percent(long a,long b){return b<=0?0:Math.Max(0,Math.Min(100,100.0*a/b));}
 static void sample(){
 string r=sh("head -1 /proc/stat; grep -E 'MemAvailable|MemTotal' /proc/meminfo; dumpsys battery | grep temperature; dumpsys cpuinfo | grep TOTAL | tail -1");
 var fields=Regex.Match(r,@"(?m)^cpu\s+([\d ]+)");double use=-1;
 if(fields.Success){var f=fields.Groups[1].Value.Split(new[]{' '},StringSplitOptions.RemoveEmptyEntries).Take(8).Select(long.Parse).ToArray();
 if(f.Length>=5){long cur=f.Sum(),idle=f[3]+f[4];if(cpu>0&&cur>cpu)use=percent(cur-cpu-idle+lastIdle,cur-cpu);cpu=cur;lastIdle=idle;}}
 if(use<0)use=num(r,@"(\d+)% TOTAL");
 int a=num(r,@"MemAvailable:\s+(\d+)"),m=num(r,@"MemTotal:\s+(\d+)"),t=num(r,@"temperature: (\d+)");
 samples.Add(new[]{use,a>0&&m>0?percent(m-a,m):-1,t<0?-1:t/10.0});if(samples.Count>60)samples.RemoveAt(0);}
 static void inspectBattery(){
 readGuard();string r=opt("dumpsys battery | grep -iE 'cycle|health:|voltage:|temperature:|level:|status:'; for k in cycle_count charge_full charge_full_design; do echo $k=$(cat /sys/class/power_supply/battery/$k 2>/dev/null); done; dumpsys -t 15 batterystats --charged | grep -Ei 'learned battery capacity|estimated battery capacity|Time on battery screen off:|Screen off discharge:' | head -7");
 int max=num(r,@"charge_full_design=(\d+)"),now=num(r,@"charge_full=(\d+)");
 string wear=max>=100000&&now>10000&&now<=max?(100-percent(now,max)).ToString("0.0")+" %":"—";
 battery=T("Цикли","Cycles")+"    "+find(r,@"cycle_count=(\d+)",find(r,@"(?i)cycle count: (\d+)"))+"\n"+T("Орієнтовний знос","Estimated wear")+"    "+wear+"\n"+T("Номінальна / повна ємність","Design / full capacity")+"    "+(max>100000?(max/1000).ToString():"—")+" / "+(now>100000?(now/1000).ToString():"—")+" mAh\n"+T("Оцінка Android","Android estimate")+"    "+find(r,@"(?i)estimated battery capacity: ([\d.,]+ mAh)")+"\n"+T("Останнє значення Android","Android learned capacity")+"    "+find(r,@"(?i)last learned battery capacity: ([\d.,]+ mAh)")+"\n"+T("З вимкненим екраном","Screen off")+"    "+find(r,@"(?i)time on battery screen off: ([^(\n]+)")+"\n"+T("Витрати з вимкненим екраном","Screen-off discharge")+"    "+find(r,@"(?i)screen off discharge: ([^\n]+)");}
 static void storage(){readGuard();string r=opt("dumpsys diskstats | grep -E '^(App|App Data|App Cache|Photos|Videos|Audio|Downloads) Size:'");
 disk=string.Join("\n",new[]{"App","App Data","App Cache","Photos","Videos","Audio","Downloads"}.Select((k,i)=>{
 long n;return (english?k:new[]{"Застосунки","Дані програм","Кеш програм","Фото","Відео","Аудіо","Завантаження"}[i])+"     "+(long.TryParse(find(r,"^"+k+" Size: (\\d+)"),out n)?(n/1073741824.0).ToString("0.00")+" GiB":"—");}));}
 static string tracker="";
 static void trackers(){
 readGuard();var r=new List<string>();var pk=packages(true).Where(package).ToArray();int n=0;
 foreach(var p in pk){if(stop)break;report(++n,pk.Length,p);
 string hits=opt("dumpsys package "+p+@" | grep -oEi 'com\.appsflyer|com\.google\.android\.gms\.ads|com\.adjust\.sdk|com\.facebook\.appevents|com\.google\.firebase\.analytics|com\.flurry|com\.applovin|com\.unity3d\.ads' | sort -u");
 if(hits!=""&&!hits.Contains("Exception"))r.Add(p+"   ·   "+hits.Replace("\n",", "));}
 tracker=T("Збігів у програмах   ","Apps with matches   ")+r.Count+"\n"+string.Join("\n",r);}
 static void privacy(){
 readGuard();if(user!="0")throw new Exception("Profile 0");
 var r=new List<string>();foreach(string a in new[]{"REQUEST_INSTALL_PACKAGES","SYSTEM_ALERT_WINDOW","GET_USAGE_STATS","MANAGE_EXTERNAL_STORAGE","CAMERA","RECORD_AUDIO","FINE_LOCATION"}){
 string v=opt("cmd appops query-op --user 0 "+a+" allow");
 var q=v.Split('\n').Where(package).Intersect(active).ToArray();
 r.Add(a+"   ·   "+(q.Length>0?q.Length.ToString():"—")+"\n"+string.Join(", ",q));}
 audit=string.Join("\n\n",r);}
 static void listGames(){readGuard();games.Clear();
 string s=opt("dumpsys game | grep -oE 'Name:[a-zA-Z0-9_.]+'");
 var pk=s.Split('\n').Select(a=>a.Replace("Name:","")).Concat(packages(true)).Distinct().Where(p=>package(p)&&active.Contains(p)).ToArray();
 foreach(var p in pk){if(stop)break;var r=opt("cmd game list-modes "+p);if(r.Contains("current mode:"))games[p]=r;}}
 static string modeOf(string s){return find(s,@"current mode: (\w+)","");}
 static bool choice(string s,string val){return new[]{"standard","battery","performance"}.Contains(val)&&find(s,@"available game modes: \[([^\]]+)\]","").Replace(" ","").Split(',').Contains(val);}
 static void frames(string p){
 if(!package(p)||!games.ContainsKey(p))return;readGuard();var r=opt("dumpsys gfxinfo "+p+" | grep -E 'Total frames rendered:|Janky frames:|percentile' | head -6");var watch=Stopwatch.StartNew();int a=num(r,@"Total frames rendered: (\d+)");Thread.Sleep(2000);
 var r2=opt("dumpsys gfxinfo "+p+" | grep -E 'Total frames rendered:|Janky frames:|percentile' | head -6");int b=num(r2,@"Total frames rendered: (\d+)");
 frameInfo=p+"\n"+(a>=0&&b>a?((b-a)/watch.Elapsed.TotalSeconds).ToString("0.0")+" UI FPS":T("Немає нових кадрів Android UI","No new Android UI frames"))+"\n"+r2;}
 static void native(string action){
 if(!new[]{"android.settings.INTERNAL_STORAGE_SETTINGS","android.net.conn.PRIVATE_DNS","android.settings.PRIVACY_SETTINGS","android.settings.MANAGE_APPLICATIONS_SETTINGS"}.Contains(action))return;
 readGuard();var r=sh("am start -a "+action);feedback=r.Contains("Error")||r.Contains("Exception")?T("Відкрий налаштування вручну.","Open Settings manually."):T("Перевір екран пристрою.","Check the device screen.");}

 static void guard(){check();if(!validSerial(stable)||stable.Contains(":")||sh("getprop ro.build.version.incremental")!=version)throw new Exception(noDevice());}
 static string backup(string k){return path(k+".undo");}
 static void saveUndo(string k,string v){if(read(backup(k))=="")write(backup(k),version+"\n"+v);}
 static string undo(string k){string s=read(backup(k));return s.StartsWith(version+"\n",StringComparison.Ordinal)?s.Substring(version.Length+1):"";}
 static void clearUndo(string k){write(backup(k),"");}
 static void snapshot(){
 guard();var r=new List<string>();dnsRead();appRead();r.Add(name+"   "+version+"   "+DateTime.Now.ToString("s"));r.Add("DNS   "+dnsMode+"   "+dnsHost);
 r.Add("Enabled optional apps   "+string.Join(", ",apps));r.Add("Disabled optional apps   "+string.Join(", ",optional.Intersect(disabled())));
 r.Add("Game modes");foreach(var p in games.Keys)r.Add(opt("cmd game list-modes "+p));
 r.Add("ART");r.AddRange(states.Select(t=>t.Key+"  "+t.Value));
 snapshotText=path("snapshot-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".txt");write(snapshotText,string.Join("\r\n",r));history(T("Збережено знімок параметрів","Settings snapshot saved"));}
 static void gameChange(string p,string target,bool restore){
 guard();if(!package(p)||!games.ContainsKey(p))throw new Exception("Game");
 string k="game-"+p,cur=sh("cmd game list-modes "+p),original=modeOf(cur);
 if(restore)target=undo(k);
 if(!choice(cur,target)||!choice(cur,original)||original==target||(!restore&&read(backup(k))!=""&&undo(k)==""))throw new Exception(T("Режим недоступний або вже вибраний","Mode not available or already selected"));
 saveUndo(k,original);sh("cmd game mode --user 0 "+target+" "+p);
 games[p]=sh("cmd game list-modes "+p);if(modeOf(games[p])!=target)throw new Exception(T("Android не підтвердив зміну","Android did not confirm this change"));
 if(restore||target==undo(k))clearUndo(k);history(p+"   "+original+" → "+target);feedback=p+"   "+target;}
 static string[] disabled(){return sh("pm list packages -d --user 0").Split('\n').Where(x=>x.StartsWith("package:")).Select(x=>x.Substring(8)).ToArray();}
 static void appRead(){readGuard();apps=sh("pm list packages -s -e --user 0").Split('\n').Select(x=>x.Replace("package:","")).Intersect(optional).ToList();}
 static void appChange(string p,bool restore){
 guard();if(!optional.Contains(p)||!package(p))throw new Exception("Protected");
 string k="app-"+p;
 if(restore){
 string state=undo(k);if(!new[]{"0","1"}.Contains(state)||!disabled().Contains(p))throw new Exception("State changed");
 sh("pm "+(state=="0"?"default-state":"enable")+" --user 0 "+p);
 if(!packages(false).Contains(p))throw new Exception(T("Не вдалося відновити. Відкрий системні налаштування.","Restore failed. Open system settings."));clearUndo(k);
 }else{
 appRead();string info=sh("dumpsys package "+p+" | grep -E 'User 0:|pkgFlags=|sharedUser=|privateFlags=' | head -12");
 string old=find(info,@"User 0:.*?\benabled=([01])\b","");
 if(!apps.Contains(p)||old==""||Regex.IsMatch(info,"PERSISTENT|PRIVILEGED|sharedUser=")||read(backup(k))!="")throw new Exception(T("Пакет захищено або його стан невідомий.","Protected or unknown package state."));
 saveUndo(k,old);guard();sh("pm disable-user --user 0 "+p);if(!disabled().Contains(p)){if(packages(false).Contains(p))clearUndo(k);throw new Exception(T("Зміну не підтверджено.","Change was not confirmed."));}}
 appRead();history(p+"  "+(restore?"enabled":"disabled"));feedback=p+"   "+(restore?T("відновлено","restored"):T("вимкнено","disabled"));}
 static bool safeHost(string s){return s=="null"||Regex.IsMatch(s,@"\A[a-zA-Z0-9][a-zA-Z0-9.-]{0,251}[a-zA-Z0-9]\z");}
 static void dnsRead(){readGuard();dnsMode=sh("settings get global private_dns_mode");dnsHost=sh("settings get global private_dns_specifier");dns=dnsMode+"   ·   "+dnsHost+"\n"+opt("dumpsys connectivity | grep -oE 'ValidatedPrivateDnsAddresses: \\[[^]]*\\]' | head -1");}
 static bool validDns(string m,string h){return new[]{"off","opportunistic","hostname","null"}.Contains(m)&&safeHost(h)&&(m!="hostname"||h!="null");}
 static void setDns(string m,string h){guard();
 if(!validDns(m,h))throw new Exception("DNS");
 string a="settings "+(m=="null"?"delete global private_dns_mode":"put global private_dns_mode "+m);
 string b="settings "+(h=="null"?"delete global private_dns_specifier":"put global private_dns_specifier "+h);
 if(m=="hostname"){sh(b);if(sh("settings get global private_dns_specifier")!=h)throw new Exception("DNS");sh(a);}else{sh(a);sh(b);}
 dnsRead();if(dnsMode!=m||dnsHost!=h)throw new Exception("DNS");}
 static void dnsChange(bool restore){
 guard();dnsRead();string k="dns";if(serial.Contains(":")||serial.Contains("._adb-"))throw new Exception(T("Для зміни DNS підключи USB.","Connect by USB to change DNS."));const string host="dns.adguard-dns.com";
 if(!validDns(dnsMode,dnsHost))throw new Exception(T("Стан DNS невідомий","Unknown DNS state"));
 if(restore){var a=undo(k).Split('\n');if(a.Length!=2)throw new Exception("DNS");
 setDns(a[0],a[1]);clearUndo(k);history("DNS   "+T("відновлено","restored"));feedback=dns;return;}
 if(read(backup(k))!=""||dnsMode=="hostname")throw new Exception(T("Перевір чинний DNS або попередню копію.","Review current DNS or existing backup."));
 string m=dnsMode,h=dnsHost;saveUndo(k,m+"\n"+h);
 try{setDns("hostname",host);for(int i=0;i<6;i++){Thread.Sleep(1300);dnsRead();
 if(dnsMode=="hostname"&&dnsHost==host&&Regex.IsMatch(dns,@"ValidatedPrivateDnsAddresses: \[[^\]]*(94\.140\.(14\.14|15\.15)|2a10:50c0:)")&&opt("ping -c 1 -W 1 example.org | head -1").StartsWith("PING example.org")){feedback=dns;history("DNS   AdGuard");return;}}}
 catch{ }
 try{guard();dnsRead();if(dnsMode!=m||dnsHost!=h)setDns(m,h);clearUndo(k);}catch{throw new Exception(T("Перевір DNS вручну. Збережено попередній стан","Check DNS manually. Previous state saved")+"   "+m+" / "+h);}
 throw new Exception(T("DNS не підтверджено. Попередні значення збережено на пристрої.","DNS not confirmed. Device retains its prior values."));}
}

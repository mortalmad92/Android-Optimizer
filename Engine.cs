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
[assembly:AssemblyTitle("Android Optimizer")]
[assembly:AssemblyVersion("3.0.0.0")]
partial class App {
 static string T(string ua,string en){return english?en:ua;}
 static bool busy,english,dark,test,ready,capable,full,portable,connected;
 static volatile bool stop;
 static string root=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Android Optimizer");
 static string data,adb="",serial="",device="",model="",user="",priority="",name="",os="",version="",block="",snap="",last="",feedback="",wifi="",update="",firmware="",toolInfo="";
 static string[] active={},candidates={};
 static Dictionary<string,string> states=new Dictionary<string,string>(),versions=new Dictionary<string,string>();
 static List<string> journal=new List<string>();
 static string location {get{return Path.Combine(data,id());}}
 static string path(string f){return Path.Combine(location,f);}
 static string read(string f){return File.Exists(f)?File.ReadAllText(f):"";}
 static void write(string f,string v){Directory.CreateDirectory(Path.GetDirectoryName(f));var temp=f+"."+Guid.NewGuid().ToString("N");File.WriteAllText(temp,v,Encoding.UTF8);if(File.Exists(f))File.Replace(temp,f,null);else File.Move(temp,f);}
 static void log(string s){lock(journal){journal.Add(DateTime.Now.ToString("HH:mm:ss")+"   "+s);}}
 static string readLog(){lock(journal)return string.Join("\n",journal.AsEnumerable().Reverse());}
 static string one(string s){return Regex.Replace(s,@"[\r\n\t]+"," ").Trim();}
 static bool package(string p){return p!=null&&Regex.IsMatch(p,@"\A[A-Za-z][A-Za-z0-9_]*(?:\.[a-zA-Z0-9_]+)+\z");}
 static bool validSerial(string s){return s!=null&&Regex.IsMatch(s,@"\A[a-zA-Z0-9][a-zA-Z0-9_.:-]{1,140}\z")&&s!="unknown";}
 static string noDevice(){return T("Під’єднай один пристрій і підтвердь доступ ADB. Перевір кабель або Wi-Fi.","Connect one device and authorize ADB. Check USB or Wi-Fi.");}
 static Func<string,string> simulation;
 static string call(string args,int timeout=30,string input=null){
 if(test&&simulation!=null)return simulation(args);
 if(!File.Exists(adb))throw new Exception(T("У розділі «Підключення» встанови ADB.","Install ADB under Connection."));
 var si=new ProcessStartInfo(adb,args){CreateNoWindow=true,UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true,RedirectStandardInput=input!=null,StandardOutputEncoding=Encoding.UTF8};
 using(var p=Process.Start(si)){
 var stdout=p.StandardOutput.ReadToEndAsync();var stderr=p.StandardError.ReadToEndAsync();
 if(input!=null){p.StandardInput.WriteLine(input);p.StandardInput.Close();}
 if(!p.WaitForExit(timeout*1000)){try{p.Kill();}catch{}throw new Exception(T("Час очікування минув. Перевір стан перед повтором.","Timed out. Check state before retrying."));}
 string r=stdout.Result.Replace("\r","").Trim();
 if(p.ExitCode!=0||stderr.Result.Contains("error:")||r.StartsWith("error:"))throw new Exception(noDevice());
 return r;}}
 static string sh(string s,int t=30){if(test&&simulation==null&&Regex.IsMatch(s,@"^(pm (disable|default-state|enable)|cmd game mode|cmd package compile|settings (put|delete)|am start)"))throw new Exception("Read-only test");if(!validSerial(serial)||s.Contains("\""))throw new Exception(noDevice());return call("-s "+serial+" shell \""+s+"\"",t);}
 static string opt(string s){try{return sh(s+" 2>/dev/null || true");}catch{return "";}}
 static string select(){
 var list=call("devices").Split('\n').Select(x=>Regex.Match(x,@"^(\S+)\s+device\s*$")).Where(m=>m.Success).Select(m=>m.Groups[1].Value).ToArray();
 if(wifi!=""&&list.Contains(wifi))return wifi;
 if(list.Length!=1||!validSerial(list[0]))throw new Exception(noDevice());
 return list[0];}
 static string identity="";
 static void check(){
 if(user!="0"||!ready||serial!=select()||sh("getprop ro.product.device; getprop ro.product.model; am get-current-user; getprop ro.serialno")!=identity)throw new Exception(T("Пристрій або профіль змінився. Перевір підключення.","Device or profile changed. Reconnect."));}
 static string find(string text,string pattern,string fallback="—"){var m=Regex.Match(text,pattern,RegexOptions.Multiline); return m.Success?m.Groups[1].Value.Trim():fallback;}
 static int num(string t,string pat){int n;return int.TryParse(find(t,pat),out n)?n:-1;}
 static string size(int kb){return kb<0?"—":(kb/1048576.0).ToString("0.#")+" ГіБ";}
 static bool support(string help,int thermal,int temp,int b,int n,string profile){
 return Regex.IsMatch(help,@"(?m)^\s*compile\s+\[")&&help.Contains("speed-profile")&&thermal>=0&&temp>=0&&b>=0&&n>0&&profile=="0";}
 static string id(){using(var sha=System.Security.Cryptography.SHA256.Create()){return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(stable))).Replace("-","").Substring(0,24);}}
 static string[] packages(bool third){return sh("pm list packages -e --user "+user+(third?" -3":"")).Split('\n').Where(t=>Regex.IsMatch(t,@"^package:[a-zA-Z0-9_]+(\.[a-zA-Z0-9_]+)*$")).Select(t=>t.Substring(8)).Distinct().OrderBy(t=>t).ToArray();}
 static Dictionary<string,string> art(){return parseArt(sh("dumpsys package dexopt | grep -E '^  \\[|\\[status=' || true",55));}
 static Dictionary<string,string> parseArt(string dump){
 var d=new Dictionary<string,string>();string name="";
 foreach(var row in dump.Split('\n')){
 string key=find(row,@"^\s*\[([\w.]+)\]","");
 if(key!=""){name=key;continue;}
 string a=find(row,@"\[status=([\w-]+)\]","");
 if(name!=""&&a!=""){if(!d.ContainsKey(name))d[name]=a;else if(!d[name].Split('+').Contains(a))d[name]+="+"+a;}}
 return d;}
 static string stat(Dictionary<string,string> d,string p){return d.ContainsKey(p)?d[p]:"—";}
 static bool speed(string s){return s.Split('+').Contains("speed");}
 static string[] plan(string[] a,Dictionary<string,string>d){return a.Where(p=>d.ContainsKey(p)&&!speed(d[p])).ToArray();}

 static string stable="",android="",screen="",net="",services="";
 static int free,temp,avail,level,thermal,mem;
 static string safetyCmd="dumpsys battery | grep -E '  (level|temperature|status):'; dumpsys thermalservice | grep 'Thermal Status'; df -k /data | tail -1";
 static string limits(string v){
 int t=num(v,@"temperature: (\d+)"),h=num(v,@"Thermal Status: (\d+)"),b=num(v,@"level: (\d+)"),space=num(v,@"^\S+\s+\d+\s+\d+\s+(\d+)\s+\d+%");
 bool c=num(v,@"^ *status: (\d+)")==2;
 if(t<0||h<0||b<0||space<0)return T("Неповні дані безпеки","Missing safety data");
 if(t>=390||h>=2)return T("Дай пристрою охолонути","Allow the device to cool down");
 if(space<3145728)return T("Потрібно 3 ГіБ вільного місця","3 GiB free space required");
 return b<(c?15:20)?T("Мінімальний заряд","Minimum battery")+" "+(c?15:20)+"%":"";}
 static Dictionary<string,string> map(string v){
 var d=new Dictionary<string,string>();foreach(Match m in Regex.Matches(v,@"(?m)^package:([\w.]+)\s+versionCode:(\d+)"))if(package(m.Groups[1].Value))d[m.Groups[1].Value]=m.Groups[2].Value;return d;}
 static string[] queue(Dictionary<string,string>d,string[] pk,Dictionary<string,string> vs,Dictionary<string,string> old,bool all){
 return plan(pk,d).Where(p=>package(p)&&(all||!vs.ContainsKey(p)||!old.ContainsKey(p)||old[p]!=vs[p])).ToArray();}
 static string shellName(string props,string maker){
 var a=props.Split('\n');var tags=new[]{"HyperOS","MIUI","One UI","ColorOS","OxygenOS","EMUI","MagicOS","realme UI","Funtouch OS"};
 for(int i=0;i<tags.Length&&i<a.Length;i++)if(a[i].TrimStart('#').Length>0)return tags[i];
 return maker.Equals("Google",StringComparison.OrdinalIgnoreCase)?"Pixel":"Android";}
 static void scan(){
 ready=connected=capable=false;feedback=dns=dnsMode=dnsHost=audit=battery=disk=tracker=last="";samples.Clear();cpu=lastIdle=0;games.Clear();apps.Clear();snapshotText="";frameInfo="";full=false;
 serial=select();stable=sh("getprop ro.serialno");if(!validSerial(stable))stable=serial;
 if(stable.Contains(":")||stable.Contains("._adb-"))throw new Exception(T("Пристрій не надав стабільного ідентифікатора. Спробуй USB.","No stable device identity. Try USB."));
 device=sh("getprop ro.product.device");model=sh("getprop ro.product.model");
 string make=sh("getprop ro.product.manufacturer"),market=sh("getprop ro.product.marketname");
 name=one(make+" "+(market.Length>0?market:model));user=sh("am get-current-user");if(!Regex.IsMatch(user,@"^\d+$"))user="invalid";
 identity=device+"\n"+model+"\n"+user+"\n"+sh("getprop ro.serialno");
 if(device==""||model==""||!validSerial(stable))throw new Exception(noDevice());
 android=sh("getprop ro.build.version.release");version=one(sh("getprop ro.build.version.incremental"));
 os=shellName(sh("for k in ro.mi.os.version.name ro.miui.ui.version.name ro.build.version.oneui ro.build.version.opporom ro.oxygen.version ro.build.version.emui ro.build.version.magic ro.build.version.realmeui ro.vivo.os.name; do echo _$(getprop $k); done").Replace("_","#"),make);
 snap=sh(safetyCmd+"; grep -E 'MemAvailable|MemTotal' /proc/meminfo; dumpsys display | grep -E 'mActiveModeId|DisplayModeRecord' | head -9; cmd wifi status | grep -oE 'RSSI: -[0-9]+' | head -1");
 temp=num(snap,@"temperature: (\d+)");level=num(snap,@"level: (\d+)");thermal=num(snap,@"Thermal Status: (\d+)");avail=num(snap,@"MemAvailable:\s+(\d+)");mem=num(snap,@"MemTotal:\s+(\d+)");free=num(snap,@"^\S+\s+\d+\s+\d+\s+(\d+)\s+\d+%");
 screen=find(snap,@"id="+find(snap,@"mActiveModeId=(\d+)")+@",.*?fps=(\d+)");net=find(snap,@"RSSI: (-\d+)");
 active=user=="invalid"?new string[0]:packages(false);states=art();versions=map(opt("pm list packages -e --show-versioncode --user 0"));
 string help=opt("pm help | grep -E 'compile |speed-profile|PRIORITY_BACKGROUND'");
 priority=help.Contains("PRIORITY_BACKGROUND")?"-p PRIORITY_BACKGROUND ":"";
 block=limits(snap);ready=user=="0"&&device!=""&&model!=""&&validSerial(stable)&&!stable.Contains(":")&&sh("getprop sys.boot_completed")=="1"&&sh("getprop ro.bootmode")!="recovery";
 capable=ready&&support(help,thermal,temp,level,states.Keys.Intersect(active).Count(),user);
 string prev=read(path("build"));firmware=prev!=""&&prev!=version?prev+" → "+version:"";
 services=string.Join("  ·  ",new[]{"com.android.updater","com.xiaomi.discover","com.android.vending","com.google.android.configupdater"}.Where(active.Contains));
 if(version!=""&&!test)write(path("build"),version);
 last=read(path("latest"));if(last=="")last=legacy();
 connected=true;refreshQueue();log(name+"   "+android+"   "+version+"   "+active.Length+" "+T("активних пакетів","enabled packages"));
 }
 static string legacy(){var a=read(Path.Combine(root,id()+".last")).Replace("\r","").Split('\n');return a.Length<8?"":a[0]+"   ·   "+a[1]+"\n"+string.Join("   /   ",a.Skip(2).Take(5))+"\n"+a[7];}
 static Dictionary<string,string> previous(){return read(path("versions")).StartsWith(version+"\n",StringComparison.Ordinal)&&version!=""?map(read(path("versions"))):new Dictionary<string,string>();}
 static void refreshQueue(){candidates=queue(states,active,versions,previous(),full);}
 static void history(string r){string line=DateTime.Now.ToString("yyyy-MM-dd HH:mm")+"   ·   "+one(name)+"   ·   "+one(r);
 Directory.CreateDirectory(location);File.AppendAllText(path("history.log"),line+"\n",Encoding.UTF8);log(line);}
 static string keys(){return T("Оброблено  /  Успішно  /  Зміна режиму  /  Без змін  /  Помилки","Processed  /  Succeeded  /  Mode changed  /  Unchanged  /  Errors");}
 static void optimize(){
 check();if(!capable||candidates.Length==0)return;
 string[] list=candidates.ToArray();var before=art();var old=previous();
 if(!test)write(path("last-compile-before.txt"),name+"   "+version+"   "+DateTime.Now.ToString("s")+"\r\n"+string.Join("\r\n",list.Select(p=>p+"  "+stat(before,p))));
 var done=new List<string>();int bad=0,same=0,changed=0;
 string why="";var timer=Stopwatch.StartNew();bool verified=false;
 try{
 if(sh("getprop ro.build.version.incremental")!=version)throw new Exception(T("Прошивка змінилася","Build changed"));
 var enabled=packages(false);
 if(list.Any(p=>!enabled.Contains(p)||!before.ContainsKey(p)||speed(before[p])||!package(p)))throw new Exception(T("Список змінився. Онови дані.","Package list changed. Rescan."));
 foreach(string p in list){
 if(stop)break;
 string v=sh("getprop ro.product.device; getprop ro.product.model; am get-current-user; getprop ro.serialno; "+safetyCmd);
 if(!v.StartsWith(identity+"\n",StringComparison.Ordinal))throw new Exception(noDevice());
 why=limits(v);if(why!=""||stop)break;
 if(stop)break;
 string r=sh("cmd package compile "+priority+"-m speed-profile "+p,600);
 if(r.Split('\n').Contains("Success"))done.Add(p);else{bad++;log(T("Помилка   ","Error   ")+p);}
 report(done.Count+bad,list.Length,p+"     ·     "+done.Count+" OK     ·     "+bad+" "+T("помилок","errors"));
 if(bad>=3){why=T("Три помилки","Three errors");break;}
 }
 check();var after=art();var now=map(opt("pm list packages -e --show-versioncode --user 0"));
 foreach(string p in done.Where(after.ContainsKey)){
 if(after[p]==before[p])same++;else changed++;
 if(versions.ContainsKey(p)&&now.ContainsKey(p)&&versions[p]==now[p])old[p]=now[p];}
 verified=same+changed==done.Count;
 states=after;versions=now;
 write(path("versions"),version+"\n"+string.Join("\n",old.Select(k=>"package:"+k.Key+" versionCode:"+k.Value)));
 refreshQueue();
 }catch(Exception e){why=e.Message;ready=capable=false;}
 string title=why!=""||stop?T("Перервано","Stopped"):bad>0||!verified?T("Потрібна перевірка","Needs review"):T("Успішно завершено","Completed successfully");
 last=title+"   ·   "+DateTime.Now.ToString("dd.MM.yyyy HH:mm")+"   ·   "+timer.Elapsed.ToString(@"hh\:mm\:ss")+"\n"+(done.Count+bad)+" / "+list.Length+"     ·     "+done.Count+"     ·     "+(verified?changed.ToString():"—")+"     ·     "+(verified?same.ToString():"—")+"     ·     "+bad+(why!=""?"\n"+why:"");
 write(path("latest"),last);write(Path.Combine(data,"recent.txt"),name+"\n"+last);history(last);feedback=title;block=why;
 }
}

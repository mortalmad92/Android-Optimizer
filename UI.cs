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
 static Window win;
 static StackPanel body,nav;
 static TextBlock foot,header;
 static ProgressBar bar;
 static ScrollViewer scroll;
 static Button cancel;
 static DispatcherTimer clock;
 static int page;
 static bool live;
 static Brush C(string hex){return new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));}
 static Brush ink{get{return C(dark?"#EBF2FB":"#132B41");}}
 static Brush mute{get{return C(dark?"#B1C1D7":"#4C6175");}}
 static Brush panel{get{return C(dark?"#1B2D44":"#FFFFFF");}}
 static Brush accent{get{return C(dark?"#7FDFCF":"#007467");}}
 static Thickness gap(double top=0){return new Thickness(0,top,0,0);}
 static TextBlock txt(string s,double z=14,Brush b=null,bool strong=false){
 return new TextBlock{Text=s,FontSize=z,Foreground=b??ink,FontWeight=strong?FontWeights.SemiBold:FontWeights.Normal,TextWrapping=TextWrapping.Wrap,VerticalAlignment=VerticalAlignment.Center};}
 static Button button(string t,Action act,bool main=false,bool yes=true){
 var b=new Button{Content=t,IsEnabled=yes,Padding=new Thickness(15,10,15,10),Foreground=main?Brushes.White:ink,Background=main?C("#2160CB"):C(dark?"#324865":"#E9F0FA"),FontSize=14,FontWeight=FontWeights.SemiBold,Cursor=System.Windows.Input.Cursors.Hand,Margin=new Thickness(0,0,8,0)};
 b.Click+=(s,e)=>{try{act();}catch(Exception err){MessageBox.Show(win,err.Message,"Android Optimizer");}};return b;}
 static WrapPanel row(params UIElement[] u){var r=new WrapPanel{Margin=gap(10)};foreach(var x in u){r.Children.Add(x);if(x is Button)((Button)x).Margin=new Thickness(0,0,8,5);}return r;}
 static StackPanel card(string h,string desc=""){
 var s=new StackPanel();if(h!="")s.Children.Add(txt(h,17,ink,true));
 if(!string.IsNullOrEmpty(desc))line(s,desc);
 body.Children.Add(new Border{Child=s,Background=panel,CornerRadius=new CornerRadius(12),Margin=gap(12),Padding=new Thickness(18,14,18,14)});
 return s;}
 static void line(Panel p,string s,Brush color=null){var t=txt(s,14,color??mute);t.Margin=gap(6);t.LineHeight=21;p.Children.Add(t);}
 static string[] titles(){return english?new[]{"Overview","Optimization","Games","Battery","Live monitor","Storage","Apps","Privacy & DNS","History & restore","Connection","Settings"}:new[]{"Головна","Оптимізація","Ігри","Батарея","Моніторинг","Сховище","Застосунки","Приватність і DNS","Історія й відновлення","Підключення","Налаштування"};}
 static void layout(){
 win.Background=C(dark?"#101E31":"#F0F4F8");
 var rootPanel=new DockPanel();win.Content=rootPanel;
 nav=new StackPanel{Margin=new Thickness(12,20,12,12)};
 var side=new ScrollViewer{Content=nav,Width=230,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,Background=C("#10263D")};
 DockPanel.SetDock(side,Dock.Left);rootPanel.Children.Add(side);
 var main=new DockPanel{Margin=new Thickness(23,18,22,14)};rootPanel.Children.Add(main);
 var top=new DockPanel();DockPanel.SetDock(top,Dock.Top);main.Children.Add(top);
 var reload=button(T("Перевірити пристрій","Scan device"),()=>run(scan));DockPanel.SetDock(reload,Dock.Right);top.Children.Add(reload);header=txt("",24,ink,true);top.Children.Add(header);
 var bottom=new DockPanel{Margin=gap(9)};DockPanel.SetDock(bottom,Dock.Bottom);main.Children.Add(bottom);
 cancel=button(T("Зупинити","Stop"),()=>{stop=true;cancel.IsEnabled=false;foot.Text=T("Завершую поточну команду…","Finishing current command…");});DockPanel.SetDock(cancel,Dock.Right);bottom.Children.Add(cancel);
 bar=new ProgressBar{Height=4,BorderThickness=new Thickness(0),Foreground=C("#008E7B"),Background=C(dark?"#30415A":"#D6E3ED"),Margin=new Thickness(0,0,10,7)};DockPanel.SetDock(bar,Dock.Top);bottom.Children.Add(bar);
 foot=txt("",13,mute);bottom.Children.Add(foot);
 scroll=new ScrollViewer{VerticalScrollBarVisibility=ScrollBarVisibility.Auto};body=new StackPanel{Margin=new Thickness(0,0,8,0)};scroll.Content=body;main.Children.Add(scroll);
 draw();}
 static void go(int n){if(busy)return;page=n;live=false;feedback="";draw();scroll.ScrollToTop();}
 static void draw(){
 nav.Children.Clear();body.Children.Clear();header.Text=titles()[page];cancel.Visibility=Visibility.Collapsed;bar.IsIndeterminate=false;
 var logo=txt("Android Optimizer",19,Brushes.White,true);logo.Margin=new Thickness(10,0,0,3);nav.Children.Add(logo);
 var versionText=txt("3.0   /   "+(portable?"Portable":"Windows"),13,C("#76D9CC"));versionText.Margin=new Thickness(11,0,0,17);nav.Children.Add(versionText);
 string[] icons={"\uE80F","\uE945","\uE7FC","\uE850","\uE9D2","\uEDA2","\uE71D","\uEA18","\uE81C","\uE88E","\uE713"};
 for(int i=0;i<titles().Length;i++){int n=i;var b=button("",()=>go(n));b.Background=C(i==page?"#224E72":"#10263D");b.HorizontalContentAlignment=HorizontalAlignment.Left;b.Padding=new Thickness(10,10,6,10);b.Margin=gap(2);
 var r=new StackPanel{Orientation=Orientation.Horizontal};var ic=txt(icons[i],16,C(i==page?"#81E2D6":"#A0B8CD"));ic.FontFamily=new FontFamily("Segoe MDL2 Assets");ic.Width=27;r.Children.Add(ic);r.Children.Add(txt(titles()[i],14,Brushes.White,i==page));b.Content=r;nav.Children.Add(b);}
 var plug=txt(connected?name:T("Без підключення","Offline"),13,C("#B2C9DA"));plug.Margin=new Thickness(10,18,5,5);nav.Children.Add(plug);
 foot.Text=feedback!=""?feedback:connected?name+"    ·    Android "+android+"    ·    "+os:T("Немає даних із пристрою","No live device data");
 if(!connected&&page<8){
 var off=card(T("Підключи смартфон або планшет","Connect a phone or tablet"),T("1. Увімкни налагодження через USB у параметрах розробника.\n2. Під’єднай один пристрій кабелем і підтвердь доступ на його екрані.\n3. Натисни «Перевірити пристрій» і переглянь доступні дії.","1. Enable USB debugging in Developer options.\n2. Connect one device and authorize the computer on its screen.\n3. Choose Scan device to see the available actions."));
 off.Children.Add(row(button(T("Налаштувати ADB або Wi-Fi","ADB or Wi-Fi setup"),()=>go(9),true)));showLast();return;}
 switch(page){case 0:case 1:home();break;case 2:gamePage();break;case 3:batteryPage();break;case 4:monitor();break;case 5:storagePage();break;case 6:appPage();break;case 7:privacyPage();break;case 8:historyPage();break;case 9:connectPage();break;case 10:settingsPage();break;}
 }
 static void tiles(string[] labels,string[] values){
 var r=new UniformGrid{Columns=labels.Length,Margin=new Thickness(0,12,-9,0)};
 for(int i=0;i<labels.Length;i++){var s=new StackPanel();s.Children.Add(txt(labels[i],13,mute));s.Children.Add(txt(values[i],22,ink,true));r.Children.Add(new Border{Background=panel,CornerRadius=new CornerRadius(11),Padding=new Thickness(13,11,8,11),Margin=new Thickness(0,0,9,0),Child=s});}body.Children.Add(r);}
 static string val(int n,string suffix){return n<0?"—":n.ToString()+suffix;}
 static string temperature(){return temp<0?"—":(temp/10.0).ToString("0.#")+" °C";}
 static string gib(int n){return n<0?"—":(n/1048576.0).ToString("0.#")+" GiB";}
 static void showLast(){
 string s=connected?last:read(Path.Combine(data,"recent.txt"));if(s=="")return;
 var c=card(T("Останній запуск","Last run"));var lines=s.Replace("\r","").Split('\n');
 if(connected&&lines.Length>=2){
 var num=Regex.Matches(lines[1],@"\d+").Cast<Match>().Select(m=>m.Value).ToArray();
 line(c,lines[0],lines[0].Contains("успішно")||lines[0].Contains("successfully")?accent:ink);
 if(num.Length==6){
 var g=new UniformGrid{Columns=5,Margin=gap(8)};var labels=keys().Split('/');
 for(int i=0;i<5;i++){var col=new StackPanel();col.Children.Add(txt(labels[i].Trim(),12,mute));col.Children.Add(txt(i==0?num[0]+" / "+num[1]:num[i+1],19,ink,true));g.Children.Add(col);}c.Children.Add(g);
 }else line(c,keys()+"\n"+lines[1]);if(lines.Length>2)line(c,lines[2]);
 }else {line(c,keys(),mute);line(c,s,ink);}}
 static Button toggle(string label,Action a,bool visible){var b=button(label,a);if(!visible)b.Visibility=Visibility.Collapsed;return b;}
 static void home(){
 var h=card(name+"    ·    Android "+android,os+"    /    "+version+"    /    "+screen+" Hz    /    Wi-Fi "+net+" dBm");
 if(firmware!="")line(h,firmware,accent);
 if(page==0)line(h,T("1   Підтвердь доступ USB      2   Запусти оптимізацію      3   Дочекайся підсумку","1   Authorize USB       2   Start optimization       3   Wait for the result"),accent);
 tiles(new[]{T("Заряд","Charge"),T("Температура","Battery temp"),T("Доступна RAM","Available RAM"),T("Вільне місце","Free storage")},new[]{val(level,"%"),temperature(),gib(avail),gib(free)});
 bool smart=previous().Count>0&&!full;
 var o=card(smart?T("Нові й оновлені застосунки","New and updated apps"):T("Оптимізація застосунків","App optimization"),
 T("У черзі   ","Queued   ")+candidates.Length+"    ·    "+T("Активні пакети   ","Enabled   ")+active.Length+"    ·    "+T("У режимі speed   ","In speed mode   ")+active.Count(p=>speed(stat(states,p))));
 line(o,T("Android компілює код за профілем використання. Пакети speed пропускаються. Це може зайняти кілька хвилин. Не від’єднуй пристрій.","Android compiles code using app profiles. Packages in speed mode are skipped. This can take several minutes. Keep the device connected."));
 if(!capable||block!="")line(o,block!=""?block:T("Лише діагностика. Перевір профіль власника та доступність ART.","Read only. Check the primary user and ART support."),accent);
 o.Children.Add(row(button(T("Оптимізувати застосунки","Optimize apps"),()=>run(optimize,true),true,capable&&block==""&&candidates.Length>0),toggle(full?T("Автовибір","Smart selection"):T("Усі доступні","All eligible"),()=>{full=!full;refreshQueue();draw();},previous().Count>0)));
 showLast();
 if(page==0){
 int points=(thermal>=0&&thermal<2?1:0)+(temp>=0&&temp<390?1:0)+(free>=3145728?1:0)+(level>=((num(snap,@"^ *status: (\d+)")==2)?15:20)?1:0);
 var z=card(T("Готовність до компіляції","Compilation readiness")+"   "+points+" / 4",T("Заряд від 15% на зарядці або 20% без неї, батарея нижче 39 °C, тепловий статус 0–1, вільно від 3 ГіБ.","Charge at least 15% while charging or 20% otherwise, battery below 39 °C, thermal status 0–1, at least 3 GiB free."));
 line(z,(block==""?T("Пороги заряджання, температури та сховища пройдено","Charge, thermal and storage checks passed"):block)+"    ·    "+T("Тепловий статус ","Thermal status ")+val(thermal,""),accent);
 line(z,T("Активні служби оновлення зі списку перевірки","Recognized active update services")+"   "+(services==""?"—":services));
 z.Children.Add(row(button(T("Показники наживо","Live charts"),()=>go(4)),button(T("Зберегти звіт","Save report"),save)));
 }else card(T("Як працює автовибір","How smart selection works"),T("Перший запуск охоплює всі доступні пакети. Наступні порівнюють версії з попереднім успішним проходом. Після зміни прошивки черга оновлюється. За відсутності версії пакет перевіряється повторно.","The first run covers all eligible packages. Subsequent runs compare version codes. A firmware change resets the selection. Unknown versions are checked again."));}
 static void batteryPage(){
 tiles(new[]{T("Заряд","Charge"),T("Температура","Temperature"),T("Тепловий статус","Thermal status")},new[]{val(level,"%"),temperature(),val(thermal,"")});
 var s=card(T("Дані контролера батареї","Battery controller"),T("Риска означає, що Android не надає показника. Оцінка зносу можлива лише за наявності обох значень ємності. Це не лабораторний вимір.","A dash means unavailable. Approximate wear requires both full and design capacity. This is not a laboratory measurement."));
 s.Children.Add(row(button(T("Прочитати показники","Read battery"),()=>run(inspectBattery),true)));if(battery!="")card(T("Ємність і розряд","Capacity and discharge"),battery);}
 static void monitor(){
 var s=card(T("Останні 60 вимірів","Last 60 samples"),T("Оновлення приблизно кожні три секунди, поки сторінка відкрита.","Refreshes about every three seconds while this page is open."));
 s.Children.Add(row(button(live?T("Пауза","Pause"):T("Почати","Start"),()=>{live=!live;if(live)tick();else draw();},true)));
 for(int i=0;i<3;i++){var c=card(new[]{"CPU","RAM",T("Температура батареї","Battery temperature")}[i]+"     "+(samples.Count==0||samples.Last()[i]<0?"—":samples.Last()[i].ToString("0.0")+(i==2?" °C":" %")));
 var plot=new Canvas{Width=600,Height=75};for(int j=0;j<=3;j++)plot.Children.Add(new System.Windows.Shapes.Line{X1=0,X2=600,Y1=j*25,Y2=j*25,Stroke=mute,Opacity=.16});
 for(int j=0;j<samples.Count;j++){double v=samples[j][i];if(v<0)continue;var mark=new System.Windows.Shapes.Rectangle{Width=7,Height=Math.Max(1,75*Math.Min(1,v/(i==2?60:100))),Fill=i==1?C("#5689E4"):accent,RadiusX=2,RadiusY=2};Canvas.SetLeft(mark,j*10);Canvas.SetBottom(mark,0);plot.Children.Add(mark);}
 c.Children.Add(new Viewbox{Child=plot,Height=75,Stretch=Stretch.Fill,Margin=gap(10)});}}
 static void storagePage(){
 var c=card(T("Сховище","Storage")+"    ·    "+gib(free)+T(" вільно"," free"),T("Дані Android можуть бути кешовані. Кеш може входити до загального обсягу даних. Очищення обираєш і підтверджуєш на пристрої.","Android storage statistics may be cached. Data totals can include cache. Review and confirm any cleanup on the device."));
 c.Children.Add(row(button(T("Аналіз","Analyze"),()=>run(storage),true),button(T("Відкрити сховище Android","Open Android storage"),()=>run(()=>native("android.settings.INTERNAL_STORAGE_SETTINGS")))));if(disk!="")card(T("Категорії","Categories"),disk);}

 static void confirm(string msg,Action act){if(!busy&&MessageBox.Show(win,name+"\n\n"+msg,"Android Optimizer",MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No)==MessageBoxResult.Yes)run(act);}
 static void gamePage(){
 var s=card(T("Режими Android Game Manager","Android Game Manager"),T("Перевірка може тривати кілька хвилин. Лише режими, які підтримує пристрій. UI FPS вимірює кадри Android за дві секунди й може не охоплювати гру Vulkan або OpenGL.","Discovery can take minutes. Only supported modes are offered. UI FPS samples Android frames over two seconds and may miss Vulkan or OpenGL gameplay."));
 s.Children.Add(row(button(T("Знайти ігри","Find games"),()=>run(()=>{listGames();feedback=T("Знайдено ігор   ","Games found   ")+games.Count;},true),true)));
 if(frameInfo!="")card("UI FPS",frameInfo);
 foreach(var g in games.ToArray()){
 string p=g.Key;var c=card(p,g.Value);var actions=row(button("UI FPS",()=>run(()=>frames(p))));
 foreach(var m in new[]{"standard","performance","battery"})if(choice(g.Value,m)&&choice(g.Value,modeOf(g.Value))&&m!=modeOf(g.Value)){string target=m;actions.Children.Add(button(m,()=>confirm(p+" → "+target+"\n"+T("Може змінити нагрівання, якість графіки й час роботи. Зберегти початковий режим і застосувати?","May affect heat, graphics and battery life. Save current mode and apply?"),()=>gameChange(p,target,false)),false,ready));}
 c.Children.Add(actions);}}
 static void appPage(){
 var s=card(T("Необов’язкові системні програми","Optional system apps"),T("Тільки обмежений набір додаткових програм. Вимкнена програма зникне з меню й перестане працювати. Дані залишаються. Відновлення доступне в «Історії».","Only a small set of optional apps is eligible. A disabled app disappears from the launcher and stops working. Data stays on the device. Restore under History."));
 s.Children.Add(row(button(T("Перевірити список","Check eligibility"),()=>run(()=>{appRead();feedback=T("Знайдено   ","Found   ")+apps.Count;}),true),button(T("Усі програми на пристрої","Apps on device"),()=>run(()=>native("android.settings.MANAGE_APPLICATIONS_SETTINGS")))));
 foreach(string app in apps){var c=card(app);c.Children.Add(row(button(T("Вимкнути для власника","Disable for owner"),()=>confirm(app+"\n"+T("Зберегти стан і вимкнути для профілю власника? Програма та пов’язані дії стануть недоступні.","Save state and disable for the owner? App functions and linked actions will be unavailable."),()=>appChange(app,false)),false,ready&&read(backup("app-"+app))=="")));}}
 static void privacyPage(){
 var d=card(T("Приватний DNS","Private DNS"),T("AdGuard отримуватиме DNS-запити всього пристрою. Деякі мережі, сайти та винагороди в іграх можуть перестати працювати. Власний активний DNS не замінюється автоматично.","AdGuard will receive device DNS queries. Some networks, sites and game rewards may stop working. Active custom DNS is not automatically replaced."));
 d.Children.Add(row(button(T("Перевірити DNS","Check DNS"),()=>run(dnsRead)),button("AdGuard DNS",()=>confirm(T("Спробувати dns.adguard-dns.com для всього пристрою? Збережу попередній DNS. У разі відмови мережі віднови його в налаштуваннях Android.","Try dns.adguard-dns.com device-wide? Previous DNS will be saved. If connectivity fails, restore it in Android settings."),()=>dnsChange(false)),true,ready&&dns!=""&&dnsMode!="hostname"&&read(backup("dns"))==""),
 button(T("Відкрити на пристрої","Open on device"),()=>run(()=>native("android.net.conn.PRIVATE_DNS")))));
 line(d,dns);
 var s=card(T("Перевірка дозволів","Permission review"),T("Показує явні дозволи AppOps у режимі allow. Не охоплює всі дозволи, вбудовані трекери або мережевий трафік. Риска означає відсутність збігів або даних.","Lists explicit AppOps allow entries. This is not a full permission, SDK tracker or traffic audit. A dash indicates no matches or missing data."));
 s.Children.Add(row(button(T("Перевірити","Review"),()=>run(privacy),true),button(T("Приватність Android","Android privacy"),()=>run(()=>native("android.settings.PRIVACY_SETTINGS")))));if(audit!="")line(s,audit);
 var tr=card(T("Ознаки рекламних SDK","Ad and analytics SDK indicators"),T("Локальний пошук назв восьми SDK у даних Android. Збіг не доводить передавання даних. Без збігів теж можуть бути трекери.","Local search for eight SDK names in Android package information. Matches do not prove data transfer. Some trackers may be missed."));
 tr.Children.Add(row(button(T("Шукати ознаки","Look for indicators"),()=>run(trackers,true))));if(tracker!="")line(tr,tracker);}
 static void historyPage(){
 var c=card(T("Локальні копії","Local backups"),T("Знімок містить режими ART, DNS, стани вибраних програм та вже виявлених ігор. Програма окремо записує початкові налаштування перед змінами. Відновлення стосується цих налаштувань на тій самій прошивці. Дані програм і скомпільований код не копіюються.","Snapshots contain ART modes, DNS, eligible apps and discovered games. Initial settings are saved separately before edits. Restore covers these settings on the same build. App data and compiled code are not copied."));
 c.Children.Add(row(button(T("Створити знімок","Save snapshot"),()=>run(snapshot),true,connected&&ready),button(T("Папка на ПК","Local folder"),()=>Process.Start("explorer.exe","\""+data+"\"")),button(T("Зберегти звіт","Save report"),save)));
 if(snapshotText!="")line(c,snapshotText);
 if(connected){
 foreach(var file in Directory.GetFiles(location,"*.undo")){
 var k=Path.GetFileNameWithoutExtension(file);if(read(file)=="")continue;
 var saved=undo(k);var panel2=card(k,saved==""?T("Інша версія прошивки. Перевір копію вручну.","Different build. Review backup manually."):saved);
 if(saved=="")continue;
 panel2.Children.Add(row(button(T("Відновити","Restore"),()=>confirm(T("Замінити поточне налаштування збереженим значенням?","Replace the current setting with the saved value?")+"\n"+k+"\n"+saved,()=>{
 if(k=="dns")dnsChange(true);else if(k.StartsWith("app-"))appChange(k.Substring(4),true);
 else if(k.StartsWith("game-")&&package(k.Substring(5))){var p=k.Substring(5);games[p]=sh("cmd game list-modes "+p);gameChange(p,saved,true);}}),false,ready)));}}
 showLast();
 var records=Directory.GetDirectories(data).Where(p=>Regex.IsMatch(Path.GetFileName(p),"^[A-F0-9]{24}$")).SelectMany(p=>read(Path.Combine(p,"history.log")).Split('\n')).Where(x=>x!="").OrderByDescending(x=>x).Take(40);
 card(T("Останні дії на цьому ПК","Recent actions on this PC"),string.Join("\n",records));
 card(T("Поточний сеанс","Current session"),readLog());}
 static TextBox field(string hint){return new TextBox{Width=180,ToolTip=hint,VerticalContentAlignment=VerticalAlignment.Center,Padding=new Thickness(8),Margin=new Thickness(0,0,8,6),MaxLength=25};}
 static void connectPage(){
 var a=card("ADB   ·   USB",toolInfo+"\n"+T("Встановлення завантажує Platform-Tools 37.0.4 з Google та перевіряє SHA-256. Драйвери Windows окремі. Зміна версії ADB може перервати інші сеанси.","Setup downloads Google Platform-Tools 37.0.4 and verifies SHA-256. Windows drivers are separate. Switching ADB versions may interrupt other sessions."));
 a.Children.Add(row(button(T("Встановити ADB","Install ADB"),()=>confirm(T("Завантажити ADB з dl.google.com? Продовжуй лише після ознайомлення з ліцензією Android SDK.","Download ADB from dl.google.com? Review the Android SDK license before continuing."),install),true,!Directory.Exists(toolDir)),button(T("Ліцензія SDK","SDK license"),()=>Process.Start("https://developer.android.com/studio#terms"))));
 if(toolInfo.Contains("1.0.31"))line(a,T("Наявна версія ADB застаріла для сполучення через Wi-Fi. Спочатку встанови нову версію.","This ADB version predates wireless pairing. Install the newer version first."),accent);
 var c=card(T("Бездротове налагодження","Wireless debugging"),T("Android 11+ і сучасний ADB. Використовуй власну мережу. У параметрах розробника ввімкни бездротове налагодження та вибери сполучення за кодом.","Android 11+ and modern ADB. Use your own network. Enable Wireless debugging in Developer options and select pairing by code."));
 var pa=field("192.168.1.10:37001");var pw=new PasswordBox{MaxLength=6,Width=95,Padding=new Thickness(8),Margin=new Thickness(0,0,8,6)};var addr=field("192.168.1.10:40001");
 line(c,T("1   Адреса IPv4:порт сполучення та шестизначний код","1   Pairing IPv4:port and six-digit code"));
 c.Children.Add(row(pa,pw,button(T("Сполучити","Pair"),()=>{var code=pw.Password;pw.Clear();var ip=pa.Text.Trim();run(()=>pair(ip,code));},true)));
 line(c,T("2   Адреса IPv4:порт із головного екрана бездротового налагодження","2   IPv4:port from the main Wireless debugging screen"));
 c.Children.Add(row(addr,button(T("Підключити","Connect"),()=>{var ip=addr.Text.Trim();run(()=>connect(ip));},true),button(T("Відключити","Disconnect"),()=>run(()=>{call("disconnect "+wifi);wifi="";connected=ready=capable=false;}),false,wifi!="")));
 line(c,T("Після роботи вимкни бездротове налагодження на пристрої. Код не зберігається.","Turn off wireless debugging on the device when finished. The code is not stored."));}
 static void settingsPage(){
 var c=card(T("Вигляд","Appearance"),portable?"Portable":data);
 c.Children.Add(row(button(dark?T("Світла тема","Light theme"):T("Темна тема","Dark theme"),()=>{dark=!dark;prefs();layout();}),button(english?"Українська":"English",()=>{english=!english;prefs();feedback=battery=disk=audit=frameInfo="";layout();if(connected)run(scan);})));
 var u=card("GitHub Releases",T("Перевірка виконується за запитом. Програма не запускає завантажені випуски автоматично.","Checks on request. Downloaded releases are never run automatically.")+"\n"+update);
 u.Children.Add(row(button(T("Перевірити оновлення","Check for updates"),()=>run(releases),true),button("GitHub",()=>Process.Start("https://github.com/"+repo+"/releases"))));
 card(T("Локальні дані","Local data"),T("Версії пакетів, історія та знімки зберігаються на цьому ПК. Перед передачею звіту переглянь його вміст. Вимкни налагодження USB після роботи.","Versions, history and snapshots stay on this PC. Review reports before sharing. Turn off USB debugging when finished."));}
 static void prefs(){write(Path.Combine(data,"preferences"),(dark?"dark":"light")+" "+(english?"en":"uk"));}
 static void save(){var d=new Microsoft.Win32.SaveFileDialog{FileName="Android-"+DateTime.Now.ToString("yyyyMMdd-HHmm")+".txt",Filter="Text|*.txt"};if(d.ShowDialog(win)==true)File.WriteAllText(d.FileName,string.Join("\r\n",new[]{name,os+" "+version,keys(),last,battery,disk,frameInfo,readLog()}),Encoding.UTF8);}

 static void report(int n,int total,string msg){win.Dispatcher.Invoke(()=>{foot.Text=n+" / "+total+"     "+msg;bar.IsIndeterminate=false;bar.Value=100.0*n/total;});}
 static void tick(){if(!busy&&page==4&&live)run(sample,false,true);}
 static async void run(Action action,bool cancellable=false,bool polling=false){
 if(busy)return;
 busy=true;stop=false;feedback="";if(!polling)live=false;
 nav.IsEnabled=body.IsEnabled=false;
 cancel.Visibility=cancellable?Visibility.Visible:Visibility.Collapsed;cancel.IsEnabled=true;
 bar.IsIndeterminate=!polling;bar.Value=0;foot.Text=T("Триває перевірка…","Checking…");
 try{await Task.Run(action);if(feedback=="")feedback=stop?T("Зупинено","Stopped"):T("Готово","Done");}
 catch(Exception ex){live=false;feedback=one(ex.Message);log(feedback);if(action==scan||feedback==noDevice())connected=ready=capable=false;}
 busy=false;nav.IsEnabled=body.IsEnabled=true;bar.IsIndeterminate=false;draw();}
 static void screenshot(string name2){
 win.UpdateLayout();var bmp=new RenderTargetBitmap((int)win.ActualWidth,(int)win.ActualHeight,96,96,PixelFormats.Pbgra32);bmp.Render(win);
 var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(bmp));using(var file=File.Create(name2+".png"))enc.Save(file);}
 [STAThread] public static int Main(string[] args){
 ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
 test=args.Contains("--test");portable=File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"portable.flag"));
 data=test?Path.GetFullPath("testdata"):portable?Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Data"):Path.Combine(root,"3");
 Directory.CreateDirectory(data);
 string options=read(Path.Combine(data,"preferences"));english=options.Contains("en");dark=options.Contains("dark");
 var app=new Application();win=new Window{Title="Android Optimizer 3.0",Width=Math.Min(1100,SystemParameters.WorkArea.Width-12),Height=Math.Min(810,SystemParameters.WorkArea.Height-12),MinWidth=810,MinHeight=560,WindowStartupLocation=WindowStartupLocation.CenterScreen,FontFamily=new FontFamily("Segoe UI"),UseLayoutRounding=true};
 using(var sr=Assembly.GetExecutingAssembly().GetManifestResourceStream("style.xaml"))win.Resources=(ResourceDictionary)System.Windows.Markup.XamlReader.Load(sr);
 try{detect();}catch(Exception e){feedback=e.Message;}
 layout();clock=new DispatcherTimer{Interval=TimeSpan.FromSeconds(3)};clock.Tick+=(s,e)=>tick();clock.Start();
 win.Closing+=(s,e)=>{if(busy){e.Cancel=true;stop=true;foot.Text=T("Дочекайся закінчення команди.","Wait for the current command.");}};
 if(test){win.ShowInTaskbar=false;win.WindowStartupLocation=WindowStartupLocation.Manual;win.Left=-5000;}
 win.Loaded+=async(s,e)=>{
 if(!test){if(adb!=null)run(scan);else go(9);return;}
 try{await Task.Run((Action)tests);draw();screenshot("overview");for(int j=0;j<2;j++){
 for(int i=0;i<11;i++){go(i);win.UpdateLayout();if(i==4||i==8||i==9)screenshot("page"+i+"-"+j);}
 dark=english=true;layout();}
 File.WriteAllText("tests.txt","PASS\n"+readLog());app.Shutdown(0);}
 catch(Exception err){File.WriteAllText("tests.txt",err.ToString());app.Shutdown(1);}
 };
 return app.Run(win);}
}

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

partial class App{
 static void assert(bool v,string msg){if(!v)throw new Exception("Test failed "+msg);}
 static void simulated(){
 string oldData=data;data=Path.Combine(data,"sim-"+Guid.NewGuid().ToString("N"));
 string m="off",h="null",mode="standard";bool enabled=true,refuse=false;int count=0;string app=optional[0];
 serial=stable="unitTest";identity="test\nunit\n0\nunitTest";device="test";model="unit";user="0";ready=connected=capable=true;version="fake";
 simulation=cmd=>{
 if(cmd=="devices")return "List of devices attached\nunitTest\tdevice";
 var c=cmd.Substring(cmd.IndexOf("shell \"")+7).TrimEnd('"');
 if(c=="getprop ro.product.model")return model;
 if(c=="getprop ro.build.version.incremental")return version;
 if(c.StartsWith("getprop ro.product.device"))return "test\nunit\n0\nunitTest"+(c.Contains("dumpsys")?"\nlevel: 80\ntemperature: 300\nThermal Status: 0\n/data 9000000 3 6000000 34% /data":"");
 if(c.StartsWith("settings get global"))return c.EndsWith("mode")?m:h;
 if(c.StartsWith("settings put")||c.StartsWith("settings delete")){
 if(refuse)return "Permission denied";
 string v=c.StartsWith("settings delete")?"null":c.Split(' ').Last();if(c.Contains("private_dns_mode"))m=v;else h=v;return "";}
 if(c.StartsWith("dumpsys connectivity"))return "ValidatedPrivateDnsAddresses: [94.140.14.14]";
 if(c.StartsWith("ping "))return "PING example.org";
 if(c.StartsWith("cmd game list-modes"))return "current mode: "+mode+", available game modes: [standard,performance]";
 if(c.StartsWith("cmd game mode")){mode=c.Split(' ')[5];return "";}
 if(c.StartsWith("pm list packages"))return (enabled!=c.Contains(" -d "))?"package:"+app:"";
 if(c.StartsWith("dumpsys package dexopt"))return "  ["+app+"]\n [status="+(count==0?"verify":"speed-profile")+"]";
 if(c.StartsWith("dumpsys package "))return "User 0: enabled=0";
 if(c.StartsWith("pm disable-user")){enabled=false;return "disabled";}
 if(c.StartsWith("pm default-state")){enabled=true;return "";}
 if(c.StartsWith("cmd package compile")){count++;return "Success";}
 throw new Exception("Unexpected mock command "+c);};
 try{
 dnsChange(false);assert(m=="hostname"&&h=="dns.adguard-dns.com","dns set");dnsChange(true);assert(m=="off"&&h=="null","dns restore");
 refuse=true;bool denied=false;try{dnsChange(false);}catch{denied=true;}assert(denied&&m=="off"&&h=="null","dns denied");
 games["unit.game"]="";gameChange("unit.game","performance",false);assert(mode=="performance","mode set");gameChange("unit.game","",true);assert(mode=="standard","game restore");
 appChange(app,false);assert(!enabled,"disable");appChange(app,true);assert(enabled,"restore");
 bool reject=false;try{appChange("com.android.updater",false);}catch{reject=true;}assert(reject&&enabled,"protect updates");
 active=candidates=new[]{app};optimize();assert(count==1&&last.Contains("1 / 1"),"compilation");
 string before=identity;identity="changed";reject=false;try{check();}catch{reject=true;}identity=before;assert(reject,"wrong device");
 }finally{simulation=null;data=oldData;connected=ready=capable=false;serial=stable=model=name=last=feedback=version=block=services="";games.Clear();apps.Clear();journal.Clear();}}
 static void tests(){simulated();
 string b="level: 16\ntemperature: 300\nThermal Status: 0\n  status: 2\n/dev/block/dm 10000000 1 4567000 10% /data";
 assert(limits(b)==""&&limits(b.Replace("16","14"))!=""&&limits(b.Replace("status: 2","status: 3"))!=""&&limits(b.Replace("300","390"))!=""&&limits(b.Replace("Status: 0","Status: 2"))!=""&&limits(b.Replace("4567000","1024"))!=""&&limits("")!="","limits");
 assert(!address("8.8.8.8:5555")&&!address("192.168.0.1:99999")&&address("192.168.0.2:45576")&&!address("10.0.0.1:5;sh")&&!package("abc.def;sh")&&!package("../app")&&!validSerial("aa --help")&&!safeHost("host;echo")&&!optional.Contains("com.android.updater"),"input filters");
 var t=parseArt("  [a.b]\n  arm64: [status=verify]\n  [a.c]\n arm64: [status=speed] [primary-abi]\n  [a.d]\n arm64: [status=speed-profile]");
 var ve=map("package:a.b versionCode:23\npackage:a.d versionCode:41");
 assert(queue(t,t.Keys.ToArray(),ve,ve,false).Length==0&&queue(t,t.Keys.ToArray(),ve,map("package:a.b versionCode:22"),false).Length==2&&plan(t.Keys.ToArray(),t).Length==2,"smart queue");
 assert(!choice("available game modes: [standard,custom]","performance")&&choice("available game modes: [standard, performance]","performance"),"games");
 if(File.Exists("../platform.zip")&&!Directory.Exists(toolDir))extract("../platform.zip");
 log("Offline validation passed");
 if(adb==null||!call("devices").Contains("\tdevice"))return;
 scan();log("ART "+states.Count+" queue "+candidates.Length+" ready "+capable+" block "+block);
 inspectBattery();storage();sample();Thread.Sleep(550);sample();dnsRead();appRead();listGames();privacy();trackers();
 log("SDK "+tracker.Split('\n')[0]);log("Game count "+games.Count+" / optional apps "+apps.Count+" / battery "+battery+" / storage "+disk);
 assert(connected&&states.Count>0&&samples.Count==2&&candidates.All(p=>package(p)&&!speed(states[p])),"read-only scan");
 }}


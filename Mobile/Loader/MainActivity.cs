using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Widget;
using Android.Graphics;
using Meridian.ApkPatch;
using Uri=Android.Net.Uri;
using File=System.IO.File;
using Path=System.IO.Path;

namespace AscensionMobile;
#if BRIDGE
[Activity(MainLauncher=true,Exported=true,Label="Ascension Menu Bridge",ConfigurationChanges=ConfigChanges.Orientation|ConfigChanges.ScreenSize|ConfigChanges.KeyboardHidden)]
#else
[Activity(MainLauncher=true,Exported=true,Label="Ascension Menu Loader",ConfigurationChanges=ConfigChanges.Orientation|ConfigChanges.ScreenSize|ConfigChanges.KeyboardHidden)]
#endif
public sealed class MainActivity:Activity {
#if BRIDGE
 const string Game="com.ascensionsandbox.game", Copy=Game+".ascensionbridge";
 byte[] Payload(string name){using var input=Assets!.Open(name);using var b=new MemoryStream();input.CopyTo(b);return b.ToArray();}
#else
 const string Game="com.ascensionsandbox.game", Copy=Game+".ascensionmenu";
#endif
 const string Repo="https://github.com/cobadevet/AscensionMenu";
 string Cache(string name)=>Path.Combine(CacheDir!.AbsolutePath,name);
 string KeyFile=>Path.Combine(FilesDir!.AbsolutePath,"local.pem");
 TextView summary=null!,state=null!;
 LinearLayout stack=null!;
 ProgressBar bar=null!;
 Button play=null!,install=null!;
 string? input;
 bool busy,prompted;
 int Px(int n)=>(int)(n*Resources!.DisplayMetrics!.Density);
 TextView Text(string value,int size,string color){
  var label=new TextView(this){Text=value,TextSize=size};
  label.SetTextColor(Color.ParseColor(color));label.SetPadding(0,Px(6),0,Px(6));stack.AddView(label);return label;
 }
 Button ActionButton(string title,Action action,bool gold=false){
  var button=new Button(this){Text=title,TextSize=16};
  button.SetAllCaps(false);button.SetTextColor(Color.ParseColor(gold?"#1B1722":"#F6E5BB"));
  button.SetBackgroundColor(Color.ParseColor(gold?"#E7BD70":"#32283F"));
  button.Click+=(_,_)=>{try{if(!busy)action();}catch(Exception ex){state.Text=ex.Message;}};
  stack.AddView(button,new LinearLayout.LayoutParams(-1,Px(54)){TopMargin=Px(8)});return button;
 }
 protected override void OnCreate(Bundle? saved){
  base.OnCreate(saved);
  var buildStamp=Cache("build.txt");
  var revision=typeof(MainActivity).Module.ModuleVersionId.ToString();
  if(!File.Exists(buildStamp)||File.ReadAllText(buildStamp)!=revision){
   File.Delete(Cache("play.apk"));File.WriteAllText(buildStamp,revision);
  }
  var scroll=new ScrollView(this){FillViewport=true};scroll.SetBackgroundColor(Color.ParseColor("#18141F"));
  stack=new LinearLayout(this){Orientation=Orientation.Vertical};
  stack.SetPadding(Px(24),Px(44),Px(24),Px(54));scroll.AddView(stack);SetContentView(scroll);
#if BRIDGE
  Text("MERIDIAN BRIDGE     •     1.0.8 PREVIEW",14,"#E7BD70");
  Text("Select MeridianLoader.apk first, then the original game APK. This builds a separate game with Meridian and Ascension Menu.",16,"#FFF2D7");
  ActionButton("Get Meridian Loader 0.3.5",()=>StartActivity(new Intent(Intent.ActionView,Uri.Parse("https://github.com/Saugataga/Meridian-manager/releases/tag/v0.3.5"))));
  ActionButton("Select MeridianLoader.apk",()=>Pick(4));
#else
  Text("ASCENSION   /   MOBILE     •     1.0.8  BETA 1",13,"#E7BD70");
  Text("Ascension Menu",30,"#FFF2D7");
#endif
  Text("Ascension Sandbox 0.14.13   ·   ARM64",16,"#C6BCD4");
  summary=Text("",16,"#C6DFB5");
  state=Text("Create a separate game with its own saves. Back up your signing key before removing this loader.",15,"#E3DCEA");
  bar=new ProgressBar(this,null,Android.Resource.Attribute.ProgressBarStyleHorizontal){Max=100};stack.AddView(bar);
  play=ActionButton("Play Ascension Menu",()=>StartActivity(PackageManager!.GetLaunchIntentForPackage(Copy)!),true);
  ActionButton("Build from installed game",()=>BuildGame(null),true);
  ActionButton("Choose original APK",()=>Pick(1));
  install=ActionButton("Install game copy",Install,true);
  Text("Tap AM in a journey to open the editor. Hold for Quick Menu. Drag to move. On point-buy, tap Character Editor.",15,"#E3DCEA");
  Text("Updates & recovery",21,"#E7BD70");
  Text("Update the official game first. Use a compatible loader and rebuild. Never uninstall the game copy to update it. Keep the private signing key safe. It does not contain saves.",14,"#C6BCD4");
  ActionButton("Back up private key",()=>Pick(2));
  ActionButton("Restore private key",()=>{if(File.Exists(KeyFile))throw new IOException("A key already exists. Restore only in a new loader installation.");Pick(3);});
  ActionButton("Releases and support",()=>StartActivity(new Intent(Intent.ActionView,Uri.Parse(Repo+"/releases"))));
  ActionButton("Credits & licenses",()=>{using var read=new StreamReader(Assets!.Open("meridian.txt"));using var ce=new StreamReader(Assets!.Open("cecil.txt"));new AlertDialog.Builder(this)!.SetTitle("APK packaging • Saugataga")!.SetMessage(read.ReadToEnd()+"\n\nMono.Cecil\n"+ce.ReadToEnd())!.SetPositiveButton("Close",(_,_)=>{})!.Show();});
 }
 string? Installed(string id){
  try{return PackageManager!.GetApplicationInfo(id,PackageInfoFlags.MetaData)?.SourceDir;}catch(PackageManager.NameNotFoundException){return null;}
 }
 protected override void OnResume(){
  base.OnResume();input=Installed(Game);
  var has=Installed(Copy)!=null;play.Visibility=has?ViewStates.Visible:ViewStates.Gone;
  var version=input==null?null:PackageManager!.GetPackageInfo(Game,PackageInfoFlags.MetaData)?.VersionName;
  summary.Text=(version==null?"Original game not detected":"Installed game: "+version)+(has?"   ·   Game copy installed":"");
  if(!prompted&&version!=null&&version!="0.14.13"&&!has){prompted=true;OfferCompatible(version);}
  ShowInstall();
 }
 void OfferCompatible(string version){
  new AlertDialog.Builder(this)!.SetTitle("Get the compatible game version?")!
   .SetMessage($"Your installed game is {version}. Ascension Menu Mobile needs 0.14.13 for ARM64. Download the original Android APK from itch.io, then choose it here. You can keep your existing game and saves. If itch.io only offers a newer build, check the loader releases.")!
   .SetPositiveButton("Open itch.io",(_,_)=>StartActivity(new Intent(Intent.ActionView,Uri.Parse("https://ascensionsandbox.itch.io/ascension-sandbox"))))!
   .SetNeutralButton("Choose APK",(_,_)=>Pick(1))!.SetNegativeButton("Later",(_,_)=>{})!.Show();
 }
 void ShowInstall()=>install.Visibility=!busy&&File.Exists(Cache("play.apk"))?ViewStates.Visible:ViewStates.Gone;
 void Pick(int action){
  var intent=new Intent(action==2?Intent.ActionCreateDocument:Intent.ActionOpenDocument);
  intent.AddCategory(Intent.CategoryOpenable);intent.SetType(action==2?"application/octet-stream":"*/*");
  if(action==2){if(!File.Exists(KeyFile))throw new IOException("Build a copy first.");intent.PutExtra(Intent.ExtraTitle,"Ascension-private-key.pem");}
  StartActivityForResult(intent,action);
 }
 protected override void OnActivityResult(int request,Result result,Intent? data){
  base.OnActivityResult(request,result,data);
  if(result!=Result.Ok||data?.Data is not Uri uri)return;
  try{
#if BRIDGE
   if(request==4){
    using var file=ContentResolver!.OpenInputStream(uri)!;
    var payload=new byte[6390178];file.ReadExactly(payload);
    if(file.ReadByte()!=-1||Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(payload))!="BE7DF0A7455BA5DB5EEDE6A0BB6876DCFBA4376FBD11BFCA110D1FE896E4EE44")throw new IOException("Expected Meridian Loader 0.3.5.");
    File.WriteAllBytes(Cache("meridian.apk"),payload);state.Text="Meridian verified. Choose your game APK.";return;
   }
#endif
   if(request==1){BuildGame(uri);return;}
   if(request==2){using var dst=ContentResolver!.OpenOutputStream(uri,"wt")!;using var src=File.OpenRead(KeyFile);src.CopyTo(dst);state.Text="Private key exported. Keep it offline and never share it.";return;}
   if(request!=3||File.Exists(KeyFile))return;
   using var source=ContentResolver!.OpenInputStream(uri)!;
   using var reader=new StreamReader(source);var chars=new char[16384];int count=reader.ReadBlock(chars,0,chars.Length);
   if(count==chars.Length)throw new IOException("Invalid backup.");
   using var key=SigningKey.FromPem(new string(chars,0,count));
   using var cert=System.Security.Cryptography.X509Certificates.X509CertificateLoader.LoadCertificate(key.Certificate);
   if(!cert.GetPublicKey().SequenceEqual(key.Rsa.ExportRSAPublicKey()))throw new IOException("Key and certificate do not match.");
   SaveKey(key);state.Text="Signing key restored.";
  }catch(Exception e){state.Text=e.Message;}
 }
 void SaveKey(SigningKey key){File.WriteAllText(KeyFile+".new",key.ToPem());File.Move(KeyFile+".new",KeyFile);}
 async void BuildGame(Uri? uri){
#if BRIDGE
  if(!File.Exists(Cache("meridian.apk"))){state.Text="Select MeridianLoader.apk first.";return;}
#endif
  var path=input;
  if(uri==null&&path!=null&&PackageManager!.GetPackageInfo(Game,PackageInfoFlags.MetaData)?.VersionName is string v&&v!="0.14.13"){OfferCompatible(v);return;}
  if(uri==null&&path==null){state.Text="Choose the original APK first.";return;}
  if(Installed(Copy)!=null&&!File.Exists(KeyFile)){state.Text="Restore your original signing key before rebuilding.";return;}
  busy=true;ShowInstall();bar.Progress=0;state.Text="Checking your copy…";
  var picked=Cache("source.apk");var temp=Cache("building.apk");var output=Cache("play.apk");
  try{
   await Task.Run(()=>{
    File.Delete(output);File.Delete(temp);
    if(uri!=null){
     using var src=ContentResolver!.OpenInputStream(uri)!;using var dest=File.Create(picked);
     var buffer=new byte[65536];int n;while((n=src.Read(buffer))>0){if(dest.Length+n>MobileGame.PackageBytes)throw new IOException("Unexpected APK size.");dest.Write(buffer,0,n);}
     path=picked;
    }
    MobileGame.Check(path!);
    using var key=File.Exists(KeyFile)?SigningKey.FromPem(File.ReadAllText(KeyFile)):SigningKey.Generate("Ascension Menu local game");
    if(!File.Exists(KeyFile))SaveKey(key);
    using var stream=Assets!.Open("editor.bin");using var bytes=new MemoryStream();stream.CopyTo(bytes);
    ApkPatcher.Patch(new(){
#if BRIDGE
     MeridianSource=Cache("meridian.apk"),Bridge=Payload("bridge.bin"),BridgeManifest=Payload("bridge.json"),PackageSuffix=".ascensionbridge",Label="Ascension Sandbox (AM + Meridian)",
#endif
     InputApk=path!,OutputApk=temp,Key=key,Editor=bytes.ToArray(),Progress=p=>RunOnUiThread(()=>{state.Text=p.Step;bar.Progress=(int)(100*p.Fraction);})});
    File.Move(temp,output);
   });
   state.Text="Game copy ready. Tap Install game copy and confirm in Android.";bar.Progress=100;
  }catch(Exception e){state.Text="Build stopped. "+e.Message;}
  finally{busy=false;ShowInstall();foreach(var f in new[]{picked,temp})try{File.Delete(f);}catch(IOException){}}
 }
 void Install(){
  if(OperatingSystem.IsAndroidVersionAtLeast(26)&&!PackageManager!.CanRequestPackageInstalls()){
   state.Text="Allow installs from this loader, return here and tap Install game copy again.";
   StartActivity(new Intent(Android.Provider.Settings.ActionManageUnknownAppSources,Uri.Parse("package:"+PackageName)));return;
  }
  var intent=new Intent(Intent.ActionView);intent.SetDataAndType(Uri.Parse(PackageFile.Location),"application/vnd.android.package-archive");
  intent.AddFlags(ActivityFlags.GrantReadUriPermission);StartActivity(intent);
 }
}

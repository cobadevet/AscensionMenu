using Mono.Cecil;
using Mono.Cecil.Cil;
using System.Security.Cryptography;
var root=Path.GetFullPath("Mod");
var dir=Path.GetFullPath("data_SandboxCultivation_windows_x86_64");
var original=Path.Combine(root,"Original","SandboxCultivation.dll");
var target=Path.Combine(dir,"SandboxCultivation.dll");
var menu=Path.Combine(root,"Menu/bin/Release/net9.0/AscensionMenu.dll");
string Hash(string path)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path)));
var vanillaPath=Path.Combine(root,"Original","Cultivation.Sim.dll");
var gameSim=Path.Combine(dir,"Cultivation.Sim.dll");
if(!File.Exists(original)||!File.Exists(vanillaPath)){
 if(Hash(target)!="CC8CE76D9835566E651A685C72AC4B19D91215D9245C6B7D06B9448813386803"||Hash(gameSim)!="16BF2671FAACEDF2D75D982BE87CBCF29C04BD035CBCDB02EE5E1BDA02D41CCD")throw new Exception("Expected unmodified Ascension Sandbox 0.14.14 Windows x64. No changes made.");
 Directory.CreateDirectory(Path.GetDirectoryName(original)!);
 if(!File.Exists(original))File.Copy(target,original);
 if(!File.Exists(vanillaPath))File.Copy(gameSim,vanillaPath);
}
if(Hash(original)!="CC8CE76D9835566E651A685C72AC4B19D91215D9245C6B7D06B9448813386803" || Hash(Path.Combine(root,"Original","Cultivation.Sim.dll"))!="16BF2671FAACEDF2D75D982BE87CBCF29C04BD035CBCDB02EE5E1BDA02D41CCD") throw new Exception("Unsupported game build");
var stamp=Path.Combine(root,"installed.txt");
if(Hash(target)!=Hash(original)&&(!File.Exists(stamp)||Hash(target)!=File.ReadAllText(stamp)))throw new Exception("Unknown game file");
var vanilla=Path.Combine(root,"Original/Cultivation.Sim.dll");
var live=Path.Combine(dir,"Cultivation.Sim.dll");
var simStamp=Path.Combine(root,"simulation.txt");
if(Hash(live)!=Hash(vanilla)&&(!File.Exists(simStamp)||Hash(live)!=File.ReadAllText(simStamp)))throw new Exception("Unknown simulation version");
void Deploy(params (string src,string dest)[] files){
 var previous=new Dictionary<string,byte[]>();
 foreach(var (_,dest) in files)if(File.Exists(dest)){
  using var probe=File.Open(dest,FileMode.Open,FileAccess.ReadWrite,FileShare.None);
  using var stream=new MemoryStream();probe.CopyTo(stream);previous[dest]=stream.ToArray();
 }
 var written=new Stack<string>();
 try{foreach(var (src,dest) in files){
  var temp=dest+"."+Guid.NewGuid().ToString("N")+".new";
  try{File.Copy(src,temp);File.Move(temp,dest,true);written.Push(dest);}finally{if(File.Exists(temp))File.Delete(temp);}
 }}catch{foreach(var dest in written){if(previous.TryGetValue(dest,out var bytes))File.WriteAllBytes(dest,bytes);else File.Delete(dest);}throw;}
}
if(args.Contains("restore")){Deploy((original,target),(vanilla,live));Console.WriteLine("Restored original game assemblies.");return;}
var resolver=new DefaultAssemblyResolver();resolver.AddSearchDirectory(dir);
using var m=ModuleDefinition.ReadModule(original,new ReaderParameters{AssemblyResolver=resolver});
using var sim=ModuleDefinition.ReadModule(vanilla,new ReaderParameters{AssemblyResolver=resolver});
// The verified 0.14.14 x64 files include ReadyToRun images alongside their IL.
// Re-emit only the IL. Native code compiled before editing would be stale.
void PrepareManagedCopy(string path,ModuleDefinition module){
 using var pe=new System.Reflection.PortableExecutable.PEReader(File.OpenRead(path));
 var header=pe.PEHeaders.CorHeader;
 var native=header.ManagedNativeHeaderDirectory;
 if(native.Size<16 || pe.GetSectionData(native.RelativeVirtualAddress).GetReader().ReadUInt32()!=0x00525452 ||
    header.ExportAddressTableJumpsDirectory.Size!=0 || header.VtableFixupsDirectory.Size!=0 ||
    module.GetTypes().SelectMany(t=>t.Methods).Any(method=>method.IsNative))
  throw new InvalidDataException("Expected the verified Windows ReadyToRun build with managed method bodies.");
 module.Attributes=ModuleAttributes.ILOnly;
}
PrepareManagedCopy(original,m);
PrepareManagedCopy(vanilla,sim);
Simulation.Contract(sim);
if(args.Contains("contract")){sim.Write(Path.Combine(root,"Contract/Cultivation.Sim.dll"));return;}
using var h=ModuleDefinition.ReadModule(menu);
Simulation.Hooks(sim,h);
var simOut=Path.Combine(root,"Cultivation.Sim.dll");
sim.Write(simOut);
var screen=m.Types.Single(x=>x.Name=="CharacterCreationScreen");
MethodDefinition M(string name)=>screen.Methods.Single(x=>x.Name==name);
MethodReference H(string name)=>m.ImportReference(h.GetType("AscensionMenu.Editor").Methods.Single(x=>x.Name==name));
var boot=M("BuildFateControls").Body;
var il=boot.GetILProcessor();var start=boot.Instructions.First();
foreach(var ins in h.GetType("AscensionMenu.Boot").Methods.Single(x=>x.Name=="Load").Body.Instructions){
 if(ins.OpCode==OpCodes.Ret)continue;
 var copy=ins.Operand switch{MethodReference r=>il.Create(ins.OpCode,m.ImportReference(r)),string val=>il.Create(ins.OpCode,val),null=>il.Create(ins.OpCode),_=>throw new Exception(ins.ToString())};
 il.InsertBefore(start,copy);
}
void Hook(string method,string handler,bool first=false){
 var body=M(method).Body;var p=body.GetILProcessor();
 foreach(var i in body.Instructions.Where(x=>first?x==body.Instructions.First():x.OpCode==OpCodes.Ret).ToArray()){
 p.InsertBefore(i,p.Create(OpCodes.Ldarg_0));p.InsertBefore(i,p.Create(OpCodes.Call,H(handler)));}
}
var creation=M("EnterWorld").Body;var place=creation.Instructions.Last(x=>x.Operand is MethodReference mr&&mr.Name=="set_World"&&mr.DeclaringType.Name=="GameSession");
var ci=creation.GetILProcessor();var screenLoad=ci.Create(OpCodes.Ldarg_0);ci.InsertAfter(place,screenLoad);ci.InsertAfter(screenLoad,ci.Create(OpCodes.Call,H("StartSix")));
var mini=m.Types.Single(t=>t.Name=="GameScreen").Methods.Single(x=>x.Name=="StartMinigame").Body;
var mp=mini.GetILProcessor();var beginMini=mini.Instructions.First();
foreach(var op in new[]{mp.Create(OpCodes.Ldarg_0),mp.Create(OpCodes.Ldarg_1),mp.Create(OpCodes.Ldarg_3),mp.Create(OpCodes.Call,H("AutoFive")),mp.Create(OpCodes.Brfalse,beginMini),mp.Create(OpCodes.Ret)})mp.InsertBefore(beginMini,op);
var input=m.Types.Single(t=>t.Name=="GameScreen").Methods.Single(x=>x.Name=="_Input").Body;
var inputIL=input.GetILProcessor();
var nativeInput=input.Instructions.First();
foreach(var op in new[]{inputIL.Create(OpCodes.Ldarg_0),inputIL.Create(OpCodes.Ldarg_1),inputIL.Create(OpCodes.Call,H("GameInput")),inputIL.Create(OpCodes.Brfalse,nativeInput),inputIL.Create(OpCodes.Ret)})inputIL.InsertBefore(nativeInput,op);
var fx=m.Types.Single(x=>x.Name=="PixelSheet").Methods.Single(x=>x.Name=="Fit").Body;
var fp=fx.GetILProcessor();var originalFit=fx.Instructions.First();
fp.InsertBefore(originalFit,fp.Create(OpCodes.Ldarg_0));
fp.InsertBefore(originalFit,fp.Create(OpCodes.Call,H("AwaitCanvas")));
fp.InsertBefore(originalFit,fp.Create(OpCodes.Brfalse,originalFit));
fp.InsertBefore(originalFit,fp.Create(OpCodes.Ret));
Hook("BuildBeast","AttachBeast108");Hook("FillPlant","PlantStart110");
Hook("BuildBuy","Attach",true);
Hook("FillBuy","Refresh");
Hook("Bought","Finish");
foreach(var name in new[]{"FillBuy","Begin"}){
 var body=M(name).Body;
 foreach(var i in body.Instructions)if(i.Operand is MethodReference r && r.DeclaringType.Name=="PointBuy" && r.Name is "Problem" or "Physiques")i.Operand=H(r.Name);
}
var nature=M("FillNature").Body;var np=nature.GetILProcessor();
foreach(var i in nature.Instructions.Where(x=>x.OpCode==OpCodes.Ldc_I4_3 && x.Previous.Operand is MethodReference r && r.Name=="get_Count").ToList()){
 i.OpCode=OpCodes.Ldarg_0;np.InsertAfter(i,np.Create(OpCodes.Call,H("Limit")));}
var outpath=Path.Combine(root,"SandboxCultivation.dll");
m.Write(outpath);

resolver.Dispose();Deploy((menu,Path.Combine(root,"AscensionMenu.dll")),(simOut,live),(outpath,target));File.WriteAllText(simStamp,Hash(live));
File.WriteAllText(stamp,Hash(target));
Console.WriteLine("Installed "+Hash(target));









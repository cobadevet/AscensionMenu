using Meridian.ApkPatch;
using Mono.Cecil;
using Mono.Cecil.Cil;
using System.Security.Cryptography;
namespace AscensionMobile;
public static partial class Weave {
 public static void Contract(ModuleDefinition sim)=>Simulation.Contract(sim);
 internal static List<(string Target,byte[] Data)> Apply(ApkZip zip,ApkInfo info,byte[] editor){
  using var resolver=new ApkAssemblyResolver(zip,info.PublishDir);
  ModuleDefinition Read(byte[] bytes)=>ModuleDefinition.ReadModule(new MemoryStream(bytes), new ReaderParameters{ AssemblyResolver=resolver });
  using var m=Read(zip.Read(info.PublishDir+"/SandboxCultivation.dll"));
  using var sim=Read(zip.Read(info.PublishDir+"/Cultivation.Sim.dll"));
  using var h=Read(editor);
  if(h.Assembly.Name.Name!="AscensionMenu")throw new InvalidDataException("Editor missing");
  Simulation.Contract(sim); Simulation.Hooks(sim,h); Screens(m,h);
  var ready=m.Types.Single(t=>t.Name=="GameScreen").Methods.Single(t=>t.Name==".ctor"&&t.Parameters.Count==1);
  var il=ready.Body.GetILProcessor();
  var mount=m.ImportReference(h.GetType("AscensionMenu.Editor").Methods.Single(x=>x.Name=="MobileMount"));
  foreach(var end in ready.Body.Instructions.Where(i=>i.OpCode==OpCodes.Ret).ToArray()){
   end.OpCode=OpCodes.Ldarg_0;il.InsertAfter(end,il.Create(OpCodes.Ret));il.InsertAfter(end,il.Create(OpCodes.Call,mount));
  }
  byte[] Write(ModuleDefinition module){using var stream=new MemoryStream();module.Write(stream);return stream.ToArray();}
  return [("publish/SandboxCultivation.dll",Write(m)),("publish/Cultivation.Sim.dll",Write(sim)),("publish/AscensionMenu.dll",editor)];
 }
}
public static class MobileGame {
 public const long PackageBytes=149981937;
 public const string Digest="B5DC84CEC89AB3DE82099B2D904BFD969EAA51B5D6B1739F126E24C7E32C9226";
 public static ApkInfo Check(string path){
  using var input=File.OpenRead(path);
  if(Convert.ToHexString(SHA256.HashData(input))!=Digest)throw new InvalidDataException("Choose the original 0.14.14 ARM64 APK from itch.io. This file is a different build.");
  return ApkInfo.Read(path);
 }
}

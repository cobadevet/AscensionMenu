using Mono.Cecil;
using Mono.Cecil.Cil;
namespace AscensionMobile;
public static partial class Weave {
 public static void Patch(ModuleDefinition module,IReadOnlyDictionary<string,string> info){
  var file=info["target"];
  var dir=info["modDir"];
  if(File.Exists(Path.Combine(info["gameDir"],"Mod","installed.txt")))throw new InvalidOperationException("Restore the standalone editor before installing Meridian.");
  using var h=ModuleDefinition.ReadModule(Path.Combine(dir,"AscensionMenu.dll"));
  if(file=="Cultivation.Sim.dll"){
   if(module.Types.Single(x=>x.Name=="Character").Properties.Any(p=>p.Name=="AscensionBodies"))throw new InvalidOperationException("Existing Ascension Menu patch detected.");
   Simulation.Contract(module);
   Simulation.Hooks(module,h);
   var ctor=module.Types[0].Methods.Single(m=>m.Name==".cctor");
   var path=ctor.Body.Instructions.Single(i=>i.OpCode==OpCodes.Ldstr&&i.Operand.ToString().Contains("AscensionMenu.dll"));
   path.Operand=Path.GetRelativePath(info["dataDir"],Path.Combine(dir,"AscensionMenu.dll"));
  }else if(file=="SandboxCultivation.dll"){
   Screens(module,h);
  }else throw new InvalidDataException(file);
 }
}

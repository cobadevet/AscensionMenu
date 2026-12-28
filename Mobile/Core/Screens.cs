using Mono.Cecil;
using Mono.Cecil.Cil;
namespace AscensionMobile;
public static partial class Weave {
 internal static void Screens(ModuleDefinition m,ModuleDefinition h){
var screen=m.Types.Single(x=>x.Name=="CharacterCreationScreen");
MethodDefinition M(string name)=>screen.Methods.Single(x=>x.Name==name);
MethodReference H(string name)=>m.ImportReference(h.GetType("AscensionMenu.Editor").Methods.Single(x=>x.Name==name));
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

 }
}

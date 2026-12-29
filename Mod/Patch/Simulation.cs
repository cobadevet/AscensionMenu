using Mono.Cecil;
using Mono.Cecil.Cil;
using Mono.Cecil.Rocks;
static class Simulation {
 static TypeDefinition T(ModuleDefinition m,string name)=>m.Types.Single(t=>t.Name==name);
 static FieldDefinition Property(TypeDefinition type,string name,TypeReference value){
  var f=new FieldDefinition("_"+name,FieldAttributes.Private,value);type.Fields.Add(f);
  var flags=MethodAttributes.Public|MethodAttributes.SpecialName|MethodAttributes.HideBySig;
  var get=new MethodDefinition("get_"+name,flags,value);
  var set=new MethodDefinition("set_"+name,flags,type.Module.TypeSystem.Void);
  set.Parameters.Add(new ParameterDefinition(value));type.Methods.Add(get);type.Methods.Add(set);
  var p=get.Body.GetILProcessor();p.Emit(OpCodes.Ldarg_0);p.Emit(OpCodes.Ldfld,f);p.Emit(OpCodes.Ret);
  p=set.Body.GetILProcessor();p.Emit(OpCodes.Ldarg_0);p.Emit(OpCodes.Ldarg_1);p.Emit(OpCodes.Stfld,f);p.Emit(OpCodes.Ret);
  type.Properties.Add(new PropertyDefinition(name,PropertyAttributes.None,value){GetMethod=get,SetMethod=set});return f;
 }
 public static void Contract(ModuleDefinition m){
  var c=T(m,"Character");var a=T(m,"Attributes");Property(c,"Hybrid111",new ArrayType(m.TypeSystem.Double));
  foreach(var name in new[]{"AscensionBodies","AscensionLines"})Property(c,name,new ArrayType(m.TypeSystem.String));
  foreach(var flag in "Recipes Slay Crit Dodge Recharge Win Unlimited NoNeck NoLimit Survive FreezeAge Quiet".Split(' '))Property(c,"Mod"+flag,m.TypeSystem.Boolean);
  foreach(var key in "Damage Defense Speed".Split(' '))Property(c,"Mod"+key,m.TypeSystem.Double);
  Property(T(m,"Body"),"ModBones",m.TypeSystem.Boolean);
  Property(T(m,"Body"),"ModOrgans",m.TypeSystem.Boolean);
  Property(T(m,"Faction"),"ModPeaks",m.TypeSystem.Boolean);
  Property(T(m,"Abode"),"ModWorkers",m.TypeSystem.Boolean);
  Property(T(m,"Prison"),"ModCells",m.TypeSystem.Boolean);
  Property(c,"ModFive",new ArrayType(m.TypeSystem.String));
  foreach(var key in "Share Projection Production".Split(' '))Property(c,"Mod"+key,m.TypeSystem.Double);
  Property(T(m,"Item"),"ModLodge",m.TypeSystem.String);Property(T(m,"Item"),"ModGuard",m.TypeSystem.Double);
  Property(c,"ModHome",m.TypeSystem.Int32);Property(c,"ModLast",m.TypeSystem.Int32);
  Property(c,"AscensionImmortal",m.TypeSystem.Boolean);
  Property(c,"AscensionQi",m.TypeSystem.Boolean);
  Property(c,"AscensionRate",m.TypeSystem.Double);
  Property(T(m,"Body"),"AscensionShield",m.TypeSystem.Boolean);
  var bonus=Property(a,"AscensionBonus",new ArrayType(m.TypeSystem.Int32));
  foreach(var name in new[]{"Strength","Agility","Constitution","Spirit","Comprehension","Luck","Charm"}.Select((n,i)=>(n,i))){
   var body=a.Properties.Single(x=>x.Name==name.n).GetMethod.Body;
   var p=body.GetILProcessor();var ret=body.Instructions.Last();p.Remove(ret);
   p.Emit(OpCodes.Ldarg_0);p.Emit(OpCodes.Ldfld,bonus);p.Emit(OpCodes.Brfalse,ret);
   p.Emit(OpCodes.Ldarg_0);p.Emit(OpCodes.Ldfld,bonus);p.Emit(OpCodes.Ldc_I4,name.i);p.Emit(OpCodes.Ldelem_I4);p.Emit(OpCodes.Add);p.Append(ret);
   // The public setter accepts a total, just like the original getter.
   var setter=a.Properties.Single(x=>x.Name==name.n).SetMethod.Body;
   var sp=setter.GetILProcessor();var begin=setter.Instructions.First();
   foreach(var i in new[]{sp.Create(OpCodes.Ldarg_0),sp.Create(OpCodes.Ldfld,bonus),sp.Create(OpCodes.Brfalse,begin),
    sp.Create(OpCodes.Ldarg_1),sp.Create(OpCodes.Ldarg_0),sp.Create(OpCodes.Ldfld,bonus),sp.Create(OpCodes.Ldc_I4,name.i),
    sp.Create(OpCodes.Ldelem_I4),sp.Create(OpCodes.Sub),sp.Create(OpCodes.Starg,setter.Method.Parameters[0])})sp.InsertBefore(begin,i);
  }
  var strength=T(m,"Bloodlines").Methods.Single(x=>x.Name=="Strength");strength.IsPublic=true;
 }
 public static void Hooks(ModuleDefinition m,ModuleDefinition helper){
  var editor110=helper.GetType("AscensionMenu.Editor");
  MethodReference Handler110(string name)=>m.ImportReference(editor110.Methods.Single(x=>x.Name==name));
  void Scale110(string type,string method,string fn){
   var target=T(m,type).Methods.Single(x=>x.Name==method);
   target.Body.SimplifyMacros();
   var gen=target.Body.GetILProcessor();
   foreach(var ret in target.Body.Instructions.Where(x=>x.OpCode==OpCodes.Ret).ToArray()){
    ret.OpCode=OpCodes.Ldarg_0;
    var arg=gen.Create(OpCodes.Ldarg_1);gen.InsertAfter(ret,arg);
    var call=gen.Create(OpCodes.Call,Handler110(fn));gen.InsertAfter(arg,call);gen.InsertAfter(call,gen.Create(OpCodes.Ret));
   }
   target.Body.OptimizeMacros();
  }
  Scale110("Plants","GrowthPerMonth","Growth110");
  Scale110("PlantHunts","Scent","Scent110");
  Scale110("PlantHunts","YearlyChance","Hunt110");
  var hurt110=T(m,"Plants").Methods.Single(x=>x.Name=="Hurt").Body;
  var protect110=hurt110.GetILProcessor();var first110=hurt110.Instructions.First();
  foreach(var op in new[]{protect110.Create(OpCodes.Ldarg_0),protect110.Create(OpCodes.Ldarg_1),protect110.Create(OpCodes.Call,Handler110("Shield110")),protect110.Create(OpCodes.Brfalse,first110),protect110.Create(OpCodes.Ret)})protect110.InsertBefore(first110,op);
  var module=m.Types[0];
  var init=new MethodDefinition(".cctor",MethodAttributes.Private|MethodAttributes.Static|MethodAttributes.SpecialName|MethodAttributes.RTSpecialName,m.TypeSystem.Void);
  var previous=module.Methods.SingleOrDefault(x=>x.Name==".cctor");if(previous!=null){previous.Name="InitializeOriginal";previous.IsRuntimeSpecialName=false;previous.IsSpecialName=false;}
  module.Methods.Add(init);var il=init.Body.GetILProcessor();
  foreach(var i in helper.GetType("AscensionMenu.Boot").Methods.Single(x=>x.Name=="Load").Body.Instructions){
   if(i.OpCode==OpCodes.Ret&&previous!=null)il.Emit(OpCodes.Call,previous);il.Append(i.Operand switch{MethodReference r=>il.Create(i.OpCode,m.ImportReference(r)),string s=>il.Create(i.OpCode,s),null=>il.Create(i.OpCode),_=>throw new Exception(i.ToString())});
  }
  void After(string type,string method,string hook,int count=-1){
   var fn=T(m,type).Methods.Single(x=>x.Name==method&&(hook!="BoostSix"||x.Parameters[1].ParameterType.Name=="DaoPath")&&(count<0||x.Parameters.Count==count)&&(method!="PotChance"||(x.Parameters[1].ParameterType.Name=="Int32")==(hook=="PotFive")));
   var call=m.ImportReference(helper.GetType("AscensionMenu.Stacks").Methods.Single(x=>x.Name==hook));
   var body=fn.Body;body.SimplifyMacros();var p=body.GetILProcessor();
   foreach(var ret in body.Instructions.Where(x=>x.OpCode==OpCodes.Ret).ToArray()){
    ret.OpCode=OpCodes.Nop;var last=ret;
    void Add(Instruction i){p.InsertAfter(last,i);last=i;}
    if(fn.HasThis)Add(p.Create(OpCodes.Ldarg_0));
    foreach(var arg in fn.Parameters.Take(call.Parameters.Count-(fn.HasThis?1:0)-(fn.ReturnType.MetadataType==MetadataType.Void?0:1)))Add(p.Create(OpCodes.Ldarg,arg));
    Add(p.Create(OpCodes.Call,call));Add(p.Create(OpCodes.Ret));
   }
   body.OptimizeMacros();
  }
  var training=T(m,"WeaponHands").Methods.Single(x=>x.Name=="AfterFight").Body;
  training.SimplifyMacros();
  var gain=training.Instructions.Single(x=>x.OpCode==OpCodes.Ldc_R8&&Equals(x.Operand,0.3)&&x.Next.OpCode==OpCodes.Mul);
  var trainer=training.GetILProcessor();
  var learner=trainer.Create(OpCodes.Ldarg_1);trainer.InsertAfter(gain,learner);
  trainer.InsertAfter(learner,trainer.Create(OpCodes.Call,m.ImportReference(helper.GetType("AscensionMenu.Stacks").Methods.Single(x=>x.Name=="Mastery111"))));
  training.OptimizeMacros();
  After("WeaponHands","Hands","Hands111");
  After("WeaponHands","Share","Share111");
  After("WeaponIntent","Learning","Learn111");
  After("WeaponIntent","Cap","Cap111");
  After("WeaponForms","FlyingSlots","Flying111");
  After("Races","PathFactor","Path111");
  After("Races","DaoFactor","Dao111");
  After("Races","AttackFactor","Attack111");
  After("Races","DefenceFactor","Guard111");
  After("Races","PowerFactor","Power111");
  void Redirect(IEnumerable<MethodDefinition> methods,string owner,string name,string hook){
   var hits=methods.Where(x=>x.HasBody).SelectMany(x=>x.Body.Instructions).Where(x=>x.Operand is MethodReference r&&r.DeclaringType.Name==owner&&r.Name==name).ToArray();
   if(hits.Length!=1)throw new Exception("Game code changed near "+hook);
   hits[0].OpCode=OpCodes.Call;hits[0].Operand=m.ImportReference(helper.GetType("AscensionMenu.Stacks").Methods.Single(x=>x.Name==hook));
  }
  Redirect(T(m,"CombatSystem").Methods,"Bloodlines","ArtPower","CombatArt");
  Redirect(T(m,"DaoEffects").Methods.Where(x=>x.Name=="Retribution"),"Character","get_BornPhysique","RetributionBody");
  void PrefixSix(string type,string method,string hook,int[] indexes,bool nullReturn=false){
   var fn=T(m,type).Methods.Single(x=>x.Name==method);
   var body=fn.Body;body.SimplifyMacros();var ip=body.GetILProcessor();var first=body.Instructions.First();
   var test=m.ImportReference(helper.GetType("AscensionMenu.Stacks").Methods.Single(x=>x.Name==hook));
   foreach(var i in indexes)ip.InsertBefore(first,ip.Create(OpCodes.Ldarg,fn.Parameters[i]));
   ip.InsertBefore(first,ip.Create(OpCodes.Call,test));ip.InsertBefore(first,ip.Create(OpCodes.Brfalse,first));
   if(nullReturn)ip.InsertBefore(first,ip.Create(OpCodes.Ldnull));else if(fn.ReturnType.MetadataType==MetadataType.Boolean)ip.InsertBefore(first,ip.Create(OpCodes.Ldc_I4_0));ip.InsertBefore(first,ip.Create(OpCodes.Ret));body.OptimizeMacros();
  }
  MethodReference Six(string name)=>m.ImportReference(helper.GetType("AscensionMenu.Stacks").Methods.Single(x=>x.Name==name));
  foreach(var owner in new[]{"Market","BlackMarket"}){
   var buy=T(m,owner).Methods.Single(x=>x.Name=="Buy").Body;var step=buy.GetILProcessor();var point=buy.Instructions.First();
   foreach(var op in new[]{step.Create(OpCodes.Ldarg_1),step.Create(OpCodes.Ldarg_2),step.Create(OpCodes.Call,Six(owner=="Market"?"LotSix":"ShadowSix")),step.Create(OpCodes.Starg,buy.Method.Parameters[2])})step.InsertBefore(point,op);
  }
  var sale=T(m,"Shops").Methods.Single(x=>x.Name=="Buy").Body;var shopIL=sale.GetILProcessor();var pointSale=sale.Instructions.First();var resume=shopIL.Create(OpCodes.Pop);
  foreach(var par in sale.Method.Parameters)shopIL.InsertBefore(pointSale,shopIL.Create(OpCodes.Ldarg,par));
  foreach(var op in new[]{shopIL.Create(OpCodes.Call,Six("ShopSix")),shopIL.Create(OpCodes.Dup),shopIL.Create(OpCodes.Brfalse,resume),shopIL.Create(OpCodes.Ret),resume})shopIL.InsertBefore(pointSale,op);
  var cons=T(m,"Consignments").Methods.Single(x=>x.Name=="Monthly").Body;var net=cons.Instructions.Single(x=>x.OpCode==OpCodes.Ldc_R8&&x.Operand is double fee&&fee==0.9&&x.Next.OpCode==OpCodes.Mul);
  cons.GetILProcessor().InsertBefore(net,Instruction.Create(OpCodes.Ldloc,cons.Variables.Single(v=>v.VariableType.Name=="Character")));net.OpCode=OpCodes.Call;net.Operand=Six("Fee106");
  foreach(var method in T(m,"AscendTogether").Methods.Where(x=>x.Name=="Carry"||x.Name=="AutoChoose")){
   var p6=method.Body.GetILProcessor();
   foreach(var hit in method.Body.Instructions.Where(x=>x.Operand is MethodReference mr&&mr.Name=="Price").ToArray()){
    var last=hit;foreach(var op in new[]{p6.Create(OpCodes.Ldarg_0),p6.Create(OpCodes.Ldarg_1),p6.Create(OpCodes.Call,Six("TotalSix"))}){p6.InsertAfter(last,op);last=op;}
   }
  }
  After("MartialStances","Known","StancesSeven");
  PrefixSix("DaoSeats","Call","Seat104",[0,1,2]);
  After("Occasions","Cast","Peace104");
  After("Occasions","Answer","Invite104");
  PrefixSix("Closeness","Yearly","Drift104",[0]);
  PrefixSix("Grief","Mourn","GriefBlock104",[1]);
  After("Consorts","Most","Consort104");
  After("Occasions","ExpectedGift","Gift104");
  After("Grief","Factor","Loss104");
  After("Secrets","SlipOdds","Secret104");
  After("DaoTalks","Gain","Talk104");
  After("Helpers","Factor","Assist104");
  After("Recruiting","Months","Speed104");
  After("Occasions","Quality","Festival104");
  After("Ventures","Odds","OddsEight");
  After("AbodeWorkers","MaxWorkers","CapacityEight");
  After("TownLife","LuckTurn","LuckEight");
  After("Assassins","Standing","StandingEight");
  Before("PlayerActions","BeginTime","DoorEight",[0,6],"seal");
  After("BeastPens","MostObeys","ObeyEight");
  After("BeastPens","TameReach","ObeyEight");
  After("HeavensJealousy","Level","JealousSeven");
  After("Peaks","MaxPeaks","PeakLimit");
  After("SocialSystem","FertilityPerYear","FertilitySeven",3);
  After("CultivationSystem","CultivateMonths","CultivateSeven");
  After("BeastShifting","Part","PartSeven");
  After("Combatant","get_InBeastForm","ShiftSeven");
  After("Combatant","get_BeastFormWhole","ShiftSeven");
  // Keep the original counters intact while the corresponding rule is active.
  void PillReturn(string owner,string method,int arity,string check,double value){
   var fn=T(m,owner).Methods.Single(f=>f.Name==method&&f.Parameters.Count==arity);
   if(fn.ReturnType.MetadataType!=MetadataType.Double||fn.Parameters[0].ParameterType.Name!="Character")
    throw new InvalidOperationException("Unsupported pill method: "+method);
   var il=fn.Body.GetILProcessor();var first=fn.Body.Instructions.First();
   foreach(var op in new[]{il.Create(OpCodes.Ldarg_0),il.Create(OpCodes.Call,Six(check)),
     il.Create(OpCodes.Brfalse,first),il.Create(OpCodes.Ldc_R8,value),il.Create(OpCodes.Ret)})
    il.InsertBefore(first,op);
  }
  PillReturn("ItemUse","ToleranceFactor",3,"NoTolerance105",1);
  PrefixSix("ItemUse","BuildTolerance","NoTolerance105",[0]);
  PillReturn("PillToxicity","Of",2,"NoToxin105",0);
  PillReturn("PillToxicity","Excess",1,"NoToxin105",0);
  PrefixSix("PillToxicity","Take","NoToxin105",[1],true);
  PrefixSix("InsightPills","SpendMonth","Freeze102",[0]);
  var convert=T(m,"ImmortalQi").Methods.Single(x=>x.Name=="Convert");
  convert.Body.SimplifyMacros();
  var timer=convert.Body.Instructions.First(i=>i.Operand is MethodReference p&&p.Name=="set_ImmortalPillMonths");
  var sub=convert.Body.Instructions.TakeWhile(i=>i!=timer).Last(i=>i.OpCode==OpCodes.Sub);
  var pill=convert.Body.GetILProcessor();
  pill.InsertBefore(sub,pill.Create(OpCodes.Ldarg_1));
  pill.InsertBefore(sub,pill.Create(OpCodes.Call,Six("PillSpend102")));
  convert.Body.OptimizeMacros();
  Before("SocialSystem","Change","Opinion102",[1,2],"arg");
  Before("DharmaImages","Gain","Dharma102",[1,2],"arg");
  Before("WeaponBody","Feed","Weapon102",[1,2],"arg");
  // Only the finished product, never returned materials or extra weapon set pieces.
  var complete=T(m,"CraftingSystem").Methods.Single(x=>x.Name=="Complete");
  complete.Body.SimplifyMacros();
  var addProduct=complete.Body.Instructions.Last(i=>i.Operand is MethodReference mr&&mr.Name=="Add"&&mr.DeclaringType.Name=="Inventory");
  var output=complete.Body.GetILProcessor();
  output.InsertBefore(addProduct,output.Create(OpCodes.Ldarg_1));
  output.InsertBefore(addProduct,output.Create(OpCodes.Call,Six("Output102")));
  complete.Body.OptimizeMacros();
  Before("Ledger","Earn","Income9",[1,2],"arg");
  Before("ProfessionSkill","Raise","Practice9",[0,2],"arg");
  Before("Body","Damage","ArmorSeven",[-1,1,2],"arg");
  After("CombatSystem","Loot","TreasureSix");
  After("Spoils","Took","SpoilsSix");
  PrefixSix("Afflictions","Inflict","BlockPlague",[1,2]);
  PrefixSix("WorldSimulation","Step","PauseStep",[0,1]);
  PrefixSix("LifeSystem","Kill","ProtectNpc",[0,1]);
  PrefixSix("FactionSystem","Destroy","ProtectHouse",[0,1]);
  PrefixSix("HeavenlyCalamities","Begin","QuietSky",[0],true);
  PrefixSix("Governance","DeclareWar","NoWars",[0]);
  PrefixSix("Plagues","Catch","ImmuneSix",[1]);
  PrefixSix("Wanted","Post","IgnoreBounty",[1]);
  PrefixSix("Calamities","Begin","NoStorm",[0],true);
  PrefixSix("AbsoluteFormations","Remove","KeepArray",[0,1]);
  After("Shops","Price","PriceSix");After("Shops","Offer","SellSix",4);
  After("AscendTogether","Slots","SlotsSix");After("AscendTogether","Total","TotalSix");
  After("SoulSearch","BacklashChance","BacklashSix");
  After("Possession","LivingChance","SeizeSix");After("Possession","Chance","SeizeSix");
  After("Possession","CannotDestroySoul","SoulWard");
  After("Auctions","Relents","BidSix");
  After("SecretRealms","TimeFactor","SecretSix");After("AbsoluteFormations","TimeFactor","ClockSix");
  After("AbsoluteFormations","QiFactor","QiSix");After("AbsoluteFormations","MaxHeld","ArraySix");
  After("DaoSeats","Boost","BoostSix");
  After("DaoSeats","CannotHold","SeatSix");
  After("BlackMarket","CannotEnter","BlackSix");
  After("Prisons","Capacity","CellsSix");
  foreach(var prop in new[]{"Karma","Fame"}){
   var fn=T(m,"Character").Properties.Single(x=>x.Name==prop).SetMethod;var p6=fn.Body.GetILProcessor();var entry=fn.Body.Instructions.First();
   foreach(var op in new[]{p6.Create(OpCodes.Ldarg_0),p6.Create(OpCodes.Ldarg_1),p6.Create(OpCodes.Call,m.ImportReference(helper.GetType("AscensionMenu.Stacks").Methods.Single(x=>x.Name=="Protect"+prop))),p6.Create(OpCodes.Starg,fn.Parameters[0])})p6.InsertBefore(entry,op);
  }
  var fall=T(m,"Avatars").Methods.Single(x=>x.Name=="Fall").Body;
  var fip=fall.GetILProcessor();var firstFall=fall.Instructions.First();
  var drop=fip.Create(OpCodes.Pop);
  foreach(var op in new[]{fip.Create(OpCodes.Ldarg_0),fip.Create(OpCodes.Ldarg_1),fip.Create(OpCodes.Ldarg_2),fip.Create(OpCodes.Ldarg_3),fip.Create(OpCodes.Call,m.ImportReference(helper.GetType("AscensionMenu.Stacks").Methods.Single(x=>x.Name=="ProtectAvatar"))),fip.Create(OpCodes.Dup),fip.Create(OpCodes.Brfalse,drop),fip.Create(OpCodes.Ret),drop})fip.InsertBefore(firstFall,op);
  After("GuRearing","PotChance","PotFive",2);After("GuRearing","PotChance","PotUnits",2);
  var annual=T(m,"GuRearing").Methods.Single(x=>x.Name=="Yearly").Body;
  var food=annual.Instructions.First(x=>x.Operand is MethodReference mr&&mr.Name=="KindOf");
  var ap=annual.GetILProcessor();ap.InsertBefore(food,ap.Create(OpCodes.Ldarg_0));food.Operand=m.ImportReference(helper.GetType("AscensionMenu.Stacks").Methods.Single(x=>x.Name=="FedKind"));
  var bowl=T(m,"GuRearing").Methods.Single(x=>x.Name=="PotChance"&&x.Parameters[1].ParameterType.Name!="Int32").Body;
  var harmony=bowl.Instructions.Single(x=>x.Operand is MethodReference mr&&mr.Name=="PotHarmony");var hp=bowl.GetILProcessor();
  hp.InsertBefore(harmony,hp.Create(OpCodes.Ldarg_0));harmony.Operand=m.ImportReference(helper.GetType("AscensionMenu.Stacks").Methods.Single(x=>x.Name=="HarmonyFive"));
  Redirect(T(m,"CombatSession").Methods,"CombatSession","NatalAbility","InvokeTreasures");
  After("Exploration","FindCount","YieldFive");
  After("DynastySystem","FormationDefense","BaseDefense");
  var wheel=T(m,"Reincarnation").Methods.Single(x=>x.Name=="Reincarnate").Body;
  var wp=wheel.GetILProcessor();var startWheel=wheel.Instructions.First();var again=wp.Create(OpCodes.Pop);
  foreach(var op in new[]{wp.Create(OpCodes.Ldarg_0),wp.Create(OpCodes.Ldarg_1),wp.Create(OpCodes.Ldarg,wheel.Method.Parameters.Last()),wp.Create(OpCodes.Call,m.ImportReference(helper.GetType("AscensionMenu.Stacks").Methods.Single(x=>x.Name=="BeastChoice"))),wp.Create(OpCodes.Dup),wp.Create(OpCodes.Brfalse,again),wp.Create(OpCodes.Ret),again})wp.InsertBefore(startWheel,op);
  After("GuPlaces","AttackFactor","GuAttack");After("GuPlaces","SenseFactor","GuSense");
  After("Avatars","Max","AvatarMax");After("Avatars","RealmOf","Projection",1);After("Avatars","QiShareOf","Share");
  After("AbodeRooms","Space","SpaceFive");After("Reincarnation","Budget","BudgetFive");
  After("GuRearing","SuccessChance","BreedFive",2);After("GuRearing","SuccessChance","BreedFive",3);
   
  After("PuppetWorks","GuardChance","GuardFive");After("PuppetWorks","Upkeep","UpkeepFive");After("PuppetBodies","ControlCap","ControlFive");
  After("Reincarnation","Reincarnate","Reborn");After("Reincarnation","ReincarnateBeast","Reborn");
  After("Processing","Revealed","Recipe");
  After("Exploration","TravelSpeed","Travel101",2);After("Exploration","SeekChance","Seek101",3);
  var craft101=T(m,"CraftingSystem").Methods.Single(x=>x.Name=="PlayerActionsTime");
  var il101=craft101.Body.GetILProcessor();var first101=craft101.Body.Instructions.First();
  foreach(var op in new[]{il101.Create(OpCodes.Ldarg_1),il101.Create(OpCodes.Ldarg_2),il101.Create(OpCodes.Call,Six("Craft101")),il101.Create(OpCodes.Starg,craft101.Parameters[2])})il101.InsertBefore(first101,op);
  After("ArtStats","Learning","Study10",3);
  After("LifeSystem","HealRate","Recover10",3);
  After("CraftStanding","QualityFactor","Quality10",3);
  After("CombatSystem","Damage","Harm106",6);
  After("CombatSystem","DefensePower","Guard",6);
  After("CombatSystem","Speed","Haste",2);
  After("CombatSystem","HitChance","Aim",5);
  After("Combatant","get_Sense","Sense");
  After("Combatant","get_SoulCooldown","Cooldown");
  After("Combatant","get_NatalCooldown","Cooldown");
  After("Devotion","Ceiling","Ceiling");
  After("StageNecks","OnStage","ClearNeck");
  After("CultivationSystem","TribulationChance","Survival",3);
  After("CultivationSystem","BreakthroughChance","BreakChance");
  void Before(string owner,string method,string hook,int[] args,string mode){
   var fn=T(m,owner).Methods.Single(x=>x.Name==method);var b=fn.Body;b.SimplifyMacros();
   var proc=b.GetILProcessor();var first=b.Instructions.First();
   void Put(Instruction i)=>proc.InsertBefore(first,i);
   foreach(var a in args)Put(a<0?proc.Create(OpCodes.Ldarg_0):proc.Create(OpCodes.Ldarg,fn.Parameters[a]));
   Put(proc.Create(OpCodes.Call,m.ImportReference(helper.GetType("AscensionMenu.Stacks").Methods.Single(x=>x.Name==hook))));
   if(mode.StartsWith("set"))Put(proc.Create(OpCodes.Starg,fn.Parameters[int.Parse(mode.Substring(3))]));
   if(mode=="seal")Put(proc.Create(OpCodes.Starg,fn.Parameters[6]));
   if(mode=="arg")Put(proc.Create(OpCodes.Starg,fn.Parameters[2]));
   if(mode=="skip"||mode=="win"){
    Put(proc.Create(OpCodes.Brfalse,first));
    if(mode=="skip")Put(proc.Create(OpCodes.Ldc_I4_0));
    else{Put(proc.Create(OpCodes.Ldarg_0));Put(proc.Create(OpCodes.Call,T(m,owner).Methods.Single(x=>x.Name=="CheckEnd")));}
    Put(proc.Create(OpCodes.Ret));
   }
   b.OptimizeMacros();
  }
  // Keep the game's eligibility and weighting pipeline. Change only the encounter draw.
  {
   var fn=T(m,"EventCatalog").Methods.Single(f=>f.Name=="MaybeTrigger");var b=fn.Body;b.SimplifyMacros();
   var list=b.Variables.Single(v=>v.VariableType.FullName.Contains("List`1<System.ValueTuple`2<System.String,System.Double>>"));
   var gate=b.Instructions.First(i=>i.Operand is MethodReference r&&r.Name=="Chance"&&r.DeclaringType.Name=="Rng"&&i.Next?.Next?.Operand==list);
   var drawIL=b.GetILProcessor();drawIL.InsertBefore(gate,drawIL.Create(OpCodes.Ldloc,list));drawIL.InsertBefore(gate,drawIL.Create(OpCodes.Ldarg,fn.Parameters[1]));
   gate.OpCode=OpCodes.Call;gate.Operand=Six("Roll107");b.OptimizeMacros();
  }
  foreach(string name in new[]{"Pour","Feed"}){
   var fn=T(m,"InnerWorld").Methods.Single(f=>f.Name==name);
   var call=fn.Body.Instructions.Single(i=>i.Operand is MethodReference r&&r.Name=="Take"&&r.DeclaringType.Name=="Inventory");
   call.Operand=Six("Feed107");
  }
  Before("Character","AddDao","Insight107",[-1,1],"set1");
  Before("Character","set_Contribution","Merit107",[-1,0],"set0");
  Before("InnerWorld","TendYear","BeforeLand107",[0,1],"");
  After("InnerWorld","TendYear","AfterLand107");
  After("InnerWorld","DisasterChance","Disaster107");
  After("Enlightenment","MonthlyChance","Inspired107");
  After("ArtStudy","LearnMonths","Learn107");After("ArtStudy","AttuneMonths","Learn107");
  After("TechniqueForge","CanComprehend","Understand107");
  After("ArtCreation","Assess","Assess107");
  After("Mimicry","StrainChance","Copy107");
  After("ArtPractice","Gain","Train107");After("ArtPractice","BattleGain","Train107");
  After("Masterpieces","Chance","Master107");
  After("SectRanks","MeetsRealm","Trial107");
  After("FactionSystem","LibraryCostFor","Exchange107");
  After("FactionSystem","TreasuryPriceFor","Exchange107");
  Before("CombatSession","Execute","Escape107",[-1,0,1],"win");
  After("CombatSession","Execute","Ready107");
  Before("CombatSession","CheckEnd","BlockFlight107",[-1],"");
  Before("BattleEpiphany","RoundEnd","Epiphany107",[0,1,2],"");
  Before("CombatSystem","Loot","Take107",[1,2,3],"set3");
  After("CombatSystem","Loot","Loot107");
  Before("Minigame","Finish","Score107",[-1,1],"set1");
  Before("Minigame","Finish","Success107",[-1,0],"set0");
  PrefixSix("ArtMastery","PayPrice","FreeArt107",[1],true);
  PrefixSix("ForbiddenPrices","CannotPay","FreeArt107",[0],true);
  PrefixSix("Karma","ChangeExact","Karma107",[1,2,3]);
  PrefixSix("Karma","Infamy","Infamy107",[1,2,3]);
  Before("CombatSession","PlayRound","Victory",[-1],"win");
  Before("CultivationSystem","CompleteTribulation","Survived",[1,2],"arg");
  Before("World","set_Date","Calendar",[-1,0],"");
  Before("EventCatalog","MaybeTrigger","Quiet",[1],"skip");
  After("Combatant","get_Qi","Infinite");
  After("CultivationSystem","MonthlyQiGain","Multiply",3);
  void Prevent(string owner,string name,string check,string fallback=null){
   var fn=T(m,owner).Methods.Single(x=>x.Name==name);
   var b=fn.Body;var proc=b.GetILProcessor();var first=b.Instructions.First();
   void Put(Instruction i)=>proc.InsertBefore(first,i);
   var isBody=owner=="Body";
   Put(proc.Create(isBody?OpCodes.Ldarg_0:OpCodes.Ldarg_1));
   Put(proc.Create(OpCodes.Call,T(m,isBody?"Body":"Character").Properties.Single(x=>x.Name==check).GetMethod));
   Put(proc.Create(OpCodes.Brfalse,first));
   if(fallback=="zero")Put(proc.Create(OpCodes.Ldc_I4_0));
   else if(fallback=="null")Put(proc.Create(OpCodes.Ldnull));
   else if(fallback!=null){
    if(fallback=="NoDamage"){Put(proc.Create(OpCodes.Ldarg_0));Put(proc.Create(OpCodes.Ldarg_2));}
    Put(proc.Create(OpCodes.Call,m.ImportReference(helper.GetType("AscensionMenu.Stacks").Methods.Single(x=>x.Name==fallback))));
   }
   Put(proc.Create(OpCodes.Ret));
  }
  Prevent("Body","Damage","AscensionShield","NoDamage");
  Prevent("Body","DamageSpiritual","AscensionShield","NoSpiritualDamage");
  Prevent("Body","Strain","AscensionShield","null");
  Prevent("Body","get_IsDead","AscensionShield","zero");
  Prevent("Body","get_IsUnconscious","AscensionShield","zero");
  Prevent("LifeSystem","Kill","AscensionImmortal");
  Prevent("LifeSystem","CheckLifespan","AscensionImmortal");
  After("Character","get_Physique","Body");
  foreach(var name in new[]{"ArtPower","Healing","Lifespan","Travel","DaoInsight","ResistsVenom","Recompute","Describe"})After("Bloodlines",name,name);
  After("BloodGifts","Ward","Ward");After("BloodGifts","AtStart","AtStart");
 }
}

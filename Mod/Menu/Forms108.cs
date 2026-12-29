using Cultivation.Sim.Dynasty;
using Cultivation.Sim.Minigames;
using System.Reflection;
using System.Text.Json;
using Godot;
using Cultivation.Sim;
using Cultivation.Sim.Arts;
using Cultivation.Sim.Bodies;
using Cultivation.Sim.Characters;
using Cultivation.Sim.Combat;
using Cultivation.Sim.Core;
using Cultivation.Sim.Cultivation;
using Cultivation.Sim.Events;
using Cultivation.Sim.Factions;
using Cultivation.Sim.Items;
using Cultivation.Sim.Professions;
using Cultivation.Sim.Social;
using Cultivation.Sim.Systems;
using Cultivation.Sim.Worlds;
using Cultivation.Sim.Persistence;
using File=System.IO.File;
using Attr=Cultivation.Sim.Characters.Attributes;
namespace AscensionMenu;
public sealed partial class Editor {
 public static void AttachBeast108(object screen){
  T Read<T>(string name)=>(T)screen.GetType().GetField(name,Flags).GetValue(screen);
  void Rebuild()=>screen.GetType().GetMethod("BeastShaped",Flags).Invoke(screen,null);
  var box=Read<VBoxContainer>("beastBox");
  if(box.GetNodeOrNull<Control>("Shape108")!=null)return;
  var row=Add(box,new HFlowContainer());row.Name="Shape108";
  void Set(string key,object v)=>screen.GetType().GetField(key,Flags).SetValue(screen,v);
  int original=Read<int>("beastBudget");
  var unlimited=Check(row,"Free shaping",false);
  unlimited.TooltipText="Ignore the beast creation points limit. Individual stat limits still apply.";
  unlimited.Toggled+=on=>{Set("beastBudget",on?9999:original);Rebuild();};
  Add(row,Btn("Max attributes",()=>{var shifts=Read<Dictionary<string,int>>("beastShifts");foreach(var n in Attr.Names)shifts[n]=BeastShaping.MaxShift;Set("beastPurity",BeastShaping.MaxPurityShift);Rebuild();})).TooltipText="Maximize beast attributes and starting blood purity. Enable Free shaping for extra points.";
  Add(row,Btn("King's Mark",()=>{Set("beastMark",true);Rebuild();})).TooltipText="Start as a marked heir. The throne must still be claimed in the world.";
  box.MoveChild(row,1);
  if(OS.GetCmdlineUserArgs().Contains("--case=beastcreation108")&&OS.GetCmdlineUserArgs().Contains("--modtest"))
   Callable.From(()=>{unlimited.ButtonPressed=true;foreach(var b in row.GetChildren().OfType<Button>().Where(b=>b is not CheckBox))b.EmitSignal(Button.SignalName.Pressed);
    GD.Print(Read<bool>("beastMark")&&Read<int>("beastPurity")==30&&Read<int>("beastBudget")==9999?"PASS beast creation":"FAIL beast creation");}).CallDeferred();
 }
 sealed partial class Manager {
  bool Special108=>hero.Plant!=null||hero.IsBeast||hero.IsGhost||hero.IsJiangshi||hero.IsArtifactSpirit||Jiaoren.Is(hero)||hero.BeastOrigin!=null;
  public void Pages108(){Lazy9("Hybrid Lab",HybridLab111);Lazy9("Weapon Mastery",Weapons111);
   if(Special108)Lazy9("Current Form",Form108);
   Lazy9("Fusion Lab",Fusion108);
   Lazy9("Realms & Travel",Travel108);
   Lazy9("Seats & Bonds",Seats108);
   Lazy9("Gear & Helpers",Gear108);
  }
  void Native108(Node p,string name,Func<string> check,Func<string> run,bool transition=false){
   var why=check();
   if(why!=null){Note(p,name+" · "+why);return;}
   Risk(p,name,()=>{
    if(world.Player!=hero||!hero.Alive||world.PendingEvent!=null)return "Resolve pending events first.";
    var blocked=check();if(blocked!=null)return blocked;
    var result=run();if(transition)close();return result;
   });
  }
  void Form108(){
   var p=Page("Current Form");Header(p,hero.FullName);
   Note(p,"Changes apply to this body. Save separately before changing form. Other Lives is under More.");
   if(hero.Plant!=null)Garden110(p);if(hero.IsBeast||hero.BeastOrigin!=null){
    Header(p,"BEAST LINEAGE");
    Note(p,$"{hero.Species??hero.BeastOrigin} · Owner: {(hero.OwnerId is int id?world.Find(id)?.FullName??"Unknown":"Free")} · Purity {hero.BloodlinePurity:0.#}%");
    if(hero.IsBeast){
     foreach(var why in new[]{BeastPlay.CannotJoin(hero),BeastPlay.CannotCraft(hero),BeastPlay.CannotTrade(hero)})if(why!=null)Note(p,why);
     var name=Add(p,new LineEdit{Text=hero.BeastName??"",PlaceholderText="Beast name",MaxLength=32});
     var value=Number(p,"Bloodline purity (%)","BeastPurity108",hero.BloodlinePurity,0,100,1);
     ActionButton(p,"Apply Beast Identity",()=>{
      if(!hero.IsBeast)return "Reopen after changing form.";
      if(name.Text.Trim().Length>0)hero.BeastName=name.Text.Trim();
      hero.BloodlinePurity=value.Value;
      return "Beast identity updated.";
     });
     Note(p,$"Pack limit {BeastPlay.MaxPack(hero)} · Core grade limit {BeastPlay.MaxCoreGrade(hero)}");
     Note(p,BeastBonds.EvolutionText(hero)??"No further evolution available.");
     if(BeastBonds.NextEvolution(hero)!=null)Risk(p,"Evolve Beast",()=>BeastBonds.Evolve(world,hero)??"No evolution available.");
     var cores=hero.Inventory.Where(i=>BeastPlay.CannotPurify(hero,i)==null).ToArray();
     if(cores.Length>0){
      var core=Pick(p,"Compatible core",cores.Select(i=>i.Name),0);
      Risk(p,"Feed Selected Core",()=>{var i=cores[core.Selected];return !hero.Inventory.Contains(i)?"Refresh inventory.":BeastPlay.CannotPurify(hero,i)??BeastPlay.PurifyMany(world,hero,i,1);});
     }
     Header(p,"SPIRIT KING");
     Note(p,SpiritKings.Describe(world,hero)??(hero.SpiritKing?"Reigning":"No throne held."));
     ActionButton(p,"Grant King's Mark",()=>{hero.KingMark=true;return "Marked. Claim the throne separately.";});
     Native108(p,"Claim Spirit Throne",()=>SpiritKings.CannotClaim(world,hero),()=>SpiritKings.Claim(world,hero));
     Native108(p,"Call Kin",()=>SpiritKings.CannotCall(world,hero),()=>SpiritKings.Call(world,hero));
     Native108(p,"Take Human Form",()=>BeastPlay.CannotTakeHumanForm(world,hero),()=>BeastPlay.TakeHumanForm(world,hero),true);
    }
    if(BeastPlay.CannotNameHumanShape(world,hero)==null){
     var humanName=Add(p,new LineEdit{MaxLength=32,PlaceholderText="Human form name"});
     ActionButton(p,"Name Human Form",()=>string.IsNullOrWhiteSpace(humanName.Text)?"Enter a name first.":BeastPlay.NameHumanShape(world,hero,humanName.Text.Trim()));
    }
    Native108(p,"Shift Beast Form",()=>BeastPlay.CannotShift(world,hero),()=>BeastPlay.Shift(world,hero),true);
   }
   if(hero.IsGhost){
    Header(p,"GHOST");
    var qi=Number(p,"Ghost Qi","GhostQi108",hero.ActiveState.Qi,0,hero.ActiveState.QiRequired,1);
    ActionButton(p,"Set Ghost Qi",()=>{hero.ActiveState.Qi=Math.Min(qi.Value,hero.ActiveState.QiRequired);return "Ghost Qi updated.";});
    Switch(p,"Infinite Ghost Qi","Restores ghost Qi every month.");
    Native108(p,"Establish Haunt",()=>Ghosts.CannotHaunt(world,hero),()=>Ghosts.Haunt(world,hero));
    Native108(p,"Reform Body",()=>Ghosts.CannotReform(world,hero),()=>Ghosts.Reform(world,hero),true);
   }
   if(hero.IsArtifactSpirit){
    Header(p,"ARTIFACT SPIRIT");Note(p,Vessels.BodyWords(hero));
    Note(p,$"Holder: {(hero.VesselHolderId is int holder?world.Find(holder)?.FullName??"Unknown":"None")} · Refinement {hero.VesselRefinement:0.##}");
    Native108(p,"Reforge Vessel",()=>Vessels.CannotRemake(world,hero),()=>Vessels.Remake(world,hero),true);
    if(hero.Manifested)Native108(p,"Withdraw into Vessel",()=>Vessels.CannotWithdraw(world,hero),()=>Vessels.Withdraw(world,hero),true);
    else Native108(p,"Manifest Spirit",()=>Vessels.CannotManifest(world,hero),()=>Vessels.Manifest(world,hero),true);
   }
   if(hero.IsJiangshi){
    Header(p,"JIANGSHI");Note(p,Jiangshi.BodyWhole(hero)?"Body intact":"Body damaged");
    ActionButton(p,"Mend Jiangshi Body",()=>{Heal(hero);return "Body restored.";});
    Native108(p,"Hunt for Blood",()=>Jiangshi.CannotPrey(world,hero),()=>Jiangshi.Prey(world,hero));
   }
   if(Jiaoren.Is(hero)){
    Header(p,"JIAOREN");Note(p,Jiaoren.Describe(hero));
    ActionButton(p,"Reset Time Away from Water",()=>{hero.AwayFromWater=0;return "Water penalty reset.";});
    Native108(p,"Call Sea Beast",()=>Jiaoren.CannotCall(world,hero),()=>Jiaoren.Call(world,hero));
   }
  }
  void Fusion108(){
   var p=Page("Fusion Lab");Header(p,"DAO PAIR");
   var all=Enum.GetValues<DaoPath>();var names=all.Select(x=>Words(x)).ToArray();
   var a=Pick(p,"First Dao",names,0);var b=Pick(p,"Second Dao",names,1);
   var preview=Add(p,Text("","a1cbbd"));preview.AutowrapMode=TextServer.AutowrapMode.WordSmart;
   FusedDao Pair()=>a.Selected==b.Selected?null:DaoFusion.Of(all[a.Selected],all[b.Selected]);
   void Update(long _){var f=Pair();preview.Text=f==null?"Choose two different paths.":f.Name+" · "+f.Effect+"\n"+(DaoFusion.Holds(hero,f.Id)?"Already learned":DaoFusion.CannotAttempt(hero,f)??"Ready to attempt");}
   a.ItemSelected+=Update;b.ItemSelected+=Update;Update(0);
   ActionButton(p,"Learn Selected Fusion",()=>{var f=Pair();if(f==null)return "Choose two different paths.";if(!DaoFusion.Holds(hero,f.Id))DaoFusion.Give(hero,f);Update(0);return f.Name;});
   var domain=Fold102(p,"Domain Composer");
   var g=Pick(domain,"Ground",names,0);
   var sky=Pick(domain,"Sky",new[]{"None"}.Concat(names),0);var law=Pick(domain,"Law",new[]{"None"}.Concat(names),0);
   DaoPath? Part(OptionButton o)=>o.Selected>0?all[o.Selected-1]:null;
   Risk(domain,"Make Domain",()=>MadeDomains.CannotMake(hero,all[g.Selected],Part(sky),Part(law))??MadeDomains.Make(world,hero,all[g.Selected],Part(sky),Part(law)));
   Note(p,$"Known fusions {DaoFusion.Count(hero)} · Domain {hero.DomainDao?.ToString()??"None"} · Dharma stage {hero.DharmaStage}");
   ActionButton(p,"Restore Soul Anchor Uses",()=>{hero.AnchorsSpent=0;return "Spent anchor uses cleared. No anchor granted.";});
  }
  void Travel108(){
   var p=Page("Realms & Travel");Header(p,"CURRENT WORLD");
   Note(p,$"Travel plans {hero.TravelPlans.Count} · Crossings {world.Crossings.Count} · Floating isles {world.DriftingIsles.Count}");
   if(world.Stars!=null)foreach(var star in world.Stars)Note(p,(star.Number==world.StarNow?"Current · ":"")+star.Name+" · "+star.Kind);
   if(world.Stars?.Count>1){
    Note(p,WorldTravel.CannotCross(world,hero)??"Ready for crossing. Use the game's travel screen to choose your destination.");
    ActionButton(p,"Discover Local World Gates",()=>{var count=0;foreach(var loc in world.Map.Locations)if(loc.WorldGate&&!hero.KnownGates.Contains(loc.Id)){hero.KnownGates.Add(loc.Id);count++;}return $"Discovered {count} gates in this world.";});
   }
   Header(p,"THE DEEP");
   Native108(p,"Buy Breath Pearl",()=>Deep.CannotBuyBreath(world,hero),()=>Deep.BuyBreath(world,hero));
   Native108(p,"Dive into the Deep",()=>Deep.CannotDive(world,hero),()=>Deep.Dive(world,hero),true);
   Native108(p,"Return to Surface",()=>Deep.CannotRise(world,hero),()=>Deep.Rise(world,hero),true);
   if(FarIsles.All(world).Any())ActionButton(p,"Chart Unmapped Islands",()=>{var n=0;foreach(var loc in FarIsles.All(world))if(FarIsles.Unknown(world,hero,loc)){FarIsles.Chart(hero,loc,world.Date.Year);n++;}return $"Charted {n} islands.";});
   if(world.Deep!=null){
    Native108(p,"Request Dragon Palace Protection",()=>Deep.CannotAskWord(world,hero),()=>Deep.AskWord(world,hero));
    Native108(p,"Serve the Dragon Palace",()=>Deep.CannotServe(world,hero),()=>Deep.Serve(world,hero));
   }
   if(hero.InUpperRealm||hero.Decays!=null){
    Header(p,"HEAVENS");
    if(world.CourtAbove is {} court){
     Note(p,$"Court authority {court.Authority:0.#} · Seals {court.Seals.Count} · Officers {court.Officers.Count}");
     if(court.Standing&&court.LordId==hero.Id){
      var authority=Number(p,"Court authority","Court108",court.Authority,0,100,1);
      ActionButton(p,"Set Court Authority",()=>{court.Authority=authority.Value;return "Court authority updated.";});
     }
    }
    Note(p,"Star Sea · "+(StarSea.CannotSail(world,hero,false)??"Ready to sail"));
    if(GreatWorks.MakingOf(world,hero) is {} work){
     Note(p,GreatWorks.StageLine(hero,work));
     Native108(p,"Answer Great Work Stage",()=>GreatWorks.CannotAnswer(world,hero,work),()=>GreatWorks.AnswerStage(world,hero,work));
    }
    foreach(var isle in world.DriftingIsles.Where(i=>i.OwnerId==hero.Id)){
     var field=Pick(p,"Isle #"+isle.Id,Enum.GetValues<IsleThing>().Select(k=>Words(k)),0);
     Risk(p,"Upgrade Isle "+isle.Id,()=>{var k=Enum.GetValues<IsleThing>()[field.Selected];return DriftingIsles.CannotRaise(world,hero,isle,k)??DriftingIsles.Raise(world,hero,isle,k);});
    }
    var merit=Number(p,"Heavenly merit","Merit108",hero.HeavensMerit,0,999999,1);
    ActionButton(p,"Apply Heavenly Merit",()=>{hero.HeavensMerit=(int)merit.Value;return "Merit updated.";});
    if(hero.Decays is {} d){Note(p,$"Five Decays · {d.Come} reached · {d.Answered.Count} answered");if(d.NextAt>0)ActionButton(p,"Delay Next Decay by 100 Years",()=>{d.NextAt=checked(d.NextAt+100);return "Next threshold: "+d.NextAt;});}
   }
  }
  void Seats108(){
   var p=Page("Seats & Bonds");Header(p,"LEADERSHIP");
   Note(p,$"Seats held: {Seats.Of(world,hero).Count} · Primary: {hero.FirstSeat} · Bounty: {Wanted.Total(world,hero)}");
   foreach(var k in Enum.GetValues<SeatKind>())if(Seats.CannotSetFirst(world,hero,k)==null)
    Native108(p,"Lead as "+Words(k),()=>Seats.CannotSetFirst(world,hero,k),()=>Seats.SetFirst(world,hero,k));
   var notices=Wanted.Active(world,hero);
   if(notices.Count>0){
    var selected=Pick(p,"Bounty",notices.Select(n=>Wanted.Poster(world,n)+" · "+n.Reason+" · "+n.Reward),0);
    Risk(p,"Settle Selected Bounty",()=>{var n=notices[selected.Selected];return Wanted.CannotMakeAmends(world,hero,n)??Wanted.MakeAmends(world,hero,n);});
   }
   if(hero.Bond is {} bond)Risk(p,"End Current Bondage",()=>{if(hero.Bond!=bond)return "Bond has changed.";BoundPeople.Free(world,bond,"Released",BondEnd.Freed);return "Released.";});
   else Note(p,"You are not bound.");
  }
  void Gear108(){
   var p=Page("Gear & Helpers");Header(p,"WORN EQUIPMENT");
   var gear=hero.Inventory.Where(i=>hero.IsEquipped(i)&&Awakened.Can(i)).ToArray();
   if(gear.Length==0)Note(p,"Equip gear with an awakening effect first.");
   else{
    var choice=Pick(p,"Gear",gear.Select(i=>i.Name+" · "+i.NurtureYears+" years"),0);
    var effect=Add(p,Text("","a1cbbd"));effect.AutowrapMode=TextServer.AutowrapMode.WordSmart;
    void Explain(long n)=>effect.Text=Awakened.Line(world,gear[n],hero);
    choice.ItemSelected+=Explain;Explain(0);
    ActionButton(p,"Bond Selected Gear",()=>{var i=gear[choice.Selected];if(!hero.IsEquipped(i))return "Equip it again first.";i.NurturerId=hero.Id;i.NurtureYears=Math.Max(30,i.NurtureYears);return "Bonded for 30 years or more.";});
   }
   var scroll=Fold102(p,"Scroll of a Hundred Names");
   if(HundredNames.Of(hero)==null)Native108(scroll,"Make Name Scroll",()=>HundredNames.CannotMake(world,hero),()=>HundredNames.Make(world,hero));
   else{
    var names=HundredNames.Unwritten(hero);
    if(names.Count>0){
     var who=Pick(scroll,"Spirit",names.Select(n=>n.Name),0);
     Risk(scroll,"Write Spirit Name",()=>{var key=names[who.Selected].Key;return HundredNames.CannotWrite(world,hero,key)??HundredNames.Write(world,hero,key);});
    }
    Native108(scroll,"Rewrite Scroll",()=>HundredNames.CannotRewrite(world,hero),()=>HundredNames.Rewrite(world,hero));
   }
   Header(p,"CRAFTING ASSISTANT");
   if(hero.Avatars.Count==0)Note(p,"Create an avatar first.");
   foreach(var a in hero.Avatars)Native108(p,"Assign "+a.Name+" to Craft",()=>Avatars.CannotAccompany(world,hero,a),()=>Avatars.Assign(world,hero,a,AvatarTask.Craft));
  }
 }
}

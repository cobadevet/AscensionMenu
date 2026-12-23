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
 sealed partial class Manager {

  void ReloadList(string id){
   var field=(LineEdit)tabs.FindChild(id+"Search",true,false);field.Text="";field.EmitSignal(LineEdit.SignalName.TextChanged,"");
  }
  void Five(){Lazy9("Avatars",Projections);Lazy9("Natal Treasures",Treasures);Lazy9("Abodes",Homes);Lazy9("Gu",Insects);Lazy9("Puppets",Machines);FamilyFive();Lazy9("Kingdoms",KingdomPage);Lazy9("World Editor",Planet);Lazy9("Minigames",Games);Utilities();}
  CheckBox Switch(Node p,string key,string help){
   var b=Check(p,key,Stacks.Has(hero,key));b.SetMeta("rule9",key);b.TooltipText=help;
   if(Array.IndexOf(Actions9,key)>=17){TrackSix(b,key);b.TooltipText+="\nRight-click to pin. Shift + right-click for Quick Menu.";}
   b.Modulate=new Color(b.ButtonPressed?"8ce6b0":"e5d6bc");
   b.Toggled+=on=>{try{BeforeEdit();}catch(Exception e){b.SetPressedNoSignal(!on);Status.Text=e.Message;return;}var set=(hero.ModFive??[]).ToHashSet();if(on)set.Add(key);else set.Remove(key);hero.ModFive=set.ToArray();b.Modulate=new Color(on?"8ce6b0":"e5d6bc");CountFive();};return b;
  }
  Func<Location> Destination(Node p)=>Search(p,"SiteFive","Search world locations…",world.Map.Locations.Where(x=>x.Type is not (LocationType.InnerWorld or LocationType.RealmChamber)),x=>x.Name+"  /  "+Words(x.Type)+(x.Upper?"   Upper":""));
  void Projections(){
   var p=Page("Avatars");var heading=Add(p,Text("SOUL PROJECTIONS   /   "+hero.Avatars.Count+" active","ffda89"));
   var pair=Row(p);Switch(pair,"Unlimited Avatars","Raises the avatar cap to 9,999.");Switch(pair,"Avatar Immortality","Intercepts ordinary avatar death.");
   ActionButton(p,"Create Free Avatar Instantly",()=>{
    if(hero.Avatars.Count>=Avatars.Max(hero))return "At capacity. Enable Unlimited Avatars first.";
    int id=hero.Avatars.Select(x=>x.Id).DefaultIfEmpty().Max()+1;
    hero.Avatars.Add(new Avatar{Id=id,Name=Avatars.NameFor(id),Task=AvatarTask.Cultivate,LocationId=hero.LocationId,Created=world.Date});heading.Text="SOUL PROJECTIONS   /   "+hero.Avatars.Count+" active";ReloadList("WhichAvatar");return "Avatar created.";});
   var realm=EnumField(p,"Shared avatar realm",Avatars.RealmOf(hero));
   var share=Number(p,"Qi contribution (%)","AvShare",100*Avatars.QiShareOf(hero),0,1000);
   ActionButton(p,"Apply Avatar Realm & Qi",()=>{hero.ModShare=share.Value+1;hero.ModProjection=1+(int)realm();return "Shared projection stats updated.";});
   Header(p,"DEPLOYMENT");
   var pick=Search(p,"WhichAvatar","Find avatar…",hero.Avatars,a=>a.Name+"   /   "+Words(a.Task));Avatar104(p,pick);
   var to=Destination(p);
   var line=Row(p);
   ActionButton(line,"Control Selected Avatar",()=>{var a=Require(pick());var msg=AvatarControl.TakeControl(world,hero,a);close();return msg;});
   ActionButton(line,"Return to Body",()=>{if(hero.AvatarControl==null)return "Already in main body.";var msg=AvatarControl.Return(world,hero);close();return msg;});
   ActionButton(p,"Teleport Avatar",()=>{var a=Require(pick());var l=Require(to());if(hero.AvatarControl!=null||world.Map.Get(a.LocationId).Upper!=l.Upper)return "Return to your body and use realm travel for crossings.";a.LocationId=l.Id;return "Moved to "+l.Name;});
   ActionButton(p,"Summon All Local Avatars",()=>{if(hero.AvatarControl!=null)return "Return to your body first.";int n=0;foreach(var a in hero.Avatars.Where(x=>world.Map.Get(x.LocationId).Upper==hero.InUpperRealm)){a.LocationId=hero.LocationId;n++;}return n+" avatars summoned.";});
   line=Row(p);ActionButton(line,"Send to Lower Realm",()=>Avatars.SendDown(world,hero,Require(pick()),Require(to())));
   ActionButton(line,"Recall from Lower Realm",()=>Avatars.CallUp(world,hero,Require(pick())));
   ActionButton(p,"Recover Avatar",()=>{var a=Require(pick());a.BonusYears+=Math.Max(0,a.LivedMonths/12-a.BonusYears);AvatarControl.Mend(world);return "Restored lost lifespan and checked avatar control.";});
  }
  void Treasures(){
   var p=Page("Natal Treasures");Header(p,"NATAL BONDS   /   "+(NatalTreasures.Of(hero)?.Name??"Unbound"));
   Note(p,"Keep several bonds in your inventory. Equip bonded items with at least 30% bond. Chain their native abilities for one Qi cost and cooldown.");
   var pick=Search(p,"TreasureFive","Find equipment…",hero.Inventory.Where(x=>x.Equippable),i=>i.Name+"   /   "+i.NatalBond.ToString("0")+"%");
   var bond=Number(p,"Natal bond (%)","BondFive",100,1,100);
   var free=Check(p,"Bypass realm and nurture requirements",true);
   var multi=Check(p,"Keep previous bonds",true);Switch(p,"Multiple Natal Treasures","Activate every equipped bonded item with your primary ability.");
   Switch(p,"Protect Natal Treasure","Restores bonded equipment integrity monthly. Does not prevent sale or theft.");
   ActionButton(p,"Bind Selected Item",()=>{
    var i=Require(pick());if(!hero.Inventory.Contains(i)||hero.AvatarControl!=null)return "Return to your main body and refresh inventory.";
    if(!free.ButtonPressed&&NatalTreasures.CannotBind(hero,i) is string why)return why;
    if(!multi.ButtonPressed&&NatalTreasures.Of(hero) is Item old)old.NatalBond=0;
    hero.NatalItemId=i.Id;i.Nurture=100;i.NatalBond=bond.Value;return i.Name+" is now primary.";});
   ActionButton(p,"Set Bond",()=>{var i=Require(pick());if(i.NatalBond<=0)return "Bind it first.";i.NatalBond=bond.Value;return "Bond updated.";});
   ActionButton(p,"Max All Bonds & Nurture",()=>{foreach(var i in hero.Inventory.Where(i=>i.NatalBond>0)){i.NatalBond=i.Nurture=i.Integrity=100;}return "Bonded treasures restored.";});
  }
  void Homes(){
   var p=Page("Abodes");Header(p,"ESTATE   /   FREE CONSTRUCTION");var to=Destination(p);
   ActionButton(p,"Build Free Abode",()=>{var l=Require(to());if(world.Abodes.ContainsKey(l.Id))return "This location already has a home.";var a=new Abode{OwnerId=hero.Id,LocationId=l.Id,Built=world.Date,Name=hero.FullName+" Manor"};a.Facilities[AbodeFacility.HerbGarden]=1;world.Abodes.Add(l.Id,a);hero.HomeLocationId=l.Id;Arrays.Gather(world);ReloadList("Estate");return "Built at "+l.Name;});
   var pick=Search(p,"Estate","Find owned property…",world.Abodes.Values.Where(x=>x.OwnerId==hero.Id&&!x.Den),a=>a.Name+"   /   "+world.Map.Get(a.LocationId).Name);
   Switch(p,"Unlimited Rooms","Raises room capacity for your estates.");
   Switch(p,"Max Formation Defense","Sets a minimum formation defense of 1,000 at owned abodes.");Switch(p,"Instant Herb Growth","Advances owned plots each month.");
   var prod=Number(p,"Bonus monthly plot growth","YieldFive",Math.Max(0,hero.ModProduction-1),0,100);
   ActionButton(p,"Apply Production",()=>{hero.ModProduction=prod.Value+1;return "Growth bonus updated.";});
   var f=EnumField(p,"Facility",AbodeFacility.HerbGarden);var level=Number(p,"Level","RoomFive",5,1,5);
   ActionButton(p,"Upgrade Facility",()=>{Require(pick()).Facilities[f()]=(int)level.Value;Arrays.Gather(world);return "Facility set.";});
   ActionButton(p,"Unlock Rooms & Max All Facilities",()=>{var a=Require(pick());foreach(var k in Enum.GetValues<AbodeFacility>())a.Facilities[k]=5;Arrays.Gather(world);return "All facilities, protection and concealment at level 5.";});
   ActionButton(p,"Instant Relocation",()=>{var a=Require(pick());var l=Require(to());if(world.Abodes.ContainsKey(l.Id)||l.Upper!=world.Map.Get(a.LocationId).Upper)return "Choose a vacant location on the same plane.";DynastySystem.Relocate(world,hero,a,world.Map.Get(a.LocationId),l);return "Moved to "+l.Name;});
  }
  void Insects(){
   var p=Page("Gu");Header(p,"GU   /   INSTANT REARING");
   var k=Search(p,"GuKindFive","Search Gu by name or effect…",GuRearing.Kinds,x=>x.Name+"   /   "+Words(x.Dao));
   var grade=Number(p,"Grade","GuGrade",7,1,7);var count=Number(p,"Quantity","GuCount",1,1,100);
   var effect=Search(p,"GuPower","Additional effect…",GuRearing.Kinds,x=>x.Name+"   /   "+string.Join(", ",x.Effects));
   var add=Check(p,"Include additional effect as consumed Gu",false);
   ActionButton(p,"Spawn Gu",()=>{var t=Require(k());var i=GuRearing.Make(t,Math.Max(t.MinGrade,(int)grade.Value),1,(int)count.Value,add.ButtonPressed?new(){Require(effect()).Id}:null);Give(i);ReloadList("GuEdit");return i.Name+" added.";});
   ActionButton(p,"Max Gu Quality & Integrity",()=>{foreach(var i in hero.Inventory.Where(i=>i.Kind==ItemKind.Gu)){i.Quality=1;i.Integrity=100;};return "Restored carried Gu.";});
   Switch(p,"Guaranteed Breeding & Rearing","Sets breeding and rearing rolls to 100%.");Switch(p,"Guaranteed Refinement","Sets pot success to 100%.");
   Switch(p,"Infinite Gu Food","Skips annual feeding costs and starvation for carried Gu.");
   Switch(p,"Max Harmony","Applies the best pot harmony to player refinement.");
   Switch(p,"Unlimited Gu Capacity","Additional Gu lend their power from inventory, one contribution per stack.");
   var gu=Search(p,"GuEdit","Find carried Gu…",hero.Inventory.Where(x=>x.Kind==ItemKind.Gu),x=>x.Name+"   #"+x.Id);
   var where=Pick(p,"Additional bond",new[]{"None","Heart / physical","Meridians / spirit","Sea / sense"},0);
   ActionButton(p,"Apply Gu Effects",()=>{var i=Require(gu());var a=i.GuEaten??new();i.ModLodge=new[]{"","heart","meridians","sea"}[where.Selected];if(add.ButtonPressed&&!a.Contains(Require(effect()).Id))a.Add(effect().Id);i.GuEaten=a;return "Gu effects updated.";});
  }
  void Machines(){
   var p=Page("Puppets");Header(p,"PUPPET WORKSHOP");var grade=Number(p,"Grade","MachineGrade",7,1,7);
   var power=Number(p,"Power","PuppetPower",200,1,99999);var role=EnumField(p,"Role",default(PuppetRole));
   ActionButton(p,"Spawn Puppet",()=>{var i=new Item{Name="Celestial Sentinel",Kind=ItemKind.Puppet,Grade=(int)grade.Value,Quality=1,Integrity=100,Role=role(),Parts=PuppetBodies.Standard(),Effects=new(){new Effect{Type=EffectType.PuppetPower,Magnitude=power.Value},new Effect{Type=EffectType.PuppetDurability,Magnitude=100}}};Give(i);ReloadList("Machine");return "Sentinel created.";});
   ActionButton(p,"Unlock All Templates",()=>{hero.PuppetTemplates.UnionWith(Beasts.Kinds.Select(x=>x.Name));return "Templates learned.";});
   Switch(p,"Unlimited Control Capacity","Raises puppet control power.");Switch(p,"No Maintenance","Waives upkeep and repairs puppet parts monthly.");
   var pick=Search(p,"Machine","Find puppet…",hero.Inventory.Where(x=>x.Kind==ItemKind.Puppet&&!x.Corpse),x=>x.Name+" #"+x.Id);
   var guard=Number(p,"Guard chance (%)","PuppetGuard",100,0,100);
   ActionButton(p,"Apply Role & Guard Chance",()=>{var i=Require(pick());i.Role=role();i.ModGuard=guard.Value+1;return "Puppet updated.";});
   ActionButton(p,"Repair & Max Quality",()=>{var i=Require(pick());i.Integrity=100;i.Quality=1;foreach(var part in PuppetBodies.Own(i)){part.Quality=1;part.Wear=0;part.WeakLink=false;}return "Fully repaired.";});
   var slot=EnumField(p,"Body part",default(PuppetSlot));var template=Search(p,"Template","Search anatomy…",Beasts.Kinds,x=>x.Name);
   ActionButton(p,"Graft Perfect Part",()=>{var i=Require(pick());var t=Require(template()).Name;var part=PuppetBodies.Own(i).FirstOrDefault(x=>x.Slot==slot());if(part==null||!PuppetBodies.Has(t,slot()))return "Incompatible anatomy.";part.Template=t;part.Quality=1;part.CleanSeam=true;part.WeakLink=false;part.Wear=0;return "Part fitted.";});
  }
  void Games(){
   var p=Page("Minigames");Header(p,"PERFECT RESULT   /   JOURNEY MINIGAMES");
   Switch(p,"Auto Complete Minigames","Settles minigames opened through the journey screen with a perfect score.");
   Note(p,"Includes standard journey challenges. Special story encounters and independent checks may still require input.");
   foreach(var k in "Alchemy Forging Fishing Cooking Formation Talisman Taming Hexagram GuRearing Go Tribulation Craft Puppet Tea ArrayRaising ArrayUnravel Drill".Split(' ')){
    var b=Switch(p,"Auto "+k,"Auto-complete this challenge when it opens.");b.Text=k switch{"Drill"=>"Martial drills","Go"=>"Weiqi","Hexagram"=>"Divination","Taming"=>"Beast Taming",_=>Words(k)};
   }
  }
 }
}

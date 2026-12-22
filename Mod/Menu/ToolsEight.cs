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

public static partial class Stacks{
 public static int CapacityEight(int n,Abode a)=>a.ModWorkers?9999:n;
 public static bool DoorEight(World w,bool current)=>current||Has(P7(w),"Seal Every Retreat");
 public static MajorRealm StandingEight(MajorRealm n,World w,Character c)=>Has(c,"Maximum Guild Standing")?Realms.All.Last().Realm:n;
 public static double LuckEight(double n,Character c)=>Has(c,"Win Pit Bets")?1:n;
 public static double OddsEight(double n,World w,Venture v)=>P7(w) is Character c&&Has(c,"Perfect Expedition Odds")&&v.LeaderId==c.Id?1:n;
 public static MajorRealm ObeyEight(MajorRealm n,Character c)=>Has(c,"Command Any Realm")?Realms.All.Last().Realm:n;
}
public sealed partial class Editor{
 sealed partial class Manager{
  void Eight(){Party8();Estate8();People8();World8();}
  void Go8(Node p,string title,string tag)=>Add(p,Btn(title,()=>jump?.Invoke(tag)));
  void Party8(){
   var p=Page("Expeditions");Header(p,"PARTY    /    "+(Ventures.Of(world,hero)?.Name??"No active journey"));
   Switch(p,"Perfect Expedition Odds","Guarantee hall rolls when you lead the party.");
   var targets=Search(p,"Dest8","Destination at your location…",Ventures.TargetsAt(world,world.LocationOf(hero),hero),x=>x.Name);
   var guest=Search(p,"Party8","Eligible companion…",Ventures.Candidates(world,hero).Where(x=>x.Why==null),x=>Who(x.Who));
   Risk(p,"Start Expedition",()=>Ventures.Begin(world,hero,Require(targets()),new[]{Require(guest()).Who}));
   var loot=Number(p,"Spoil stones","Loot8",0,0,1000000000);
   ActionButton(p,"Add Supplies & Loot",()=>{var v=Ventures.Of(world,hero);if(v?.LeaderId!=hero.Id)return "Lead an expedition first.";v.SpoilStones=checked(v.SpoilStones+(long)loot.Value);v.Supplies=Math.Max(v.Supplies,99);return "Party provisioned.";});
   var split=EnumField(p,"Spoils",SpoilRule.Agreed);
   Note(p,"Finishing early divides existing loot and skips remaining rooms. It does not generate their rewards.");
   Risk(p,"Finish Expedition",()=>{var v=Ventures.Of(world,hero);if(v?.LeaderId!=hero.Id||world.PendingEvent!=null)return "Lead a party and resolve pending events first.";v.Stage=VentureStage.Spoils;return Ventures.Divide(world,v,split());});
   p=Page("Beast Ranch");Header(p,"BEAST PENS");
   Switch(p,"Command Any Realm","Raise obedience and taming limits to the highest realm.");
   Go8(p,"Create or edit beasts","Beasts");
   Risk(p,"Lease Local Pen",()=>{var b=BeastPens.At(world,hero.LocationId);return b==null?"No local pen.":BeastPens.CannotLease(world,hero,b)??BeastPens.Lease(world,hero,b);});
   var pen=Search(p,"Pen8","Your pens…",world.BeastPens.Where(x=>BeastPens.KeptByPlayer(world,x)),x=>"Site "+x.LocationId+"   /   "+x.BeastIds.Count+" beasts");
   var breed=Check(p,"Breed",true);var rent=Check(p,"Rent",true);var farm=Check(p,"Farm",false);var sell=Check(p,"Sell offspring",false);
   ActionButton(p,"Apply Ranch Orders",()=>{var b=Require(pen());b.Breed=breed.ButtonPressed;b.Rent=rent.ButtonPressed;b.Farm=farm.ButtonPressed;b.Sell=sell.ButtonPressed;return "Ranch orders updated.";});
   p=Page("Totem & Shaman");Header(p,"VILLAGE SPIRITS");
   var village=Search(p,"Totem8","Village with a totem…",world.Settlements.Where(x=>x.Totem!=null),x=>x.Totem.Species+"   /   Site "+x.LocationId);
   var worship=Number(p,"Worship","Worship8",1000,0,1000000);
   ActionButton(p,"Max Worship",()=>{var t=Require(village()).Totem;t.Worship=Math.Max(t.Worship,1000000);return "Worship raised. Strength updates yearly.";});
   ActionButton(p,"Set Worship",()=>{Require(village()).Totem.Worship=worship.Value;return "Worship updated. Normal village limits apply.";});
   var title=Add(p,new LineEdit{PlaceholderText="Village name",MaxLength=48});
   Risk(p,"Raise Totem Village",()=>TotemVillages.CannotRaise(world,hero)??TotemVillages.Raise(world,hero,string.IsNullOrWhiteSpace(title.Text)?null:title.Text.Trim()));
  }
  void Estate8(){
   var p=Page("Estate Management");Header(p,"WORKFORCE");
   ActionButton(p,"Toggle Worker Limit",()=>{var homes=world.Abodes.Values.Where(x=>x.OwnerId==hero.Id).ToList();if(homes.Count==0)return "Build an abode first.";var on=homes.Any(x=>!x.ModWorkers);foreach(var home in homes)home.ModWorkers=on;return on?"Limit raised for current estates.":"Normal limits restored.";});
   ActionButton(p,"Waive Current Wages",()=>{var staff=world.Abodes.Values.Where(x=>x.OwnerId==hero.Id).SelectMany(x=>x.Workers).ToArray();foreach(var w in staff)w.Wage=0;return $"Removed wages for {staff.Length} workers.";});
   var jobs=new[]{AbodeWork.Mining,AbodeWork.Gardening,AbodeWork.Gathering,AbodeWork.Hunting};
   var task=Pick(p,"Work",jobs.Select(x=>Words(x)),0);
   Go8(p,"Manage rooms and abodes","Abodes");
   Risk(p,"Hire Expert at Current Abode",()=>AbodeWorkers.Hire(world,hero,2,jobs[task.Selected]));
   var worker=Search(p,"Worker8","Select a worker…",world.Abodes.Values.Where(x=>x.OwnerId==hero.Id).SelectMany(x=>x.Workers),x=>x.Name+"   /   "+x.Work);
   ActionButton(p,"Change Assignment",()=>{var w=Require(worker());w.Work=jobs[task.Selected];w.DesignId=null;w.Progress=0;w.Resting=false;return "Orders changed.";});
   ActionButton(p,"Improve Treatment",()=>{var w=Require(worker());w.Treatment=100;return "Treatment improved.";});
   p=Page("Town & Business");Header(p,"LOCAL SHOP");
   Switch(p,"Win Pit Bets","Turn losing pit bets into wins using the game’s luck rule.");
   var price=Number(p,"Markup (%)","Price8",110,10,500);
   Risk(p,"Open Local Shop",()=>TownLife.CannotOpenShop(world,hero)??TownLife.OpenShop(world,hero));
   ActionButton(p,"Set Shop Prices",()=>{var shop=TownLife.ShopAt(world,hero,hero.LocationId);if(shop==null)return "Visit your shop first.";shop.Markup=price.Value/100;return "Markup changed.";});
   ActionButton(p,"Collect Local Earnings",()=>TownLife.ShopAt(world,hero,hero.LocationId) is PlayerShop shop?TownLife.Collect(world,hero,shop):"No shop here.");
   var goods=Search(p,"Goods8","Carried stock…",hero.Inventory,i=>i.Name);
   ActionButton(p,"Stock One Item",()=>{var shop=TownLife.ShopAt(world,hero,hero.LocationId);var i=Require(goods());return shop==null?"Visit your shop first.":!hero.Inventory.Contains(i)?"Refresh the menu.":TownLife.Stock(world,hero,shop,i,1);});
   Go8(p,"Manage stock items","Items");Go8(p,"Trade and currency","Economy");
   p=Page("Advanced Seclusion");Header(p,"SEALED DOOR");
   Note(p,"Sealing blocks visits, messages and requests during retreat. Emergencies can still interrupt you. Relationships may cool.");
   ActionButton(p,"Check Retreat Site",()=>TrueSeclusion.CannotSeal(world,hero)??"This site supports sealed seclusion.",false);
   Switch(p,"Seal Every Retreat","Apply the sealed door automatically whenever the site allows it.");
   Go8(p,"Clear cultivation barriers","Advanced Path|Clear Seals & Base Wounds");
   Go8(p,"Cultivation speed and progress","Cultivation");
  }

  void People8(){
   var p=Page("Assassin Guild");Header(p,"CONTRACTS");
   Switch(p,"Maximum Guild Standing","Unlock higher guild contracts while you are a member.");
   Risk(p,"Join Guild",()=>Assassins.CannotJoin(world,hero)??Assassins.Join(world,hero));
   var victim=Search(p,"Mark8","Choose a target…",Folk().Where(x=>x!=hero),Who);
   ActionButton(p,"Inspect Contract",()=>{var n=Require(victim());return n.FullName+"   /   "+Assassins.PriceFor(n)+" stones   /   "+(Assassins.CannotHire(world,hero,n)??"Available");},false);
   var free=Check(p,"Cover contract fee",false);
   Risk(p,"Hire Assassin",()=>{var n=Require(victim());if(!free.ButtonPressed)return Assassins.Hire(world,hero,n);var amount=hero.SpiritStones;try{hero.SpiritStones=checked(amount+Assassins.PriceFor(n));return Assassins.Hire(world,hero,n);}finally{hero.SpiritStones=amount;}});
   var bounty=Search(p,"Contract8","Available contracts…",Assassins.Board(world,hero),x=>(world.Find(x.TargetId)?.FullName??"Unknown")+"   /   "+x.Price);
   Risk(p,"Accept Contract",()=>{var b=Require(bounty());return Assassins.CannotTake(world,hero,b)??Assassins.Take(world,hero,b);});
   p=Page("Bandit Empire");Header(p,"BANDIT HOLDS");
   var hold=Search(p,"Hold8","Select a hold…",world.BanditHolds,x=>(world.Find(x.ChiefId)?.FullName??"Vacant")+"   /   "+x.Band);
   var size=Number(p,"Band size","Band8",12,1,100);
   ActionButton(p,"Set Band Size",()=>{var h=Require(hold());h.Band=(int)size.Value;return "New strength: "+BanditHolds.Strength(world,h).ToString("N0");});
   var foe=Search(p,"Foe8","Enemy faction…",Houses().Where(x=>x.Id!=hero.FactionId),x=>x.Name);
   Risk(p,"Hire Band Against Enemy",()=>{var h=Require(hold());var f=Require(foe());var house=Houses().FirstOrDefault(x=>x.Id==hero.FactionId);return house==null?"Join a faction first.":BanditHolds.CannotHire(world,hero,house,h,f)??BanditHolds.Hire(world,house,h,f,hero);});
   p=Page("Rumours & Quests");Tasks104(p);Header(p,"RUMOUR BOARD");
   ActionButton(p,"Reveal Local Rumours",()=>TownLife.CannotListen(world,hero)??string.Join("  •  ",TownLife.Listen(world,hero)),false);
   var offer=Search(p,"Rumour8","Find a rumour…",world.Rumours.Where(x=>!x.Passed),x=>Rumours.Title(x.Kind)+"   /   Town "+x.TownId+"   #"+x.Id);
   ActionButton(p,"Take Rumour",()=>Rumours.Take(world,hero,Require(offer())));
   ActionButton(p,"Extend by One Year",()=>{var r=Require(offer());r.Expires+=12;return "Deadline extended.";});
   Risk(p,"Resolve Rumour",()=>{var r=Require(offer());if(world.PendingEvent!=null)return "Resolve pending events first.";var why=Rumours.CannotDo(world,hero,r);if(why!=null)return why;Launch("DoRumour",r);return "Started.";});
   Risk(p,"Drop Rumour",()=>Rumours.Drop(world,hero,Require(offer())));
   p=Page("Ambush & Traps");Header(p,"AMBUSH");
   var kind=Pick(p,"Bait",new[]{"Rumour","Self"},0);
   var reach=EnumField(p,"Reach",BaitReach.Local);
   Risk(p,"Lay Bait Here",()=>{var k=kind.Selected==0?BaitKind.Rumour:BaitKind.Self;return Baits.CannotLay(world,hero,k,reach())??Baits.Lay(world,hero,k,reach());});
   Bait Mine()=>world.Baits.FirstOrDefault(x=>x.OwnerId==hero.Id&&x.LocationId==hero.LocationId);
   ActionButton(p,"Prepare Ambush",()=>{var b=Mine();if(b==null)return "Lay bait here first.";b.Prepared=Math.Max(10,b.Prepared);b.Suspicion=0;return "Ambush prepared.";});
   ActionButton(p,"Scout Targets",()=>Mine() is Bait b?string.Join(", ",Baits.Candidates(world,hero,b).Take(5).Select(x=>x.FullName).Prepend("Potential targets")):"No bait here.",false);
   ActionButton(p,"Recover Bait",()=>Mine()==null?"No bait here.":Baits.TakeUp(world,hero));
  }
  void World8(){
   var p=Page("World Conquest");Header(p,"WORLD MEETING    /    "+(world.Meeting?.OtherName??"No contact"));
   Go8(p,"Open world crossings","Crossings");
   var wins=Number(p,"Wins","Wins8",world.Meeting?.Wins??0,0,9999);
   var losses=Number(p,"Losses","Loss8",world.Meeting?.Losses??0,0,9999);
   ActionButton(p,"Set Meeting Score",()=>{var m=world.Meeting;if(m==null)return "Open a world meeting first.";m.Wins=(int)wins.Value;m.Losses=(int)losses.Value;return "Score updated.";});
   Risk(p,"Lead Meeting Score",()=>{var m=world.Meeting;if(m==null)return "No world meeting.";m.Wins=Math.Max(m.Wins,m.Losses+10);return "Your world leads the score.";});
   ActionButton(p,"View Champions",()=>world.Meeting is WorldMeeting m?string.Join(", ",WorldsMeet.Champions(world,m).Select(x=>x.FullName).Prepend("Champions")):"No contact yet.",false);
   var dead=Search(p,"Dead8","Fallen character…",WorldHarvest.FallenHere(world,hero),Who);
   Risk(p,"Harvest Fallen World",()=>{var n=Require(dead());return WorldHarvest.CannotHarvest(world,hero,n)??WorldHarvest.Harvest(world,hero,n);});
   p=Page("Story Director");Header(p,"WORLD AT A GLANCE");
   Note(p,$"{world.Living.Count()} living    •    {Houses().Count()} factions    •    {world.Kingdoms.Count} kingdoms    •    {world.Ventures.Count} expeditions");
   Note(p,"Choose a scene to review the existing game controls. Nothing starts until you trigger the action.");
   foreach(var pair in new[]{("Auction","Events|Trigger Auction"),("Beast invasion","Events|Trigger Beast Horde"),("Tribulation","Events|Trigger Tribulation"),("Custom battle","Events|Start Custom Battle"),("Lost inheritance","World Editor|Spawn Inheritance"),("Mystic site","World Editor|Spawn Mystic Site"),("New rival","NPC Studio"),("Disasters","Calamities")})Go8(p,pair.Item1,pair.Item2);
  }
 }
}



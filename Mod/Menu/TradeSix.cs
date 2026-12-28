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

  void RingsSix(){
   var p=Page("Storage Rings");Header(p,"SEALED INVENTORY   /   INSTANT UNSEAL");
   Switch(p,"Guaranteed Treasure Drops","Adds one heavenly treasure when you loot a defeated opponent.");Switch(p,"Max Spoils Quality","Raises combat spoils to full quality.");Rates(p,"Combat material loot");
   var preview=Text("","9bd5c3");preview.AutowrapMode=TextServer.AutowrapMode.WordSmart;
   void Describe(Item i)=>preview.Text=i?.Sealed==null?"No ring selected.":i.Sealed.Owner+"   /   "+string.Join("   •   ",i.Sealed.Within.Select((x,k)=>(k+1)+". "+x.Name+" ×"+x.Count));
   var select=Search(p,"RingSix","Find a sealed ring…",hero.Inventory.Where(x=>x.Kind==ItemKind.SealedRing&&x.Sealed!=null),x=>x.Name+" #"+x.Id,Describe);
   Add(p,preview);
   var label=Add(p,new LineEdit{PlaceholderText="Custom ring name"});
   ActionButton(p,"Create Storage Ring",()=>{Give(new Item{Kind=ItemKind.SealedRing,Name=string.IsNullOrWhiteSpace(label.Text)?"Celestial Vault":label.Text.Trim(),Grade=7,Quality=1,Sealed=new RingSeal(new(){GameData.Materials.First().CreateItem(1,1)},1,hero.FullName)});ReloadList("RingSix");return "Ring created with one starter material.";});
   var product=Search(p,"VaultProduct","Choose a material, design or manual…",Catalog(),x=>x.Title);
   var count=Number(p,"Stack size","RingCount",1,1,9999);var quality=Number(p,"Quality (%)","RingQuality",100,1,100);
   ActionButton(p,"Add Item to Ring",()=>{var i=Require(select());var x=Require(product()).Make(quality.Value/100);if(x.Kind==ItemKind.SealedRing)return "Nested rings are unsupported.";x.Count=x.Kind==ItemKind.Material?(int)count.Value:1;i.Sealed.Within.Add(x);Describe(i);return "Added "+x.Name;});
   var index=Number(p,"Entry number","RingEntry",1,1,99999);
   ActionButton(p,"Edit Entry",()=>{var i=Require(select());var x=Require(i.Sealed.Within.ElementAtOrDefault((int)index.Value-1));if(x.Kind==ItemKind.Material)x.Count=(int)count.Value;x.Quality=quality.Value/100;Describe(i);return "Entry updated.";});
   var multi=Number(p,"Material loot ×","LootSix",1,1,100);var max=Check(p,"Max ring loot quality",true);var treasure=Check(p,"Guaranteed heavenly treasure on unseal",false);
   ActionButton(p,"Unseal & Take All",()=>{var i=Require(select());if(!hero.Inventory.Remove(i))return "Ring no longer carried.";
    foreach(var x in i.Sealed.Within){if(x.Kind==ItemKind.Material)x.Count=(int)Math.Min(999999,(long)x.Count*(int)multi.Value);if(max.ButtonPressed)x.Quality=1;Give(x);}
    if(treasure.ButtonPressed)Give(HeavenTreasures.Roll(world.Rng));ReloadList("RingSix");return "Ring opened. All contents transferred.";});
  }
  void PrisonSix(){
   var p=Page("Justice");Header(p,"WANTED   /   CRIME");
   Switch(p,"Never Wanted","Prevents new wanted notices.");Switch(p,"No Karma Loss","Blocks decreases including deliberate edits.");Switch(p,"No Reputation Loss","Prevents fame loss.");
   ActionButton(p,"Clear My Wanted Status",()=>world.WantedNotices.RemoveAll(x=>x.TargetId==hero.Id)+" notices removed.");
   Risk(p,"Clear All Bounties",()=>{world.WantedNotices.Clear();return "All global notices removed.";});
   var person=Search(p,"Warrant","Choose target…",Folk(),Who);
   var cost=Number(p,"Bounty","RewardSix",10000,1,1000000000);
   ActionButton(p,"Post or Edit Bounty",()=>{var c=Require(person());var old=world.WantedNotices.FirstOrDefault(x=>x.TargetId==c.Id&&x.PosterId==hero.Id);if(old!=null)old.Reward=(long)cost.Value;else Wanted.Post(world,c,null,hero,(long)cost.Value,"by decree");return "Total reward "+Wanted.Total(world,c);});
   Header(p,"PRISONS");ActionButton(p,"Build Prison",()=>Prisons.Build(world,hero));
   ActionButton(p,"Toggle Unlimited Prison Capacity",()=>{var cells=world.Prisons.Where(x=>x.KeeperId==hero.Id).ToList();if(cells.Count==0)return "Build your prison first.";bool on=cells.Any(x=>!x.ModCells);foreach(var a in cells)a.ModCells=on;return on?"Expanded to 99,999 cells.":"Normal capacity restored.";});
   Risk(p,"Imprison Selected NPC",()=>{var s=Prisons.Imprison(world,hero,Require(person()));ReloadList("Captive");return s;});
   var held=Search(p,"Captive","Find a prisoner…",world.Prisoners,x=>world.Find(x.CharacterId)?.FullName??"Unknown");
   void Free(Prisoner r){Prisons.Free(world,r,"released by decree","freed");ReloadList("Captive");}
   ActionButton(p,"Release Prisoner",()=>{Free(Require(held()));return "Released.";});
   ActionButton(p,"Escape Prison",()=>{var r=Prisons.RecordOf(world,hero);if(r==null)return "You are already free.";Free(r);return "You are free.";});
  }
  void MarketSix(){
   var p=Page("Economy");Header(p,"TRADE & AUCTIONS");Market110(p);
   Switch(p,"Free Shopping","Free market lots and purchases in local NPC shops.");Switch(p,"Infinite Merchant Money","Refills NPC shop tills when quoting an offer.");
   Switch(p,"Always Win Bids","Rivals relent. You still need to bid and pay.");Switch(p,"No Auction Fees","Waives the consignment house cut.");
   Switch(p,"Unlock Black Market","Allows access to black market lots.");Switch(p,"Free Black Market","Waives black market lot prices.");
   Rates(p,"Buy price","Sell price");
   ActionButton(p,"Max Trade Profit",()=>{hero.ModFive=(hero.ModFive??[]).Where(x=>!x.StartsWith("Sell price = ")&&!x.StartsWith("Buy price = ")).Concat(new[]{"Sell price = 10000","Buy price = 1","Infinite Merchant Money"}).Distinct().ToArray();return "NPC shop buy ×0.01 and sell ×100. Reopen to refresh.";});
   ActionButton(p,"Refresh Auction",()=>{if(world.PendingEvent!=null)return "Resolve pending events first.";if(EventCatalog.Trigger(world,hero,"auction")==null)return "No local auction.";Launch("AfterAction");return "New auction.";},false);
   var black=Search(p,"BlackLot","Black market stock…",BlackMarket.Stock(world,world.LocationOf(hero)),x=>x.Item.Name+"   /   "+x.Price);
   ActionButton(p,"Buy Black Market Lot",()=>BlackMarket.Buy(world,hero,Require(black())));
   var shop=Search(p,"ShopSix","Choose NPC shop…",world.NpcShops,x=>x.Name+"   /   "+world.Map.Get(x.LocationId).Name);
   ActionButton(p,"Instant Restock",()=>{var s=Require(shop());var k=Require(world.Find(s.KeeperId));var i=Shops.Restock(world,s,k);if(i==null)return "No stock available.";if(!s.Wares.Contains(i))Inventory.Add(world,s.Wares,i);return "Restocked "+i.Name;});
   var product=Search(p,"StoreProduct","Stock from all designs, materials and manuals…",Catalog(),x=>x.Title);
   ActionButton(p,"Stock Selected Item",()=>{var i=Require(product()).Make(1);Inventory.Add(world,Require(shop()).Wares,i);return "Stocked "+i.Name;});
   var own=Search(p,"MyShop","Your shops…",world.Shops.Where(x=>x.OwnerId==hero.Id),x=>world.Map.Get(x.LocationId).Name);
   var till=Number(p,"Till","TillSix",100000,0,1000000000);var markup=Number(p,"Markup","MarkSix",1,.1,100,.1);
   ActionButton(p,"Update Personal Shop",()=>{var s=Require(own());s.Till=(long)till.Value;s.Markup=markup.Value;return "Shop updated.";});
   var months=Number(p,"Months of condensation","VeinSix",12,1,1200);
   ActionButton(p,"Instant Condensation",()=>{var n=QiVeins.StonesFor(hero,(int)months.Value);hero.SpiritStones+=n;return n+" stones condensed.";});
   ActionButton(p,"Restore Depleted Veins",()=>{int n=0;foreach(var l in world.Map.Locations.Where(x=>x.Type==LocationType.SpiritVein&&x.QiDensity<2)){l.QiDensity=2;n++;}return n+" veins restored.";});
  }
 }
}


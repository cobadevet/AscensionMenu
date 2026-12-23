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
 public static double SixValue(Character c,string key,double fallback=1){
  if(c?.ModFive is not {Length:>0} rules)return fallback;
  foreach(var s in rules){
   if(s==null||s.Length<=key.Length+3||!s.StartsWith(key,StringComparison.Ordinal))continue;
   var suffix=s.AsSpan(key.Length);
   if(suffix.StartsWith(" = ")&&int.TryParse(suffix[3..],out var n))return Math.Clamp(n,1,10000)/100d;
  }
  return fallback;
 }
 public static bool IgnoreBounty(Character c)=>Has(c,"Never Wanted");
 public static bool NoStorm(World w)=>w.PlayerId!=null&&Has(w.Player,"Disable New Calamities");
 public static bool ImmuneSix(Character c)=>Has(c,"Disaster Protection");
 public static bool KeepArray(World w,AbsoluteFormation f)=>w.PlayerId==f.OwnerId&&Has(w.Player,"Protect Formations");
 public static int ProtectFame(Character c,int n)=>n<c.Fame&&Has(c,"No Reputation Loss")?c.Fame:n;
 public static double ProtectKarma(Character c,double n)=>n<c.Karma&&Has(c,"No Karma Loss")?c.Karma:n;
 public static long PriceSix(long n,World w,NpcShop shop,Item i,Character c)=>Math.Max(1,(long)(n*SixValue(c,"Buy price")));
 public static long SellSix(long n,World w,NpcShop shop,Item i,Character c){
  if(n<=0)return n;
  if(Has(c,"Infinite Merchant Money"))shop.Till=Math.Max(shop.Till,1000000000000L);
  return Math.Max(1,(long)(n*SixValue(c,"Sell price")));
 }
 public static MarketLot LotSix(Character c,MarketLot lot)=>lot with {Price=lot.Price==0||Has(c,"Free Shopping")?0:Math.Max(1,(long)(lot.Price*SixValue(c,"Buy price")))};
 public static MarketLot ShadowSix(Character c,MarketLot lot)=>Has(c,"Free Black Market")?lot with {Price=0}:lot;
 public static string ShopSix(World w,Character c,NpcShop shop,Item i,int count){
  if(!Has(c,"Free Shopping")||shop.LocationId!=c.LocationId||!shop.Wares.Contains(i)||shop.KeeperId==c.Id)return null;
  var copy=Inventory.Take(w,shop.Wares,i,Math.Clamp(count,1,i.Count));if(copy==null)return "Sold out.";
  Inventory.Add(w,c.Inventory,copy);return "Collected "+copy.Name+" for free.";
 }
 public static double Fee106(Character owner)=>Has(owner,"No Auction Fees")?1:0.9;
 public static long NetSix(long n,Character owner)=>Has(owner,"No Auction Fees")?n:Consignments.Net(n);
 public static string TreasureSix(string msg,World w,Character c,Character lost){
  if(!Has(c,"Guaranteed Treasure Drops")||!w.IsPlayer(c)||SharedHeavens.Projected(lost))return msg;
  var i=Inventory.Add(w,c.Inventory,HeavenTreasures.Roll(w.Rng));if(Has(c,"Max Spoils Quality"))i.Quality=1;return msg+"  Found "+i.Name+".";
 }
 public static void SpoilsSix(World w,Character c,Item stack,int count){
  if(!w.IsPlayer(c)||stack==null)return;
  if(Has(c,"Max Spoils Quality"))stack.Quality=1;
  if(stack.Kind==ItemKind.Material&&count>0)stack.Count=(int)Math.Clamp(stack.Count+Math.Round(count*(SixValue(c,"Combat material loot")-1)),1,int.MaxValue);
 }
 public static bool BlockPlague(Character c,AfflictionKind kind)=>kind==AfflictionKind.Plague&&ImmuneSix(c);
 public static int SlotsSix(int n,Character c)=>Has(c,"Unlimited Ascension Companions")?9999:n;
 public static long TotalSix(long n,World w,Character c)=>Has(c,"Free Companion Ascension")?0:n;
 public static double BacklashSix(double n,Character c)=>Has(c,"No Soul Search Backlash")?0:n;
 public static double SeizeSix(double n,World w,Character c)=>Has(c,"Guaranteed Possession")?1:n;
 public static string SoulWard(string why,World w,Character a,Character c)=>Has(c,"Soul Ward")?"This soul is protected.":why;
 public static bool BidSix(bool b,Character r,Character c)=>b||Has(c,"Always Win Bids");
 public static double SecretSix(double n,World w,Character c)=>SecretRealms.Inside(w,c)?SixValue(c,"Secret time",n):n;
 public static double ClockSix(double n,World w,Character c)=>n*SixValue(c,"Formation time");
 public static double QiSix(double n,World w,int id)=>w.PlayerId!=null&&w.Player?.LocationId==id?n*SixValue(w.Player,"Formation Qi"):n;
 public static int ArraySix(int n,Character c)=>Has(c,"Unlimited Formations")?9999:n;
 public static double BoostSix(double n,Character c,DaoPath d)=>Has(c,"Max Dao Authority")?Math.Max(n,1.5):n;
 public static string SeatSix(string why,World w,Character c)=>c.Alive&&Has(c,"Unrestricted Dao Seats")?null:why;
 public static string BlackSix(string why,World w,Character c)=>Has(c,"Unlock Black Market")?null:why;
 public static int CellsSix(int n,Prison p)=>p.ModCells?99999:n;
}



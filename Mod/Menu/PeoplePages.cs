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
  IEnumerable<Character> Folk()=>world.Living.Where(x=>x!=hero&&!x.IsBeast);
  static string Who(Character c)=>c.FullName+"   /   "+c.RealmTitle+"   #"+c.Id;
  static void Recompute(Character c)=>typeof(Bloodlines).GetMethod("Recompute",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,new object[]{c});
  void People(){
   var page=Page("Relationships");Header(page,"PERSONAL TIES");
   var fields=new VBoxContainer();
   void Fill(Character c){
    Empty(fields);if(c==null)return;Bonds104(fields,c);Rival110(fields,c);
    void Tie(bool enemy){
     foreach(var r in new[]{hero.RelationTo(c.Id),c.RelationTo(hero.Id)}){
      r.Flags&=~(RelationFlags.Friend|RelationFlags.Enemy|RelationFlags.Rival);
      r.Flags|=enemy?RelationFlags.Enemy:RelationFlags.Friend;r.Opinion=enemy?-100:100;r.Trust=enemy?0:100;
     }
    }
    var pair=Row(fields);
    ActionButton(pair,"Make Friend",()=>{Tie(false);return c.FullName+" is now a friend.";});
    ActionButton(pair,"Make Enemy",()=>{Tie(true);return c.FullName+" is now an enemy.";});
    ActionButton(pair,"Summon NPC",()=>{if(hero.InnerWorldOf!=null||c.InnerWorldOf!=null)return "Leave the inner world first.";c.LocationId=hero.LocationId;c.InUpperRealm=hero.InUpperRealm;return "Summoned "+c.FullName;});
    string Teach(Character master,Character disciple){
     var ids=new HashSet<int>();Character next=master;
     while(next!=null&&ids.Add(next.Id)){if(next==disciple)return "This would create a cycle.";next=world.Find(next.MasterId);}
     if(disciple.MasterId!=null&&disciple.MasterId!=master.Id)return "The disciple already has a master.";
     SocialSystem.MakeMasterDisciple(world,master,disciple);return master.FullName+" teaches "+disciple.FullName;
    }
    var teach=Row(fields);ActionButton(teach,"Make Master",()=>Teach(c,hero));ActionButton(teach,"Make Disciple",()=>Teach(hero,c));
    ActionButton(fields,"Marry / Make Dao Companion",()=>{
     if(c.SpouseId!=null||hero.IsDaoCompanion(c.Id))return "Already partnered.";
     SocialSystem.Marry(world,hero,c);return hero.IsDaoCompanion(c.Id)?"Bond formed.":"The game's marriage conditions were not met.";
    });
    var causality=Number(fields,"Causality link (0 to clear)","Link",hero.Mediums.FirstOrDefault(x=>x.TargetId==c.Id)?.Strength??0,0,3);
    ActionButton(fields,"Set Causality",()=>{hero.Mediums.RemoveAll(x=>x.TargetId==c.Id);if(causality.Value>0)Causality.Grant(hero,c,(int)causality.Value);return "Causality link updated.";});
    Header(fields,"AGE & GIFTS");
    var age=Number(fields,"Age","FriendAge",c.AgeYears(world.Date),0,2000000);
    var bodies=GameData.Physiques.OrderBy(x=>x.Name).ToList();
    var body=Pick(fields,"Physique",bodies.Select(x=>x.Name),bodies.FindIndex(x=>x.Id==c.PhysiqueId));
    var lines=Bloodlines.Every.OrderBy(x=>x.Name).ToList();
    var blood=Pick(fields,"Bloodline",new[]{"None"}.Concat(lines.Select(x=>x.Name)),lines.FindIndex(x=>x.Species==c.Bloodline)+1);
    var purity=Number(fields,"Purity (%)","NpcPurity",c.BloodlinePurity,0,100);
    ActionButton(fields,"Apply NPC Gifts",()=>{
     c.BirthDate=c.BirthDate.AddYears(c.AgeYears(world.Date)-(int)age.Value);
     var old=c.BornPhysique;var now=bodies[body.Selected];
     if(old.Id!=now.Id){
      foreach(var n in Attr.Names){var prop=typeof(PhysiqueDef).GetProperty(n);c.Attributes.Add(n,(int)prop.GetValue(now)-(int)prop.GetValue(old));}
      c.PhysiqueId=now.Id;
     }
     c.Bloodline=blood.Selected==0?null:lines[blood.Selected-1].Species;c.BloodlinePurity=blood.Selected==0?0:purity.Value;Recompute(c);return "Updated "+c.FullName;
    });
    RootFields(fields,c,"Apply NPC Roots");
    var gift=Search(fields,"Gift","Search your inventory…",hero.Inventory,x=>x.Name+"   #"+x.Id);
    ActionButton(fields,"Give Item Copy",()=>{Inventory.Add(world,c.Inventory,CopyItem(Require(gift())));return "Gift delivered.";});
   }
   Search(page,"Person","Choose a character…",Folk(),Who,Fill);Add(page,fields);
   Header(page,"REVIVAL");
   var dead=Search(page,"Dead","Search deceased NPCs…",world.Characters.Values.Where(x=>!x.Alive&&!x.IsBeast&&!x.Departed&&x.DeathDate!=null&&x.SoulHeldBy==null&&x.InnerWorldOf==null&&x.Id!=hero.Id),Who);
   Note(page,"Experimental. Restores a surviving character record at your location. Lost titles, inheritance and past events stay unchanged.");
   ActionButton(page,"Revive NPC",()=>{
    var c=Require(dead());if(c.Alive)return "Already alive.";
    Heal(c);if(c.Body.IsDead)return "Unable to restore vital parts.";
    c.BonusLifespan+=Math.Max(0,c.AgeYears(world.Date)+world.Date.YearsSince(c.DeathDate.Value)+25-c.Lifespan);
    c.DeathDate=null;c.DeathCause=null;c.LocationId=hero.LocationId;c.InUpperRealm=hero.InUpperRealm;c.Alive=true;
    return "Revived "+c.FullName+". Reopen the menu.";
   });
  }
  IEnumerable<Faction> Houses()=>world.Factions.Values.Where(x=>x.Active&&x.Type==FactionType.Sect);
  void Sects(){
   var page=Page("Sects");Header(page,"SECT AUTHORITY");War110(page);
   var fields=new VBoxContainer();
   void Fill(Faction f){
    Empty(fields);if(f==null)return;
    var rank=EnumField(fields,"Rank",hero.FactionId==f.Id?hero.Rank:FactionRank.InnerDisciple);
    string Join(FactionRank value){
     if(value==FactionRank.None)return "Select a rank.";
     if(hero.FactionId!=f.Id)FactionSystem.Join(world,hero,f,true);
     if(value==FactionRank.Leader){
      var previous=world.Find(f.LeaderId);if(previous!=null&&previous!=hero&&previous.FactionId==f.Id)previous.Rank=FactionRank.Elder;
      f.LeaderId=hero.Id;f.LeaderSince=world.Date.Year;
     }else if(f.LeaderId==hero.Id)return "Leave the leadership before changing rank.";
     hero.Rank=value;return f.Name+"   /   "+Words(value);
    }
    ActionButton(fields,"Join / Set Rank",()=>Join(rank()));
    ActionButton(fields,"Become Sect Leader",()=>Join(FactionRank.Leader));
    ActionButton(fields,"Leave Current Sect",()=>{if(hero.FactionId==null)return "No current sect.";FactionSystem.Leave(world,hero,true);return "Left your faction.";});
    var prestige=Number(fields,"Prestige","Prestige",f.Prestige,0,999999);
    var stones=Number(fields,"Treasury","Treasury",f.SpiritStones,0,999999999999);
    ActionButton(fields,"Apply Sect Resources",()=>{f.Prestige=(int)prestige.Value;f.PeakPrestige=Math.Max(f.PeakPrestige,f.Prestige);f.SpiritStones=(long)stones.Value;return "Treasury and reputation updated.";});
    var mat=Search(fields,"Stock","Search materials…",GameData.Materials,x=>x.Name);
    ActionButton(fields,"Add 100 Materials",()=>{Inventory.Add(world,f.Treasury,Require(mat()).CreateItem(100,1));return "Sect stock increased.";});
    ActionButton(fields,"Learn Sect Techniques",()=>{foreach(var id in f.TechniqueIds)if(world.Techniques.TryGetValue(id,out var t))FactionSystem.Learn(hero,t,false,100);return "Studied the sect library.";});
    var recruit=Search(fields,"Recruit","Search recruits…",Folk().Where(x=>x.Rank!=FactionRank.Leader),Who);
    ActionButton(fields,"Recruit Member",()=>{var npc=Require(recruit());if(npc.FactionId!=f.Id)FactionSystem.Join(world,npc,f,true);return "Recruited "+npc.FullName;});
    Header(fields,"SECT WAR");
    var target=Search(fields,"Rival","Choose another sect…",Houses().Where(x=>x!=f),x=>x.Name);
    ActionButton(fields,"Start Sect War",()=>{var other=Require(target());if(f.AtWarWith.Contains(other.Id))return "Already at war.";return Governance.DeclareWar(world,f,other,"a challenge from the heavens")?"War declared.":"The sect council refused war.";});
    ActionButton(fields,"End Sect War",()=>{var other=Require(target());f.AtWarWith.Remove(other.Id);other.AtWarWith.Remove(f.Id);WarAimRules.Clear(f,other);WarAimRules.Clear(other,f);return "War ended.";});
   }
   Search(page,"Sect","Search sects…",Houses(),x=>x.Name+"   #"+x.Id,Fill);Add(page,fields);
  }
  (Character,Technique) Spawn(BeastKind kind,MajorRealm realm){
   var (beast,attack)=Beasts.Create(world.Rng,world.Date,realm,kind);
   world.Add(beast);world.AddTechnique(attack);FactionSystem.Learn(beast,attack,false,80);
   beast.LocationId=hero.LocationId;beast.InUpperRealm=hero.InUpperRealm;return (beast,attack);
  }
  string Tame(Character beast,Technique natural=null){
   if(beast.OwnerId!=null&&beast.OwnerId!=hero.Id)return "Already bonded to another cultivator.";
   return (string)typeof(Companions).GetMethods(BindingFlags.Static|BindingFlags.NonPublic).First(m=>m.Name=="Tame"&&m.GetParameters().Length==5).Invoke(null,new object[]{world,hero,beast,natural,true});
  }
  void BeastPage(){
   var page=Page("Beasts");Header(page,"BEAST SUMMONING");
   var kind=Search(page,"Kind","Choose a species…",Beasts.Kinds,k=>k.Name);
   var realm=EnumField(page,"Spawn realm",MajorRealm.FoundationBuilding);
   ActionButton(page,"Spawn Beast",()=>Spawn(Require(kind()),realm()).Item1.FullName+" appeared. Reopen menu to edit.");
   ActionButton(page,"Add Beast Companion",()=>{var (b,t)=Spawn(Require(kind()),realm());return Tame(b,t);});
   ActionButton(page,"Spawn Beast Egg",()=>{
    var k=Require(kind());var a=Spawn(k,realm()).Item1;var b=Spawn(k,realm()).Item1;
    a.Sex=Sex.Female;b.Sex=Sex.Male;Give(BeastBreeding.Egg(world,world.Rng,a,b,hero));return "Egg added. Its parents are at your location.";
   });
   Note(page,"Spawning an egg creates two parents. Reopen to refresh the list.");
   Header(page,"BEAST EDITOR");
   var fields=new VBoxContainer();
   void Fill(Character b){
    Empty(fields);if(b==null)return;
    var path=Realm(fields,b,"Pet",out var stage);
    var purity=Number(fields,"Blood purity (%)","PetBlood",b.BloodlinePurity,0,100);
    var stats=Stats(fields,b,"Pet");
    ActionButton(fields,"Apply Beast",()=>{stats();SetRealm(b,path(),(int)stage.Value);b.BloodlinePurity=purity.Value;Recompute(b);return "Beast updated.";});
    ActionButton(fields,"Tame Beast",()=>Tame(b));
    ActionButton(fields,"Max Loyalty",()=>{if(b.OwnerId!=hero.Id)return "Tame this beast first.";b.BeastBond=BeastBond.Loyal;b.RelationTo(hero.Id).Opinion=100;b.RelationTo(hero.Id).Trust=100;return "Loyal bond applied.";});
    ActionButton(fields,"Force Evolution",()=>{
     var evo=BeastBonds.Evolutions.FirstOrDefault(x=>x.From==BeastBonds.GrownForm(b));
     if(evo==null)return "No further evolution for this species.";
     if(b.Realm<evo.Realm)SetRealm(b,evo.Realm,1);
     b.BloodlinePurity=Math.Max(BeastBonds.PurityFor(evo),b.BloodlinePurity);return BeastBonds.Evolve(world,b)??"No change.";
    });
    var gene=EnumField(fields,"Gene",Gene.Might);
    var a=Number(fields,"First allele","AlleleA",1,0,2);var second=Number(fields,"Second allele","AlleleB",1,0,2);
    ActionButton(fields,"Edit Genes",()=>{BeastGenes.Set(b,BeastGenes.Of(b).With(gene(),(int)a.Value,(int)second.Value));return "Updated "+gene();});
   }
   Search(page,"Animal","Search beasts…",world.Living.Where(x=>x.IsBeast&&x!=hero),x=>(x.OwnerId==hero.Id?"Bonded   /   ":"")+x.Species+"   #"+x.Id,Fill);Add(page,fields);
  }
 }
}

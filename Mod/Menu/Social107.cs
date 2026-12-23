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
  void Identity107(Node p){
   var title=InputLine(p,"Personal title",hero.Title??"");title.Name="Title107";
   var names=Epithets.All.Select(x=>x.Name).ToArray();
   var epithet=Pick(p,"Epithet",names.Prepend("Use typed title"),0);
   var diff=EnumField(p,"Difficulty",hero.Difficulty);
   var toxin=Field107(p,"Pill toxicity","Toxin107",hero.PillToxin,0,100,"Replace stored toxin level without changing tolerance.",.1);
   Run107(p,"Apply personal settings","Set title, difficulty and stored toxicity for this character.",()=>{
    hero.Title=epithet.Selected>0?names[epithet.Selected-1]:string.IsNullOrWhiteSpace(title.Text)?null:title.Text.Trim();
    hero.PillToxin=toxin.Value;hero.Difficulty=diff();return "Personal settings saved.";});
   var vow=Pick(p,"Life vow",LifeVows.All.Select(x=>x.Name),0);
   Run107(p,"Toggle life vow","Swear or release this vow in the current life. Starting points are unchanged.",()=>{
    var id=LifeVows.All[vow.Selected].Id;var vows=(hero.LifeVows??[]).ToList();bool add=!vows.Remove(id);
    if(add){vows.Add(id);if(LifeVows.Problem(vows,null) is string reason)return reason;}
    hero.LifeVows=vows.Count>0?vows:null;return add?"Vow sworn.":"Vow released.";});
   var d=Pick(p,"Destiny",Destinies.All.Select(x=>x.Name),0);
   var status=Add(p,Text("","a8dfc3"));status.AutowrapMode=TextServer.AutowrapMode.WordSmart;
   void Draw(){var entry=Destinies.All[d.Selected];status.Text=(hero.Destinies.Contains(entry.Id)?"Active · ":"")+entry.Effect+" · "+entry.Requirement;}
   d.ItemSelected+=_=>Draw();Draw();
   Run107(p,"Grant destiny","Add this destiny to the current life without changing permanent deeds.",()=>{
    var t=Destinies.All[d.Selected];if(!hero.Destinies.Contains(t.Id))hero.Destinies.Add(t.Id);Draw();return t.Name;});
   Run107(p,"Grant eligible destinies","Check the usual destiny requirements for the current life.",()=>{var count=Destinies.Check(world,hero).Count;Draw();return count+" new destinies.";});
   Risk(p,"Remove destiny",()=>{hero.Destinies.Remove(Destinies.All[d.Selected].Id);Draw();return "Removed. Past outcomes remain.";});
   p.GetChild<Button>(-1).TooltipText="Remove this current-life effect. Earned destinies may return on the next check.";
   Run107(p,"Awaken dormant physique","Replace your primary body with your dormant constitution.",()=>{
    if(hero.DormantPhysiqueId is not string key)return "No dormant body.";
    if(hero.AscensionBodies?.Contains(key)==true||hero.AllPaths.Any(x=>GameData.Physique(key).Closes(x.Path)))return "Remove conflicting gifts or paths first.";
    Constitutions.Become(world,hero,key);hero.DormantPhysiqueId=null;Stacks.Recompute(hero);return hero.BornPhysique.Name;});
   Run107(p,"Restore congenital parts","Regrow missing parts, tidy prosthetics and release the linked vow.",()=>{
    if(hero.Body.Missing.Count==0)return "No congenital losses.";
    foreach(var id in hero.Body.Missing)if(hero.Body.Find(id) is {} part){part.Lost=false;part.Integrity=100;}
    hero.Body.Missing.Clear();Prosthetics.Tidy(hero.Body);Prosthetics.Collect(world,hero);hero.LifeVows?.Remove(LifeVow.EternalNugget);return "Body restored.";});
   Run107(p,"Clear afflictions","Remove active ailments. Does not alter pill tolerance.",()=>{hero.Afflictions.Clear();return "Afflictions cleared.";});
  }
  void Bonds107(Node p){
   var details=Add(p,new VBoxContainer());
   void Select(Character other){
    Empty(details);if(other==null)return;
    var a=Field107(details,"Your opinion","OpinionA107",hero.OpinionOf(other.Id),-100,100,"How you feel about this person.");
    var b=Field107(details,"Their opinion","OpinionB107",other.OpinionOf(hero.Id),-100,100,"How this person feels about you.");
    Run107(details,"Set mutual opinions","Save both directions independently.",()=>{
     if(!other.Alive||other==hero)return "Choose a living contact.";hero.RelationTo(other.Id).Opinion=(int)a.Value;other.RelationTo(hero.Id).Opinion=(int)b.Value;return other.FullName+" · opinions updated.";});
    var flag=Pick(details,"Bond",new[]{"Friend","Rival","Lover","Sworn sibling","Enemy"},0);
    RelationFlags[] masks=[RelationFlags.Friend,RelationFlags.Rival,RelationFlags.Lover,RelationFlags.SwornSibling,RelationFlags.Enemy];
    string Change(bool add){
     if(!other.Alive||other==hero)return "Choose a living contact.";
     var f=masks[flag.Selected];var l=hero.RelationTo(other.Id);var r=other.RelationTo(hero.Id);
     if(add&&f==RelationFlags.Lover&&(hero.AgeYears(world.Date)<18||other.AgeYears(world.Date)<18||hero.FatherId==other.Id||hero.MotherId==other.Id||other.FatherId==hero.Id||other.MotherId==hero.Id))return "Choose unrelated adults.";
     if(add){l.Flags|=f;r.Flags|=f;}else{l.Flags&=~f;r.Flags&=~f;}return other.FullName+" · "+flag.Text+(add?" added":" removed");}
    var row=Row(details);Run107(row,"Add bond","Set this bond in both directions without changing family records.",()=>Change(true));
    Run107(row,"Remove bond","Only clear the selected relationship flag on both sides.",()=>Change(false));
   }
   var pick=Search(p,"Social107","Select a contact…",world.Living.Where(x=>x!=hero),x=>x.FullName,Select);
   p.MoveChild(details,-1);Select(pick());
   Run107(p,"Max favorite opinions","Set mutual opinions to 100 for living contacts in your Favorites.",()=>{
    int n=0;foreach(int id in Favorites9)if(world.Find(id) is {Alive:true} x&&x!=hero){hero.RelationTo(id).Opinion=x.RelationTo(hero.Id).Opinion=100;n++;}return n+" favorites updated.";});
   Risk(p,"Clear enemy flags",()=>{
    int n=0;foreach(var (id,r) in hero.Relations.ToArray())if((r.Flags&RelationFlags.Enemy)!=0){r.Flags&=~RelationFlags.Enemy;if(world.Find(id) is {} x)x.RelationTo(hero.Id).Flags&=~RelationFlags.Enemy;n++;}return n+" enemies cleared.";});
   p.GetChild<Button>(-1).TooltipText="Clear hostility flags on existing player contacts. Opinions and bounties are unchanged.";
  }
  void Npc107(Node p){
   Note(p,"Only the controls inside this panel affect the selected person. Player rules stay with you.");
   var box=Add(p,new VBoxContainer());var choices=world.Living.Where(c=>c!=hero).ToArray();if(choices.Length==0)return;
   Character selected=null;
   void Draw(Character target){
    Empty(box);selected=target;if(target==null)return;
    Header(box,"EDITING  /  "+target.FullName+" · "+target.RealmTitle);
    string Safe(Func<string> apply)=>target==selected&&target.Alive&&world.Find(target.Id)==target?apply():"Select a living character again.";
    More104(box,"Identity, stats & gifts",b=>{
     var title=InputLine(b,"Title",target.Title??"");
     var values=Attr.Names.ToDictionary(x=>x,x=>Field107(b,x,"Target107"+x,target.Attributes.Own(x),1,9999,"Base value on the selected NPC, before extra gift bonuses."));
     var purity=Field107(b,"Existing roots (%)","TargetRoot107",100,1,100,"Purity to apply to every existing affinity.");
     Run107(b,"Apply target attributes","Set the title and seven base values on this NPC.",()=>Safe(()=>{
      target.Title=title.Text.Trim();foreach(var k in values)typeof(Attr).GetProperty(k.Key).SetValue(target.Attributes,(int)k.Value.Value);return target.FullName+" updated.";}));
     Run107(b,"Set target roots","Update existing affinities without granting a new root.",()=>Safe(()=>{foreach(var a in target.Root.Affinities)a.Purity=(int)purity.Value;return target.Root.Describe();}));
     if(!target.IsBeast)NpcTools101(b,target);
    });
    More104(box,"Inventory, arts & progress",b=>{
     var item=Search(b,"Give107","Find a catalog entry…",Catalog(),x=>x.Title);
     var qty=Field107(b,"Units","GiveCount107",1,1,99999,"Stackable units. Individual pieces are given one at a time.");
     Run107(b,"Give target item","Add to this person's bag without removing your items.",()=>Safe(()=>{var i=Require(item()).Make(1);if(i.Stackable)i.Count=(int)qty.Value;Inventory.Add(world,target.Inventory,i);return i.Name+" → "+target.FullName;}));
     var art=Search(b,"Teach107","Find a technique…",world.Techniques.Values,x=>x.Name);
     Run107(b,"Teach target","Grant the selected technique at maximum mastery.",()=>Safe(()=>{var t=Require(art());FactionSystem.Learn(target,t,false,100);if(target.Knows(t.Id) is {} known){known.Mastery=100;return t.Name;}return "Cannot learn this art.";}));
     var path=EnumField(b,"Dao",DaoPath.Space);var job=EnumField(b,"Profession",Profession.Forging);
     var n=Field107(b,"Target level","Level107",100,0,100,"Use this level for the selected Dao or trade.");
     Run107(b,"Set target Dao","Set insight for this NPC on one path.",()=>Safe(()=>{target.SetDao(path(),n.Value);return target.FullName+" · "+path();}));
     Run107(b,"Set target profession","Change proficiency for one NPC profession.",()=>Safe(()=>{target.Skill(job()).Level=n.Value;return target.FullName+" · "+job();}));
    });
   }
   var pick=Search(p,"Target107","Find person to edit…",choices,c=>c.FullName,Draw);p.MoveChild(box,-1);Draw(pick());
  }
 }
}
public static partial class Stacks {

}

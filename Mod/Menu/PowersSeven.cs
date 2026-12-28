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

  void Seven(){Lazy9("Custom Dao",ForgeDao7);Lazy9("Advanced Path",Stages7);Lazy9("Art Workshop",Art7);Lazy9("Anatomy",Anatomy7);Lazy9("Other Lives",Forms7);Lazy9("Heaven & Abyss",Sky7);Lazy9("Immortal Sects",Upper7);Lazy9("Sect Empire",Empire7);Lazy9("Martial Arts",Styles7);Lazy9("NPC Studio",Creator7);Lazy9("Simulation",Simulation7);Lazy9("Interface",Menu7);}
  void ForgeDao7(){
   var p=Page("Custom Dao");Header(p,"GREAT COMPLETION    /    FORGED DAO");
   var title=Add(p,new LineEdit{Text=hero.ForgedDao?.Name??"Dao of Eternity",MaxLength=64});
   var domain=EnumField(p,"Domain",hero.DomainDao??DaoPath.Space);
   Note(p,"Forge instantly. Five concepts complete a Dao. Merge another selection to share all of its concepts in the active domain.");
   var checks=new Dictionary<ConceptId,CheckBox>();var grid=new GridContainer{Columns=3};
   foreach(var d in Enum.GetValues<DaoPath>())for(int i=0;i<5;i++){var id=DaoConcepts.IdOf(d,i);checks[id]=Check(grid,Words(id),hero.ForgedDao?.Concepts.Contains(id)==true);}
   var row=Row(p);foreach(var all in new[]{true,false})Add(row,Btn(all?"All Concepts":"Clear Selection",()=>{foreach(var b in checks.Values)b.ButtonPressed=all;}));
   foreach(var merge in new[]{false,true})ActionButton(p,merge?"Merge Concepts":"Forge Custom Dao",()=>{
    var ids=checks.Where(x=>x.Value.ButtonPressed).Select(x=>x.Key).ToList();
    if(merge&&hero.ForgedDao!=null)ids=ids.Union(hero.ForgedDao.Concepts).ToList();
    if(ids.Count==0||title.Text.Trim()=="")return "Choose concepts and a name.";
    hero.ForgedDao=new ForgedDao{Name=title.Text.Trim(),Concepts=ids};hero.DomainDao=domain();return ids.Count+" concepts forged.";});
   ActionButton(p,"Perfect Domain",()=>{hero.DomainDao=domain();PerfectSix(hero,new[]{domain()});return "Domain perfected.";});
   Add(p,grid);
  }
  void Stages7(){
   var p=Page("Advanced Path");Header(p,"HIDDEN STAGE    /    "+hero.ActiveState.Title);
   Switch(p,"Auto Breakthrough","Attempt a ready breakthrough after cultivation below Deity Transformation. Normal trials still apply.");
   Switch(p,"Infinite Immortal Qi","Restore immortal Qi on each monthly tick.");Switch(p,"Clean Cultivation","Clear turbidity, unsettled Qi, refinement seals and stage necks monthly.");
   ActionButton(p,"Unlock Hidden Stage",()=>{var s=hero.ActiveState;s.Stage=s.Info.Stages;s.Hidden=true;s.PressingHidden=false;s.HiddenQi=0;s.Qi=s.QiRequired;return s.Title;});
   ActionButton(p,"Perfect Foundations & Consolidate",()=>{foreach(var x in hero.AllPaths){x.State.Foundation=100;x.State.UnsettledQi=0;x.State.ImmortalQi=1;x.State.Quality[x.State.Realm]=1;}hero.ConsolidateMonths=0;return "All active paths consolidated.";});
   ActionButton(p,"Clear Seals & Base Wounds",()=>{BaseWounds.Mend(world,hero,10000);hero.Deeds.Remove("refine_seal");foreach(var x in hero.AllPaths){x.State.FailedBreakthroughs=0;x.State.StageNeck=0;x.State.StageAsk=null;}return "Cultivation impediments cleared.";});
   var r=Search(p,"Refine7","Find refinement…",Refinements.All,x=>x.Name);
   ActionButton(p,"Instant Refinement",()=>{var x=Require(r());hero.Deeds["refine:"+x.Id]=x.Times;return x.Name+" mastered.";});
   Note(p,"For direct realm editing use Player / Paths. Special story requirements are separate.");
  }
  void Art7(){
   var p=Page("Art Workshop");Header(p,"TECHNIQUES    /    SHARED WORLD RECORD");
   Note(p,"Editing the original affects all holders. Make a personal copy to leave the original intact.");
   var title=Add(p,new LineEdit{MaxLength=70,PlaceholderText="Name"});
   var grade=Number(p,"Grade","Art7Grade",1,1,7);var power=Number(p,"Power","Art7Power",1,0,1000000,.1);
   var cost=Number(p,"Qi cost","Art7Cost",0,0,1000000,.1);var mult=Number(p,"Power multiplier","Art7Mult",1,.01,100,.01);
   var els=Enum.GetValues<Element>();var el=Pick(p,"Element",els.Select(x=>Words(x)),0);
   var kinds=Enum.GetValues<TechniqueTrait>();var trait=Pick(p,"Effect",kinds.Select(x=>Words(x)),0);
   void Fill(Technique t){if(t==null)return;title.Text=t.Name;grade.Value=t.Grade;power.Value=t.Power;cost.Value=t.QiCost;el.Selected=Array.IndexOf(els,t.Element);trait.Selected=Array.IndexOf(kinds,t.Trait);}
   var pick=Search(p,"Art7","Search world arts…",world.Techniques.Values,x=>x.Name+"   /   "+Words(x.Kind)+" #"+x.Id,Fill);
   Art110(p,pick);var weave108=Fold102(p,"Method Dao");
   var dao108=EnumField(weave108,"Add Dao",DaoPath.Metal);
   Risk(weave108,"Add Dao to Selected Method",()=>{var t=Require(pick());var d=dao108();return MethodDaos.CannotAdd(world,hero,t,d)??MethodDaos.Add(world,hero,t,d);});
   var clean=Check(p,"Remove forbidden cost and comprehension requirement",false);
   string Edit(Technique t){t.Name=title.Text.Trim().Length==0?t.Name:title.Text.Trim();t.Power=power.Value*mult.Value;t.QiCost=cost.Value;t.Element=els[el.Selected];t.Grade=(int)grade.Value;t.Trait=kinds[trait.Selected];t.Quality=1;if(clean.ButtonPressed){t.Forbidden=default;t.ComprehensionRequired=0;t.Heresy=false;}return t.Name+" updated.";}
   Risk(p,"Edit Original Art",()=>Edit(Require(pick())));
   ActionButton(p,"Create Refined Copy",()=>{var t=Require(pick()).Clone();t.Id=0;t.CreatorId=hero.Id;Edit(t);world.AddTechnique(t);FactionSystem.Learn(hero,t,false,100);return t.Name+" learned.";});
   Header(p,"CULTIVATION METHODS");var form=EnumField(p,"Method path",CultivationPath.Qi);
   var speed=Number(p,"Cultivation multiplier","Method7",3,.1,100,.1);
   var traits=new Dictionary<MethodTraitKind,CheckBox>();var list=new GridContainer{Columns=2};
   foreach(var d in MethodTraits.All){var b=Check(list,d.Name,false);b.TooltipText=d.Effect;traits[d.Kind]=b;}
   Add(p,Btn("All Method Traits",()=>{foreach(var b in traits.Values)b.ButtonPressed=true;}));
   ActionButton(p,"Create Custom Method",()=>{
    var path=form();if(path is not (CultivationPath.Qi or CultivationPath.Body or CultivationPath.Soul))return "Choose Qi, Body or Soul.";
    var t=TechniqueForge.RandomMethod(world,world.Rng,path,els[el.Selected],(int)grade.Value,hero.Id);
    t.Name=title.Text.Trim().Length>0?title.Text.Trim():"Heavenly Scripture";t.CultivationMultiplier=speed.Value;t.Quality=1;t.ComprehensionRequired=0;
    t.MethodTraits=traits.Where(x=>x.Value.ButtonPressed).Select(x=>new MethodTrait{Kind=x.Key,Roll=1}).ToList();
    FactionSystem.Learn(hero,t,false,100);if(hero.StateOf(path)!=null){hero.SetMethodOn(path,t.Id);MethodTraits.Refresh(world,hero);}return t.Name+" created with "+t.MethodTraits.Count+" traits.";});
   Add(p,list);
  }
  void Anatomy7(){
   var p=Page("Anatomy");Header(p,"BODY    /    ORGANS & BONES");
   var bones=Check(p,"Unbreakable bones",hero.Body.ModBones);var organs=Check(p,"Indestructible organs",hero.Body.ModOrgans);
   var integrity=Number(p,"Integrity (%)","Part7",100,1,100);
   var pick=Search(p,"Organ7","Select a body part…",hero.Body.Parts,x=>x.Def.Name+"   /   "+Words(x.Def.Kind),x=>{if(x!=null)integrity.Value=x.Integrity;});
   ActionButton(p,"Apply Body Changes",()=>{var x=Require(pick());hero.Body.ModBones=bones.ButtonPressed;hero.Body.ModOrgans=organs.ButtonPressed;if(!x.Lost)x.Integrity=integrity.Value;return "Protection updated. Regenerate lost parts separately.";});
   ActionButton(p,"Regenerate Body",()=>{hero.Body.Regrow(100000);hero.Body.Heal(10000);return "Body restored.";});
   Header(p,"TREASURE GRAFT");var part=EnumField(p,"Graft slot",default(TreasurePart));var element=EnumField(p,"Affinity",Element.Fire);
   var grade=Number(p,"Grade","Graft7",7,1,7);
   ActionButton(p,"Graft Perfect Treasure",()=>{var recipe=BodyTreasures.WildRecipe(part(),(int)grade.Value,element());if(recipe==null)return "No compatible recipe.";var i=BodyTreasures.Build(hero,part(),recipe,1);i.Id=world.NextItemId++;hero.Grafts.RemoveAll(t=>BodyTreasures.PartOf(t)==part());hero.Grafts.Add(i);return i.Name+" fitted.";});
   var bp=EnumField(p,"Shifted part",default(BloodPart));Switch(p,"Permanent Beast Form","Requires a beast bloodline. Applies in combat.");Switch(p,"Custom Beast Part","Use the selected part for shifting effects.");
   ActionButton(p,"Set Beast Part",()=>{hero.Deeds["menu_part"]=(int)bp();return BeastShifting.PartGift(bp());});
  }
 }
}

using Godot;
using Cultivation.Sim;
using Cultivation.Sim.Characters;
using Cultivation.Sim.Cultivation;
using Cultivation.Sim.Items;
using Cultivation.Sim.Professions;
namespace AscensionMenu;
public sealed partial class Editor {
 sealed partial class Manager {
  void Materials106(Node page){
   More104(page,"Custom Material Maker",p=>{
    var kinds=Enum.GetValues<MaterialKind>();
    var type=Pick(p,"Type",kinds.Select(k=>Words(k)),Array.IndexOf(kinds,MaterialKind.Ore));
    type.Name="MaterialType109";
    MaterialKind kind()=>kinds[type.Selected];
    string[] families=["Default","Flower","Ginseng","Grass","Heart","Kelp","Lily","Lingzhi","Lotus","Moss","Mushroom","Orchid","Peach","Pod","Root","Seed","Vine"];
    var family=Pick(p,"Herb Family",families,0);
    family.Name="Family109";
    family.TooltipText="Adds the herb family to the material name. Seed is a herb name, not a plantable seed. Aspects and grade are unchanged.";
    var familyRow=(Control)family.GetParent();
    familyRow.Visible=false;
    type.ItemSelected+=_=>familyRow.Visible=kind()==MaterialKind.Herb;
    var element=EnumField(p,"Element",Element.Metal);
    var grade=Pick(p,"Grade",Enumerable.Range(1,Item.TopGrade).Select(Item.GradeName),0);
    grade.Name="Grade106";
    var count=Number(p,"Amount","Count106",1,1,999999);
    var quality=Number(p,"Quality (%)","Quality106",100,0,100);
    var name=InputLine(p,"Custom name","");name.Name="Name106";name.PlaceholderText="Leave blank for automatic naming";
    Note(p,"Set any combination of aspects. Zero omits an aspect. Each distinct design is stored in this world.");
    var values=Enum.GetValues<Aspect>().ToDictionary(a=>a,a=>Number(p,Words(a),"Aspect106"+a,0,0,Processing.MostAspect));
    var preview=Add(p,Text("","94c9ba"));preview.AutowrapMode=TextServer.AutowrapMode.WordSmart;
    MaterialDef Draft(){
     var aspects=values.Where(x=>x.Value.Value>0).ToDictionary(x=>x.Key,x=>(int)x.Value.Value);
     var title=name.Text.Trim();
     var suffix=kind()==MaterialKind.Herb&&family.Selected>0?families[family.Selected]:null;
     if(title.Length==0)title=$"{element()} {aspects.OrderByDescending(k=>k.Value).FirstOrDefault().Key} {suffix??kind().ToString()}";
     else if(suffix!=null&&!title.Equals(suffix,StringComparison.OrdinalIgnoreCase)&&!title.EndsWith(" "+suffix,StringComparison.OrdinalIgnoreCase))title+=" "+suffix;
     return new MaterialDef{Name=title,Grade=grade.Selected+1,Kind=kind(),Element=element(),Aspects=aspects};
    }
    void Draw(){var m=Draft();preview.Text=m.Aspects.Count==0?"Choose at least one aspect.":m.GradedName+"   •   "+m.AspectSummary;}
    foreach(var f in values.Values)f.ValueChanged+=_=>Draw();
    foreach(var o in p.FindChildren("*","OptionButton",true,false).OfType<OptionButton>())o.ItemSelected+=_=>Draw();
    name.TextChanged+=_=>Draw();Draw();
    ActionButton(p,"Create Material",()=>{
     var m=Draft();
     if(m.Aspects.Count==0)return "Choose at least one aspect.";
     if(m.Name.Any(char.IsControl)||m.Name.IndexOfAny(['[',']'])>=0)return "Use a plain text name without brackets.";
     // The game resolves fixed strains through its own save/load registry.
     var data=System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(new{m.Name,m.Grade,m.Kind,m.Element,m.Aspects});
     m.Id="hybrid~#"+Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(data),0,8).ToLowerInvariant();
     if(world.FixedStrains.TryAdd(m.Id,m))Processing.AdoptFixed(new Dictionary<string,MaterialDef>{{m.Id,m}});
     var item=GameData.Material(m.Id).CreateItem((int)count.Value,quality.Value/100);
     Give(item);return $"Added {count.Value:0} × {item.Name}.";
    });
   });
  }
  void Martial106(Node page){
   More104(page,"Martial Arts & Joining",p=>{
    int Tier(CultivationPath path)=>MortalPaths.TierOf(hero,path);
    var status=Add(p,Text("","94c9ba"));status.AutowrapMode=TextServer.AutowrapMode.WordSmart;
    void Draw(){
     int m=Tier(CultivationPath.Martial),s=Tier(CultivationPath.Shaman);
     status.Text=$"Martial {m}/12   •   Shaman {s}/12   •   Drill cap {WayDeeds.Cap(m)}   •   Road {Words(world.RootlessRoad)}\n"+(Joining.CannotJoin(world,hero)??"Ready for the Joining of Flesh and Spirit.");
    }
    Draw();
    var path=Pick(p,"Mortal way",new[]{"Martial","Shaman"},0);path.Name="Way106";
    CultivationPath Way()=>path.Selected==0?CultivationPath.Martial:CultivationPath.Shaman;
    var tier=Number(p,"Tier","Tier106",Math.Max(1,Tier(Way())),1,12);
    path.ItemSelected+=_=>tier.Value=Math.Max(1,Tier(Way()));
    ActionButton(p,"Apply Mortal Tier",()=>{
     if(hero.Joining!=null)return "Finish the active rite first.";
     if(MortalPaths.Forsworn(hero,Way()))return "Resolve your vow first.";
     MortalPaths.Begin(hero,Way());var state=MortalPaths.StateOf(hero,Way());
     if(state==null)return "This path is unavailable.";
     state.Stage=(int)tier.Value;Draw();return $"{Way()} tier set to {state.Stage}.";
    });
    ActionButton(p,"Complete Current Deed",()=>{
     if(!WayDeeds.Asked(Tier(Way())))return "No deed required at this tier.";
     if(Way()==CultivationPath.Martial)WayDeeds.CauseCarried(world,hero);else WayDeeds.SpiritBound(world,hero);
     return WayDeeds.Lacks(world,hero,Way())??"Deed fulfilled. Other advancement requirements still apply.";
    });
    More104(p,"Drills & rival",b=>{
     Note(b,WayDeeds.RivalLine(world,hero)??"No current rival.");
     var focus=EnumField(b,"Focus",hero.Drills?.Focus??MartialDrill.Even);
     var fields=WayDeeds.Drills.ToDictionary(d=>d,d=>Number(b,WayDeeds.Name(d),"Drill106"+d,WayDeeds.Measure(hero,d),0,120));
     string Train(bool max){
      double cap=WayDeeds.Cap(Tier(CultivationPath.Martial));if(cap==0)return "Choose a martial tier first.";
      var drills=WayDeeds.Own(hero);drills.Focus=focus();
      foreach(var (d,f) in fields){f.Value=max?cap:Math.Min(cap,f.Value);drills.Set(d,f.Value);}
      return "Drills updated within the current tier cap.";
     }
     var row=Row(b);ActionButton(row,"Apply Drills",()=>Train(false));ActionButton(row,"Max Drills",()=>Train(true));
     ActionButton(b,"Reset Practice Limit",()=>{if(hero.Drills!=null)hero.Drills.Played=0;return "Manual practice count cleared.";});
    });
    More104(p,"Joining & manifestation",b=>{
     var road=EnumField(b,"World road",world.RootlessRoad);
     Note(b,"Player Only opens the rite for you. Open also allows eligible NPCs to join.");
     ActionButton(b,"Apply World Road",()=>{world.RootlessRoad=road();Draw();return Joining.Name(world.RootlessRoad);});
     ActionButton(b,"Clear Joining Cooldown",()=>{hero.Deeds.Remove(Joining.FailedKey);Draw();return "Joining cooldown cleared.";});
     ActionButton(b,"Clear Rite Failures",()=>{if(hero.Joining==null)return "No active rite.";hero.Joining.Failed=0;return "Current rite failures cleared.";});
     var offers=Manifestations.All.ToArray();
     var pick=Pick(b,"Manifestation",offers.Select(d=>d.Name),0);
     Note(b,"Requires tier 12. Taking a manifestation grants its art and is permanent.");
     ActionButton(b,"Take Manifestation",()=>Manifestations.Take(world,hero,offers[pick.Selected]));
    });
   });
  }
 }
}

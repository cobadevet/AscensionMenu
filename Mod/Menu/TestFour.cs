using System.Reflection;
using Cultivation.Sim.Minigames;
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
 static void TestFour(Control game,Control menu,World world,Character c){
  void Assert(bool yes,string name){GD.Print(yes?"PASS ":"FAIL ",name);}
  T Find<T>(string id) where T:Control=>(T)menu.FindChild(id,true,false);
  var buttons=menu.FindChildren("*","Button",true,false).OfType<Button>().ToList();
  var tabs=menu.FindChildren("*","TabContainer",true,false).OfType<TabContainer>().First();
  void Press(string key){
   var button=menu.FindChildren("*","Button",true,false).OfType<Button>().FirstOrDefault(b=>b is not OptionButton&&GodotObject.IsInstanceValid(b)&&!b.HasMeta("recent10")&&b.Text.Trim(' ','›')==key);
   if(button==null){GD.PrintErr("FAIL missing ",key);return;}
   button.EmitSignal(BaseButton.SignalName.Pressed);
  }
  void Tick(string text,bool value=true)=>menu.FindChildren("*","CheckBox",true,false).OfType<CheckBox>().First(x=>x.Text.StartsWith(text)).ButtonPressed=value;
  void Set(string id,double value)=>Find<SpinBox>(id).Value=value;
  void Group(string group,string section){
   Press(group);Press(section);Assert(tabs.GetTabTitle(tabs.CurrentTab)==section,"page "+section);
  }
  var mode8=buttons.FirstOrDefault(b=>b.Text=="All Tools");
  if(mode8!=null){Press("All Tools");Assert(mode8.Text=="Essentials","expanded tools");Press("Essentials");Assert(mode8.Text=="All Tools","essentials");Press("All Tools");}
  var filter=menu.FindChildren("*","LineEdit",true,false).OfType<LineEdit>().First(x=>x.PlaceholderText.StartsWith("Search tools"));
  filter.Text="One Hit Kill";filter.EmitSignal(LineEdit.SignalName.TextChanged,filter.Text);Assert(tabs.GetTabTitle(tabs.CurrentTab)=="Combat","power search");
  Group("Player","Identity");Set("Karma",132);Set("Fame",354);Set("Infamy",56);Press("Apply Identity");
  Assert(c.Karma==132&&c.Fame==354&&c.Infamy==56,"identity and reputation");
  c.Turbidity=38;Press("Full Restoration");Assert(c.Turbidity==0&&c.DaoHeart==100,"restoration");
  Group("Player","Spirit Roots");Set("AffFire",73);Press("Apply Roots");
  Assert(c.Root.Affinities.Any(x=>x.Element==Element.Fire&&x.Purity==73),"root editing");
  Press("Dao");Press("Max All Daos");Assert(Enum.GetValues<DaoPath>().All(x=>c.DaoLevel(x)>=99),"maximum Dao levels");
  Set("Concept0",87);Press("Apply Concepts");Assert(c.ConceptsOf(DaoPath.Metal).Levels[0]==87,"concept editing");
  Tick(DaoFusion.All[0].Name+"   /");Press("Apply Fusions");Assert(c.Fusions.Contains(DaoFusion.All[0].Id),"fusion");
  Press("Golden Core");Set("CoreQuality",88);Press("Apply Golden Core");Assert(c.CoreQuality==0.88,"core");Press("Perfect Core Quality");Assert(c.CoreQuality==1,"perfect core");
  Press("Paths");Tick("No stage");Tick("Guaranteed tribulation");Press("Apply Breakthrough Rules");
  foreach(var path in new[]{"Qi","Body","Soul"})Press("Apply & Focus "+path);
  Assert(c.AllPaths.Count()>=3,"three cultivation paths");
  Assert(CultivationSystem.TribulationChance(c,Realms.Get(MajorRealm.NascentSoul))==1&&CultivationSystem.BreakthroughChance(world,c)==1,"breakthrough rules");
  Press("Combat");Set("Damage",3);Set("Defense",2);Set("Speed",4);
  var a=new Combatant{C=c,MaxQi=100,MaxSense=110,Sense=1,SoulCooldown=3,NatalCooldown=4};
  var opponent=CharacterFactory.RollCultivator(world.Rng,world.Date,MajorRealm.QiCondensation);world.Add(opponent);opponent.LocationId=c.LocationId;
  var b=new Combatant{C=opponent,MaxQi=100};
  double speed=CombatSystem.Speed(world,a),def=CombatSystem.DefensePower(world,a);
  Tick("No Soul");Tick("Always Dodge");Tick("Infinite combat");Tick("Always Critical");Press("Apply Combat Rules");
  Assert(Math.Abs(CombatSystem.Speed(world,a)-4*speed)<0.001&&Math.Abs(CombatSystem.DefensePower(world,a)-2*def)<0.001,"combat speed and defense");
  Assert(CombatSystem.HitChance(world,b,a,null)==0&&a.SoulCooldown==0&&a.NatalCooldown==0&&a.Sense==110,"dodge resources and cooldowns");
  Assert(Stacks.Harm(1,world,a,b)==6,"critical damage factor");
  Tick("One Hit");Tick("Instant Win");Press("Apply Combat Rules");
  var duel=new CombatSession(world,c,opponent,spar:true);
  Assert(CombatSystem.Damage(world,world.Rng,duel.A,duel.B,null)==100000000,"one hit");
  duel.PlayRound();Assert(duel.Over&&duel.WinnerSide==duel.A.Side,"instant win");duel.Unmark();
  Group("Inventory","Equipment");
  var count=c.Inventory.Count;Press("Create Equipment");Assert(c.Inventory.Count==count+1&&c.Inventory.Last().Kind==ItemKind.Weapon,"custom equipment");
  Press("Crafting");Press("Learn All World Designs");Press("Unlock Material Recipes");
  Assert(world.Designs.Keys.All(c.KnownDesigns.Contains)&&c.KnownRecipes.Count>0,"designs and recipes");
  long next=world.NextItemId;Press("Free Craft   /   Guaranteed Success");Assert(world.NextItemId>next,"free craft");
  next=world.NextItemId;Press("Spawn Heavenly Treasure");Assert(world.NextItemId>next,"heavenly treasure");
  next=world.NextItemId;Press("Spawn Primordial Material");Assert(world.NextItemId>next,"primordial material");
  Press("Technique Forge");var arts=world.Techniques.Count;int artId=world.NextTechniqueId;Set("ForgePower",432);Set("ForgeCost",0);Press("Create Technique");
  var t=world.Techniques[artId];GD.Print("Forge ",t.Id," power ",t.Power," cost ",t.QiCost," known ",c.Knows(t.Id)!=null," manual ",c.Inventory.Any(i=>i.TechniqueId==t.Id));Assert(world.Techniques.Count==arts+1&&t.Power==432&&t.QiCost==0&&c.Knows(t.Id)!=null&&c.Inventory.Any(i=>i.TechniqueId==t.Id),"forge with manual");
  Group("World","Teleport");var id=c.LocationId;Press("Teleport to Location");Assert(c.LocationId!=id,"location teleport");Press("Return to Previous Location");Assert(c.LocationId==id,"return teleport");
  Press("Unlock Known Gates");Assert(world.Map.Locations.Where(x=>x.WorldGate).All(x=>c.KnownGates.Contains(x.Id)),"gate reveal");
  Press("Reveal Map");Assert(world.Inheritances.All(x=>c.DiscoveredInheritances.Contains(x.Id)),"map reveal");
  Group("People","Relationships");Press("Make Friend");Press("Summon NPC");Set("Link",3);Press("Set Causality");Assert(c.Mediums.Any(x=>x.Strength==3),"causality");
  Press("Sects");Press("Become Sect Leader");Assert(world.FactionOf(c)?.LeaderId==c.Id,"sect leadership");
  Set("Treasury",345678);Press("Apply Sect Resources");Assert(world.FactionOf(c)?.SpiritStones==345678,"sect treasury");
  Press("Learn Sect Techniques");Press("Add 100 Materials");
  Press("Beasts");var total=world.Characters.Count;Press("Spawn Beast");Assert(world.Characters.Count==total+1,"spawn beast");
  var pets=c.CompanionIds.Count;Press("Add Beast Companion");Assert(c.CompanionIds.Count>pets,"beast companion");
  Press("Spawn Beast Egg");Assert(c.Inventory.Any(x=>x.Egg!=null),"beast egg");
  Group("World","Inner World");Press("Create / Rename Inner World");Press("Max World Development");Assert(c.InnerWorld?.Lands.Count>0&&c.InnerWorld.Growth>=9000,"world creation and growth");
  buttons=menu.FindChildren("*","Button",true,false).OfType<Button>().ToList();
  Set("Population",1234);Press("Apply Land");Press("Add World Law");Press("Add Resources");
  Assert(c.InnerWorld.Lands[0].People==1234&&c.InnerWorld.Daos.Count>0&&c.InnerWorld.Stores.Count>0,"land law and resource edits");
  Press("Enter Inner World");Assert(InnerWorld.Inside(world,c),"enter inner world");Press("Leave Inner World");Assert(!InnerWorld.Inside(world,c),"leave inner world");
  Press("Events");Tick("Freeze NPC");Tick("Pause random");Press("Apply World Rules");
  var start=opponent.BirthDate;Stacks.Calendar(world,world.Date.AddMonths(1));Assert(start.AddMonths(1)==opponent.BirthDate&&Stacks.Quiet(c),"world freeze");opponent.BirthDate=start;
  total=world.Characters.Count;Press("Spawn Ancient Cultivator");Press("Spawn World Boss");Assert(world.Characters.Count==total+2,"spawn world encounters");
  var saved=SaveSystem.Deserialize(SaveSystem.Serialize(world));
  Assert(saved.Player.ModNoLimit&&saved.Player.ModSurvive&&saved.Player.ModCrit&&saved.Player.ModDamage==3&&saved.Player.InnerWorld?.Lands[0].People==1234&&saved.Player.AllPaths.Count()>=3,"v0.4 world round trip");
  Group("System","Settings");Group("Favorites","Character");Group("Player","Combat");
  var which=OS.GetCmdlineUserArgs().FirstOrDefault(x=>x.StartsWith("--case="))?.Split('=')[1];
  if(which!=null){
   Press("World");
   if(which=="update107"||which=="ui107"){
    void Open107(string area,string page,string label){
     Group(area,page);
     var head=tabs.GetTabControl(tabs.CurrentTab).FindChildren("*","CheckBox",true,false).OfType<CheckBox>().FirstOrDefault(b=>b.Text==label);
     Assert(head!=null,"107 open "+label);if(head==null)return;
     head.ButtonPressed=true;
     foreach(var note in head.GetParent().FindChildren("*","Label",true,false).OfType<Label>().Where(l=>l.Text.StartsWith("Unavailable here ·")))GD.PrintErr("FAIL ",note.Text);
    }
    void Use107(string action){
     var btn=tabs.GetTabControl(tabs.CurrentTab).FindChildren("*","Button",true,false).OfType<Button>().FirstOrDefault(b=>b.Text==action);
     if(btn==null){GD.PrintErr("FAIL 107 missing "+action);return;}
     btn.EmitSignal(BaseButton.SignalName.Pressed);
    }
    Open107("Inventory","Bulk Inventory","Bulk Material Spawner");
    if(which=="ui107"){
     var screenSize=game.GetViewportRect().Size;var rect=tabs.GetGlobalRect();
     Assert(rect.Position.X>=0&&rect.Position.Y>=0&&rect.End.X<=screenSize.X+1&&rect.End.Y<=screenSize.Y+1,"107 viewport "+screenSize+" "+rect);
     Use107("Preview materials");GD.Print("PASS 107 layout complete");return;
    }
    var timer107=System.Diagnostics.Stopwatch.StartNew();
    var mat107=GameData.Materials.First(m=>!m.Id.Contains('~'));
    Find<OptionButton>("BulkGrade107").Selected=mat107.Grade;Set("Units107",31);
    long Count107()=>c.Inventory.Where(i=>i.MaterialId==mat107.Id).Sum(i=>(long)i.Count);
    var before107=Count107();Use107("Preview materials");Use107("Add filtered materials");
    Assert(Count107()==before107+31,"107 bulk add");
    Set("Units107",77);Use107("Refill filtered supplies");Assert(Count107()>=77,"107 refill");
    Find<LineEdit>("SupplyName107").Text=mat107.Name;Use107("Maintain filtered supplies");
    c.Inventory.RemoveAll(i=>i.MaterialId==mat107.Id);Use107("Refill tracked supplies");Assert(Count107()==77,"107 recreated missing material");Use107("Clear supply rules");
    Open107("Inventory","Equipment","Advanced Forge");
    var piece=Find<OptionButton>("Piece107");
    for(int i=0;i<9;i++){
     piece.Selected=i;piece.EmitSignal(OptionButton.SignalName.ItemSelected,(long)i);
     int before=c.Inventory.Sum(x=>x.Count);Use107("Forge piece");
     Assert(c.Inventory.Sum(x=>x.Count)>before,"107 forge "+piece.Text);
    }
    Open107("Player","Identity","Titles, vows & destinies");Find<LineEdit>("Title107").Text="Aurora";Set("Toxin107",12);Use107("Apply personal settings");Use107("Grant destiny");
    Assert(c.Title=="Aurora"&&c.PillToxin==12&&c.Destinies.Contains(Destinies.All[0].Id),"107 destiny and title");
    Open107("Player","Cultivation","Enlightenment & Three Bodies");Use107("Grant enlightenment");Assert(Enlightenment.Holds(c),"107 inspired");
    Tick("Three Bodies & advanced roads");Use107("Fill active paths");Assert(c.ActiveState.Qi>0,"107 fill paths");
    Open107("Powers","Golden Core","Dharma Image");Use107("Max eligible image");
    Open107("Powers","Dao","Insight rules");Tick("Instant Dao insight");c.SetDao(DaoPath.Fire,0);c.AddDao(DaoPath.Fire,1);
    Assert(c.DaoLevel(DaoPath.Fire)>=99,"107 instant insight");
    Open107("Inventory","Skills","Arts & profession rules");Tick("Stay Saint");Tick("Instant art learning");Tick("Safe copying");Tick("Sure art creation");
    var art107=world.Techniques.Values.First();Assert(ArtStudy.LearnMonths(c,art107)<=1&&Mimicry.StrainChance(c,art107)==0,"107 arts");
    Stacks.Month9(world,world.Date.AddMonths(1));Assert(Enum.GetValues<Profession>().All(x=>c.Skill(x).Level==100),"107 Saint");
    Open107("People","NPCs","Character target");Tick("Identity, stats & gifts");Tick("Inventory, arts & progress");
    Open107("People","Relationships","Advanced bonds");Use107("Set mutual opinions");
    Open107("People","Sects","Standing & exchanges");
    Open107("World","Inner World","Land development");Use107("Apply to all lands");
    Assert(c.InnerWorld.Devotion==100&&c.InnerWorld.Lands.All(x=>x.Vein&&x.Ward==InnerWorld.MaxWard),"107 lands");
    Tick("Prevent land disasters");InnerWorld.TendYear(world,c);
    Open107("World","Events","Rare events");Find<OptionButton>("Odds107").Selected=5;Use107("Set odds");
    Assert(Stacks.Odds107(c,"remnant_soul")==25,"107 event odds");Use107("Reset odds");
    c.ModQuiet=false;EventCatalog.MaybeTrigger(world,c,false,Activity.Busy);
    Open107("Player","Combat","Advanced combat rules");Tick("Never miss");Tick("Full robbery loot");Tick("Prevent enemy escape");Tick("Battle epiphany");
    var match=new CombatSession(world,c,opponent,spar:false);
    var foe107=match.Fighters.First(f=>f.C==opponent);var player107=match.Fighters.First(f=>f.C==c);
    BattleEpiphany.RoundEnd(world,match,player107);Assert(player107.EpiphanyDone,"107 battle epiphany");
    foe107.Fled=true;Stacks.BlockFlight107(match);Assert(!foe107.Fled,"107 prevent escape");
    Open107("More","Minigames","Result mode");Find<OptionButton>("Result107").Selected=2;Use107("Apply result mode");Assert(Stacks.Has(c,"Perfect results"),"107 manual perfect");
    Open107("System","Interface","Compatibility report");
    Open107("Player","Bloodlines","Custom Bloodline Creator");Find<LineEdit>("Line107Name").Text="Celestial Dust";Set("Line107Luck",33);Use107("Save draft");Use107("Clear draft");Use107("Load draft");
    Assert(Find<SpinBox>("Line107Luck").Value==33,"107 template");
    Use107("Found & equip bloodline");Assert(c.FoundedLine?.Name=="Celestial Dust"&&c.Bloodline=="Celestial Dust","107 founder");
    Open107("Player","Physiques","Custom Physique Creator");
    Find<LineEdit>("Body107Name").Text="Celestial Body";Set("Body107Luck",23);Use107("Forge & equip physique");
    Assert(c.BornPhysique.Name=="Celestial Body"&&c.BornPhysique.Luck==23,"107 forged body");
    var drill107=new DrillGame(world.Rng,MartialDrill.Body);
    Stacks.Register107(drill107,c);drill107.Settle(.2,"test");Assert(drill107.Score==1&&drill107.Succeeded,"107 perfect manual drill");
    var beforeAction=Stacks.Has(c,"Never miss");Run9(game,c,17);Run9(game,c,17);Assert(Stacks.Has(c,"Never miss")==beforeAction,"107 quick toggle pair");
    var rolls=new List<(string,double)>{("cave",1),("map_fragment",1)};
    var tags107=c.ModFive;c.ModFive=["Event107|cave|1000"];
    Assert(Stacks.Roll107(world.Rng,0,rolls,c)&&rolls.Count==1&&rolls[0].Item1=="cave","107 forced eligible event");c.ModFive=tags107;
    Stacks.Rate107(c,"Contribution gain",2);int previous107=c.Contribution;c.Contribution+=10;Assert(c.Contribution==previous107+20,"107 contribution");
    var re107=SaveSystem.Deserialize(SaveSystem.Serialize(world));
    Assert(re107.Player.Contribution==c.Contribution,"107 contribution retained");
    Assert(re107.Player.BornPhysique.Name=="Celestial Body"&&re107.Player.FoundedLine?.Attributes["Luck"]==33,"107 saved custom gifts");
    Assert(re107.Player.AscensionLines?.Length==c.AscensionLines?.Length&&re107.Player.AscensionBodies?.Length==c.AscensionBodies?.Length,"107 saved extra gifts");
    GD.Print("PASS 107 complete ",timer107.ElapsedMilliseconds);
    var sw107=System.Diagnostics.Stopwatch.StartNew();long alloc107=GC.GetAllocatedBytesForCurrentThread();
    for(int z=0;z<1000;z++)Stacks.Supply107(world,c);
    GD.Print("PERF107 1000 inactive supply passes ",sw107.Elapsed.TotalMilliseconds," ms ",GC.GetAllocatedBytesForCurrentThread()-alloc107," bytes");
    return;
   }
   if(which=="new106"){
    Group("Player","Cultivation");Tick("Martial Arts & Joining");
    Set("Tier106",4);Press("Apply Mortal Tier");Press("Complete Current Deed");
    Assert(MortalPaths.TierOf(c,CultivationPath.Martial)==4&&WayDeeds.Done(world,c,CultivationPath.Martial),"106 martial deed");
    Set("Tier106",12);Press("Apply Mortal Tier");Tick("Drills & rival");Press("Max Drills");
    Assert(WayDeeds.Drills.All(d=>c.Drills?.Of(d)==120),"106 tier cap");
    Set("Drill106Body",42);Press("Apply Drills");c.Drills.Played=4;Press("Reset Practice Limit");
    Assert(c.Drills.Body==42&&c.Drills.Played==0,"106 manual drills");
    Find<OptionButton>("Way106").Selected=1;Set("Tier106",9);Press("Apply Mortal Tier");
    Assert(MortalPaths.TierOf(c,CultivationPath.Shaman)==9,"106 shaman");
    Tick("Joining & manifestation");c.Deeds[Joining.FailedKey]=world.Date.Year;Press("Clear Joining Cooldown");
    c.Joining=new JoiningRite{Failed=1};Press("Clear Rite Failures");
    Assert(!c.Deeds.ContainsKey(Joining.FailedKey)&&c.Joining.Failed==0,"106 rite reset");c.Joining=null;
    Press("Take Manifestation");Assert(c.Manifest!=null&&c.Knows(c.Manifest.ArtId)!=null,"106 manifestation and art");
    Group("Inventory","Items");Tick("Custom Material Maker");
    Find<LineEdit>("Name106").Text="Sun Iron";Find<OptionButton>("Grade106").Selected=6;Set("Count106",321);
    Assert(Find<SpinBox>("Count106").GetLineEdit().GetTooltip().Contains("stack")&&Find<OptionButton>("Grade106").GetTooltip().Contains("Quality")&&Find<LineEdit>("Name106").GetTooltip().Contains("strongest"),"106 field hover help");
    Assert(menu.FindChildren("*","Button",true,false).OfType<Button>().Any(b=>b.Text=="Create Material"&&b.GetTooltip().Contains("positive aspect")),"106 action hover help");
    foreach(var aspect in Enum.GetValues<Aspect>())Set("Aspect106"+aspect,17);
    Press("Create Material");
    var made=c.Inventory.Single(i=>i.Name.Contains("Sun Iron"));
    Assert(made.Count==321&&made.Grade==7&&GameData.Material(made.MaterialId).Aspects.Count==9,"106 nine aspects");
    var reload=SaveSystem.Deserialize(SaveSystem.Serialize(world));
    Assert(reload.FixedStrains[made.MaterialId].Aspects.Values.All(x=>x==17)&&reload.Player.Inventory.Any(i=>i.MaterialId==made.MaterialId)&&reload.Player.Manifest!=null&&reload.Player.Drills.Body==42,"106 save round trip");
    Find<LineEdit>("Name106").Text="";Press("Create Material");
    Assert(c.Inventory.Any(i=>i.Name.Contains("Metal Vitality Ore")),"106 automatic naming");
    GD.Print("PASS 106 complete");return;
   }
   if(which=="pills105"){
    Group("Player","Character");
    Tick("Pill Management");Tick("View Tolerance Details");
    var pill=new Item{Kind=ItemKind.Pill,Name="Test Pill",Grade=3,Effects=[
     new Effect{Type=EffectType.LifespanExtend,Magnitude=5},
     new Effect{Type=EffectType.FoundationRepair,Magnitude=10}]};
    c.PillTolerance.Clear();c.PillToxin=0;
    void Dose(Character target)=>ItemUse.ApplyPill(world,target,pill,quiet:true);
    Dose(c);
    double original=ItemUse.ToleranceFactor(c,pill);
    Assert(original<1&&c.PillTolerance.Count==2&&c.PillToxin>0,"pill baseline and mixed effects");
    pill.Grade=4;Assert(ItemUse.ToleranceFactor(c,pill)==1,"independent grade");pill.Grade=3;
    c.PillToxin=65;
    Tick(Stacks.Tolerance105);
    Assert(ItemUse.ToleranceFactor(c,pill)==1&&PillToxicity.Factor(c)==.75,"tolerance only");
    Tick(Stacks.Toxin105);c.PillToxin=95;Dose(c);Dose(c);
    Assert(c.PillTolerance.Values.All(v=>v==1)&&c.PillToxin==95&&PillToxicity.Of(c,pill)==0&&
     PillToxicity.Factor(c)==1&&PillToxicity.BreakthroughPenalty(c)==0,"blocked doses and penalties");
    Assert(Find<Label>("PillDetails105").Text.Contains("Lifespan")&&Find<Label>("PillOverview105").Text.Contains("100%"),"pill overview and details");
    Dose(opponent);Assert(ItemUse.ToleranceFactor(opponent,pill)<1&&PillToxicity.Of(opponent,pill)>0,"NPC pill rules unchanged");
    var loaded=SaveSystem.Deserialize(SaveSystem.Serialize(world)).Player;
    Assert(Stacks.NoToxin105(loaded)&&Stacks.NoTolerance105(loaded)&&loaded.PillTolerance.Count==2&&loaded.PillToxin==95,"pill save round trip");
    Tick(Stacks.Tolerance105,false);
    Assert(ItemUse.ToleranceFactor(c,pill)==original&&PillToxicity.Factor(c)==1,"toxicity only");
    Tick(Stacks.Toxin105,false);
    Assert(PillToxicity.Factor(c)<1&&PillToxicity.BreakthroughPenalty(c)>0,"toxin penalty restored");
    Press("Reset Pill Tolerance");Assert(c.PillTolerance.Count==0&&c.PillToxin==95,"reset tolerance only");
    Press("Purge Pill Toxicity");Assert(c.PillToxin==0,"purge toxicity");
    Dose(c);Assert(c.PillTolerance.Count==2&&c.PillToxin>0,"normal accumulation resumes");
    foreach(int shortcut in new[]{13,14,15,16})Run9(game,c,shortcut);
    Assert(Stacks.NoTolerance105(c)&&Stacks.NoToxin105(c)&&c.PillToxin==0&&c.PillTolerance.Count==0,"four pill quick actions");
    Run9(game,c,13);Run9(game,c,14);
    pill.Grade=1;
    pill.Effects=[new Effect{Type=EffectType.ImmortalConversion,Magnitude=1}];
    Dose(c);Assert(c.PillTolerance.Count==0,"standalone conversion follows game rules");
    pill.Effects.Add(new Effect{Type=EffectType.FoundationRepair,Magnitude=1});
    Dose(c);Assert(c.PillTolerance.Count==2,"mixed conversion counted");
    Tick("Pill Management",false);
    filter.Text="No Pill Toxicity";filter.EmitSignal(LineEdit.SignalName.TextChanged,filter.Text);
    Assert(Find<Label>("PillOverview105").IsVisibleInTree(),"search reveals pill controls");
    filter.Text="";filter.EmitSignal(LineEdit.SignalName.TextChanged,"");
    Group("Player","Character");Tick("Pill Management");Tick("View Tolerance Details");
    var scroll105=(ScrollContainer)tabs.GetTabControl(tabs.CurrentTab);
    game.GetTree().CreateTimer(.4).Timeout+=()=>scroll105.EnsureControlVisible(Find<Label>("PillDetails105"));
    GD.Print("PASS pills105 complete");return;
   }
   if(which=="new104"){
    Group("People","Relationships");Tick("Closeness & pins");Press("Reconnect & Ease Envy");Press("Import Game Pins to Favorites");Tick("Secrets & trust");Tick("Protect My Secrets");Tick("Sworn circle & reunions");
    Assert(Stacks.Has(c,"Protect My Secrets"),"secret guard");
    Group("World","Events");Tick("Mourning & inspiration");c.MourningUntil=world.Date.TotalMonths+12;Tick("No Mourning Penalty");Assert(Grief.Factor(world,c)==1,"mourning hook");Press("End Mourning");Assert(c.MourningUntil==0,"end grief");Tick("Occasions & hosting");Tick("Grand Occasions");Assert(Occasions.Quality(world,new Occasion{HostId=c.Id,PlaceId=c.LocationId})==100,"occasion quality");
    Group("Powers","Dao");Tick("Mastery & discussion");Press("Complete Selected Dao");c.DaoQueue.Add(DaoPath.Fire);Press("Clear Player Dao Queue");Assert(c.DaoQueue.Count==0,"player queue");
    Group("Powers","Avatars");Tick("Unlimited Avatars");Press("Create Free Avatar Instantly");Tick("Avatar realm & orders");Press("Sync to Shared Realm");Assert(c.Avatars.Last().KeptRealm==Avatars.RealmOf(c),"realm sync");
    Group("Inventory","Items");Tick("Keepsakes");Group("Inventory","Crafting");Tick("Material browser");Press("Filter Carried Materials");Tick("Crafting assistant");Press("Dismiss Assistant");
    var house104=world.Factions.Values.First(f=>f.Active&&f.LeaderId!=null);
    c.FactionId=house104.Id;house104.LeaderId=c.Id;house104.Recruiting=new RecruitSearch{Standard=house104.RecruitStandard,EndMonth=world.Date.TotalMonths+10};
    Group("People","Sect Empire");Tick("Recruitment search");Set("Recruit104",3);Press("Edit Current Search");Assert(house104.Recruiting.EndMonth==world.Date.TotalMonths+3,"search time");Tick("House limits & tournaments");Set("Room104",7);Press("Apply House Rules");Assert(house104.EmpireRoom==7,"house rules");
    Group("World","Rumours & Quests");Tick("Task book & deadlines");Group("World","Simulation");Tick("World population & travel waits");Tick("Simple lives");Tick("Prevent new houses");Press("Apply Population Rules");
    var round104=SaveSystem.Deserialize(SaveSystem.Serialize(world));
    Assert(round104.SimpleLives&&round104.NoNewHouses&&Stacks.Has(round104.Player,"Protect My Secrets"),"104 persistence");
    return;
   }
   if(which=="update102"){
    Group("Player","Character");
    int before=c.Attributes.Luck;
    Set("PlayerLuck",before+8);Press("Discard Changes");Assert(Find<SpinBox>("PlayerLuck").Value==before,"discard attributes");
    Set("PlayerLuck",before+8);Press("Apply Attributes");
    Assert(c.Attributes.Luck==before+8,"applied before history");game.GetViewport().GuiReleaseFocus();
    GameInput(game,new InputEventKey{Pressed=true,CtrlPressed=true,Keycode=Key.Z});Assert(c.Attributes.Luck==before,"undo without Builds");
    GameInput(game,new InputEventKey{Pressed=true,Keycode=Key.Insert});game.GetViewport().GuiReleaseFocus();GameInput(game,new InputEventKey{Pressed=true,CtrlPressed=true,Keycode=Key.Y});Assert(c.Attributes.Luck==before+8,"redo without Builds");
    GameInput(game,new InputEventKey{Pressed=true,Keycode=Key.Insert});menu=(Control)game.GetType().GetField("overlay",Flags).GetValue(game);
    tabs=menu.FindChildren("*","TabContainer",true,false).OfType<TabContainer>().First();
    if(menu.FindChildren("*","Button",true,false).OfType<Button>().Any(b=>b.Text=="All Tools"))Press("All Tools");
    Group("Player","Character");c.Body.Bleeding=10;Press("Treat Selected");Assert(c.Body.Bleeding==0,"stop bleeding");
    c.InsightPillMonths=3;Tick("Sustain pill buffs");InsightPills.SpendMonth(c);Assert(c.InsightPillMonths==3,"frozen insight timer");
    Tick("Sustain pill buffs",false);InsightPills.SpendMonth(c);Assert(c.InsightPillMonths==2,"normal timer");
    Group("Player","Automation");Tick("More rates");
    Set("RateRelationshipgain",2);Set("RateDharmaXP",5);Set("RateWeapontraining",2);Set("RateCraftingoutput",3);Press("Apply Relationship gain Settings");
    var npc=world.Living.First(x=>x!=c&&!x.IsBeast&&!x.IsGhost);
    Assert(Stacks.Opinion102(c,5)==10&&Stacks.Opinion102(c,-5)==-5,"relationship scaling");
    npc.RelationTo(c.Id).Opinion=0;SocialSystem.ChangeOpinion(npc,c,4);Assert(npc.OpinionOf(c.Id)==8,"native opinion change");
    Assert(Stacks.Dharma102(c,3)==15&&Stacks.Weapon102(c,3)==6,"combat rates");
    var mat=new Item{Kind=ItemKind.Material,Count=3};Assert(Stacks.Output102(mat,c).Count==9,"material output");
    var gear=new Item{Kind=ItemKind.Weapon,Count=1};Assert(Stacks.Output102(gear,c).Count==1,"unique output excluded");
    var who=world.Seed+"-"+c.Id;config.People[who]=new(){npc.Id};Tick("Protect favorite NPCs");
    LifeSystem.Kill(world,npc,"test");Assert(npc.Alive&&Stacks.ProtectNpc(world,npc),"favorite protection");Tick("Protect favorite NPCs",false);
    c.ModFreezeAge=false;c.ModFive=c.ModFive.Append("Keep age #"+npc.Id).ToArray();var birth=npc.BirthDate;Stacks.Month9(world,world.Date.AddMonths(1));Assert(npc.BirthDate.TotalMonths==birth.TotalMonths+1,"targeted age lock");
    Group("System","Settings");Tick("Controls and keyboard");return;
   }
   if(which=="years101"){
    var copy=SaveSystem.Deserialize(SaveSystem.Serialize(world));var who=copy.Player;who.AscensionImmortal=true;
    who.ModFive=["Auto Heal","Auto Refill Qi","Auto Restore Dao Heart","Lock Stones = 9000"];
    var start101=copy.Date.TotalMonths;
    for(int month=1;month<=2400;month++){
     WorldSimulation.AdvanceMonth(copy);
     if(month%120==0){WorldSimulation.FinishYear(copy);copy=SaveSystem.Deserialize(SaveSystem.Serialize(copy));Assert(copy.Date.TotalMonths==start101+month&&copy.Player!=null,"simulation and reload year "+month/12);}
    }
    return;
   }
   if(which=="history101"){var tester=new Manager(game,c,tabs,()=>{});Assert(tester.HistoryTest101(),"25 undo and redo");return;}
   if(which=="stress101"){
    var sw=System.Diagnostics.Stopwatch.StartNew();int changes=0;
    var destinations=new[]{"Character","Combat","Cultivation","Identity","Overview"};
    for(int i=0;i<1000;i++){var name=destinations[i%5];Press(name);if(tabs.GetTabTitle(tabs.CurrentTab)==name)changes++;}
    Assert(changes==1000,"1000 page changes");
    foreach(var term in Enumerable.Range(0,100).Select(i=>new[]{"money","immortal","gear","travel speed","healing"}[i%5])){filter.Text=term;filter.EmitSignal(LineEdit.SignalName.TextChanged,term);}
    filter.Text="";filter.EmitSignal(LineEdit.SignalName.TextChanged,"");Assert(filter.Text=="","100 queries");
    bool prev=c.ModDodge;for(int j=0;j<200;j++)Run9(game,c,11);Assert(prev==c.ModDodge,"100 toggle pairs");
    GD.Print("STRESS actions ms ",sw.ElapsedMilliseconds);return;
   }
   if(which is "core101" or "nine" or "overview9" or "undo9" or "profile9" or "active9"){
    Group("Player","Overview");var purse=c.SpiritStones;Press("+10k Stones");Assert(c.SpiritStones==purse+10000,"quick money");
    Group("Player","Automation");Tick("Auto Heal");Tick("Auto Refill Qi");Tick("Auto Restore Dao Heart");
    Set("Lock9",2400);Press("Set Monthly Lock");c.DaoHeart=20;c.Body.Blood=62;Stacks.Month9(world,world.Date.AddMonths(1));
    Assert(c.Body.Blood==100&&c.DaoHeart==100&&c.Attributes.Strength==2400,"monthly lock and care");
    var baseTravel=Exploration.TravelSpeed(world,c);Set("RateTravelspeed",2);Set("RateCraftingspeed",2);Press("Apply Travel speed Settings");
    Assert(Math.Abs(Exploration.TravelSpeed(world,c)-2*baseTravel)<.001&&Stacks.Craft101(c,6)==3,"travel and crafting rates");
    var healing10=LifeSystem.HealRate(c,true,world);var art10=ArtStats.Learning(c,default(TechniqueKind),default(TechniqueForm));
    Set("RateArtlearning",2);Set("RateRecovery",2);Press("Apply Art learning Settings");
    Assert(Math.Abs(ArtStats.Learning(c,default(TechniqueKind),default(TechniqueForm))-2*art10)<.001&&art10>0,"native learning multiplier");
    Assert(Math.Abs(LifeSystem.HealRate(c,true,world)-2*healing10)<.001&&healing10>0,"native recovery multiplier");
    Set("RateLedgerincome",2);Set("RateProfessionXP",3);Set("RateCombatmaterialloot",4);Press("Apply Ledger income Settings");
    Assert(Stacks.Income9(c,200)==400&&Stacks.Practice9(c,2)==6&&Stacks.Income9(opponent,100)==100,"income and experience");
    var testStack=Inventory.Add(world,c.Inventory,new Item{Name="Nine Supplies",Kind=ItemKind.TradeGood,Count=8});
    Group("Inventory","Bulk Inventory");var query=Find<LineEdit>("BulkQuery9");query.Text="Nine Supplies";query.EmitSignal(LineEdit.SignalName.TextChanged,query.Text);Press("Select Shown");Press("Add Units");Assert(testStack.Count==8,"bulk confirmation");Press("Add Units");Assert(testStack.Count==18,"bulk add");
    Set("Units9",6);Press("Set Units");Press("Set Units");Assert(testStack.Count==6,"bulk set");Set("Units9",2);Press("Remove Units");Press("Remove Units");Assert(testStack.Count==4,"bulk remove");
    Group("People","NPCs");int prior9=config.People.Values.Sum(x=>x.Count);Press("Toggle Favorite NPC");
    Group("World","Teleport");Press("Save Favorite Location");Press("Name Waypoint");Press("Travel to Favorite");Assert(Math.Abs(config.People.Values.Sum(x=>x.Count)-prior9)==1,"favorite people");
    Group("System","Profiles");Press("Save Cheat Profile");Press("Overwrite Profile");Press("Overwrite Profile");Group("System","Builds");Press("Save Build");
    Group("System","Settings");Press("Apply Controls");Assert(config.Quick.Length==6,"quick bindings");
    Group("System","Active Cheats");
    var row9=menu.FindChildren("*","Label",true,false).OfType<Label>().First(x=>x.Text=="Auto Heal").GetParent();
    row9.GetChild<Button>(1).EmitSignal(BaseButton.SignalName.Pressed);Assert(!Stacks.Has(c,"Auto Heal"),"single switch off");Press("OFF");Assert(Stacks.Has(c,"Auto Heal"),"single switch on");
    var restored9=SaveSystem.Deserialize(SaveSystem.Serialize(world));Assert(Stacks.Has(restored9.Player,"Auto Heal")&&Stacks.Income9(restored9.Player,100)==200,"v0.9 world round trip");
    if(which=="profile9"){c.ModFive=null;Group("System","Profiles");Press("Load Cheat Profile");Press("Load Cheat Profile");Assert(Stacks.Has(c,"Auto Heal"),"restore profile");}
    if(which=="core101"){var original=c.CoreQuality;Group("Powers","Golden Core");Set("CoreQuality",original==.43?82:43);Press("Apply Golden Core");Assert(c.CoreQuality!=original,"changed core");Group("System","Builds");Press("Undo Last Build Edit");Assert(c.CoreQuality==original,"undo core");return;}
   if(which=="undo9"){var before9=c.Attributes.Luck;Group("Player","Character");Set("PlayerLuck",7777);Press("Apply Attributes");Group("System","Builds");Press("Undo Last Build Edit");Assert(c.Attributes.Luck==before9,"reverse attributes");}
    if(which=="nine")Group("Player","Automation");
    Group("System","Active Cheats");var before10=c.ModFive?.ToArray()??[];Press("Pause Cheats");Assert((c.ModFive?.Length??0)==0,"pause overrides");Press("Resume Cheats");Assert(before10.SequenceEqual(c.ModFive),"resume overrides");
    Group("Player","Automation");Tick("Pause Automation");c.DaoHeart=31;Stacks.Month9(world,world.Date.AddMonths(1));Assert(c.DaoHeart==31,"suspend care");Tick("Pause Automation",false);
    if(which=="nine")Group("Player","Automation");if(which=="active9")Group("System","Active Cheats");if(which=="overview9"){Press("Essentials");Press("Home");}
   }
   if(which is "eight" or "home8"){
    Group("Player","Overview");var wallet=c.SpiritStones;Press("+10k Stones");Assert(c.SpiritStones==wallet+10000,"quick stones");
    Press("Inventory Items");Assert(tabs.GetTabTitle(tabs.CurrentTab)=="Items","quick link");
    Group("World","Expeditions");Tick("Perfect Expedition Odds");Assert(Stacks.Has(c,"Perfect Expedition Odds"),"expedition override");
    Group("People","Beast Ranch");Tick("Command Any Realm");Assert(BeastPens.MostObeys(c)==Realms.All.Last().Realm,"command realm");
    Group("People","Bandit Empire");if(world.BanditHolds.Count>0){Set("Band8",37);Press("Set Band Size");Assert(world.BanditHolds.Any(h=>h.Band==37),"band size");}
    Group("People","Assassin Guild");Tick("Maximum Guild Standing");Assert(Assassins.Standing(world,c)==Realms.All.Last().Realm,"guild rank");Press("Inspect Contract");
    Group("More","Totem & Shaman");Group("More","Estate Management");Group("More","Town & Business");Tick("Win Pit Bets");Assert(TownLife.LuckTurn(c)==1,"pit luck");Press("Set Shop Prices");
    Group("More","Advanced Seclusion");Tick("Seal Every Retreat");Assert(Stacks.DoorEight(world,false),"seal preference");Press("Check Retreat Site");
    Group("World","Rumours & Quests");Group("World","Ambush & Traps");Press("Scout Targets");Group("World","World Conquest");Press("View Champions");
    var prev8=world.Meeting;world.Meeting=new WorldMeeting();Set("Wins8",8);Press("Set Meeting Score");Assert(world.Meeting.Wins==8,"world meeting score");world.Meeting=prev8;
    var house8=new Abode{OwnerId=c.Id,ModWorkers=true};Assert(AbodeWorkers.MaxWorkers(house8)>1000,"estate expansion");
    Group("World","Expeditions");var exp8=new Venture{LeaderId=c.Id,Name="Trial"};world.Ventures.Add(exp8);Set("Loot8",888);Press("Add Supplies & Loot");Assert(exp8.SpoilStones==888&&exp8.Supplies==99,"supplies");world.Ventures.Remove(exp8);
    Group("World","Story Director");Press("Lost inheritance");Assert(tabs.GetTabTitle(tabs.CurrentTab)=="World Editor","scene link");
    Assert(SaveSystem.Deserialize(SaveSystem.Serialize(world)).Player.SpiritStones==c.SpiritStones,"save eight");
    Press("Essentials");filter.Text="Perfect Expedition Odds";filter.EmitSignal(LineEdit.SignalName.TextChanged,filter.Text);Assert(tabs.GetTabTitle(tabs.CurrentTab)=="Expeditions","search hidden tools");
    if(which=="home8"){Press("Home");Assert(tabs.GetTabTitle(tabs.CurrentTab)=="Overview","home button");}
   }
   if(which=="hybrid111"){
    Group("Player","Hybrid Lab");Tick("Personal traits");Set("Hybrid1117",2);Set("Hybrid11117",140);Press("Apply Personal Traits");
    Assert(c.Hybrid111 is {Length:20}&&c.Hybrid111[7]==2&&c.Hybrid111[17]==140,"111 personal traits");
    Tick("Templates & sharing");Tick("Race creator");
    var template=JsonSerializer.Deserialize<Build111>(JsonSerializer.Serialize(Snapshot111(c)));
    Assert(Valid111(template),"111 template round trip");
    Group("Powers","Weapon Mastery");Tick("Weapon intent");Tick("Ignore natural intent cap");
    Press("Max All Weapon Intents");Press("Max All Weapon Intents");
    Assert(WeaponIntent.Kinds.All(k=>WeaponIntent.Of(c,k)==100),"111 all 13 intent categories");
    Tick("Hands & mastery");Set("Hands111",95);Set("Slots111",6);Tick("Full secondary weapon efficiency");Press("Apply Weapon Hands");
    Assert(WeaponHands.Hands(c)==6&&WeaponHands.Share(c,1)==1&&c.HandMastery==95,"111 six hands and efficiency");
    Tick("Equipped & flying weapons");
    var oldCount=world.Characters.Count;var oldRace=c.Race;
    var group111=Register111(world,c,"Cloudkin","Cloudkin",Beasts.Kinds.First().Name,MadePeoples.Gifts);
    Assert(MadePeoples.Of(world,group111.Race)==group111&&group111.Gifts.Count==5,"111 world registration");
    Spawn111(world,c,group111,2);
    Assert(world.Characters.Count==oldCount+2&&c.Race==oldRace&&world.Characters.Values.Any(n=>n.Race==group111.Race&&WeaponHands.Hands(n)>=4),"111 spawned four-arm race");
    var save111=SaveSystem.Deserialize(SaveSystem.Serialize(world));
    Assert(save111.Player.Hybrid111?[0]==6&&WeaponHands.Hands(save111.Player)==6&&save111.MadePeoples.Any(x=>x.Name=="Cloudkin"),"111 personal and world save");
    return;
   }

   if(which=="living110"){
    Group("World","World & Time");Tick("NPC difficulty");Set("Edge1100",125);Set("Edge1101",2);Set("Edge1102",175);Set("Edge1103",80);Set("Edge1104",50);Press("Apply NPC Difficulty");
    Assert(world.PeopleEdge is {Cultivation:125,Paths:2,Dao:175,Design:80,Crafting:50},"110 NPC settings");
    Group("People","Sects");Tick("War score & peace");Tick("Prevent new wars between peoples");Assert(world.NoPeopleWars,"110 people wars");Tick("Council & stability");
    Group("Inventory","Economy");Tick("Local market stock");
    Group("Powers","Art Workshop");Tick("Traits, moves & scriptures");
    foreach(var tree in new[]{false,true}){
     var mat=PlantPlay.Kinds.First(x=>(x.Kind==MaterialKind.Wood)==tree);
     PlantPlay.Become(world,c,mat,c.LocationId);
     ShowLive(game,c);menu=(Control)game.GetType().GetField("overlay",Flags).GetValue(game);
     tabs=menu.FindChildren("*","TabContainer",true,false).OfType<TabContainer>().First();
     if(menu.FindChildren("*","Button",true,false).OfType<Button>().Any(x=>x.Text=="All Tools"))Press("All Tools");
     Group("Player","Current Form");Tick("Growth & roots");Tick("Plant survival");
     Set("HerbAge110",90);Set("Fruit110",3);Press("Apply Plant Growth");Press("Max Root Depth");
     Assert(c.Plant.Age==90&&c.Plant.Fruit==3&&PlantPlay.Depth(world,c)==5,"110 growth "+mat.Name);
     Set("Speed110",1);var rate=Plants.GrowthPerMonth(world,c);Set("Speed110",4);
     Assert(rate>0&&Math.Abs(Plants.GrowthPerMonth(world,c)-4*rate)<.000001,"110 multiplier");
     Tick("Prevent plant injury");Tick("Suppress scent");Tick("Prevent annual hunts");Plants.Hurt(world,c,12);
     Assert(c.Plant.BodyHurt==0&&PlantHunts.Scent(world,c)==0&&PlantHunts.YearlyChance(world,c)==0,"110 plant protection");
     var loaded=SaveSystem.Deserialize(SaveSystem.Serialize(world));
     Assert(loaded.Player.Plant?.Age==90&&loaded.PeopleEdge?.Dao==175,"110 plant save "+mat.Name);
    }
    return;
   }
   if(which=="features108"){
    Group("Inventory","Items");Tick("Custom Material Maker");
    var mt=Find<OptionButton>("MaterialType109");var hf=Find<OptionButton>("Family109");
    Assert(!((Control)hf.GetParent()).Visible,"109 hidden for ore");
    mt.Selected=Array.IndexOf(Enum.GetValues<MaterialKind>(),MaterialKind.Herb);
    mt.EmitSignal(OptionButton.SignalName.ItemSelected,mt.Selected);
    Assert(((Control)hf.GetParent()).Visible&&hf.ItemCount==17,"109 herb families");
    Set("Aspect106"+Enum.GetValues<Aspect>()[0],5);
    Find<LineEdit>("Name106").Text="Moonrise";
    foreach(var ix in new[]{1,9,13,15}){
     hf.Selected=ix;Press("Create Material");
     var title="Moonrise "+hf.GetItemText(ix);
     Assert(c.Inventory.Any(i=>i.Name.Contains(title)),"109 created "+title);
    }
    var familySave=SaveSystem.Deserialize(SaveSystem.Serialize(world));
    Assert(familySave.FixedStrains.Values.Count(m=>m.Kind==MaterialKind.Herb&&m.Name.StartsWith("Moonrise "))==4,"109 four herb families survive reload");
    Group("Powers","Art Workshop");Group("Player","Character");
    var oldRace=c.Race;c.Race=Race.Jiaoren;c.AwayFromWater=24;
    ShowLive(game,c);menu=(Control)game.GetType().GetField("overlay",Flags).GetValue(game);
    tabs=menu.FindChildren("*","TabContainer",true,false).OfType<TabContainer>().First();
    if(menu.FindChildren("*","Button",true,false).OfType<Button>().Any(x=>x.Text=="All Tools"))Press("All Tools");
    Group("Player","Current Form");Press("Reset Time Away from Water");Assert(c.AwayFromWater==0,"Jiaoren water");
    c.Race=oldRace;
   }
   if(which is "beast108" or "ghost108" or "artifact108" or "jiangshi108" or "features108"){
    Group("Powers","Fusion Lab");Press("Learn Selected Fusion");
    Assert(DaoFusion.Holds(c,DaoFusion.Of(DaoPath.Metal,DaoPath.Wood).Id),"pair fusion");
    Group("Inventory","Gear & Helpers");Group("World","Realms & Travel");Group("People","Seats & Bonds");
    if(which!="features108"){
     Group("More","Other Lives");world.PendingEvent=null;
     string form=which switch{"beast108"=>"Spirit Beast","artifact108"=>"Artifact Spirit","jiangshi108"=>"Jiangshi",_=>"Ghost"};
     if(which=="beast108"){
      var field=Find<LineEdit>("Form7");if(field!=null)field.Text=Beasts.Kinds.First().Name;
     }
     Press("Play as "+form);Press("Play as "+form);
     var actor108=world.Player;Assert(actor108!=c&&actor108.Deeds.GetValueOrDefault("menu_return")==c.Id,"entered "+form);
     if(actor108!=c){
      ShowLive(game,actor108);menu=(Control)game.GetType().GetField("overlay",Flags).GetValue(game);
      tabs=menu.FindChildren("*","TabContainer",true,false).OfType<TabContainer>().First();
      if(menu.FindChildren("*","Button",true,false).OfType<Button>().Any(x=>x.Text=="All Tools"))Press("All Tools");
      Group("Player","Bloodlines");Group("Player","Physiques");Group("Player","Bonuses");
      var species111=actor108.Species;var blood111=actor108.Bloodline;
      actor108.AscensionLines=[Bloodlines.All.First(x=>x.Species!=Bloodlines.Of(actor108)?.Species&&x.Attributes.Count>0).Species];
      actor108.AscensionBodies=[GameData.Physiques.First(x=>x.Id!="ordinary"&&x.Id!=actor108.PhysiqueId&&Stacks.Stats(x).Any(i=>i>0)).Id];
      actor108.BloodlinePurity=100;Stacks.Recompute(actor108);
      Assert(actor108.Species==species111&&actor108.Bloodline==blood111&&actor108.Attributes.AscensionBonus.Any(x=>x>0),"111 extras preserve form");

      Group("Player","Current Form");if(actor108.IsBeast){Press("Grant King's Mark");Assert(actor108.KingMark,"beast mark");}
      Group("Player","Character");Group("System","Active Cheats");Group("Inventory","Items");
      Assert(SaveSystem.Deserialize(SaveSystem.Serialize(world)).Player.Id==actor108.Id,"form roundtrip");
      Group("More","Other Lives");Press("Return to Previous Life");Press("Return to Previous Life");Assert(world.Player==c,"return from "+form);
     }
    }
   }
   if(which=="forms"){
    Group("More","Other Lives");world.PendingEvent=null;Press("Play as Ghost");Press("Play as Ghost");
    Assert(world.Player.IsGhost&&world.Player.Deeds.GetValueOrDefault("menu_return")==c.Id,"ghost life");
   }
   if(which=="seven"){
    Group("Powers","Custom Dao");Press("All Concepts");Press("Forge Custom Dao");Assert(c.ForgedDao?.Concepts.Count>5,"forge all concepts");Press("Perfect Domain");
    Group("Player","Advanced Path");Tick("Infinite Immortal Qi");Press("Perfect Foundations & Consolidate");
    Group("Powers","Art Workshop");Press("Create Custom Method");
    Group("Player","Anatomy");Press("Regenerate Body");Press("Apply Body Changes");
    Group("More","Other Lives");Tick("Infinite Ghost Qi");
    Group("World","Heaven & Abyss");Tick("No Heavenly Jealousy");Press("Restore Heavenly Favour");
    Group("People","Immortal Sects");Group("People","Sect Empire");Press("Toggle Unlimited Peaks");
    Group("Powers","Martial Arts");Tick("All Martial Stances");Press("Found Martial Style");
    Group("People","NPC Studio");Press("Save NPC Template");Group("World","Simulation");Tick("No New Sect Wars");Press("Apply Birth Cutoff");
    Group("System","Interface");Press("Export Character");Press("Check Installation");
    Assert(SaveSystem.Deserialize(SaveSystem.Serialize(world)).Player.Id==c.Id,"round trip seven");Group("Player","Overview");
   }
   if(which is "six" or "storm6" or "market6" or "origin"){
    void Confirm(string name){Press(name);Press(name);}
    Group("Powers","Spirit Flames");Press("All Flame Natures");Press("Create or Update Flame");
    Assert(c.Flame?.Natures.Count==11&&c.Flame.Grade==7,"all flame natures");
    int flames=world.SpiritFlames.Count;Press("Spawn Wild Flame");Assert(world.SpiritFlames.Count>flames,"wild flame");
    Press("Refine or Devour");Assert(world.SpiritFlames.Count==flames,"devour wild flame");
    Group("Powers","Dao Authority");Press("Perfect All Daos & Fusions");
    Assert(DaoFusion.All.All(f=>DaoPerfection.Reached(c,f)),"all perfected fusions");Tick("Max Dao Authority");Tick("Unrestricted Dao Seats");
    Confirm("Claim Dao Seat");Assert(c.SeatsHeld>=1&&DaoSeats.Boost(c,DaoPath.Soul)>=1.5,"seat and authority");
    Confirm("Release Current Holder");Assert(DaoSeats.Holder(world,DaoSeats.Keys().First())==null,"seat released");
    Group("Powers","Formations");Tick("Unlimited Formations");Press("Place or Update Formation");Assert(world.AbsoluteFormations.Any(f=>f.OwnerId==c.Id)&&AbsoluteFormations.MaxHeld(c)>100,"free formation");
    Set("RateFormationtime",3);Set("RateFormationQi",2);Press("Apply Formation time Settings");
    Assert(AbsoluteFormations.TimeFactor(world,c)>=3&&AbsoluteFormations.QiFactor(world,c.LocationId)>=2,"formation multipliers");
    Press("Remove Formation");Assert(!world.AbsoluteFormations.Any(f=>f.OwnerId==c.Id),"removed formation");
    Group("Powers","Souls");Tick("Guaranteed Possession");Tick("No Soul Search");Tick("Soul Ward");
    Assert(Possession.LivingChance(world,c,opponent)==1&&SoulSearch.BacklashChance(c,opponent)==0&&Possession.CannotDestroySoul(world,opponent,c)=="This soul is protected.","soul overrides");
    Group("World","Crossings");Tick("Free Companion");Tick("Unlimited Ascension");Press("Include Everyone");
    Assert(AscendTogether.Slots(c)>1000&&AscendTogether.Total(world,c)==0,"ascension crew");
    if(world.Map.Locations.Any(x=>x.Type==LocationType.SecretRealm)){
     Press("Enter Secret Realm");Set("RateSecrettime",5);Press("Apply Secret time Settings");Assert(SecretRealms.Inside(world,c)&&SecretRealms.TimeFactor(world,c)==5,"secret realm");Press("Free Exit");Assert(!SecretRealms.Inside(world,c),"exit secret realm");
    }
    Group("Inventory","Storage Rings");Press("Create Storage Ring");Press("Add Item to Ring");
    Assert(c.Inventory.Any(i=>i.Sealed?.Within.Count==2),"ring contents");Tick("Guaranteed heavenly");Press("Unseal & Take All");Assert(!c.Inventory.Any(i=>i.Name=="Celestial Vault"),"instant unseal");
    Tick("Guaranteed Treasure Drops");Tick("Max Spoils Quality");var beforeLoot=c.Inventory.Count;var reward=CombatSystem.Loot(world,c,opponent,true);Assert(reward.Contains("Found ")&&c.Inventory.Count>beforeLoot,"bonus loot");
    Group("People","Justice");Tick("Never Wanted");Tick("No Karma Loss");Tick("No Reputation Loss");
    var rep=c.Fame;var karma=c.Karma;c.Fame--;c.Karma--;Assert(c.Fame==rep&&c.Karma==karma,"reputation protection");
    var warrants=world.WantedNotices.Count;Wanted.Post(world,c,null,opponent,9000,"test");Assert(world.WantedNotices.Count==warrants,"wanted protection");
    Group("Inventory","Economy");Tick("Free Shopping");Tick("Free Black Market");Tick("Unlock Black Market");Tick("Always Win Bids");Tick("Infinite Merchant");
    Assert(Auctions.Relents(opponent,c)&&BlackMarket.CannotEnter(world,c)==null,"bid and black market overrides");
    var stones=c.SpiritStones;Press("Instant Condensation");Assert(c.SpiritStones>stones,"condensation");
    Group("System","Profiles");Press("Export Preset");var st=c.Attributes.Strength;c.Attributes.Strength++;Confirm("Import Preset");Assert(c.Attributes.Strength==st,"portable preset");
    Group("World","Calamities");Tick("Disaster Protection");Afflictions.Inflict(world,c,AfflictionKind.Plague,50,"test");Assert(!Plagues.Sick(c),"plague protection");Tick("Disable New Calamities");Assert(Calamities.Begin(world,CalamityTier.Minor,CalamityKind.BeastKing)==null,"disable calamities");Tick("Disable New Calamities",false);
    if(which=="storm6"){
     foreach(var k in Enum.GetValues<CalamityKind>()){var clone=SaveSystem.Deserialize(SaveSystem.Serialize(world));var threat=Calamities.Begin(clone,CalamityTier.Minor,k);if(threat==null){GD.Print("UNAVAILABLE ",k);continue;}Calamities.End(clone,threat,clone.Player,"test");Assert(!threat.Active,"calamity "+k);}
     Confirm("Claim All Dao Seats");Assert(c.SeatsHeld==DaoSeats.Keys().Count(),"claim every seat");
    }
    if(which=="market6"){
     var shop=world.NpcShops.FirstOrDefault(x=>x.KeeperId!=c.Id);if(shop!=null){
      c.LocationId=shop.LocationId;var good=GameData.Materials.First().CreateItem(1,1);shop.Wares.Add(good);long funds=c.SpiritStones;
      Shops.Buy(world,c,shop,good,1);Assert(!shop.Wares.Contains(good)&&funds==c.SpiritStones,"free NPC shop purchase");
      Press("Max Trade Profit");Assert(Shops.Price(world,shop,good,c)>0&&Shops.Offer(world,shop,good,c)>=0,"quotes");
     }
     Group("System","Active Cheats");Press("Backup");Group("System","Archives");Press("Verify Snapshot");Confirm("Restore to Empty Slot");Assert(File.Exists(Path.Combine(folder,"Test","v101","recovery.sav")),"native snapshot export");
    }
    var archive=SaveSystem.Deserialize(SaveSystem.Serialize(world));Assert(archive.Player.Flame?.Natures.Count==11&&Stacks.Has(archive.Player,"Guaranteed Possession"),"v0.6 world round trip");
    if(which=="six")Group("Powers","Spirit Flames");else Group("Player","Overview");
   }
   if(which is "five" or "tools" or "duo" or "reborn"){
    Group("Powers","Avatars");Tick("Unlimited Avatars");Tick("Avatar Immortality");Press("Create Free Avatar Instantly");Press("Apply Avatar Realm & Qi");
    Assert(Avatars.Max(c)==9999&&c.Avatars.Count>0&&Avatars.Fall(world,c,c.Avatars.Last().Id,"test").Contains("survives"),"avatar hooks");
    Group("Powers","Natal Treasures");Press("Bind Selected Item");Assert(c.NatalItemId!=null,"natal bind");
    Group("More","Gu");Tick("Guaranteed Breeding");Tick("Guaranteed Refinement");Tick("Max Harmony");Tick("Infinite Gu Food");Press("Spawn Gu");Press("Max Gu Quality & Integrity");
    var gu=c.Inventory.First(i=>i.Kind==ItemKind.Gu);
    Assert(GuRearing.PotChance(c,new[]{gu,gu,gu})==1&&GuRearing.SuccessChance(c,7)==1,"gu rolls");
    GuRearing.Yearly(world);Assert(gu.Integrity==100,"annual feeding");
    Group("More","Puppets");Tick("No Maintenance");Tick("Unlimited Control");Press("Spawn Puppet");Press("Unlock All Templates");
    var machine=c.Inventory.First(i=>i.Kind==ItemKind.Puppet);Assert(PuppetWorks.Upkeep(world,c,machine)==0&&PuppetBodies.ControlCap(world,c,machine)>10000,"puppet rules");
    Group("World","Abodes");Tick("Unlimited Rooms");Press("Build Free Abode");Assert(world.Abodes.Values.Any(x=>x.OwnerId==c.Id&&AbodeRooms.Space(world,x)==999),"estate");
    Group("More","Rebirth");Tick("Unlimited Reincarnation");Assert(Cultivation.Sim.Dynasty.Reincarnation.Budget(world,c)>100000,"reincarnation");
    Group("People","Dynasty");Group("World","World Editor");var old=world.Inheritances.Count;Press("Spawn Inheritance");Press("Spawn Mystic Site");Press("Create Custom NPC");Assert(world.Inheritances.Count>old,"legacy spawned");
    Group("World","Kingdoms");Press("Max Stability & Dragon Luck");Press("Instant Academy");Assert(world.Kingdoms.Any(k=>k.Stability==100&&k.Academy),"kingdom");
    Group("More","Minigames");Tick("Auto Complete Minigames");
    Group("System","Builds");Press("Save Build");Group("System","Active Cheats");Press("God Mode");Assert(c.ModSlay&&c.AscensionImmortal,"god mode");
    var loaded=SaveSystem.Deserialize(SaveSystem.Serialize(world));Assert(loaded.Player.ModFive?.Length>5&&loaded.Player.Avatars.Count>0,"v0.5 round trip");
    Press("Repair & Max Quality");Press("Apply Role & Guard Chance");Assert(PuppetWorks.GuardChance(machine)==1,"puppet guard");
    Press("Unlock Rooms & Max All Facilities");Assert(world.Abodes.Values.Any(a=>a.OwnerId==c.Id&&a.Level(AbodeFacility.ProtectiveFormation)==5),"max facilities");
    if(which=="duo"){
     Tick("Unlimited Gu Capacity");var place=menu.FindChildren("*","OptionButton",true,false).OfType<OptionButton>().First(x=>x.ItemCount==4&&x.GetItemText(1)=="Heart / physical");place.Selected=1;Press("Apply Gu Effects");Assert(GuPlaces.AttackFactor(c,true)>1,"extra gu bond");
     Tick("Max Formation Defense");Assert(Cultivation.Sim.Dynasty.DynastySystem.FormationDefense(world,world.Abodes.Values.First(a=>a.OwnerId==c.Id))>=1000,"formation defense");
     c.ModRecharge=false;c.ModUnlimited=false;c.AscensionQi=false;
     var armor=Inventory.Add(world,c.Inventory,new Item{Name="Test A",Kind=ItemKind.Armor,Grade=3,Quality=1,NatalBond=100});
     var gem=Inventory.Add(world,c.Inventory,new Item{Name="Test B",Kind=ItemKind.Accessory,Grade=3,Quality=1,NatalBond=100});
     c.ArmorId=armor.Id;c.AccessoryId=gem.Id;c.NatalItemId=gem.Id;Tick("Multiple Natal Treasures");
     var battle=new CombatSession(world,c,opponent);var shield=battle.A.Shield;battle.A.Qi=battle.A.MaxQi;
     Stacks.InvokeTreasures(battle,battle.A,battle.B);
     Assert(battle.A.Shield>shield&&c.NatalItemId==gem.Id&&battle.A.NatalCooldown==4,"two natal abilities");
     var mini=new Cultivation.Sim.Minigames.FormationGame(world.Rng,3,9);
     game.GetType().GetMethod("StartMinigame",Flags|BindingFlags.Public).Invoke(game,new object[]{mini,"Test",new Action<Cultivation.Sim.Minigames.Minigame>(g=>Assert(g.Succeeded&&g.Score==1,"minigame callback")),true,null});
     Assert(mini.Finished,"formation auto settle");
     var rng=world.Rng;
     Minigame[] games={new AlchemyGame(rng,4,30,20,0),new ForgingGame(rng,20,20),new FishingGame(rng,5,60,60),new CookingGame(rng,2,40),new TalismanGame(rng,2,20,20,0),new TamingGame(rng,2,30,50),new HexagramGame(rng,40,.5,"Test"),new GuRearingGame(rng,"Moon-Edge Gu",2,40,Array.Empty<string>()),new GoGame(rng,.5,"Elder"),new TribulationGame(rng,6,1.1,80,2,1,.3,.1)};
     Tick("Auto Complete Minigames",false);
     foreach(var challenge in games){
      var tag="Auto "+challenge.GetType().Name.Replace("Game","");
      c.ModFive=c.ModFive.Append(tag).ToArray();
      game.GetType().GetMethod("StartMinigame",Flags|BindingFlags.Public).Invoke(game,new object[]{challenge,"Test",new Action<Minigame>(g=>Assert(g.Succeeded&&g.Score==1&&g.Finished&&(g is not FishingGame fish||fish.Catches.Count==5),tag+" completed")),true,null});
     }
     Press("Apply Capital Resources");Press("Take Over Kingdom");Press("Take Over Kingdom");Assert(world.Kingdoms.Any(x=>x.OverlordId==c.Id),"kingdom takeover");
     Press("Become Emperor");Press("Become Emperor");Assert(world.Empires.Any(x=>x.EmperorId==c.Id),"emperor");
     Set("RespawnFive",4);Press("Apply Gathering Yield");Assert(Stacks.YieldFive(10,world,c)==40,"gather bonus");
     Press("Backup");Assert(Directory.GetFiles(Path.Combine(folder,"Test","v05","Snapshots")).Length>0,"isolated backup");
    }
    if(which=="reborn"){
     Tick("Keep Roots");Tick("Keep Memories");Tick("Keep All Techniques");Tick("Keep Bloodlines");var copy=SaveSystem.Deserialize(SaveSystem.Serialize(world));var oldHero=copy.Player;oldHero.Alive=false;
     var rebirth=Cultivation.Sim.Dynasty.Reincarnation.Reincarnate(copy,oldHero);
     Assert(rebirth.Techniques.Count>=oldHero.Techniques.Count&&rebirth.PhysiqueId==oldHero.PhysiqueId&&rebirth.Dao.Count>=oldHero.Dao.Count,"rebirth transfer");
     Press("Reincarnate as Beast Next Life");Press("Reincarnate as Beast Next Life");var copy2=SaveSystem.Deserialize(SaveSystem.Serialize(world));var who=copy2.Player;who.Alive=false;
     var beastNext=Cultivation.Sim.Dynasty.Reincarnation.Reincarnate(copy2,who);Assert(beastNext.IsBeast,"beast reincarnation");
    }
    if(which=="tools"){var talent=c.BattleTalent;c.BattleTalent=talent==0?1:0;Press("Load Build");Press("Load Build");Assert(c.BattleTalent==talent,"build restored");}
    else Group("Powers","Avatars");
   }
   if(which=="extra"){
    Group("People","Relationships");Press("Make Enemy");Press("Make Friend");
    Press("Apply NPC Gifts");Press("Apply NPC Roots");Press("Give Item Copy");
    var living=world.Living.Count();Press("Revive NPC");GD.Print("Revival delta ",world.Living.Count()-living);
    Press("Sects");Press("Recruit Member");Press("Start Sect War");GD.Print("War count ",world.FactionOf(c)?.AtWarWith.Count);Press("End Sect War");Press("Leave Current Sect");Assert(c.FactionId==null,"leave sect");
    Press("Beasts");Press("Apply Beast");Press("Edit Genes");Press("Force Evolution");Press("Tame Beast");Press("Max Loyalty");
    Group("Inventory","Equipment");Press("Apply Item Changes");Press("Duplicate Item");
    Group("World","Teleport");Press("Teleport to NPC");Press("Teleport to Sect");
    Group("Player","Golden Core");Press("Set Breakthrough Quality");Press("Apply Traits");
    var again=SaveSystem.Deserialize(SaveSystem.Serialize(world));
    Assert(again.Player.Alive,"extra operations save");
   }
   if(which=="upper"){Press("Teleport");Press("Teleport to Upper Realm");Assert(c.InUpperRealm,"upper realm");}
   if(which=="ascend"){Press("Inner World");Press("Unlock Ascension");Press("Ascend to Upper Realm");Assert(c.InUpperRealm,"ascension");}
   if(which=="bank"){Press("System");Press("Save Manager");Press("Create World Snapshot");}
   if(which=="auction"||which=="storm"||which=="horde"||which=="fight"||which=="mystic"||which=="legacy"){
    if(which=="auction"||which=="mystic"||which=="legacy")world.PendingEvent=null;
    Press("Events");
    Press(which switch{"auction"=>"Trigger Auction","storm"=>"Trigger Tribulation","horde"=>"Trigger Beast Horde","fight"=>"Start Custom Battle","mystic"=>"Visit Mystic Realm",_=>"Reveal & Visit Inheritance"});
    game.GetTree().CreateTimer(.4).Timeout+=()=>{var current=game.GetType().GetField("overlay",Flags).GetValue(game);GD.Print("EVENT ",which," => ",current?.GetType().Name," location ",world.LocationOf(c).Name);};
   }
  }
 }
}

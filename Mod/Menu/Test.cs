using Godot;
using Cultivation.Sim.Persistence;
using Cultivation.Sim.Worlds;
using Cultivation.Sim.Characters;
using Cultivation.Sim.Cultivation;
namespace AscensionMenu;
public sealed partial class Editor {
 void Test(){
  var args=OS.GetCmdlineUserArgs();
  if(!args.Contains("--screen=creation")||!args.Contains("--modtest"))return;
  void Assert(bool ok,string message){if(!ok)throw new Exception("FAIL "+message);GD.Print("PASS "+message);}
  Character Current()=>Field<Character>("current");
  try{
   if(args.Contains("--key")){
    Input.ParseInputEvent(new InputEventKey{Pressed=true,Keycode=Key.F1});
    Input.ParseInputEvent(new InputEventKey{Pressed=false,Keycode=Key.F1});
    screen.GetTree().CreateTimer(0.4).Timeout+=()=>GD.Print(overlay==null?"FAIL F1":"PASS F1");
    return;
   }
   Open();
   if(args.Contains("--panel"))return;
   var nums=overlay.FindChildren("*","SpinBox",true,false).OfType<SpinBox>().ToArray();
   var btns=overlay.FindChildren("*","Button",true,false).OfType<Button>().ToArray();
   void Press(string name)=>btns.First(x=>x.Text==name).EmitSignal(BaseButton.SignalName.Pressed);
   var preview102=btns.OfType<CheckBox>().First(x=>x.Text.StartsWith("Live preview"));preview102.ButtonPressed=true;
   Assert(overlay.FindChildren("*","Label",true,false).OfType<Label>().Any(x=>x.Text.Contains("Projected start")),"creation projection");
   preview102.ButtonPressed=false;
   Press("Max All");Assert(nums.Take(7).All(x=>x.Value==100),"Max All");
   Press("Reset All");Assert(nums.Take(7).All(x=>x.Value==50),"Reset All");
   nums[7].Value=333;Press("Set All");Assert(nums.Take(7).All(x=>x.Value==333),"Set All");
   nums[0].Value=999;nums[8].Value=97;nums[9].Value=92;nums[10].Value=89;
   var picks=overlay.FindChildren("*","OptionButton",true,false).OfType<OptionButton>().ToArray();
   picks[3].Selected=1;picks[4].Selected=3;picks[5].Selected=2;
   if(args.Contains("--case=new106"))foreach(int k in new[]{0,1,3,4})((OptionButton)overlay.FindChild("Inborn106"+k,true,false)).Selected=1;
   Press("Save Template");Press("Roll Unlocked");Assert(nums[0].Value<=100,"roll unlocked");Press("Load Template");Assert(nums[0].Value==999,"creation template round trip");
   Press("Apply");
   if(args.Contains("--case=new106"))Assert(Current().Eyes!=SpecialEyes.None&&Current().Bone!=DaoBone.None&&Current().SoulNature!=SoulNature.None&&Current().Fate!=Fate.None,"106 new creation gifts");
   Assert(overlay==null && Current().Attributes.Strength==999&&Current().Attributes.Charm==333,"exact stats via Apply");
   Assert(Current().BloodlinePurity==97&&Current().Root.Affinities.First().Purity==89&&Current().Foundation==92&&Current().BattleTalent==3,"purities, foundation and talent");
   Assert(Problem(B)==null&&PointBuy.Remaining(B)<0,"overspend Normal");
   o.Free=false;Assert(Problem(B)!=null,"budget restored");o.Free=true;
   B.Difficulty=Difficulty.Impossible;o.Vows=false;Assert(Problem(B)!=null,"vow requirement restored");o.Vows=true;
   Assert(Problem(B)==null,"optional vows");B.Difficulty=Difficulty.Normal;
   Character Roll()=>(Character)screen.GetType().GetMethod("Bought",Flags).Invoke(screen,null);
   var originalBlood=B.Bloodline;
   foreach(var line in Bloodlines.All){
    B.Bloodline=line.Species;var rolled=Roll();
    if(rolled.Bloodline!=line.Species||rolled.BloodlinePurity!=97)throw new Exception("Bloodline "+line.Name);
   }
   B.Bloodline=originalBlood;
   Assert(true,"all "+Bloodlines.All.Length+" bloodlines rolled");
   foreach(var body in Physiques(B.Unlocked)){
    B.PhysiqueId=body.Id;
    if(Roll().PhysiqueId!=body.Id)throw new Exception("Physique "+body.Name);
   }
   B.PhysiqueId="ordinary";
   Assert(true,"all "+Physiques(B.Unlocked).Count()+" physiques rolled");
   Assert(SecretBodies.All.All(x=>B.Unlocked.Contains(x.PhysiqueId)),"secret bodies");
   B.PhysiqueId="asura_body";o.Dormant="ordinary";Update();
   Assert(Current().PhysiqueId=="asura_body"&&Current().DormantPhysiqueId=="ordinary","active and dormant physique");
   B.PhysiqueId="ordinary";o.Dormant="";B.Congenital=null;
   foreach(var t in Enum.GetValues<Trait>())if(!B.Traits.Any(x=>CharacterFactory.Opposed(x,t))&&B.Traits.Count<5)B.Traits.Add(t);
   Update();Assert(Field<Godot.HFlowContainer>("natureFlow").GetChildren().OfType<CheckBox>().Any(x=>!x.IsQueuedForDeletion()&&!x.ButtonPressed&&!x.Disabled),"trait picker beyond three");Assert(Current().Traits.Count==5&&Problem(B)==null,"five traits");
   Open();nums=overlay.FindChildren("*","SpinBox",true,false).OfType<SpinBox>().ToArray();
   foreach(var n in nums.Skip(11))n.Value=100;
   commit();Close();
   Assert(Current().Root.Affinities.Count==8&&Problem(B)==null,"eight root elements");
   if(System.IO.File.Exists(Slot(0)))throw new Exception("Test slot busy");Save(0);B.Attributes["Strength"]=1;Load(0);System.IO.File.Delete(Slot(0));
   Assert(Current().Attributes.Strength==999&&Current().Root.Affinities.Count==8,"preset round trip");
   if(args.Contains("--stack")){
    tab=4;Open();
    var select=overlay.FindChildren("*","Button",true,false).OfType<Button>().Where(x=>x.Text=="Select All").ToArray();
    foreach(var button in select)button.EmitSignal(BaseButton.SignalName.Pressed);
    commit();Close();
    var actor=Current();
    GD.Print("Extras ",actor.AscensionLines?.Length," + ",actor.AscensionBodies?.Length);
    Assert(actor.AscensionLines?.Length==42&&actor.AscensionBodies?.Length>75,"bulk selection");
    var allBodies=actor.AscensionBodies.Select(Cultivation.Sim.GameData.Physique).ToArray();
    var scale=Bloodlines.Strength(actor);
    Assert(actor.Attributes.Strength==999+Bloodlines.All.Sum(x=>(int)Math.Round(x.Attributes.GetValueOrDefault("Strength")*scale))+allBodies.Sum(x=>Math.Max(0,x.Strength)),"stacked Strength with cap bypass");
    Assert(Math.Abs(Bloodlines.Healing(actor)-(1+Bloodlines.All.Sum(x=>(x.Healing-1)*scale)))<1e-6,"healing");
    Assert(Math.Abs(Bloodlines.Travel(actor)-(1+Bloodlines.All.Sum(x=>Math.Max(0,x.Travel-1)*scale)))<1e-6,"travel");
    Assert(Bloodlines.Lifespan(actor)==Bloodlines.All.Sum(x=>(int)(x.Lifespan*scale)),"line lifespan");
    Assert(Bloodlines.ArtPower(actor,Element.Fire)>1&&Bloodlines.DaoInsight(actor,DaoPath.Time)>1&&Bloodlines.ResistsVenom(actor)&&BloodGifts.Ward(actor,Element.Fire)<1,"arts, dao, venom resistance, ward");
    var composite=actor.Physique;
    Assert(composite.LifespanYears==allBodies.Sum(x=>Math.Max(0,x.LifespanYears))&&composite.CultivationMultiplier>1&&composite.BreakthroughBonus>0&&composite.TribulationBonus>0,"physique lifespan, cultivation, breakthrough, tribulation");
    Assert(allBodies.SelectMany(x=>x.Tags).Where(Stacks.Positive).All(composite.Tags.Contains)&&composite.Tags.All(Stacks.Positive),"beneficial body tags");
    var elemental=allBodies.Where(x=>x.Affinity.HasValue&&x.Tags.Contains("elemental_arts")).ToArray();
    Assert(elemental.Length>1&&elemental.All(x=>Stacks.CombatArt(actor,x.Affinity.Value)>Bloodlines.ArtPower(actor,x.Affinity.Value)),"all elemental physique bonuses");
    int strength=actor.Attributes.Strength;
    actor.Attributes.Strength+=5;Assert(actor.Attributes.Strength==strength+5,"stat increases do not duplicate gifts");actor.Attributes.Strength-=5;
    Stacks.Recompute(actor);Stacks.Recompute(actor);Assert(actor.Attributes.Strength==strength,"idempotent bonus calculation");
    Save(0);Load(0);System.IO.File.Delete(Slot(0));Assert(Current().Attributes.Strength==strength&&Current().AscensionLines.Length==42,"stack preset");
    GD.Print("Totals: STR ",strength," / healing ",Bloodlines.Healing(actor)," / life ",Bloodlines.Lifespan(actor)+composite.LifespanYears," / tags ",composite.Tags.Count);
   }
   var expected=Current().Attributes.Strength;
   GD.Print("PASS ALL");
   if(args.Contains("--journey")){
    if(args.Contains("--high")){B.BeginAt=MajorRealm.DaoAncestor;Update();}
    if(args.Contains("--case=origin")){
     o.Journey=new LaunchSix{Enabled=true,Numbers=new(){{"Age",45},{"Lifespan",50000},{"Spirit stones",987654},{"Avatars",3},{"Equipment grade",5}},Picks=new(){{"Perfect Dao","All"},{"Spirit flame","All"},{"Golden Core","Sword"}},Flags=new(){"Body","Soul"}};
     tab=6;Open();var ui=overlay;ui.FindChildren("*","Button",true,false).OfType<Button>().First(x=>x.Text=="Apply").EmitSignal(BaseButton.SignalName.Pressed);Assert(overlay==null&&o.Journey.Enabled&&o.Journey.Numbers["Age"]==45,"journey form commit");Save(0);Load(0);System.IO.File.Delete(Slot(0));Assert(o.Journey.Enabled,"journey preset");
    }
    Run("Begin");if(args.Contains("--case=origin")){
     var born=Current();Assert(born.Avatars.Count==3&&born.AgeYears(Field<World>("world").Date)==45&&born.SpiritStones==987654&&born.Flame?.Natures.Count==11&&born.GoldenCore==CoreKind.Sword&&born.WeaponId!=null,"journey start applied");
    }GD.Print("After Begin ",Current().Attributes.Strength," realm ",Current().Realm," blood ",Current().BloodlinePurity);
    if(args.Contains("--live")){
     var game=Field<Node>("main").GetChildren().OfType<Control>().First(x=>x.GetType().Name=="GameScreen");
     Control Live(){
      game._Input(new InputEventKey{Keycode=Key.Insert,Pressed=true});
      var modal=(Control)game.GetType().GetField("overlay",Flags).GetValue(game);
      Assert(modal!=null&&modal.HasMeta("ascension_mod"),"Insert in GameScreen");
      return modal;
     }
     void Push(Control modal,string action){
      foreach(var x in modal.FindChildren("*","Button",true,false).OfType<Button>().Where(x=>x.Text==action).ToList())x.EmitSignal(BaseButton.SignalName.Pressed);
     }
     if(args.Contains("--case=cycle101")){
      int k=0;long total=0;
      void Cycle(){
       try{
        if(game.GetType().GetField("overlay",Flags).GetValue(game) is Control tutorial&&!tutorial.HasMeta("ascension_mod")){
         tutorial.GetType().GetMethod("Close").Invoke(tutorial,null);game.GetTree().CreateTimer(.12).Timeout+=Cycle;return;}
        if(k==400){GD.Print("PASS 200 menu cycles and 200 quick cycles. Mean menu build ms ",total/200);game.GetTree().Quit();return;}
        bool quick=k%2==1;var sw=System.Diagnostics.Stopwatch.StartNew();
        var input=new InputEventKey{Pressed=true,Keycode=quick?Key.F2:Key.Insert,ShiftPressed=quick&&config.ShiftQuick};
        GameInput(game,input);var active=(Control)game.GetType().GetField("overlay",Flags).GetValue(game);
        if(active==null||!active.HasMeta("ascension_mod"))throw new Exception("No menu");
        if(!quick)total+=sw.ElapsedMilliseconds;
        GameInput(game,input);k++;
        if(k%20==0)GD.Print("CYCLE ",k," managed MB ",GC.GetTotalMemory(false)/1048576," nodes ",game.GetTree().GetNodeCount());
        game.GetTree().CreateTimer(.02).Timeout+=Cycle;
       }catch(Exception ex){GD.PrintErr("FAIL cycle ",k," ",ex.Message);game.GetTree().Quit();}
      }
      Cycle();return;
     }
     var first=Live();Push(first,"Clear");Push(first,"Apply");
     Assert(Current().AscensionLines==null&&Current().AscensionBodies==null&&Current().Attributes.AscensionBonus==null,"live clear");
     int basic=Current().Attributes.Strength;
     var partial=Live();
     var lists=partial.FindChildren("*","TabContainer",true,false).OfType<TabContainer>().First().GetChildren().OfType<Control>().Where(x=>x.Name.ToString() is "Bloodlines" or "Physiques").SelectMany(x=>x.FindChildren("*","CheckBox",true,false)).OfType<CheckBox>().Where(x=>!x.Disabled&&x.TooltipText.Length>0).ToArray();
     lists[0].ButtonPressed=true;lists[^1].ButtonPressed=true;Push(partial,"Apply");
     Assert(Current().AscensionLines.Length==1&&Current().AscensionBodies.Length==1,"individual live picks");
     var second=Live();Push(second,"Select All");Push(second,"Apply");
     Assert(Current().Attributes.Strength==expected&&expected>basic,"live reapply without duplicates");
     if(args.Contains("--showlive")){
      game.GetTree().CreateTimer(0.65).Timeout+=()=>{
       var existing=(Control)game.GetType().GetField("overlay",Flags).GetValue(game);
              existing?.GetType().GetMethod("Close").Invoke(existing,null);
       game.GetTree().CreateTimer(0.15).Timeout+=()=>{
        bool quickTest=args.Contains("--case=quick9");
        var testKey=quickTest?Key.F2:Key.Insert;
        Input.ParseInputEvent(new InputEventKey{Keycode=testKey,ShiftPressed=quickTest&&config.ShiftQuick,Pressed=true});
        Input.ParseInputEvent(new InputEventKey{Keycode=testKey,ShiftPressed=quickTest&&config.ShiftQuick,Pressed=false});
        game.GetTree().CreateTimer(0.35).Timeout+=()=>{
         var menu=(Control)game.GetType().GetField("overlay",Flags).GetValue(game);
         if(menu==null||!menu.HasMeta("ascension_mod")){GD.PrintErr("FAIL Insert input");return;}
         if(quickTest){var wallet9=Current().SpiritStones;Push(menu,"+10k Stones");Assert(Current().SpiritStones==wallet9+10000&&menu.Name=="QuickMenu9","F2 and quick action");return;}
         GD.Print("PASS Insert through Godot input");
         if(args.Contains("--suite"))Suite(game,menu,args.Contains("--timecheck"));
         GD.Print("DISPLAY ",DisplayServer.WindowGetMode()," ",DisplayServer.WindowGetSize()," DPI ",DisplayServer.ScreenGetDpi());
        };
       };
      };
     }
    }
    var w=Field<World>("world");
    var payload=SaveSystem.Serialize(w);
    var legacy=System.Text.RegularExpressions.Regex.Replace(payload,@",?""Ascension(Qi|Shield|Rate|Immortal)"":(false|0)(?=[,}])","",System.Text.RegularExpressions.RegexOptions.IgnoreCase);
    legacy=legacy.Replace("{,","{");
    var copy=SaveSystem.Deserialize(legacy);
    Assert(!copy.Player.AscensionQi&&!copy.Player.AscensionImmortal&&!copy.Player.Body.AscensionShield&&copy.Player.AscensionRate==0&&!legacy.Contains("AscensionShield"),"defaults with v0.3 fields omitted");
    var saved=copy.Find(Current().Id);
    GD.Print("Restored ",saved.Attributes.Strength," / ",saved.Root.Affinities.Count," / ",saved.BloodlinePurity," / ",saved.Realm);
    Assert(saved.Attributes.Strength==expected&&saved.Root.Affinities.Count==8&&saved.BloodlinePurity==97&&saved.Realm==B.BeginAt,"world save round trip");
    if(args.Contains("--stack")){
     Assert(saved.AscensionLines.Length==42&&saved.AscensionBodies.Length==Current().AscensionBodies.Length&&saved.Physique.Tags.Count==Current().Physique.Tags.Count&&Bloodlines.Healing(saved)==Bloodlines.Healing(Current()),"restored stack effects");
    }
   }else {tab=args.Contains("--stack")?4:args.Contains("--gifts")?1:0;Open();}
  }catch(Exception ex){GD.PrintErr(ex.ToString());}
 }
}

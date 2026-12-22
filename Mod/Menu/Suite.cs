using Godot;
using Cultivation.Sim.Characters;
using Cultivation.Sim.Combat;
using Cultivation.Sim.Cultivation;
using Cultivation.Sim.Items;
using Cultivation.Sim.Professions;
using Cultivation.Sim.Systems;
using Cultivation.Sim.Worlds;
using Cultivation.Sim.Persistence;
namespace AscensionMenu;
public sealed partial class Editor {
 static void Suite(Control game,Control menu,bool timeCheck){
  void Verify(bool ok,string name){GD.Print((ok?"PASS ":"FAIL ")+name);}
  T Find<T>(string key)where T:Control=>(T)menu.FindChild(key,true,false);
  void Set(string key,double value)=>Find<SpinBox>(key).Value=value;
  void Push(string name)=>menu.FindChildren("*","Button",true,false).OfType<Button>().First(b=>!b.HasMeta("recent10")&&(b.HasMeta("page10")?b.GetMeta("page10").AsString():b.Text.Trim(' ','›'))==name).EmitSignal(BaseButton.SignalName.Pressed);
  void Query(string key,string q){
   var input=Find<LineEdit>(key+"Search");input.Text=q;input.EmitSignal(LineEdit.SignalName.TextChanged,q);
  }
  void Select(string id,int i){
   var pick=Find<OptionButton>(id);pick.Selected=i;pick.EmitSignal(OptionButton.SignalName.ItemSelected,i);
  }
  try{
   var w=(World)game.GetType().GetProperty("World").GetValue(game);
   var c=w.Player;
   var flags=menu.FindChildren("*","CheckBox",true,false).OfType<CheckBox>().Take(3).ToArray();
   foreach(var f in flags)f.ButtonPressed=true;
   Push("Apply Protection");
   var part=c.Body.Parts.First(p=>!p.Lost);
   var old=part.Integrity;
   Verify(c.Body.AscensionShield&&c.Body.Damage(w.Rng,part.DefId,200,true).Damage==0&&part.Integrity==old&&c.Body.DamageSpiritual(w.Rng,500).Count==0,"God Mode physical and spiritual");
   var fighter=new Combatant{C=c,MaxQi=100,Qi=12};
   Verify(fighter.Qi==100,"Infinite Qi");fighter.Qi=1;Verify(fighter.Qi==100,"Qi after spending");
   if(c.AscensionImmortal){
    LifeSystem.Kill(w,c,"test");Verify(c.Alive,"Immortality death");
    var birth=c.BirthDate;c.BirthDate=w.Date.AddYears(-c.Lifespan-1);LifeSystem.CheckLifespan(w,c);Verify(c.Alive,"Immortality age");c.BirthDate=birth;
   }else Verify(false,"Immortality");
   foreach(var f in flags)f.ButtonPressed=false;Push("Apply Protection");
   Verify(!c.Body.AscensionShield&&!c.AscensionImmortal&&fighter.Qi==1,"toggle off");
   foreach(var f in flags)f.ButtonPressed=true;Push("Apply Protection");
   Set("Stones",1234567);Set("Years",34);Push("Apply Resources");
   Verify(c.SpiritStones==1234567&&c.AgeYears(w.Date)==34,"age and stones");
   c.Body.Blood=75;Push("Heal Body");Verify(c.Body.Blood==100,"heal body");
   Set("PlayerStrength",1555);Push("Apply Attributes");Verify(c.Attributes.Strength==1555,"player stats");
   Push("Cultivation");var state=c.ActiveState;
   Set("Progress",40);Set("Foundation",95);Set("Rate",1);Push("Apply Cultivation");
   double gain=CultivationSystem.MonthlyQiGain(w,c);
   Set("Rate",7);Push("Apply Cultivation");
   double boosted=CultivationSystem.MonthlyQiGain(w,c);
   GD.Print("Monthly Qi ",gain," => ",boosted);
   Verify(gain>0&&Math.Abs(boosted-gain*7)<0.01,"cultivation multiplier");
   Verify(Math.Abs(state.Progress-0.4)<0.001&&state.Foundation==95,"foundation and progress");
   Select("PlayerRealm",(int)MajorRealm.QiCondensation);Set("PlayerStage",6);Push("Set Realm & Stage");
   Verify(state.Realm==MajorRealm.QiCondensation&&state.Stage==6,"realm and stage");
   Push("Instant Breakthrough");Verify(state.Realm==MajorRealm.FoundationBuilding&&state.Stage==1,"instant breakthrough");
   Push("Items");
   foreach(string category in new[]{"Material","Manual","Pill","Weapon"}){
    Query("Item",category+"   /");
    var box=Find<OptionButton>("ItemPick");
    if(box.ItemCount==0){GD.Print("No design: ",category);continue;}
    int total=c.Inventory.Sum(x=>x.Count);Set("Quantity",3);Push("Spawn Item");
    Verify(c.Inventory.Sum(x=>x.Count)==total+3,"spawn "+category);
   }
   Push("Skills");
   var art=w.Techniques.Values.First(x=>c.Knows(x.Id)==null);
   Query("Art",art.Name+"   •   G"+art.Grade+"   #"+art.Id);
   Set("Mastery",77);Push("Learn / Set Mastery");Verify(c.Knows(art.Id)?.Mastery==77,"teach art");
   Push("Master Known Techniques");Verify(c.Techniques.All(x=>x.Mastery==100),"master techniques");
   Set("SkillLevel",88);Push("Set Skill Level");Verify(c.Skill(Profession.Alchemy).Level==88,"profession skill");
   Push("NPCs");
   var npc=w.Living.First(x=>x!=c&&!x.IsBeast&&x.ActiveState!=null&&!x.AscensionImmortal);
   Query("Npc",npc.FullName+"   •   "+npc.RealmTitle+"   #"+npc.Id);
   Set("Opinion",75);Set("Trust",32);Set("NpcStones",98765);Set("NpcLuck",232);Select("NpcRealm",1);Set("NpcStage",2);
   Push("Apply NPC");Push("Apply NPC Attributes");
   Verify(npc.SpiritStones==98765&&npc.Attributes.Luck==232&&npc.OpinionOf(c.Id)==75&&npc.RelationTo(c.Id).Trust==32&&npc.ActiveState.Stage==2&&npc.ActiveState.Realm==MajorRealm.QiCondensation,"NPC edits");
   Verify(!npc.AscensionQi&&!npc.AscensionImmortal&&!npc.Body.AscensionShield&&npc.AscensionRate==0,"NPC isolation");
   Push("World & Time");Select("Era",4);Push("Apply Qi Era");
   Verify(w.QiEra==QiEra.Golden&&w.EraLevel==4,"world Qi era");
   var copy=SaveSystem.Deserialize(SaveSystem.Serialize(w));var p=copy.Player;
   Verify(p.AscensionQi&&p.Body.AscensionShield&&p.AscensionImmortal&&p.AscensionRate==7&&p.SpiritStones==1234567&&p.Attributes.Strength==1555&&copy.Find(npc.Id).OpinionOf(p.Id)==75&&p.Knows(art.Id)?.Mastery==100&&p.Inventory.Count==c.Inventory.Count,"v0.3 save round trip");
   if(OS.GetCmdlineUserArgs().Contains("--four"))TestFour(game,menu,w,c);
   if(timeCheck){
    var start=w.Date.TotalMonths;
    Set("Months",1);Push("Advance Time");
    game.GetTree().CreateTimer(2.5).Timeout+=()=>Verify(w.Date.TotalMonths==start+1,"advance time by one month");
   }else if(!OS.GetCmdlineUserArgs().Contains("--four"))Push("Character");
  }catch(Exception ex){GD.PrintErr("SUITE FAILED ",ex.ToString());}
 }
}

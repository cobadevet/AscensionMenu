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
public static partial class Stacks {
 public static bool Seat104(World w,string key,string kind)=>kind=="challenge"&&Has(P7(w),"Guard Dao Seats")&&DaoSeats.Holder(w,key)==P7(w);
 public static List<OccasionTrouble> Peace104(List<OccasionTrouble> n,World w,Occasion o,Character host){
  if(Has(host,"Peaceful Hosting"))n.Clear();
  return n;
 }
 public static void Invite104(World w,Occasion o,Invite inv){
  if(o.HostId==w.PlayerId&&Has(P7(w),"Welcome Personal Guests")&&!inv.Struck&&inv.PersonId is int id&&w.Find(id) is Character c&&c.Alive&&Occasions.MayAttend(w,c,o.Kind)&&c.InUpperRealm==P7(w).InUpperRealm){
   inv.SentId=id;inv.Answer=InviteAnswer.Comes;
  }
 }
 public static bool Drift104(World w)=>Has(P7(w),"No Friendship Decay");
 public static bool GriefBlock104(Character c)=>Has(c,"Prevent Mourning");
 public static int Consort104(int n,World w,Character c)=>n>0&&Has(c,"Extra Consort Slots")?Math.Max(n,100):n;
 public static long Gift104(long n,World w,Character c)=>Has(c,"Low Gift Expectations")?Math.Min(1,n):n;
 public static double Loss104(double n,World w,Character c)=>Has(c,"No Mourning Penalty")?1:n;
 public static double Secret104(double n,World w,Character h,Character a)=>Has(a,"Protect My Secrets")?0:n;
 public static double Talk104(double n,Character c)=>n*SixValue(c,"Dao discussion");
 public static double Assist104(double n,World w,Character c)=>n>1?1+(n-1)*SixValue(c,"Helper efficiency"):n;
 public static int Speed104(int n,World w,Faction f)=>w.PlayerId!=null&&f.LeaderId==w.PlayerId?Math.Max(1,(int)Math.Ceiling(n/SixValue(P7(w),"Recruitment speed"))):n;
 public static int Festival104(int n,World w,Occasion o)=>o.HostId==w.PlayerId&&Has(P7(w),"Grand Occasions")?Math.Max(n,100):n;
}
public sealed partial class Editor {
 sealed partial class Manager {
  void More104(Node p,string title,Action<VBoxContainer> build){
   var open=Check(p,title,false);open.TooltipText=Explain106(title)??("Expand to edit "+title+". Collapse to hide its controls.");
   var box=Add(p,new VBoxContainer{Visible=false});
   open.Toggled+=on=>{
    box.Visible=on;
    Empty(box);
    if(on)try{build(box);}catch(Exception ex){Empty(box);Note(box,ex.Message);}
   };
  }
  int Now104=>world.Date.TotalMonths;
  void Bonds104(Node p,Character x){
   More104(p,"Closeness & pins",b=>{
    Note(b,(Closeness.Line(world,hero,x)??"No recent contact")+"   /   Envy "+Envy.Level(world,x,hero));
    Switch(b,"No Friendship Decay","Stop yearly drift from time apart.");
    var years=Number(b,"Years apart","Apart104",Math.Max(0,Closeness.YearsUnseen(world,hero,x)),0,999);
    var envy=Number(b,"Their envy","Envy104",x.RelationTo(hero.Id).Envy,0,100);
    ActionButton(b,"Apply Contact History",()=>{
     var date=Math.Max(1,Now104+1-12*(int)years.Value);
     x.RelationTo(hero.Id).LastMet=hero.RelationTo(x.Id).LastMet=date;
     x.RelationTo(hero.Id).Envy=(int)envy.Value;return "Contact history updated.";});
    ActionButton(b,"Reconnect & Ease Envy",()=>{Closeness.Met(world,hero,x);Envy.Ease(world,x,hero,"reconciliation");x.RelationTo(hero.Id).Envy=0;return "Contact restored.";});
    ActionButton(b,"Send Letter",()=>Closeness.Write(world,hero,x));
    ActionButton(b,Pins.Pinned(hero,x)?"Unpin in Game":"Pin in Game",()=>Pins.Toggle(world,hero,x));
    ActionButton(b,"Import Game Pins to Favorites",()=>{int n=0;foreach(var c in Folk())if(Pins.Pinned(hero,c)&&Favorites9.Add(c.Id))n++;Store();return n+" favorites added.";});
    ActionButton(b,"Pin Favorite NPCs in Game",()=>{int n=0;foreach(int id in Favorites9)if(world.Find(id) is Character c&&c.Alive&&!Pins.Pinned(hero,c)&&Pins.CannotPin(hero,c)==null){Pins.Toggle(world,hero,c);n++;}return n+" pinned.";});
   });
   More104(p,"Secrets & trust",b=>{
    Switch(b,"Protect My Secrets","Stops random leaks about you. Deliberate disclosures still work.");
    foreach(var s in Secrets.About(world,x).Concat(Secrets.HeldBy(world,x)).Take(12))
     Note(b,$"{world.Find(s.HolderId)?.FullName} knows {s.Kind} about {world.Find(s.AboutId)?.FullName}"+(s.Oath?" • sworn":""));
    var options=Secrets.Confidable(world,hero,x);
    if(options.Count>0){
     var what=Pick(b,"My secret",options.Select(k=>Words(k)),0);
     var oath=Check(b,"Request secrecy",true);
     Risk(b,"Confide Selected Secret",()=>Secrets.Confide(world,hero,x,options[what.Selected],oath.ButtonPressed));
    }
    ActionButton(b,"Divine Secrets",()=>Secrets.Divined(world,hero,x)??"Nothing discovered.");
   });
   More104(p,"Sworn circle & reunions",b=>{
    var circle=Circles.Of(world,hero);
    var name=Add(b,new LineEdit{Text=circle?.Name??"Sworn Friends",MaxLength=36});
    if(circle==null){
     var third=Search(b,"Third104","Second companion",Folk().Where(c=>c!=hero&&c!=x),Who);
     Risk(b,"Found Circle Together",()=>Circles.Found(world,hero,new[]{x,Require(third())},name.Text));
    }else{
     Note(b,string.Join(", ",circle.Members.Select(id=>world.Find(id)?.FullName)));
     ActionButton(b,"Rename Circle",()=>Circles.Rename(world,hero,name.Text));
     Risk(b,"Invite to Circle",()=>Circles.Join(world,hero,x));
    }
    var years=Number(b,"Years from now","Promise104",10,1,1000);
    ActionButton(b,"Promise Reunion Here",()=>Reunions.Promise(world,hero,x,(int)years.Value,hero.LocationId));
    foreach(var r in Reunions.Of(world,hero).Where(r=>r.Members.Contains(x.Id)&&r.Month>Now104).Take(5)){
     Note(b,world.Map.Get(r.PlaceId).Name+" • "+(r.Month-Now104)+" months left");
     ActionButton(b,"Visit Reunion Site",()=>{Go(r.PlaceId);return "Travel complete.";});
     ActionButton(b,"Meet Next Month",()=>{if(r.Month<=Now104)return "Already due.";r.Month=Now104+1;r.Told=false;return "Reunion moved.";});
    }
   });
  }
  void Events104(Node p){
   More104(p,"Mourning & inspiration",b=>{
    var months=Number(b,"Mourning months","Grief104",Math.Max(0,hero.MourningUntil-Now104),0,12000);
    ActionButton(b,"Apply Mourning Duration",()=>{
     if(months.Value>0&&hero.Mourns==null)return "No one is currently mourned.";
     hero.MourningUntil=months.Value==0?0:Now104+(int)months.Value;
     if(months.Value==0)hero.Mourns=null;return "Mourning adjusted.";});
    ActionButton(b,"End Mourning",()=>{hero.MourningUntil=0;hero.Mourns=null;return "Mourning ended.";});
    ActionButton(b,"Grant Joy",()=>{Grief.Joy(world,hero,"a moment of peace");return "Joy granted.";});
    Switch(b,"Prevent Mourning","Prevent new mourning periods.");
    Switch(b,"No Mourning Penalty","Keep the story without the general mourning slowdown.");
   });
   More104(p,"Occasions & hosting",b=>{
    Switch(b,"Peaceful Hosting","Suppress new trouble at events you host.");
    Switch(b,"Welcome Personal Guests","Eligible personal invitees in your realm attend your events.");
    Switch(b,"Low Gift Expectations","Reduce your expected guest contribution to one stone.");
    Switch(b,"Grand Occasions","Set quality to 100 for events you host.");
    var mine=Occasions.OfPlayer(world,hero);
    if(mine!=null&&mine.HostId==hero.Id){
     Note(b,Occasions.PartsWords(world,mine));
     var spend=Number(b,"Budget in stones","Budget104",mine.Spend,0,1000000000);
     ActionButton(b,"Apply Hosting Budget",()=>Occasions.SetSpend(world,hero,mine,(long)spend.Value));
    }
    var next=world.Occasions.Where(o=>o.Month>=Now104).OrderBy(o=>o.Month).Take(8).ToList();
    if(next.Count==0)Note(b,"No upcoming occasions.");
    foreach(var o in next){
     Note(b,$"{o.Kind} • {world.Find(o.HostId)?.FullName} • in {o.Month-Now104} months • {o.Invites.Count} invited");
     ActionButton(b,"Visit "+world.Map.Get(o.PlaceId).Name,()=>{Go(o.PlaceId);return "Travel complete.";});
    }
   });
  }
  void House104(Node p){
   More104(p,"Recruitment search",b=>{
    var f=world.FactionOf(hero);
    if(f==null||f.LeaderId!=hero.Id){Note(b,"Lead a house to manage searches.");return;}
    var grade=EnumField(b,"Root standard",f.Recruiting?.Standard??f.RecruitStandard);
    if(f.Recruiting is RecruitSearch r){
     var left=Number(b,"Months remaining","Recruit104",Math.Max(1,r.EndMonth-Now104),1,12000);
     ActionButton(b,"Edit Current Search",()=>{if(f.Recruiting!=r)return "Refresh the search.";r.Standard=grade();r.EndMonth=Now104+(int)left.Value;return "Search updated.";});
     Risk(b,"Complete Search Now",()=>{if(f.Recruiting!=r||f.LeaderId!=hero.Id)return "Search changed.";f.Recruiting=null;return Recruiting.Arrive(world,f,grade(),hero);});
    }else{
     Note(b,Recruiting.Terms(world,f));
     ActionButton(b,"Set Root Standard",()=>{f.RecruitStandard=grade();return "Standard updated.";});
     Risk(b,"Start Paid Search",()=>Recruiting.Start(world,hero));
     Risk(b,"Recruit Instantly for Free",()=>f.LeaderId==hero.Id?Recruiting.Arrive(world,f,grade(),hero):"Leadership changed.");
    }
    Rates(b,"Recruitment speed");
   });
   More104(p,"House limits & tournaments",b=>{
    var f=world.FactionOf(hero);
    if(f==null||f.LeaderId!=hero.Id){Note(b,"Requires house leadership.");return;}
    var member=Search(b,"Title104","House member",world.Members(f.Id).Where(m=>m!=hero&&m.Alive),Who);
    Note(b,"Title • "+(SectWarfare.Titled(world,f)?.FullName??"None")+"   /   Protector • "+(SectWarfare.Protector(world,f)?.FullName??"None"));
    Risk(b,"Name Holy Son or Daughter",()=>SectWarfare.Name(world,hero,Require(member())));
    Risk(b,"Appoint Protector",()=>SectWarfare.Appoint(world,hero,Require(member())));
    Switch(b,"Extra Consort Slots","Raise an existing limit to at least 100.");
    var room=Number(b,"Empire room","Room104",f.EmpireRoom,0,9999);
    var kin=Check(b,"Kin keep",f.KinKeep);
    var year=Number(b,"Tournament year","Year104",f.TournamentYear,0,999999);
    ActionButton(b,"Apply House Rules",()=>{f.EmpireRoom=(int)room.Value;f.KinKeep=kin.ButtonPressed;f.TournamentYear=(int)year.Value;return "House updated.";});
    var low=EnumField(b,"Lowest realm",(MajorRealm)0);
    var high=EnumField(b,"Highest realm",hero.Realm);
    var prize=Number(b,"Prize","Prize104",500,1,100000000);
    Risk(b,"Call House Tournament",()=>HouseTournaments.Call(world,hero,low(),high(),(long)prize.Value));
   });
  }
  void Craft104(Node p){
   More104(p,"Crafting assistant",b=>{
    if(hero.WorkHelperId is int id)Note(b,"Current helper • "+world.Find(id)?.FullName);
    var who=Search(b,"Helper104","Find helper",Folk().Where(x=>x!=hero),Who);
    var craft=EnumField(b,"Profession",(Profession)0);
    ActionButton(b,"Ask for Assistance",()=>Helpers.Ask(world,hero,Require(who()),craft()));
    ActionButton(b,"Dismiss Assistant",()=>{Helpers.Dismiss(hero);return "Assistant dismissed.";});
    Rates(b,"Helper efficiency");
   });
   More104(p,"Material browser",b=>{
    var element=EnumField(b,"Element",(Element)0);
    var any=Check(b,"Include all elements",true);
    var quality=Number(b,"Minimum quality (%)","Quality104",0,0,100);
    var list=Add(b,new VBoxContainer());
    ActionButton(b,"Filter Carried Materials",()=>{
     Empty(list);int count=0;
     foreach(var i in hero.Inventory.Where(i=>i.Kind==ItemKind.Material&&(any.ButtonPressed||i.Element==element())&&i.Quality*100>=quality.Value))
      if(++count<=20)Note(list,$"{i.Name} ×{i.Count} • {i.Element} • {i.Quality:P0}");
     return count+" matches • showing up to 20.";},false);
   });
  }
  void Keeps104(Node p){
   More104(p,"Keepsakes",b=>{
    var items=hero.Inventory.Where(i=>i.Keepsake!=null).ToList();
    if(items.Count==0){Note(b,"No keepsakes in your inventory.");return;}
    var item=Search(b,"Keeps104","Find by name or giver",items,i=>i.Name+" • "+Keepsakes.Line(i));
    Risk(b,"Return Keepsake",()=>Keepsakes.Return(world,hero,Require(item())));
    Risk(b,"Remove Keepsake Mark",()=>{Require(item()).Keepsake=null;return "Mark removed.";});
   });
  }
  void Tasks104(Node p){
   More104(p,"Task book & deadlines",b=>{
    var tasks=TaskBook.Open(world,hero);
    if(tasks.Count==0){Note(b,"No open tasks.");return;}
    var t=Search(b,"Task104","Find task",tasks,x=>x.What+" • "+x.By+" • "+x.Reward);
    ActionButton(b,"Visit Task Location",()=>{
     var x=Require(t());if(x.PlaceId is not int id)return "No location.";
     if(TaskBook.CannotGo(world,hero,x) is string why)return why;
     Go(id);return "Travel complete.";});
    var delay=Number(b,"Extra months","Extra104",12,1,1200);
    ActionButton(b,"Extend Request or Rumour",()=>{
     var x=Require(t());int n=(int)delay.Value;
     if(x.Request!=null)x.Request.Expires=new GameDate(x.Request.Expires.TotalMonths+n);
     else if(x.Rumour!=null)x.Rumour.Expires+=n;
     else return "Only requests and rumours support extensions.";
     return "Deadline extended.";});
   });
  }
  void Simulation104(Node p){
   More104(p,"World population & travel waits",b=>{
    var simple=Check(b,"Simple lives",world.SimpleLives);
    var houses=Check(b,"Prevent new houses",world.NoNewHouses);
    ActionButton(b,"Apply Population Rules",()=>{world.SimpleLives=simple.ButtonPressed;world.NoNewHouses=houses.ButtonPressed;return "World rules updated.";});
    var waiting=world.Movers.Where(m=>m.WaitsUntil>Now104).ToList();
    if(waiting.Count==0){Note(b,"No waiting travelers.");return;}
    var target=Search(b,"Wait104","Waiting travelers",waiting,m=>m.Name+" • "+m.Kind+" • "+(m.WaitsUntil-Now104)+" months");
    ActionButton(b,"End Selected Wait",()=>{Require(target()).WaitsUntil=Now104;return "Wait ended.";});
   });
  }
  void Avatar104(Node p,Func<Avatar> selected){
   More104(p,"Avatar realm & orders",b=>{
    if(selected() is not Avatar a){Note(b,"Select an avatar first.");return;}
    Note(b,$"{a.Name} • {Avatars.RealmOf(hero,a)} • {a.DaoQueue.Count} queued • {a.Carried.Count(i=>i.Kind==ItemKind.Gu)} Gu");
    var realm=EnumField(b,"Retained realm",a.KeptRealm);
    string Change(Action edit){
     if(hero.AvatarControl!=null||selected()!=a||!hero.Avatars.Contains(a))return "Return to your body and reopen this section.";
     edit();return "Avatar updated.";
    }
    ActionButton(b,"Set Retained Realm",()=>Change(()=>a.KeptRealm=realm()));
    ActionButton(b,"Sync to Shared Realm",()=>Change(()=>a.KeptRealm=Avatars.RealmOf(hero)));
    ActionButton(b,"Reset Realm Floor",()=>Change(()=>a.KeptRealm=default));
    ActionButton(b,"Clear Avatar Dao Queue",()=>Change(()=>a.DaoQueue.Clear()));
    ActionButton(b,"Restore Carried Gu",()=>Change(()=>{foreach(var i in a.Carried.Where(i=>i.Kind==ItemKind.Gu))i.Integrity=100;}));
   });
  }
 }
}
using Cultivation.Sim.Characters;
using Cultivation.Sim.Cultivation;
using Cultivation.Sim.Persistence;
using Godot;
using Cultivation.Sim.Systems;
using Meridian;
using Meridian.UI;

namespace AscensionCompanion;

public sealed class Companion : Mod
{
    public override void OnLoad()
    {
        Ui.AddPage(Manifest.Id, "Ascension Menu", "Ascension", Build,
            "Live edits affect your next save. Keep a separate slot. Select a section below.");
        Log.Info("Ascension Menu Companion registered.");
    }

    static Character? Player => Game.Player is { Alive: true } c ? c : null;

    static void Change(Action<Character> edit)
    {
        if (Game.Version != "0.14.9" || Player is not { } c || SaveSystem.WritingOut)
        {
            Ui.Toast("Load a living character on 0.14.9 and wait for saving to finish.");
            return;
        }
        edit(c);
        Game.RefreshScreen();
    }

    static void Build(PageBuilder page)
    {
        if (Game.Version != "0.14.9")
        {
            page.Section("Version check").Text(() => $"Requires 0.14.9. Detected {Game.Version}.");
            return;
        }
        page.RequiresJourney();
        var main = page.Section("Character");
        main.Text(() => Player is { } c ? $"{c.FullName} • {c.RealmTitle} • {c.Root.Describe()}" : "Load a journey.");
        main.Button("Full editor", "Requires the separate Ascension Menu installation. Close game dialogs first.", "Open", OpenFull);
        void Field(SectionBuilder section, string title, int low, int high,
            Func<Character,double> get, Action<Character,int> set)
        {
            section.Number(title, "Enter a value and apply.", low, high,
                () => Player is { } c ? get(c) : 0, n => {
                    if (double.IsFinite(n)) Change(c => set(c, (int)Math.Clamp(Math.Round(n),low,high)));
                });
        }

        Field(main,"Spirit stones",0,1000000000,c=>c.SpiritStones,(c,n)=>c.SpiritStones=n);
        Field(main,"Dao heart",0,100,c=>c.DaoHeart,(c,n)=>c.DaoHeart=n);
        Field(main,"Karma",-1000000,1000000,c=>c.Karma,(c,n)=>c.Karma=n);
        Field(main,"Fame",0,1000000,c=>c.Fame,(c,n)=>c.Fame=n);
        Field(main,"Infamy",0,1000000,c=>c.Infamy,(c,n)=>c.Infamy=n);

        var stats = page.Section("Attributes", "Base values. The game's current caps apply.");
        foreach (var name in Cultivation.Sim.Characters.Attributes.Names)
            Field(stats,name,1,1000,c=>c.Attributes.Own(name),(c,n)=>{
                var a=c.Attributes;
                a.Add(name, Math.Min(n,a.Max(name))-a.Own(name));
            });

        var roots = page.Section("Spiritual roots", "Adjust existing affinities together.");
        roots.Button("Purity", "Set every current root to 100%.", "Maximize",
            () => Change(c => { foreach (var a in c.Root.Affinities) a.Purity=100; }));

        var dao = page.Section("Dao", "Devotion limits still apply.");
        var paths=Enum.GetValues<DaoPath>();
        dao.ChoiceAction("Master a path", "Open its concepts and set level to 100.",
            paths.Select(d=>d.ToString()).ToArray(),"Master",i=>{
                if ((uint)i < paths.Length) Change(c=>{
                    DaoConcepts.OpenEvery(c,paths[i]);
                    c.SetDao(paths[i],100);
                });
            });
        dao.Button("Study queue","Remove pending Dao studies.","Clear",()=>Change(c=>c.DaoQueue.Clear()));
        var social=page.Section("Relationships");
        social.Button("Mourning","End your current mourning period.","End",
            ()=>Change(c=>{c.Mourns=null;c.MourningUntil=0;}));
    }

    static void OpenFull()
    {
        var method=AppDomain.CurrentDomain.GetAssemblies()
            .FirstOrDefault(a=>a.GetName().Name=="AscensionMenu")?
            .GetType("AscensionMenu.Editor")?.GetMethod("GameInput");
        if (method==null || Player==null)
        {
            Ui.Toast("Full editor unavailable. The Companion controls work independently.");
            return;
        }
        Ui.Close();
        Callable.From(()=>{
            using var key=new InputEventKey { Keycode=Key.Insert, Pressed=true };
            Input.ParseInputEvent(key);
        }).CallDeferred();
    }
}

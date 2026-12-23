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
        if (Game.Version != "0.14.11" || Player is not { } c || SaveSystem.WritingOut)
        {
            Ui.Toast("Load a living character on 0.14.11 and wait for saving to finish.");
            return;
        }
        edit(c);
        Game.RefreshScreen();
    }

    static void Build(PageBuilder page)
    {
        if (Game.Version != "0.14.11")
        {
            page.Section("Version check").Text(() => $"Requires 0.14.11. Detected {Game.Version}.");
            return;
        }
        page.RequiresJourney();
        var main = page.Section("Character");
        main.Text(() => Player is { } c ? $"{c.FullName} • {c.RealmTitle} • {c.Root.Describe()}" : "Load a journey.");
        main.Button("Full editor", "Requires the separate Ascension Menu installation. Close game dialogs first.", "Open", OpenFull);
        void Field(SectionBuilder section, string title, int low, int high,
            Func<Character,double> get, Action<Character,int> set)
        {
            var hint = title switch {
                "Spirit stones" => "Set your balance. This replaces the total instead of adding stones.",
                "Dao heart" => "Set current Dao Heart between 0 and 100.",
                "Karma" => "Replace your karma total. Negative values are allowed.",
                "Fame" => "Set your fame without changing infamy.",
                "Pill toxicity" => "Replace stored toxicity from 0 to 100. This leaves pill tolerance unchanged.",
                "Infamy" => "Set your infamy without changing fame.",
                _ => $"Set base {title} before bonuses. Your current attribute cap still applies."
            };
            section.Number(title, hint, low, high,
                () => Player is { } c ? get(c) : 0, n => {
                    if (double.IsFinite(n)) Change(c => set(c, (int)Math.Clamp(Math.Round(n),low,high)));
                });
        }

        Field(main,"Spirit stones",0,1000000000,c=>c.SpiritStones,(c,n)=>c.SpiritStones=n);
        Field(main,"Dao heart",0,100,c=>c.DaoHeart,(c,n)=>c.DaoHeart=n);
        Field(main,"Karma",-1000000,1000000,c=>c.Karma,(c,n)=>c.Karma=n);
        Field(main,"Fame",0,1000000,c=>c.Fame,(c,n)=>c.Fame=n);
        Field(main,"Infamy",0,1000000,c=>c.Infamy,(c,n)=>c.Infamy=n);

        var pills = page.Section("Pill Management", "Reset and Purge clear stored values immediately.");
        pills.Text(() => Player is { } c
            ? $"Tolerance entries {c.PillTolerance.Count}  •  Toxicity {c.PillToxin:0.##}/100  •  Toxin-adjusted potency {PillToxicity.Factor(c)*100:0.#}%  •  Breakthrough penalty {PillToxicity.BreakthroughPenalty(c)*100:0.#}%"
            : "Load a journey.");
        pills.Button("Reset Pill Tolerance", "Clear all recorded doses once.", "Reset", () => Change(c => c.PillTolerance.Clear()));
        Field(pills,"Pill toxicity",0,100,c=>c.PillToxin,(c,n)=>c.PillToxin=n);
        pills.Button("Purge Pill Toxicity", "Remove existing pill toxins once.", "Purge", () => Change(c => c.PillToxin = 0));

        // The standalone installer supplies the saved rule list and both simulation hooks.
        var rules = typeof(Character).GetProperty("ModFive");
        var hooks = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault(a => a.GetName().Name == "AscensionMenu")?.GetType("AscensionMenu.Stacks");
        if (rules?.PropertyType == typeof(string[]) && rules.CanWrite &&
            hooks?.GetMethod("NoTolerance105") != null && hooks.GetMethod("NoToxin105") != null)
        {
            string[] Read(Character c) => rules.GetValue(c) as string[] ?? [];
            void Rule(string key, string help) => pills.Toggle(key, help,
                () => Player is { } c && Read(c).Contains(key),
                on => Change(c => {
                    var values = Read(c).ToHashSet();
                    if (on) values.Add(key); else values.Remove(key);
                    rules.SetValue(c, values.ToArray());
                }));
            Rule("No Pill Tolerance", "Ignore stored doses and prevent new counts.");
            Rule("No Pill Toxicity", "Block new toxins and suppress penalties while toxins decay.");
        }
        else pills.Text(() => "Install the full v1.0.7 editor before Meridian to enable both switches.");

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

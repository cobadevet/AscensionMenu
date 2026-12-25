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
        Log.Info("Ascension Menu registered.");
    }

#if FULL_MERIDIAN
    // Native properties keep standalone round trips working. Keep a separate
    // per-character recovery snapshot when a save travels through vanilla.
    static readonly System.Reflection.PropertyInfo[] Extras=typeof(Character).GetProperties()
        .Where(p=>p.CanRead && p.CanWrite && (p.Name.StartsWith("Ascension",StringComparison.Ordinal)||p.Name.StartsWith("Mod",StringComparison.Ordinal)) && p.GetMethod?.DeclaringType==typeof(Character) && typeof(Character).GetField("_"+p.Name,System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance)!=null).ToArray();
    public override void OnSaving(Cultivation.Sim.Worlds.World world){
        if(world.PlayerId==null||world.Player is not {} hero)return;
        var bag=Data.Of(hero);
        foreach(var prop in Extras)
            bag.Set("hero."+prop.Name,System.Text.Json.JsonSerializer.Serialize(prop.GetValue(hero),prop.PropertyType));
    }
    static void Recover(){
        if(Player is not {} hero || SaveSystem.WritingOut)return;
        var data=ModData.For("cobadevet.ascensionmenu").Of(hero);
        var pending=Extras.Where(p=>data.Has("hero."+p.Name)).Select(p=>(p,val:System.Text.Json.JsonSerializer.Deserialize(data.Get<string>("hero."+p.Name,"null"),p.PropertyType))).ToArray();
        foreach(var pair in pending)pair.p.SetValue(hero,pair.val);
        Game.RefreshScreen(); Ui.Toast(pending.Length==0?"No recovery snapshot found.":"Restored saved character modifiers. Reopen the editor.");
    }
#endif
    static Character? Player => Game.Player is { Alive: true } c ? c : null;

    static void Change(Action<Character> edit)
    {
        if (Game.Version != "0.14.13" || Player is not { } c || SaveSystem.WritingOut)
        {
            Ui.Toast("Load a living character on 0.14.13 and wait for saving to finish.");
            return;
        }
        edit(c);
        Game.RefreshScreen();
    }

    static void Build(PageBuilder page)
    {
        if (Game.Version != "0.14.13")
        {
            page.Section("Version check").Text(() => $"Requires 0.14.13. Detected {Game.Version}.");
            return;
        }
        page.RequiresJourney();
        var main = page.Section("Character");
        main.Text(() => Player is { } c ? $"{c.FullName} • {c.RealmTitle} • {c.Root.Describe()}" : "Load a journey.");
        main.Button("Full editor", "Open the full Ascension Menu. Close other dialogs first.", "Open", OpenFull);
#if FULL_MERIDIAN
        main.Button("Recover modifiers", "Replace hero modifiers with the last Meridian snapshot. Save to another slot first. Reopen the menu afterward.", "Restore", Recover);
        main.Button("Save data", "Check which extra character values are backed up with this journey.", "Check",()=>{if(Player is {} c) Ui.Toast(Extras.Count(p=>ModData.For("cobadevet.ascensionmenu").Of(c).Has("hero."+p.Name))+" saved modifier fields");});
#endif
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
        else pills.Text(() => "Install the full v1.0.8 editor before Meridian to enable both switches.");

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

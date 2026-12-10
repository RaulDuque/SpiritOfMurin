using System.Collections.Generic;
using System.Linq;
using Godot;
using SpiritOfMurin.Elements;
using SpiritOfMurin.Characters;
using SpiritOfMurin.Caves;
using SpiritOfMurin.Creatures;
using SpiritOfMurin.Items;
using SpiritOfMurin.Progression;
using SpiritOfMurin.Save;
using SpiritOfMurin.Audio;
using SpiritOfMurin.Combat;
using SpiritOfMurin.Vale;
using SpiritOfMurin.Game;

namespace SpiritOfMurin.Plains;

public partial class PlainsGame
{
    // the animal of a track (the Rastreamento variety)
    private static string TrackKind(TrackPrint t) => t.Hoof ? "boar" : t.FoxPaw ? "fox" : t.HawkMark ? "hawk" : t.WolfPaw ? "wolf" : t.DeerHoof ? "deer" : "rabbit";

    /// <summary>A strike of the tool in hand on an element: work, refusal or nothing (decor). Returns what happened.</summary>
    public WorkResult StrikeElement(WorldElement e)
    {
        var tool = ToolInHand;
        if (tool != null && HandBroken && e.Def.Tools.Contains(tool.Kind))
        {
            // T18b: a broken tool refuses the work (nothing is spent, the element is untouched)
            Sfx?.Play(e.Def.Family == "rocha" ? "stone" : "parry");
            if (Time.GetTicksMsec() - _refusedAt > 1500) { _refusedAt = Time.GetTicksMsec(); Hud.Toast($"{UnitName(HandUnitNow!)} está quebrada: conserte na fogueira acesa ou com a Pedra de Amolar."); }
            return WorkResult.WrongTool;
        }
        // T18b + T05b: the reserve unit that took the hand in the middle of a swing only strikes from the next swing on
        if (tool != null && SwappedThisSwing(_lastSwing)) return WorkResult.NotWorkable;
        float workBefore = e.Work;
        string kind = tool?.Kind ?? ""; float power = tool?.Power ?? 1;
        // T05b: cost, work and wear are one decision, taken only for a strike that will really work the target (pure probe first)
        ToolKiStrike? ks = null;
        var probe = ResourceRules.Strike(e.Def, e.Work, kind, power);
        if (tool != null && probe.Result is WorkResult.Worked or WorkResult.Depleted)
        {
            var k = ToolKiForStrike(_lastSwing, e.Def.Family, e.Def.Toughness - e.Work, tool);
            ks = k; power = k.Power;
        }
        var res = e.Strike(kind, power, Player.GlobalPosition);
        bool rock = e.Def.Family == "rocha";
        if (res is WorkResult.Worked or WorkResult.Depleted) TrainWork(e, e.Work - workBefore, res == WorkResult.Depleted); // T20: the work really taken off (the Ki finishes sooner, never adds practice)
        if (res is WorkResult.Worked or WorkResult.Depleted && e.Work > workBefore)
        {
            if (ks is { Reinforced: true }) PayToolKi(_lastSwing); // T05b: the Ki of a reinforced strike that worked
            WearHandOnce(_lastSwing, ks?.Wear ?? HandPerUse); // T18b: only a strike with real work wears the tool (T05b: the reinforced wear in place of the plain one)
        }
        switch (res)
        {
            case WorkResult.Worked:
                SaveWork(e); // T11: a cave's vein keeps its work in its place's memory
                Sfx?.Play(rock ? "stone" : "hit");
                break;
            case WorkResult.WrongTool:
                Sfx?.Play(rock ? "stone" : "parry");
                // T10: the shovel on a rock says what to do: a vein is the pickaxe's (and how to get it in hand); plain rock and wood are not for it
                string refusal = tool?.Kind == "pa" ? (rock && e.Def.Veined ? "O veio está exposto. Use a picareta." + PickaxeHint() : rock ? "Rocha dura demais para a pá." : "A pá não corta madeira.")
                    : e.Def.Refusal.Length > 0 ? e.Def.Refusal : $"{e.Def.Name}: essa ferramenta não serve.";
                if (ToolKiOn) { refusal += HudSettings.Current.ToolKi.NothingSpent; ToolKiSaid(_lastSwing); } // T05b
                if (Time.GetTicksMsec() - _refusedAt > 1500) { _refusedAt = Time.GetTicksMsec(); Hud.Toast(refusal); }
                break;
            case WorkResult.NotWorkable when rock && tool?.Kind == "picareta":
                Sfx?.Play("stone");
                if (ToolKiOn) ToolKiSaid(_lastSwing); // T05b
                if (Time.GetTicksMsec() - _refusedAt > 1500) { _refusedAt = Time.GetTicksMsec(); Hud.Toast("Esta pedra não tem veio: procure uma rocha com o veio claro à vista." + (ToolKiOn ? HudSettings.Current.ToolKi.NothingSpent : "")); }
                break;
        }
        return res;
    }

    /// <summary>
    /// T20: Lenhador / Minerador from a strike: the work it really removed (limited to what was left, so a vein half mined
    /// and finished later never counts twice; a better tool or the Ki only finishes it sooner), the finishing bonus when it
    /// fell and the variety bonus the first time of its species. A strike that did no work never gets here.
    /// </summary>
    private void TrainWork(WorldElement e, float work, bool finished)
    {
        if (Data.SkillOfFamily(e.Def.Family) is not { } skill) return;
        var sp = Data.SkillPractice;
        float done = Mathf.Max(0, work) * sp.PerWork;
        float amount = done + (finished ? sp.FinishBonus : 0);
        string reason = finished ? $"{e.Def.Name} {(e.Def.Family == "rocha" ? "esgotado" : "derrubado")} ({SkillNum(done)} do golpe + {SkillNum(sp.FinishBonus)} ao terminar)"
            : $"golpe em {e.Def.Name} ({SkillNum(e.Work)}/{SkillNum(e.Def.Toughness)} do trabalho)";
        Train(skill, amount, null, e.Def.Identity, reason, quiet: !finished);
    }

    // the strike that used an element up: its materials, once (the work is saved as full, so it never gives again)
    private void OnElementUsedUp(WorldElement e)
    {
        SaveWork(e);
        OnVeinMinedOut(e); // T10: a vein uncovered by the shovel empties its hole
        // T20: the Lenhador / Minerador grade adds to the yield (plains_progression.json → skills.<id>.extra_yield, bonus_chance)
        string? craft = Data.SkillOfFamily(e.Def.Family);
        int craftGrade = craft != null ? Skills.Grade(craft) : 0;
        var got = ResourceRules.Yield(e.Def, SeedInUse, e.PlaceId, Stats.Total("sor"), craft != null ? SkillDef.ByGrade(Data.Skill(craft).BonusChance, craftGrade) : 0);
        int extra = craft != null ? SkillDef.ByGrade(Data.Skill(craft).ExtraYield, craftGrade) : 0;
        if (extra > 0 && e.Def.Drops.Count > 0)
        {
            string main = e.Def.Drops[^1].Item; // the last drop is the main one: the log of a tree, the ore of a vein
            int at = got.FindIndex(x => x.Item == main);
            if (at >= 0) got[at] = (got[at].Item, got[at].Count + extra); else got.Add((main, extra));
        }
        var parts = new List<string>();
        foreach (var (item, count) in got)
        {
            Inventory.Add(item, count);
            Feed.Add("item:" + item, Catalog.Get(item).Name, count);
            bool bonus = e.Def.Bonus.Any(b => b.Item == item);
            parts.Add($"+{count} {Catalog.Get(item).Name}{(bonus ? " (achado!)" : "")}");
        }
        Sfx?.Play(e.Def.Family == "rocha" ? "stone" : e.Def.Family == "arvore" ? "gate" : "pickup");
        Hud.Toast($"{e.Def.Name}: " + (parts.Count > 0 ? string.Join(" · ", parts) : "nada aproveitável."));
        LastYield = got;
        if (e.Def.Xp > 0) GainXp(e.Def.Xp, e.Def.Name, quiet: true);
        CheckNewRecipes();
        RefreshRows();
    }

    /// <summary>What the last used-up element gave (checks).</summary>
    public List<(string Item, int Count)> LastYield { get; private set; } = new();

    // ------------------------------------------------------------------ interaction

    /// <summary>The nearest thing E can act on, or null.</summary>
    /// <summary>Everything E can act on within reach now, nearest first (the trail's prints a little behind, as before).</summary>
    public List<Node2D> Interactables()
    {
        // P3: the scan below reads every child of the objects layer (thousands); it ran three times per physics step
        // (the chosen target, the prompt, the hints). Now once per step while the swordsman stays put; a node used or
        // freed since is dropped from the kept list.
        ulong frame = Engine.GetPhysicsFrames();
        Vector2 me = Player.GlobalPosition;
        if (_interactFrame == frame && _interactAt.DistanceSquaredTo(me) < 1f && _interactObjects == ActiveObjects)
        {
            var kept = new List<Node2D>(_interactList.Count);
            foreach (var n in _interactList) if (IsInstanceValid(n) && !n.IsQueuedForDeletion()) kept.Add(n);
            return kept;
        }
        _interactList = ScanInteractables();
        _interactFrame = frame;
        _interactAt = me;
        _interactObjects = ActiveObjects;
        return new List<Node2D>(_interactList);
    }

    private ulong _interactFrame = ulong.MaxValue;
    private Vector2 _interactAt;
    private Node? _interactObjects;
    private List<Node2D> _interactList = new();

    private List<Node2D> ScanInteractables()
    {
        var found = new List<(Node2D N, float Score)>();
        foreach (var n in ActiveObjects.GetChildren())
        {
            if (n is SpiritOfMurin.Dungeons.IPlaceUse pu) // T12: a chest, the shortcut's door, a trap to disarm, the glint, the mark on the wall
            {
                var pn = (Node2D)n;
                float pd = pn.GlobalPosition.DistanceTo(Player.GlobalPosition);
                if (!pn.IsQueuedForDeletion() && (pu.Usable || n is SpiritOfMurin.Dungeons.ShortcutDoor) && pd <= InteractRadius + pu.UseReach) found.Add((pn, pd));
                continue;
            }
            if (n is CaveMouthNode or CaveExit or CaveSeal or CaveReward) // T11: a mouth, the exit, the seal, the dead end's reward
            {
                var cn = (Node2D)n;
                float cd = cn.GlobalPosition.DistanceTo(Player.GlobalPosition);
                if (!cn.IsQueuedForDeletion() && cd <= InteractRadius + (n is CaveSeal ? 22 : 10)) found.Add((cn, cd));
                continue;
            }
            if (n is Turtle tt) { if (!tt.IsQueuedForDeletion() && HerbInReach(tt)) found.Add((tt, tt.GlobalPosition.DistanceTo(Player.GlobalPosition))); continue; } // T08b: the Musgo-Antigo's herb
            if (n is DigSite ds) { if (!ds.IsQueuedForDeletion() && ds.Interactable && ds.GlobalPosition.DistanceTo(Player.GlobalPosition) <= InteractRadius) found.Add((ds, ds.GlobalPosition.DistanceTo(Player.GlobalPosition) + 6)); continue; } // T10: a sign to examine, a find to pick up (a herb or a print beside it keeps the T06 choice)
            if (n is not (Pickup or Carcass or TrackPrint or Campfire or MeditationMat) || n.IsQueuedForDeletion()) continue;
            var nd = (Node2D)n;
            float reach = n is Campfire or MeditationMat ? InteractRadius + 12 : InteractRadius;
            float d = nd.GlobalPosition.DistanceTo(Player.GlobalPosition);
            if (d <= reach) found.Add((nd, d + (n is TrackPrint ? 10 : 0)));
        }
        // one print per trail (the nearest): two prints of the same trail are one choice, not two "pegada" in the list
        var seen = new HashSet<string>();
        return found.OrderBy(f => f.Score).Where(f => f.N is not TrackPrint tp || seen.Add(tp.TrailId)).Select(f => f.N).ToList();
    }

    /// <summary>The target E acts on now: the chosen one among <see cref="Interactables"/> (the nearest unless the wheel chose another).</summary>
    public Node2D? ChosenTarget()
    {
        var list = Interactables();
        var ids = new List<string>(list.Count);
        foreach (var n in list) ids.Add(n.GetInstanceId().ToString());
        Choice.Update(ids);
        string chosen = Choice.Chosen;
        foreach (var n in list) if (n.GetInstanceId().ToString() == chosen) return n; // the first one, as FirstOrDefault gave
        return null;
    }

    /// <summary>What a target is called in the list ("erva", "pegada", "carcaça de coelho"…).</summary>
    public string TargetName(Node2D n) => n switch
    {
        Pickup { ItemId: "moedas" } => "bolsinha de moedas",
        Pickup { ItemId: "grama_sangue" } => "erva",
        Pickup { ItemId: "raiz_amarga" } => "raiz",
        Pickup p => Catalog.Get(p.ItemId).Name.ToLowerInvariant(),
        Carcass c => c.Kind switch
        {
            "boar" => c.Rare ? "carcaça de Javali Casca-de-Ferro" : "carcaça de javali", "pheasant" => c.Rare ? "carcaça de Faisão Cauda-de-Fogo" : "carcaça de faisão",
            "viper" => c.Rare ? "carcaça de Víbora Jade" : "carcaça de víbora", "turtle" => c.Rare ? "carcaça de Tartaruga Musgo-Antigo" : "carcaça de tartaruga",
            "grasshopper" => "carcaça de gafanhoto", "mantis" => "carcaça de Louva-a-Deus Jade",
            "fox" => c.Rare ? "carcaça de Raposa Prateada" : "carcaça de raposa",
            "deer" => c.Rare ? "carcaça do Cervo de Cristal" : "carcaça de cerva", "deer_fawn" => "carcaça de filhote de cervo",
            "deer_stag" => c.Rare ? "carcaça do Cervo de Cristal" : "carcaça de cervo",
            "hawk" => c.Rare ? "carcaça de Falcão Asas-de-Nuvem" : "carcaça de falcão",
            "duck" => c.Rare ? "carcaça de Pato-de-Jade" : "carcaça de pato",
            "wolf" => "carcaça de lobo", "wolf_alpha" => c.Rare ? "carcaça do Alfa Carmesim" : "carcaça do Lobo Alfa",
            _ => c.Rare ? "carcaça de Coelho Lunar" : "carcaça de coelho",
        },
        Turtle => "erva no casco",
        DigSite ds => ds.CanExamine ? "pista no chão" : FindName(ds.Record?.FindNow ?? DigFind.Nothing).ToLowerInvariant(), // T10
        TrackPrint => "pegada",
        Campfire => "fogueira",
        MeditationMat => "esteira",
        SpiritOfMurin.Dungeons.DungeonStairs => "subida", // T12
        SpiritOfMurin.Dungeons.IPlaceUse pu => pu.UseName, // T12
        CaveSeal { Guided: true, Opened: true } => "descida",
        CaveMouthNode cm => $"entrada da {cm.Mouth.Name}", CaveExit => "saída", CaveSeal => "passagem fechada", CaveReward => "algo brilhando", // T11
        _ => n.Name,
    };

    public Node2D? NearestInteractable()
    {
        Node2D? best = null; float bestD = float.MaxValue;
        foreach (var n in ActiveObjects.GetChildren())
        {
            if (n is not (Pickup or Carcass or TrackPrint or Campfire or MeditationMat) || n.IsQueuedForDeletion()) continue;
            var nd = (Node2D)n;
            // a print only wins when it is clearly closer (10 px): a carcass, a plant or the fire beside a
            // trail's last prints must not be shadowed by them
            // the campfire and the mat are wider than a pebble, and the fire's base is solid: reach them from a bit farther
            float reach = n is Campfire or MeditationMat ? InteractRadius + 12 : InteractRadius;
            float d = nd.GlobalPosition.DistanceTo(Player.GlobalPosition), score = d + (n is TrackPrint ? 10 : 0);
            if (d <= reach && score <= bestD) { bestD = score; best = nd; }
        }
        return best;
    }

    private bool Blade => Player.Equipped != Player.Weapon.None;

    /// <summary>The nearest standing workable element within reach of the feet (≈ 30 px), or null.</summary>
    public WorldElement? NearestWorkable()
    {
        if (InVillageRoom) return null;
        WorldElement? best = null; float bestD = 30;
        Vector2 at = Player.GlobalPosition;
        foreach (var n in GetTree().Cached("elements"))
            if (n is WorldElement { State: ElementState.Standing } e && e.Def.Workable)
            {
                // P2: the foot kept by the element throws out the far ones without asking the engine (d < 30 needs it within 30 + half width)
                float far = bestD + e.Def.BaseHalfWidth + 4;
                if (Mathf.Abs(e.Foot.X - at.X) > far || Mathf.Abs(e.Foot.Y - at.Y) > far) continue;
                float d = e.GlobalPosition.DistanceTo(at) - e.Def.BaseHalfWidth;
                if (d < bestD) { bestD = d; best = e; }
            }
        return best;
    }

    private static string PartName(string part) => part switch { "hide" => "a pele", "meat" => "a carne", "feathers" => "as penas", "gland" => "a glândula de veneno", "shell" => "o casco", "herb" => "a erva", "chitin" => "a quitina", "leg" => "a pata serrilhada", "jadeblade" => "a lâmina de jade", "teeth" => "os dentes", "tail" => "a cauda", "antlers" => "a galhada", "crystal" => "o chifre de cristal", "fangs" => "as presas", "bloodfang" => "a presa sangrenta", "flight" => "as penas de voo", "talons" => "as garras", "plume" => "a pluma leve", _ => "as presas" };

    /// <summary>T08b: the parts that come off by hand (no blade needed): the pheasant's feathers, the turtle's shell and herb; T08c: the grasshopper's leg and the mantis's blade.</summary>
    public static bool ByHand(string part) => part is "feathers" or "shell" or "herb" or "leg" or "jadeblade" or "tail" or "plume";

    private void UpdatePrompt()
    {
        if (_placing && !Hud.AnyPanelOpen) { Target.Show(System.Array.Empty<string>(), 0, Vector2.Zero); PlacingPrompt(); return; } // T19: the preview's own prompt
        Node2D? t = null;
        if (!Hud.AnyPanelOpen)
        {
            t = ChosenTarget();
            var all = Interactables();
            if (t != null && all.Count > 1) Target.Show(all.Select(TargetName).ToList(), Mathf.Max(0, all.IndexOf(t)), t.GlobalPosition);
            else Target.Show(System.Array.Empty<string>(), 0, Vector2.Zero);
        }
        else Target.Show(System.Array.Empty<string>(), 0, Vector2.Zero);
        string? text = t switch
        {
            Pickup { ItemId: "moedas" } => Bindings.F("[use] · pegar a bolsinha de moedas"),
            Pickup p => Bindings.F("[use]") + $" · pegar {Catalog.Get(p.ItemId == "grama_sangue" ? HarvestRules.HerbItem(Data, Skills.Grade("erboristeria")) : p.ItemId).Name}",
            Carcass c => !Blade && !ByHand(c.Parts[0]) ? "precisa de uma lâmina na mão" : Bindings.F($"[use] · tirar {PartName(c.Parts[0])}" + (c.Parts[0] is "hide" or "tusks" or "crystal" ? " · [ki] com Ki" : "")),
            Turtle tu => HerbPrompt(tu),
            DigSite ds => ds.CanExamine ? Bindings.F("[use] · examinar o chão") : Bindings.F($"[use] · recolher {FindName(ds.Record?.FindNow ?? DigFind.Nothing)}"), // T10
            TrackPrint => Bindings.F("[use] · examinar a pegada"),
            Campfire cf => Bindings.F(cf.Lit ? "[use] · cozinhar" : "[use] · fogueira apagada: reacender ou recolher"), // T19
            MeditationMat => Bindings.F("[use] · meditar (grava a jornada)"),
            CaveMouthNode cm => Bindings.F($"[use] · entrar na {cm.Mouth.Name}"), // T11
            SpiritOfMurin.Dungeons.DungeonStairs => Bindings.F("[use] · subir para a Gruta do Eco"), // T12
            SpiritOfMurin.Dungeons.IPlaceUse pu => pu.UseHint(Player.GlobalPosition), // T12
            CaveSeal { Guided: true, Opened: true } => Bindings.F("[use] · descer"),
            CaveSeal { Guided: true } => Bindings.F("[use] · examinar a laje · [ki] dar Ki à laje"),
            CaveExit => Bindings.F("[use] · sair para a Planície"),
            CaveSeal => Bindings.F("[use] · examinar a passagem fechada"),
            CaveReward => Bindings.F("[use] · pegar"),
            _ => null,
        };
        if (t == null && !Hud.AnyPanelOpen && NearestWorkable() is { } we)
        {
            // a tree, a rock or a bamboo within reach: what the cut button does with what is in hand
            t = we;
            var tool = ToolInHand;
            text = tool != null && we.Def.Tools.Contains(tool.Kind)
                ? Bindings.F($"[cut] · {(we.Def.Family == "rocha" ? "quebrar" : "cortar")} {we.Def.Name.ToLowerInvariant()} ({WorkStrikesShort(we, tool)})") // T05b: the same count as the strike
                : tool?.Kind == "pa" && we.Def.Veined ? $"{we.Def.Name}: o veio está exposto. Use a picareta{PickaxeKey()}." // T10
                : $"{we.Def.Name}: precisa de {string.Join(" ou ", we.Def.Tools.Select(k => k switch { "machado" => "um machado", "picareta" => "uma picareta", "faca" => "uma faca", _ => k }))}";
        }
        Vector2 anchor = t?.GlobalPosition ?? Vector2.Zero;
        // Tall workable elements put the prompt beside the work bar, above the silhouette.
        if (t is WorldElement element) anchor += Vector2.Up * (element.BarY + 10);
        if (t == null && text == null && !Hud.AnyPanelOpen && DigPrompt() is { } dig) { text = dig.Text; anchor = dig.At; } // T10: the shovel in front of open ground
        Vector2 screen = t == null && text == null ? Vector2.Zero : GetViewport().GetCanvasTransform() * anchor;
        if (text != null)
        {
            // PlainsHud positions a 200×12 prompt at screen + (-100,-40). Keep that box on-screen
            // when an interactable sits near a viewport edge; this is presentation-only.
            Vector2 view = GetViewportRect().Size;
            screen.X = Mathf.Clamp(screen.X, 102, Mathf.Max(102, view.X - 102));
            screen.Y = Mathf.Clamp(screen.Y, 42, Mathf.Max(42, view.Y + 26));
        }
        Hud.SetPrompt(text, screen);
        Hud.SetContext(ContextHints(t, text));
    }

    private int AddItem(string id, int n = 1)
    {
        int total = Inventory.Add(id, n);
        Feed.Add("item:" + id, Catalog.Get(id).Name, n); // over the head, adding up (T06)
        Hud.Log($"+{n} {Catalog.Get(id).Name}   (tem {total})");
        CheckNewRecipes();
        return total;
    }

    /// <summary>Acts on the nearest thing; <paramref name="withKi"/> is K (skin with Ki). Returns true when something happened.</summary>
    public bool TryInteract(bool withKi)
    {
        if (_useLatch) return false; // T11: the key that went in or out is spent until it is let go
        switch (withKi ? NearestInteractable() : ChosenTarget())
        {
            case CaveMouthNode cm when !withKi: return EnterCave(cm.Mouth); // T11
            case CaveExit when !withKi: if (Cave is SpiritOfMurin.Dungeons.DungeonWorld) LeaveDungeon(); else LeaveCave(); return true; // T12: the stairway goes back up to the cave
            case CaveSeal { Guided: true } gs when !withKi: return UseGuidedSeal(gs); // T12
            case CaveSeal cs when !withKi: return ExamineSeal(cs);
            case JucaViajante juca when !withKi: return TalkToJuca(juca);
            case CreekTrailSign when !withKi: return UseCreekTrailSign();
            case VillageDoor door when !withKi: return door.Use();
            case SpiritOfMurin.Dungeons.IPlaceUse pu when !withKi: return UsePlace(pu); // T12
            case CaveReward cr when !withKi: return TakeCaveReward(cr);
            case Pickup p: return withKi ? false : TakePickup(p);
            case Carcass c: return TakePart(c, withKi);
            case Turtle tu when !withKi: return PickHerb(tu); // T08b
            case TrackPrint t when !withKi: return Examine(t);
            case DigSite ds when !withKi: return ds.CanExamine ? ExamineDig(ds) : TakeDigFind(ds); // T10
            case Campfire cf when !withKi: return OpenFireMenu(cf); // T19: the list of what can be cooked here
            case MeditationMat m when !withKi: return Meditate(m);
        }
        if (withKi) Hud.Toast(Bindings.F("[ki]: aplique Ki ao esfolar, junto a uma carcaça."));
        return false;
    }

    private bool TakePickup(Pickup p)
    {
        if (!World.State.MarkCollected(p.FeatureId)) return false;
        World.Remove(p);
        if (p.ItemId == "moedas") { ReceiveCoins(Gen.Settings.CoinPouchAmount); Sfx?.Play("pickup"); return true; }
        if (p.ItemId == "trouxa_viajante") { OpenBundle(); return true; } // T18
        if (p.ItemId == "pa_velha") { AddItem("pa_velha"); OnOldShovelTaken(); Sfx?.Play("pickup"); return true; } // T10
        bool plant = p.ItemId is "grama_sangue" or "raiz_amarga";
        string item = p.ItemId == "grama_sangue" ? HarvestRules.HerbItem(Data, Skills.Grade("erboristeria")) : p.ItemId;
        AddItem(item);
        string source = plant ? "herb" : p.ItemId == "silex" ? "flint" : "";
        if (source.Length > 0 && Data.Secondary.ContainsKey(source) && HarvestRules.HasSecondary(SeedInUse, p.FeatureId, Stats.SecondaryChance))
        { Hud.Toast("Sorte: havia mais um."); AddItem(item); }
        if (plant)
        {
            Practice("erboristeria", p.FeatureId, p.ItemId);
            GainXp(Data.Xp.HerbHarvested, "planta nova");
        }
        return true;
    }

    private bool TakePart(Carcass c, bool withKi)
    {
        string part = c.Parts[0], kind = c.Kind;
        if (!Blade && !ByHand(part)) { Hud.Toast("Sem lâmina não dá para aproveitar a caça."); return false; } // T08a/T08b: feathers, shell and herb come off by hand
        if (part == "hide" && HandBroken) { Hud.Toast($"{UnitName(HandUnitNow!)} está quebrada: não esfola até ser consertada."); return false; } // T18b
        if (!World.State.MarkPartTaken(c.CreatureId, part)) { c.Parts.RemoveAt(0); return false; }
        c.Parts.RemoveAt(0);
        switch (part)
        {
            case "hide":
            {
                int g = Skills.Grade("esfolar");
                if (withKi && g < 1) Hud.Toast("Esfolar Bruto: ainda não sabe guiar o Ki pela lâmina (precisa de Iniciante).");
                else if (withKi && Ki < Data.Base.KiPreserveCost) Hud.Toast($"Ki insuficiente ({Data.Base.KiPreserveCost:0} para preservar).");
                var h = HarvestRules.Skin(Data, kind == "fox" && c.Rare ? "fox_silver" : kind == "wolf_alpha" && c.Rare ? "wolf_crimson" : kind == "boar" && c.Rare ? "boar_iron" : kind == "rabbit" && c.Rare ? "rabbit_lunar" : kind, g, withKi, Ki); // T08i: the Casca-de-Ferro's and the Lunar's // T08d: the Prateada's coat
                Ki -= h.KiSpent;
                if (h.KiSpent > 0) Hud.Toast($"Um fio de Ki guia a lâmina (−{h.KiSpent:0} Ki): o material sai um grau acima.");
                AddItem(h.Item);
                Practice("esfolar", c.CreatureId, kind);
                WearHand(HandPerUse); // T18b: each carcass skinned wears the blade
                break;
            }
            case "meat":
            {
                int n = HarvestRules.MeatCount(Data, Skills.Grade("preparo"));
                AddItem(kind switch { "boar" => "carne_rija", "pheasant" or "duck" => "carne_ave", "turtle" => "carne_tartaruga", "fox" => "carne_raposa", "deer" or "deer_fawn" or "deer_stag" => "carne_cervo", "wolf" or "wolf_alpha" or "wolf_pup" => "carne_lobo", "hawk" => "carne_ave", _ => "carne_macia" }, n);
                // T08f (decision of 2026-11-30): the bones of the bigger animals, from Preparo de Caça Iniciante
                if (Data.Bones.Kinds.Contains(kind) && Skills.Grade("preparo") >= Data.Bones.MinGrade) AddItem(Data.Bones.Item, Data.Bones.Count);
                if (Data.Secondary.TryGetValue(kind, out var sec) && HarvestRules.HasSecondary(SeedInUse, c.CreatureId, Stats.SecondaryChance))
                { Hud.Toast("Sorte: um tendão inteiro."); AddItem(sec); }
                Practice("preparo", c.CreatureId, kind);
                break;
            }
            case "feathers" when kind == "duck": // T08h: the duck's feathers (Penas de Faisão: the creator's decision), the Pato-de-Jade's Penas de Jade
            {
                var dks = DuckSettings.Current;
                AddItem(c.Rare ? "penas_jade" : "penas_faisao", c.Rare ? dks.RareFeathers : dks.Feathers);
                if (c.Rare) Hud.Toast("Penas de Jade: leves e frescas como a água do lago.", important: true);
                break;
            }
            case "feathers": // T08a: the pheasant's feathers, once per carcass (the Cauda-de-Fogo's are the rare ones)
            {
                var ps = PheasantSettings.Current;
                AddItem(c.Rare ? "penas_cauda_de_fogo" : "penas_faisao", c.Rare ? ps.RareFeathers : ps.Feathers);
                if (c.Rare) Hud.Toast("Penas de Cauda-de-Fogo: valem muito na primeira vila.", important: true);
                break;
            }
            case "gland": // T08b: the viper's venom gland (Preparo de Caça; Extração and Alquimia do not exist yet)
                AddItem(c.Rare ? "glandula_jade" : "glandula_veneno");
                Practice("preparo", c.CreatureId, kind);
                if (c.Rare) Hud.Toast("Glândula de Jade: base de antídotos e de revestir lâminas, mais adiante.", important: true);
                break;
            case "shell": // T08b: the turtle's shell, by hand
                AddItem(c.Rare ? "casco_espiritual" : "carapaca_rachada");
                if (c.Rare) Hud.Toast("Casco Espiritual: as ervas do musgo ainda vivem nele.", important: true);
                break;
            case "herb": // T08b: the Musgo-Antigo's herb, if it was not picked alive
                AddItem("erva_agua");
                Practice("erboristeria", c.CreatureId + "#erva", "erva_agua");
                break;
            case "chitin": // T08c: the chitin, with a blade (Esfolar; the Extração does not exist yet)
                AddItem(kind == "mantis" ? "quitina_jade" : "quitina_leve");
                Practice("esfolar", c.CreatureId, kind);
                if (kind == "mantis") Hud.Toast("Quitina de Jade: leve e dura, guardada para mais adiante.", important: true);
                break;
            case "leg": // T08c: the serrated leg comes off by hand — an improvised blade (equip it from the bag)
                AddItem("pata_serrilhada");
                Hud.Toast(Bindings.F("Pata Serrilhada: uma lâmina improvisada. Equipe pela bolsa ([inventory])."));
                break;
            case "flight": // T08g: the flight feathers, with a blade: more of them whole with a better Esfolar
            {
                var hs = HawkSettings.Current;
                AddItem("penas_voo", hs.FlightFeathers + hs.FlightFeathersPerGrade * Skills.Grade("esfolar"));
                Practice("esfolar", c.CreatureId, kind);
                break;
            }
            case "plume": // T08g: the Asas-de-Nuvem's Pluma Leve, by hand
                AddItem("pluma_leve");
                Hud.Toast("Pluma Leve: quase não pesa na mão, e o vento parece segui-la. Rara, para as técnicas de movimento mais adiante.", important: true);
                break;
            case "talons": // T08g: the talons, with a blade (Preparo de Caça)
                AddItem("garras_falcao");
                Practice("preparo", c.CreatureId + "#garras", kind);
                break;
            case "fangs": // T08f: the wolf's fangs, with a blade (Preparo de Caça); the alpha's two pairs
                AddItem("presas_lobo", kind == "wolf_alpha" ? 2 : 1);
                Practice("preparo", c.CreatureId + "#presas", kind);
                break;
            case "bloodfang": // T08f: the Alfa Carmesim's Presa Sangrenta
                AddItem("presa_sangrenta");
                Practice("preparo", c.CreatureId + "#presas", kind);
                Hud.Toast("Presa Sangrenta: o vermelho do Alfa Carmesim não sai dela. Rara.", important: true);
                break;
            case "antlers": // T08e: the stag's antlers, with a blade (Preparo de Caça)
                AddItem("chifre_cervo");
                Practice("preparo", c.CreatureId + "#galhada", kind);
                break;
            case "crystal": // T08e: the Cervo de Cristal's antlers: whole only with a steady hand (Esfolar), or a thread of Ki
            {
                int g = Skills.Grade("esfolar");
                if (withKi && g < 1) Hud.Toast("Esfolar Bruto: ainda não sabe guiar o Ki pela lâmina (precisa de Iniciante).");
                var h = HarvestRules.Skin(Data, "deer_crystal", g, withKi, Ki);
                Ki -= h.KiSpent;
                AddItem(h.Item);
                Practice("esfolar", c.CreatureId + "#cristal", kind);
                Hud.Toast(h.Item == "chifre_cristal" ? "Chifre de Cristal, inteiro: o Ki ainda corre dentro dele. Um catalisador espiritual, guardado para mais adiante."
                    : Bindings.F("O cristal trinca na lâmina: só lascas. Com Esfolar Adepto (ou guiando o Ki com [ki]) ele sai inteiro."), important: true);
                break;
            }
            case "teeth": // T08d: the fox's teeth, with a blade (Preparo de Caça)
                AddItem("dentes_raposa");
                Practice("preparo", c.CreatureId + "#dentes", kind);
                break;
            case "tail": // T08d: the fox's tail, by hand
                AddItem(c.Rare ? "cauda_raposa_prateada" : "cauda_raposa");
                if (c.Rare) Hud.Toast("Cauda de Raposa Prateada: escura, de ponta branca. Rara.", important: true);
                break;
            case "jadeblade": // T08c: the mantis's blade, by hand
                AddItem("lamina_jade");
                Hud.Toast("Lâmina de Jade: o braço do louva-a-deus, guardado para mais adiante.", important: true);
                break;
            default:
            {
                int g = Skills.Grade("esfolar");
                if (withKi && g < 3) Hud.Toast("Extração espiritual pede Esfolar Mestre.");
                var (item, spent) = HarvestRules.SpiritualPart(Data, kind, kind == "boar" && c.Rare ? "presa_pesada" : "presa_javali", g, withKi, Ki); // T08i: the Casca-de-Ferro's Presa Pesada
                Ki -= spent;
                AddItem(item);
                break;
            }
        }
        if (c.Parts.Count == 0) World.Remove(c);
        return true;
    }

    /// <summary>The hint of the last print examined (for checks): centre angle and half width.</summary>
    public (float Center, float Half) LastTrackSector { get; private set; }
    /// <summary>The last print examined (for checks).</summary>
    public TrackPrint? LastTrackPrint { get; private set; }

    private bool Examine(TrackPrint t)
    {
        int g = Skills.Grade("rastreamento");
        bool boar = t.Hoof;
        var target = World.Objects.GetChildren().OfType<IHittable>().FirstOrDefault(h => h.CreatureId == t.CreatureId);
        Vector2 at = target?.GlobalPosition ?? (World.State.CarcassAt(t.CreatureId) ?? t.GlobalPosition + t.Dir * 200);
        // T07: the hint points to where the animal (or its burrow) really is, as precise as the grade allows
        Vector2 real = at - t.GlobalPosition; if (real.LengthSquared() < 1) real = t.Dir;
        var sector = TrackingRules.Sector(real, g, t.FeatureId, FaunaSettings.Current);
        LastTrackSector = sector; LastTrackPrint = t;
        World.Objects.AddChild(new TrackHint { Sector = sector, Life = FaunaSettings.Current.TrackHintSeconds, GlobalPosition = t.GlobalPosition });
        string age = t.Fresh ? (t.Age < 20 ? " Frescas: o animal passou agora há pouco." : $" Deixadas há uns {Mathf.RoundToInt(t.Age / 10f) * 10} segundos.") : "";
        if (t.DeerHoof) return ExamineDeer(t, g, target, at, sector); // T08e
        if (t.WolfPaw) return ExamineWolf(t, g, target, at, sector); // T08f
        if (t.HawkMark) return ExamineHawk(t, g, target); // T08g
        bool fox = t.FoxPaw; // T08d
        string kindName = boar ? "javali" : fox ? "raposa" : "coelho", kindId = boar ? "boar" : fox ? "fox" : "rabbit";
        string first = boar ? "Pegadas de casco, fundas" : fox ? "Pegadas de raposa: quatro dedos e uma almofada, uma atrás da outra, em linha" : "Pegadas pequenas, de coelho";
        string text = $"{first}.{age} Levam {TrackingRules.Words(sector, g)}.";
        if (g >= 1) text += $" O rastro termina a uns {Mathf.RoundToInt(at.DistanceTo(t.GlobalPosition) / 32f)} passos.";
        if (g >= 2) text += $" Pela marca: {kindName} de Nv {World.LevelOf(kindId, t.CreatureId)}.";
        // T08i: Adepto reads the rare ones in the marks
        if (g >= 2 && target is Rabbit { Lunar: true }) text += " Fios de pelo prateado presos na relva: um Coelho Lunar.";
        if (g >= 2 && target is Boar { IronHide: true }) text += " Cascos fundos e riscos de cerdas duras como agulhas: um Javali Casca-de-Ferro.";
        // Adepto: a fox's trail that runs over a rabbit's says it was hunting; Mestre: and whether it got the rabbit
        if (fox && g >= 2 && target is Fox fx)
        {
            if (fx.Brain.PreyId.Length > 0) text += " Ela segue um coelho agora.";
            else if (g >= 3 && fx.Brain.Outcomes["caught"] > 0) text += " Ela já pegou um coelho por aqui.";
            else if (g >= 3 && fx.Brain.Outcomes["burrow"] > 0) text += " Um coelho escapou dela pela toca.";
        }
        if (World.State.CarcassAt(t.CreatureId) != null) text += " (O animal já foi caçado.)";
        Hud.Toast(text);
        AddClue("rastro-" + t.TrailId, text, t.GlobalPosition, t.GlobalPosition + t.Dir * 200);
        // the next prints shine along the trail (from Iniciante)
        if (g >= 1)
            foreach (var p in World.Objects.GetChildren().OfType<TrackPrint>().Where(p => p.TrailId == t.TrailId && p.Index > t.Index && (g >= 3 || p.Index <= t.Index + 3)))
                p.Glow = g >= 3 ? -1f : 4f; // Mestre: the whole trail ahead keeps shining
        if (t.CreatureId.Length > 0) SeenAnimals.Add(t.CreatureId); // tracked: it shows on the map
        if (World.State.MarkTrailExamined(t.TrailId))
        {
            Practice("rastreamento", t.TrailId, TrackKind(t));
            GainXp(Data.Xp.TrailExamined, "pista nova");
        }
        return true;
    }

    // P2: an animal within the focus radius (a plain loop: this runs every frame and the LINQ chain allocated each time)
    private bool AnyFocusable()
    {
        Vector2 at = Player.GlobalPosition;
        foreach (var n in GetTree().Cached("creatures"))
            if (n is IHittable h && h.CanBeHit && h.GlobalPosition.DistanceTo(at) < FocusRadius) return true;
        return false;
    }

    // the footer's useful actions now (T06): the target, the tool in front of a tree or rock, the water, an animal near
    private string ContextHints(Node2D? t, string? prompt)
    {
        var parts = new List<string>();
        if (t != null && prompt != null) parts.Add(prompt.Replace(" · ", "  "));
        if (Interactables().Count > 1) parts.Add("roda: trocar alvo");
        if (t == null && NearestWorkable() is { } we && ToolInHand is { } tool && we.Def.Tools.Contains(tool.Kind)) parts.Add($"[cut] {(we.Def.Family == "rocha" ? "quebrar" : "cortar")}");
        if (t is WorldElement fe && ElementForecast(fe) is { } fc) parts.Add(fc); // T05b: plain × reinforced, from what is left
        else if (t == null && prompt == null && Player.Equipped == Player.Weapon.Shovel) parts.Add("[cut] cavar"); // T10
        if (Player.OnWater != WaterState.None) parts.Add(Player.OnWater == WaterState.Walk ? "[sneak] segurado: sobre a água" : "[sneak] andar sobre a água");
        if (Focused == null && AnyFocusable()) parts.Add("[lock] focar");
        else if (Focused != null) parts.Add("[cut] corte · [step] passo");
        if (HasPocket("erva") && Player.Health < Player.MaxHealth && Inventory.Entries.Any(e => Catalog.Get(e.Id).QuickSlot)) parts.Add("[heal] erva");
        if (HasPocket("comida") && Player.Vigor < Player.MaxVigor * 0.5f && BestFood() != null) parts.Add("[eat] comida"); // T06b
        if (t == null && ShortcutEffects() is { Length: > 0 } fx) parts.Add(fx); // T19: what the shortcuts' preparations would do now
        return string.Join(" · ", parts);
    }

}

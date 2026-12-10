using Godot;
using SpiritOfMurin.Characters.Visual;

namespace SpiritOfMurin.Characters;

/// <summary>
/// The Ki gathering in the palm while the charged shot is held (pedido 13, item 8): a jade orb at the front
/// hand that grows with the Ki invested, with sparks drawn inward; at the full charge it rings and pulses.
/// A child of the player drawn over the body, so the protagonist's own drawing stays untouched.
/// <para>In the "Código" style (Pacote C, Artista de Poderes) it reads the real pose (the hand, the blade's spine, the head: <see cref="Player.TryGetDollAnchors"/>)
/// instead of a guessed line, follows the leap's lift and tumble like the body, paints the orb as a cached pixel picture (<see cref="OrbeKiArt"/>) and
/// draws the Reforço in the blue family over the real blade. It only redraws while something shows.</para>
/// </summary>
public partial class KiPalm : Node2D
{
    private float _t;
    private bool _shown;
    private static readonly Color Core = new("#e6fff0"), Glow = new("#6fd8d2"), Ring = new("#a6f2e2");

    /// <inheritdoc />
    public override void _Ready() { ZIndex = 1; }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        // a picture pose (T18) holds the clock too, so the sparks stand in the same place every frame
        var p = GetParent() as Player;
        _t = p is { PoseFrozen: true } ? p.PoseClock : _t + (float)delta;
        bool active = p != null && (p.Charging || p.Reinforcing || p.ReinforceCharges > 0);
        if (active || _shown) QueueRedraw(); // one more frame after it ends, to clear
        _shown = active;
    }

    // the ReforÃ§o de Ki: Ki running up the blade during the gesture, a jade shimmer on it while charges remain,
    // and the charges as pips over the head (3, 2, 1)
    private void DrawReinforce(Player p)
    {
        Vector2 hand = p.Facing * 9 + new Vector2(0, -16), tip = hand + p.Facing * 22;
        if (p.Reinforcing)
        {
            float k = p.ReinforceProgress;
            for (int i = 0; i < 8; i++) { float u = i / 7f; if (u > k) break; DrawRect(new Rect2(hand.Lerp(tip, u) - Vector2.One, new Vector2(2, 2)), new Color(Glow, 0.9f)); }
            DrawCircle(hand.Lerp(tip, k), 2.5f, Core);
        }
        if (p.ReinforceCharges <= 0) return;
        for (int i = 0; i < 5; i++)
        {
            float u = (_t * 1.6f + i / 5f) % 1f;
            DrawRect(new Rect2(hand.Lerp(tip, u) - Vector2.One, new Vector2(2, 2)), new Color(Glow, 0.75f));
        }
        for (int i = 0; i < p.ReinforceCharges; i++)
        {
            Vector2 c = new(-6 + i * 6 - (p.ReinforceCharges - 1) * 0f, -52);
            DrawRect(new Rect2(c - new Vector2(2, 2), new Vector2(4, 4)), new Color("#16140f"));
            DrawRect(new Rect2(c - new Vector2(1, 1), new Vector2(2, 2)), Ring);
        }
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        if (GetParent() is not Player p) return;
        if (EstiloPersonagens.Codigo)
        {
            if (p.Lying > 0 || !p.TryGetDollAnchors(out var a)) return;
            bool lifted = p.TumbleAngle != 0 || p.Airborne > 0;
            if (lifted) DrawSetTransformMatrix(Transform2D.Identity.Translated(new Vector2(0, 20)).Rotated(p.TumbleAngle).Translated(new Vector2(0, -20 - p.Airborne)));
            DrawReinforceCodigo(p, a);
            if (p.Charging) DrawChargeCodigo(p, a);
            if (lifted) DrawSetTransformMatrix(Transform2D.Identity);
            return;
        }
        DrawReinforce(p);
        if (!p.Charging) return;
        float k = Mathf.Clamp(p.ChargeInvested / Mathf.Max(1, p.ChargeCost), 0, 1);
        Vector2 hand = p.Facing * 11 + new Vector2(0, -17);
        float r = 2 + 6 * k;
        // sparks pulled in toward the palm
        for (int i = 0; i < 6; i++)
        {
            float a = _t * 3 + i * Mathf.Tau / 6, d = 14 - (_t * 20 + i * 5) % 12;
            DrawRect(new Rect2(hand + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * d - Vector2.One, new Vector2(2, 2)), new Color(Glow, 0.5f + 0.4f * k));
        }
        DrawCircle(hand, r + 2, new Color(Glow, 0.35f));
        DrawCircle(hand, r, new Color(Glow, 0.8f));
        DrawCircle(hand, Mathf.Max(1, r * 0.5f), Core);
        // Four notches make the charge stages legible without relying on the jade hue alone.
        for (int i = 0; i < 4; i++)
        {
            float angle = -Mathf.Pi / 2 + i * Mathf.Pi / 2;
            Vector2 radial = new(Mathf.Cos(angle), Mathf.Sin(angle));
            Color mark = k >= (i + 1) / 4f ? Core : new Color(Ring, 0.45f);
            DrawLine(hand + radial * (r + 3), hand + radial * (r + 5), mark, 1);
        }
        if (p.ChargeComplete)
        {
            float pulse = 1 + 0.25f * Mathf.Sin(_t * 12);
            DrawArc(hand, (r + 5) * pulse, 0, Mathf.Tau, 24, Ring, 2);
            DrawArc(hand, (r + 9) * pulse, 0, Mathf.Tau, 24, new Color(Ring, 0.4f), 1);
        }
    }

    // ---------------------------------------------------------------------------------------------------------------
    // the "Código" style

    private static Vector2 Spine(Player p, in DollAnchors a, float u) => CamadasArma.Resolve(p.HeldArtCodigo)?.Espinha(a, u) ?? a.Hand.Lerp(a.Tip, u);

    // the ReforÃ§o in the blue family over the real blade: the Ki climbs it in four steps during the gesture, then while charges remain
    // a few light points run up it; the charges are three small diamonds over the head
    private void DrawReinforceCodigo(Player p, in DollAnchors a)
    {
        var fam = PaletaPoderes.Reforco;
        bool blade = p.HeldArtCodigo != null;
        if (p.Reinforcing && blade)
        {
            float k = Mathf.Floor(p.ReinforceProgress * 4f) / 4f; // four readable steps
            for (int i = 0; i <= 8; i++)
            {
                float u = i / 8f;
                if (u > k) break;
                DrawRect(new Rect2(Spine(p, a, u).Round(), Vector2.One), PaletaPoderes.A(fam.Meio, 0.9f));
            }
            var head = Spine(p, a, k).Round();
            DrawRect(new Rect2(head - Vector2.One, new Vector2(3, 3)), PaletaPoderes.A(fam.Sombra, 0.8f));
            DrawRect(new Rect2(head, Vector2.One), fam.Luz);
        }
        if (p.ReinforceCharges <= 0) return;
        if (blade && !p.ToolHeld)
        {
            int n = OrcamentoFagulhas.Pedir(4);
            for (int i = 0; i < n; i++)
            {
                float u = Mathf.PosMod(_t * 1.6f + i / 4f, 1f);
                DrawRect(new Rect2(Spine(p, a, u).Round(), Vector2.One), PaletaPoderes.A(u > 0.7f ? fam.Luz : fam.Meio, 0.85f));
            }
        }
        int c = Mathf.Min(p.ReinforceCharges, 3);
        float y = a.Head.Y - 7;
        for (int i = 0; i < c; i++) Diamond(new Vector2(a.Head.X - (c - 1) * 3 + i * 6, y), fam);
    }

    private void Diamond(Vector2 c, FamiliaPoder fam)
    {
        c = c.Round();
        var ink = PaletaPoderes.Contorno;
        DrawRect(new Rect2(c.X - 1, c.Y - 2, 3, 5), ink); DrawRect(new Rect2(c.X - 2, c.Y - 1, 5, 3), ink);
        DrawRect(new Rect2(c.X, c.Y - 1, 1, 3), fam.Meio); DrawRect(new Rect2(c.X - 1, c.Y, 3, 1), fam.Meio);
        DrawRect(new Rect2(c.X, c.Y - 1, 1, 1), fam.Luz);
    }

    // the orb in the palm: the cached pixel orb and its halo, four notches for the charge's quarters, sparks drawn in, and at the full charge a pulsing ring of pixels
    private void DrawChargeCodigo(Player p, in DollAnchors a)
    {
        var fam = PaletaPoderes.Ki;
        float k = Mathf.Clamp(p.ChargeInvested / Mathf.Max(1, p.ChargeCost), 0, 1);
        Vector2 palm = GestoKiArt.Palma(a).Round();
        int r = Mathf.RoundToInt(OrbeKiArt.RaioMin + (OrbeKiArt.RaioMax - OrbeKiArt.RaioMin) * k);

        int n = OrcamentoFagulhas.Pedir(6);
        for (int i = 0; i < n; i++)
        {
            float ang = _t * 3 + i * Mathf.Tau / 6, d = r + 12 - (_t * 20 + i * 5) % 10;
            DrawRect(new Rect2((palm + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * d).Round(), Vector2.One), PaletaPoderes.A(d < r + 6 ? fam.Luz : fam.Meio, 0.5f + 0.4f * k));
        }
        OrbeKiArt.DesenharEm(this, OrbeKiArt.Halo(r + 2), palm, PaletaPoderes.A(Colors.White, 0.35f));
        OrbeKiArt.DesenharEm(this, OrbeKiArt.Orbe(r), palm, Colors.White);
        for (int i = 0; i < 4; i++)
        {
            float ang = -Mathf.Pi / 2 + i * Mathf.Pi / 2;
            var d = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
            bool lit = k >= (i + 1) / 4f;
            var q = (palm + d * (r + 4)).Round();
            DrawRect(new Rect2(q - Vector2.One, new Vector2(3, 3)), PaletaPoderes.Contorno);
            DrawRect(new Rect2(q, Vector2.One), lit ? fam.Luz : PaletaPoderes.A(fam.Sombra, 0.9f));
        }
        if (p.ChargeComplete)
        {
            float rr = r + 6 + Mathf.Round(Mathf.Sin(_t * 12) * 1.5f);
            for (int i = 0; i < 20; i++)
            {
                float ang = i * Mathf.Tau / 20 + _t;
                DrawRect(new Rect2((palm + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * rr).Round(), Vector2.One), i % 2 == 0 ? fam.Luz : PaletaPoderes.A(fam.Meio, 0.6f));
            }
        }
    }
}

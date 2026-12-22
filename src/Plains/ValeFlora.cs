using Godot;

namespace SpiritOfMurin.Plains;

// Atlas RGBA único. Cada motivo cabe em 16 × 12, com a base no centro inferior.
internal static class ValeFlora
{
    private static readonly string[][] Motifs =
    {
        new[] { "....l.....h..", "...hm...lh...", "l...hm..m..hl", ".hm..m.hm.hm.", "..hm.d.m.m...", "....mdmdm....", "..ddddddddd.." },
        new[] { "....h.....l....", "lh...m...hm..hl", "..ml.hm..m.hm..", ".hmh..m.hm.mlh.", "...mhmmdmmhm...", "..hm.dmdmd.hm..", "....ddddddd...." },
        new[] { ".....l.....", "....lfl....", ".h...s..l..", "hhm..s.lfm.", ".mmh.s.h...", "...mdsmhm..", "..ddddddd.." },
        new[] { "....hhhh.....", "..hhmmmhl.h..", ".hmmmhmdmhmh.", "hmmhdmmmmmdmh", ".ddmmmhdmmdd.", "..ddddddddd.." },
        new[] { "...bb....b...", "..bb....b....", "...s.h..s..h.", "h..s.m..s.m..", ".m.s.m.sm.m..", "..mdmdmdmm...", "..ddddddddd.." },
        new[] { "....bb......", "..bbbbb..b..", "..ddddd.bbb.", "....l....s..", ".hm.s.h..s..", "..dddddddd.." },
        new[] { "..h.....h..", ".hhm.hlhmh.", "..mmhmhm...", "...dmmdd...", "..ddddddd.." },
        new[] { "......b...", "..b..s....", "...ss.....", ".ss...bb..", "s....dd..." },
        new[] { "..hh..ll.....", "hmmdmhmmh.hh.", ".ddmmdmmhmmh.", "...dddddddd.." },
        new[] { "..ll....hh..", ".lffl.hmmmh.", "..mmhhmmdm..", "...dmmdmd...", "..ddddddd..." }
    };
    private static readonly Color[] Ink =
    {
        new("#203b37"), new("#48734e"), new("#92a353"), new("#c7bc69"),
        new("#f7d593"), new("#a87946"), new("#375940")
    };
    private static ImageTexture? _atlas;
    private static ImageTexture Atlas()
    {
        if (_atlas != null) return _atlas;
        using var img = Image.CreateEmpty(16 * Motifs.Length, 12, false, Image.Format.Rgba8);
        img.Fill(Colors.Transparent);
        for (int i = 0; i < Motifs.Length; i++)
        {
            var rows = Motifs[i];
            for (int y = 0; y < rows.Length; y++)
                for (int x = 0; x < rows[y].Length; x++)
                {
                    int pigment = "dmhlfbs".IndexOf(rows[y][x]);
                    if (pigment >= 0) img.SetPixel(i*16 + 8 - rows[y].Length/2 + x, 11 - rows.Length + y, Ink[pigment]);
                }
        }
        return _atlas = ImageTexture.CreateFromImage(img);
    }

    internal static void Sprig(CanvasItem c, float x, float y, int i, Color tint)
        => c.DrawTextureRectRegion(Atlas(), new Rect2(Mathf.Round(x)-8, Mathf.Round(y)-11,16,12),
            new Rect2(i*16,0,16,12), tint);

    internal static void Roots(CanvasItem c, Vector2 p, int variant, bool stone)
    {
        int sign = (variant & 1) == 0 ? -1 : 1;
        c.DrawRect(new Rect2(p.X-10,p.Y-3,20,4),new Color(.08f,.16f,.13f,.21f));
        for (int j=0; j<4; j++)
            c.DrawRect(new Rect2(p.X+sign*(4+2*j)-1,p.Y-3+j%3,3,1), Ink[stone ? 6 : 5]);
        Sprig(c,p.X+sign*5,p.Y+1,stone ? 8 : 6, new Color(.81f,.92f,.8f));
    }
}

public partial class ChunkGround
{
    private void Understory(TileKind tile, int tx, int ty, float x, float y, int size)
    {
        if (tile is not (TileKind.Bank or TileKind.Mud or TileKind.Grass or TileKind.BushGrass)
            || Gen.InVillageFootprint(tx,ty) || Gen.IsCreekTrail(new Vector2I(tx,ty))) return;
        uint h = PlainsGenerator.Hash(Gen.Seed, tx, ty, 1810);
        float patch = WorldNoise(tx*size, ty*size, 109, 1811);
        float wet = TileField(Near.Moist,tx,ty);
        bool shade = tile == TileKind.BushGrass || TileField(Near.Shade,tx,ty) > .32f;
        bool grove = Gen.InGrove(tx,ty);
        bool bank = tile == TileKind.Bank;
        bool mud = tile == TileKind.Mud;
        float chance = bank ? .58f : mud ? .46f : shade ? .74f : .26f;
        if ((h & 255) >= 255 * chance * (.42f + patch)) return;
        float px = x + 9 + ((h >> 8) % 14), py = y + 10 + ((h >> 13) % 19);
        int kind = (int)((h >> 20) % 8);
        int motif = bank ? (kind < 4 ? 4 : 1) : mud ? (kind < 5 ? 7 : 6)
            : shade ? (kind switch { 0 => 5, 1 => 3, 2 => 8, 3 => 6, _ => 1 })
            : wet > .32f ? (kind < 5 ? 1 : 9) : kind < 2 ? 2 : 0;
        Color tint = grove ? new Color(.84f,1,1.14f) : wet > .3f ? new Color(.76f,.95f,1)
            : shade ? new Color(.73f,.87f,.81f) : new Color(1,.97f,.83f);
        if (mud)
        {
            R(px-6,py,12,2,Mud2);
            R(px-4,py,7,1,MudWet);
            R(px+4,py-2,3,2,PebbleDark);
            R(px+4,py-2,2,1,Pebble);
            if (kind < 2)
                for (int i = 0; i < 3; i++)
                {
                    R(px-6+i*4,py-5-i%2*3,2,2,Mud2);
                    R(px-3+i*4,py-5-i%2*3,1,2,Mud2);
                }
        }
        if (shade && !mud && !bank && patch > .57f)
        {
            // Pequenas moitas no mesmo atlas, com o centro livre para a leitura dos objetos.
            for (int j = 0; j < 3; j++)
                ValeFlora.Sprig(this,x+8+j*8,y+13+((h>>(j*4))%13),j==1?3:8,tint);
        }
        if (patch > .51f)
            ValeFlora.Sprig(this,x+(px-x>16?8:24),py-2,bank ? 6 : shade ? 8 : 0,tint);
        ValeFlora.Sprig(this,px,py,motif,tint);
    }
}

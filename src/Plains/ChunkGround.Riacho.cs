using Godot;

namespace SpiritOfMurin.Plains;

public partial class ChunkGround
{
    private void DrawWaterTile(TileKind k, int tx, int ty, float X, float Y, int ts)
    {
        uint h = PlainsGenerator.Hash(Gen.Seed, tx, ty, 900);
        int worldX = tx * ts, worldY = ty * ts;
        bool ford = k == TileKind.Ford;
        bool inCreek = Gen.InCreekChannel(tx, ty);
        bool crossing = inCreek && Gen.IsFordRow(ty);
        bool rocky = inCreek && Gen.HasCreekRock(tx, ty);
        var reach = inCreek ? Gen.CreekReachAt(ty) : default;
        float poolN = inCreek ? Gen.CreekReachAt(ty - 1).Pool : 0;
        float poolS = inCreek ? Gen.CreekReachAt(ty + 1).Pool : 0;
        bool cais = inCreek && HasCaisShoreDetail(tx, ty);
        var banks = ShoreNeighbors(tx, ty, ts, water: false);
        R(X, Y, ts, ts, ford ? Shallow : Deep);

        // Distância assinada à outra classe de água, incluindo diagonais.
        System.Span<Vector2> edges = stackalloc Vector2[24];
        int count = 0;
        bool channel = inCreek;
        System.Span<Vector2> shoals = stackalloc Vector2[25];
        int stonesNear = 0;
        if (channel)
            for (int row=-2; row<=2; row++)
                for (int col=-2; col<=2; col++)
                    if (Gen.HasCreekRock(tx+col,ty+row) && !Gen.IsFordRow(ty+row))
                    {
                        uint rockSeed = PlainsGenerator.Hash(Gen.Seed,(tx+col)*3,ty+row,901);
                        shoals[stonesNear++] = new Vector2(col*ts+9+rockSeed%20,row*ts+6+(rockSeed>>8)%20);
                    }
        float axis0 = channel ? Gen.CreekOffsetAt(tx,ty) : 0;
        float axisN = channel ? Gen.CreekOffsetAt(tx,ty-1) : 0;
        float axisS = channel ? Gen.CreekOffsetAt(tx,ty+1) : 0;
        float widthN = channel ? Gen.CreekReachAt(ty-1).HalfWidth : 0;
        float widthS = channel ? Gen.CreekReachAt(ty+1).HalfWidth : 0;
        for (int dy = -2; dy <= 2; dy++)
            for (int dx = -2; dx <= 2; dx++)
                if ((dx != 0 || dy != 0) && T(tx + dx, ty + dy) == (ford ? TileKind.Water : TileKind.Ford))
                    edges[count++] = new Vector2(dx * ts, dy * ts);

        const int step = 4;
        for (int sy = 0; sy < ts; sy += step)
            for (int sx = 0; sx < ts; sx += step)
            {
                float px = sx + 2f;
                float py = sy + 2f;
                float wx = worldX + px;
                float wy = worldY + py;

                // Distância contínua em pixels até terra seca (raio de 4 tiles para degradê sem costura)
                float shoreDist = DistanceToShorePx(banks, px, py, ts);
                float n = FractalNoise(wx, wy, 56, 920);
                float wobble = (WorldNoise(wx, wy, 26, 923) - 0.5f) * 14f;

                // Canal profundo -> leito médio
                Color wCol = n < 0.42f
                    ? DeepDark.Lerp(Deep, n / 0.42f)
                    : Deep.Lerp(Water, (n - 0.42f) / 0.58f);

                float pool = Mathf.Lerp(reach.Pool, py < ts*.5f ? poolN : poolS, Mathf.Abs(py/ts - .5f));
                if (inCreek && pool > 0)
                {
                    float deepCore = Mathf.Clamp(shoreDist / (ts * 1.35f), 0f, 1f);
                    wCol = wCol.Lerp(DeepDark, pool * deepCore * 0.64f);
                }

                // Degradê suave de profundidade até a margem rasa (até 24 px da borda)
                float effectiveShore = shoreDist + wobble * 0.55f;
                if (effectiveShore < 24f)
                {
                    float rimT = 1f - Mathf.Clamp(effectiveShore / 24f, 0f, 1f);
                    rimT = rimT * rimT * (3f - 2f * rimT); // smoothstep
                    wCol = wCol.Lerp(Shallow, rimT * 0.88f);
                }

                float dist2 = 48 * 48;
                for (int j = 0; j < count; j++)
                {
                    var o = edges[j];
                    float ax = px - Mathf.Clamp(px, o.X, o.X + ts);
                    float ay = py - Mathf.Clamp(py, o.Y, o.Y + ts);
                    dist2 = Mathf.Min(dist2, ax * ax + ay * ay);
                }
                float signed = (ford ? 1 : -1) * Mathf.Sqrt(dist2);
                float blend = Mathf.SmoothStep(-32, 14, signed + wobble * .65f);
                if (channel)
                {
                    // Rocks also count as Ford for movement. Keep their visual shoal local.
                    float row = py/ts-.5f;
                    float axis = Mathf.Lerp(axis0,row<0?axisN:axisS,Mathf.Abs(row))+px/ts-.5f;
                    float width = Mathf.Lerp(reach.HalfWidth,row<0?widthN:widthS,Mathf.Abs(row));
                    float shelf = 1-Mathf.SmoothStep(.15f,1.65f,width-Mathf.Abs(axis)+wobble/ts);
                    float meander = FractalNoise(wx,wy,45,1820);
                    float visual = Mathf.SmoothStep(-32,14,signed+(meander-.5f)*27);
                    float stoneLight = 0;
                    for (int i=0;i<stonesNear;i++)
                    {
                        float d = shoals[i].DistanceSquaredTo(new Vector2(px,py));
                        stoneLight = Mathf.Max(stoneLight,1-Mathf.SmoothStep(25,900,d));
                    }
                    float bankDepth = Mathf.Max(shelf,1-Mathf.SmoothStep(5,48,shoreDist+wobble));
                    float crossingTone = Mathf.Lerp(visual,stoneLight,stoneLight*.65f);
                    blend = Mathf.Clamp(.48f*crossingTone + .18f*blend + .34f*bankDepth,0,1);
                    wCol = wCol.Lerp(Water2,.08f+.17f*meander);
                }
                wCol = wCol.Lerp(Water.Lerp(Shallow, .52f + n * .48f), blend);
                float depth = Mathf.Lerp(shoreDist, Mathf.Min(shoreDist,32),blend);
                Color imugi = MeadowLight.Water(wx,wy,depth,n);
                wCol = imugi.Lerp(wCol,channel ? .42f : .09f);
                if (!channel && shoreDist<28)
                {
                    float shade = Field(Near.Shade,wx,wy);
                    float reflection = Mathf.SmoothStep(.21f,.76f,shade+n*.26f) * (1-shoreDist/28);
                    wCol = wCol.Lerp(BankReflection,reflection*(.36f+.13f*Mathf.Sin(wy*.8f+wx*.022f)));
                }
                if (cais)
                    wCol = CaisWaterTone(wCol, wx, wy, shoreDist, pool, blend);
                R(X + sx, Y + sy, step, step, wCol);
            }

        if (!channel && h%3==0)
        {
            int u = 4+(int)(h>>6)%16, v = 5+(int)(h>>14)%22;
            float distance = DistanceToShorePx(banks,u,v,ts);
            if (distance < 23 && !crossing)
            {
                R(X+u-3,Y+v,8,2,new Color(.14f,.37f,.28f,.66f));
                R(X+u-2,Y+v-1,5,1,new Color(.56f,.68f,.38f));
            }
            R(X+u,Y+v+2,3+h%9,1,new Color(.73f,.93f,.83f,.26f));
        }
        if (!ford && !crossing && banks.Count > 0 && h % 5 == 0)
        {
            float u = 8 + (h >> 8) % 16, v = 9 + (h >> 16) % 15;
            if (DistanceToShorePx(banks, u, v, ts) < 17)
            {
                R(X+u-4,Y+v,9,2,Deep);
                R(X+u-3,Y+v-2,6,2,PebbleDark);
                R(X+u-2,Y+v-3,3,1,Pebble);
                R(X+u-5,Y+v,6,1,WaterHi);
                R(X+u+2,Y+v+3,5,1,Water2);
            }
        }
        if (crossing || rocky)
        {
            int stones = rocky ? 2 : 3;
            for (int i = 0; i < stones; i++)
            {
                uint g = PlainsGenerator.Hash(Gen.Seed, tx * 3 + i, ty, 901);
                float sx = X + 5 + (g % 20);
                float sy = Y + 5 + ((g >> 8) % 20);
                int width = rocky ? 9 : 5;
                R(sx, sy + 1, width, 3, Deep);
                R(sx + 1, sy - (rocky ? 2 : 0), width - 2, rocky ? 5 : 3, Stone);
                R(sx + 2, sy - (rocky ? 2 : 0), width - 4, 1, Pebble);
            }
        }

        if (cais && !crossing)
        {
            DrawCaisWaterMarks(X, Y, worldX, worldY, ts, banks, h);
        }
        else if ((!IsWater(tx - 1, ty) || !IsWater(tx + 1, ty)) && (h % 4) == 0)
        {
            float rx = !IsWater(tx - 1, ty) ? X + 6 : X + ts - 9;
            float ry = Y + 8 + ((h >> 8) % 16);
            R(rx, ry - 5, 1, 6, TuftDark);
            R(rx + 2, ry - 7, 1, 8, TuftCool);
            R(rx + 4, ry - 4, 1, 5, TuftLight);
        }
    }

    private static readonly Color BankReflection = new("#204733");
    private static readonly Color BankDark = new("#473d32"), BankClay = new("#624d39"), BankDry = new("#806344");

    private void DrawBankTile(TileKind k, int tx, int ty, float X, float Y, int ts)
    {
        uint h = PlainsGenerator.Hash(Gen.Seed, tx, ty, 900);
        int worldX = tx * ts, worldY = ty * ts;

        var water = ShoreNeighbors(tx, ty, ts, water: true);
        bool cais = HasCaisShoreDetail(tx, ty) && Gen.NearCreek(tx, ty, 0.5f);
        bool outcrop = Gen.HasBasins && Gen.LakeAt(tx,ty)?.RockyShore(tx,ty)==true;
        const int step = 4;
        for (int sy = 0; sy < ts; sy += step)
            for (int sx = 0; sx < ts; sx += step)
            {
                float px = sx + 2f;
                float py = sy + 2f;
                float minDist = DistanceToShorePx(water, px, py, ts);
                float distFactor = Mathf.Clamp(minDist / 52f, 0f, 1f);
                distFactor = distFactor * distFactor * (3f - 2f * distFactor); // smoothstep

                float n = FractalNoise(worldX + px, worldY + py, 64, 930);
                float dryFactor = Mathf.Clamp(distFactor * 0.78f + n * 0.34f - 0.06f, 0f, 1f);

                Color sand = SampleBankGradient(dryFactor, (worldX + sx) / step, (worldY + sy) / step);
                sand = sand.Lerp(Water2, .28f * (1 - Mathf.SmoothStep(0, 9, minDist + (n - .5f) * 6)));
                if (!cais)
                {
                    float z = MeadowLight.Wave(worldX+px,worldY+py)+8*Mathf.Sin((worldX+px)*.012f+(worldY+py)*.021f);
                    Color earth = BankDark.Lerp(BankClay,Mathf.SmoothStep(-8,6,z)).Lerp(BankDry,Mathf.SmoothStep(6,14,z));
                    sand = sand.Lerp(earth,.71f*(1-Mathf.SmoothStep(20,56,minDist-z*.6f)));
                }
                if (cais)
                {
                    float sediment = WorldNoise(worldX + px, (worldY + py) * 2.4f, 36, 1253);
                    float wetLine = 1f - Mathf.SmoothStep(2f, 12f, minDist + (n - 0.5f) * 7f);
                    sand = sand.Lerp(SandWet, 0.35f * wetLine).Lerp(SandLight, 0.3f * sediment);
                }
                if (outcrop) sand = sand.Lerp(PebbleDark,.14f+.32f*n);
                R(X + sx, Y + sy, step, step, sand);
            }

        if (outcrop)
            for (int i=0;i<5;i++)
            {
                uint chip = PlainsGenerator.Hash(Gen.Seed,tx,ty,8510+i);
                float u = X+4+chip%23, v = Y+3+(chip>>8)%25;
                R(u-1,v,3+chip%4,2,PebbleDark);
                R(u,v-1,2+chip%3,1,Pebble);
            }
        if (cais)
            DrawCaisBankMarks(X, Y, ts, water, h);
        else if ((h % 2) == 0)
        {
            uint g = PlainsGenerator.Hash(Gen.Seed, tx, ty, 902);
            float px = X + 4 + (g % 22), py = Y + 4 + ((g >> 8) % 22);
            R(px, py, 3, 2, PebbleDark);
            R(px, py, 2, 1, Pebble);
        }
    }


    private bool HasCaisShoreDetail(int tx, int ty) =>
        Gen.Village is { } village && village.Fence.Size.X >= 22
        && village.Footprint.Grow(2).HasPoint(new Vector2I(tx, ty));

    private static readonly Color CaisBlueGreen = new("#67a294");

    private Color CaisWaterTone(Color water, float x, float y, float shoreDist,
        float pool, float blend)
    {
        // A wide blue-green band at the shore, with thinner sandbars inside the shallows.
        float coast = 1f - Mathf.SmoothStep(3f, 38f, shoreDist);
        float dune = FractalNoise(x * 0.7f, y * 1.65f, 68, 1245);
        float shoal = coast * Mathf.SmoothStep(0.35f, 0.68f, dune);
        water = water.Lerp(CaisBlueGreen, shoal * (.49f + .13f * blend));
        float cloud = WorldNoise(x * 0.74f, y * 1.3f, 96, 1246);
        float openWater = 1f - coast;
        return water.Lerp(Water2, openWater * (0.15f + cloud * 0.26f) * (1f - pool * 0.54f));
    }

    private void DrawCaisWaterMarks(float x, float y, int worldX, int worldY, int size,
        System.Collections.Generic.List<Rect2> banks, uint seed)
    {
        for (int i = 0; i < 4; i++)
        {
            uint mark = PlainsGenerator.Hash((int)seed, worldX + i, worldY, 1249);
            float px = 3 + mark % (uint)(size - 15);
            float py = 3 + (mark >> 12) % (uint)(size - 6);
            float shore = DistanceToShorePx(banks, px + 4f, py, size);
            float length = 4 + (mark >> 6) % 8;
            if (shore > 3f && shore < 21f)
            {
                // Broken bright arcs leave air between the shoreline and the deeper water.
                Color foam = Shallow.Lerp(WaterHi, 0.32f + (mark % 4) * 0.12f);
                R(x + px, y + py, length - 2, 1, foam);
                R(x + px + length - 2, y + py - 1, 2, 1, foam);
            }
            else if (shore >= 21f && i < 2)
            {
                Color glint = Water2.Lerp(WaterHi, 0.15f);
                R(x + px, y + py, length, 1, new Color(glint, 0.45f));
            }
        }
    }

    private void DrawCaisBankMarks(float x, float y, int size, System.Collections.Generic.List<Rect2> water, uint seed)
    {
        for (int i = 0; i < 3; i++)
        {
            uint grain = PlainsGenerator.Hash((int)seed, i, 0, 1251);
            float px = 3 + grain % (uint)(size - 9);
            float py = 3 + (grain >> 12) % (uint)(size - 8);
            float distance = DistanceToShorePx(water, px, py, size);
            if (distance < 6f || distance > 48f) continue;
            int width = 2 + (int)((grain >> 8) % 4);
            R(x + px, y + py + 1, width, 2, SandWet);
            R(x + px, y + py, width - 1, 1, Pebble);
        }

        float reedsX = 5 + seed % (uint)(size - 12), reedsY = 10 + (seed >> 9) % (uint)(size - 15);
        float reedDistance = DistanceToShorePx(water, reedsX, reedsY, size);
        if (seed % 3 != 0 || reedDistance < 5f || reedDistance > 23f) return;
        R(x + reedsX - 2, y + reedsY, 10, 2, SandWet);
        for (int stem = 0; stem < 4; stem++)
        {
            float dx = stem * 2f, height = 5 + ((seed >> (stem * 3)) & 3);
            R(x + reedsX + dx, y + reedsY - height, 1, height, stem % 2 == 0 ? TuftCool : TuftLight);
            R(x + reedsX + dx + (stem < 2 ? -1 : 1), y + reedsY - height - 1, 1, 2, TuftDark);
        }
    }

    private System.Collections.Generic.List<Rect2> ShoreNeighbors(int tx, int ty, int size, bool water)
    {
        var neighbors = new System.Collections.Generic.List<Rect2>();
        int radius = water ? 2 : 4;
        for (int dy = -radius; dy <= radius; dy++)
            for (int dx = -radius; dx <= radius; dx++)
            {
                if ((dx == 0 && dy == 0) || IsWater(tx + dx, ty + dy) != water) continue;
                // A rectangle behind one of the same class on its shortest route
                // cannot be closer to any point of the source tile.
                if (!water && (Mathf.Abs(dx)>1 || Mathf.Abs(dy)>1)
                    && !IsWater(tx+dx-System.Math.Sign(dx),ty+dy-System.Math.Sign(dy))) continue;
                neighbors.Add(new Rect2(dx * size, dy * size, size, size));
            }
        return neighbors;
    }

    private static float DistanceToShorePx(System.Collections.Generic.List<Rect2> neighbors, float px, float py, int size)
    {
        float minSquared = size * size * 16f;
        foreach (var tile in neighbors)
        {
            float dx = px - Mathf.Clamp(px, tile.Position.X, tile.End.X);
            float dy = py - Mathf.Clamp(py, tile.Position.Y, tile.End.Y);
            minSquared = Mathf.Min(minSquared, dx * dx + dy * dy);
        }
        return Mathf.Sqrt(minSquared);
    }

    private static Color SampleBankGradient(float t, int bx, int by)
    {
        // Dithering sutil sem quantização dura (elimina os anéis concêntricos na areia)
        float dither = Grao(bx, by) * 0.03f;
        t = Mathf.Clamp(t + dither, 0f, 1f);

        if (t < 0.35f) return SandWet.Lerp(Sand2, t / 0.35f);
        if (t < 0.72f) return Sand2.Lerp(Sand, (t - 0.35f) / 0.37f);
        return Sand.Lerp(SandLight, (t - 0.72f) / 0.28f);
    }
}

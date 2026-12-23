using Godot;
using SpiritOfMurin.Creatures;
using SpiritOfMurin.Elements;

namespace SpiritOfMurin.Dev;

public partial class Inspecao
{
    public sealed partial class FaunaView
    {
        // Only pose inputs are staged. No creature, AI, save, terrain or tuning instance is edited.
        private static readonly string[] Families = { "Javali", "Víbora", "Faisão", "Pato", "Falcão" };
        private static readonly string[] RestNames = { "Volta", "Assimétrica", "Sol", "Pedras", "Observação", "Alerta", "Preparo", "Bote", "Deslocamento", "Acomodação" };
        private static readonly string[] FlightNames = { "L", "SE", "S", "SO", "O", "NO", "N", "NE", "Curva", "Decolagem / pouso" };
        private static readonly float[] Masses = { 0,.15f,.25f,.35f };
        private static readonly BoarState[] BoarPoses = System.Enum.GetValues<BoarState>();
        private int _family, _poseIndex, _massIndex=2, _zoomArt=2;
        private bool _freezeAnatomy, _specialArt, _pairArt=true, _groupArt, _bonesArt, _shadeArt=true;
        private float _artTime, _rate=1;

        private bool AnatomyKey(Godot.Key k,bool echo)
        {
            if(k is Godot.Key.F or Godot.Key.Escape) return false;
            if(echo && k!=Godot.Key.N) return true;
            int count=_family==0?BoarPoses.Length:_family==1?RestNames.Length:FlightNames.Length;
            switch(k)
            {
                case Godot.Key.Tab: _family=(_family+1)%Families.Length; _poseIndex=_family>=2?2:0; break;
                case Godot.Key.Left: _poseIndex=(_poseIndex+count-1)%count; break;
                case Godot.Key.Right: _poseIndex=(_poseIndex+1)%count; break;
                case Godot.Key.Up: _massIndex=(_massIndex+1)%4; break;
                case Godot.Key.Down: _massIndex=(_massIndex+3)%4; break;
                case Godot.Key.Space: _freezeAnatomy=!_freezeAnatomy; break;
                case Godot.Key.N: _freezeAnatomy=true; _artTime+=1f/60; break;
                case Godot.Key.V: _rate=_rate>.25f?_rate*.5f:1; break;
                case Godot.Key.Z: _zoomArt=_zoomArt%3+1; break;
                case Godot.Key.S: _shadeArt=!_shadeArt; break;
                case Godot.Key.X: _bonesArt=!_bonesArt; break;
                case Godot.Key.C: _pairArt=!_pairArt; break;
                case Godot.Key.R: _specialArt=!_specialArt; break;
                case Godot.Key.G: _groupArt=!_groupArt; break;
            }
            return true;
        }

        private void DrawAnatomy()
        {
            string label=_family switch {0=>BoarPoses[_poseIndex].ToString(),1=>RestNames[_poseIndex],_=>FlightNames[_poseIndex]};
            Text($"{Families[_family]} · {label}    {_zoomArt}×   {_rate}×   {(_freezeAnatomy?"pausa":"")}   {_artTime:0.00}s",new(16,46),13);
            bool group=_family>=2 && _groupArt;
            bool pair=_pairArt&&!group;
            for(int i=0;i<(group?3:pair?2:1);i++)
            {
                bool rare=_specialArt ^ (pair&&i==0&&_family!=0);
                int m=pair&&i==0?0:_massIndex;
                float scale=_zoomArt*(_family==0&&rare?IronBoarSettings.Current.Scale:1);
                float x=group?320+(i-1)*65*scale:pair?160+i*320:320;
                float y=group&&i!=1?229:207;
                if(_family==1) x+=22*scale;
                if(!group||i==1)
                    Text((rare?"Raro":"Comum")+(_family==0?$" · {"ABCD"[m]} +{Masses[m]:0%}":""),new(x-36,278),10);
                DrawSetTransform(new(x,y),0,Vector2.One*scale);
                try { DrawSpecimen(rare,Masses[m],_artTime+(group?i*.061f:0)); }
                finally { DrawSetTransform(Vector2.Zero,0,Vector2.One); }
            }
            Text("Tab espécie   ← → pose / direção   ↑ ↓ largura   C comparar   R variante   G bando   F voltar",new(16,310),10);
            Text("Espaço pausa   N +1/60 s   V velocidade   Z zoom   S sombra   X eixos / coluna",new(16,332),10);
        }

        private void DrawSpecimen(bool rare,float mass,float t)
        {
            var guide=new Color("#ffda85");
            if(_family==0)
            {
                var st=BoarPoses[_poseIndex];
                float u=t%1, r=1-u;
                if(_shadeArt)
                    for(int j=-2;j<=2;j++)
                    {
                        float w=16+8*mass-j*j;
                        DrawRect(new Rect2(-w,j,w*2,1),ViboraArt.SombraCor);
                    }
                JavaliArt.Desenhar(this,st,rare,1,0,t*(st==BoarState.Charge?3:1.4f)%1,
                    st is BoarState.Charge or BoarState.Return or BoarState.ToShelter,
                    st==BoarState.Warn?u:0,st==BoarState.Recover?r*r:0,
                    st==BoarState.Dead?0:.5f*Mathf.Sin(t*3),st is BoarState.Sleep or BoarState.Dead,0,0,0,1,mass,_bonesArt);

                return;
            }
            if(_family==1)
            {
                var p=Viper.PoseOf(ViperState.Basking,Vector2.Right,t,0,rare);
                p.Fase=_poseIndex switch {5=>ViboraFase.Alerta,6=>ViboraFase.Enrolada,7=>ViboraFase.Bote,8=>ViboraFase.Rastejando,_=>ViboraFase.Aquecendo};
                p.Bote=Mathf.Sin(t*3)*.5f+.5f;
                p.RestShape=_poseIndex%5;
                p.QuietClock=t;
                p.HideShadow=!_shadeArt;
                float u=t%6;
                p.Settle=_poseIndex==9?Mathf.Clamp(Mathf.Min(u-2,5-u)*1.55f,0,1):_poseIndex<5?1:0;
                p.Travel=_poseIndex==9?(Mathf.Min(2,u)+Mathf.Max(0,u-5))*32:t*32;
                ViboraArt.Draw(this,p);
                if(_bonesArt)
                {
                    System.Span<Vector2> pts=stackalloc Vector2[81];
                    ViboraArt.Espinha(p,p.Curva.OuPadrao(),pts);
                    for(int j=2;j<pts.Length;j+=2) DrawLine(pts[j-2],pts[j],guide);
                }
                return;
            }
            float angle=_poseIndex switch {8=>t,9=>Mathf.Pi/2,_=>_poseIndex*Mathf.Pi/4};
            var d=Vector2.FromAngle(angle);
            float lift=_poseIndex==9?.5f-.5f*Mathf.Cos(t*2):1;
            float h=24*lift, bank=_poseIndex==8?.24f:0;
            int side=d.X<-.001f?-1:1;
            if(_family==4)
            {
                float stage=t%4;
                var state=_poseIndex!=9?HawkState.Soar:stage<1?HawkState.Climb:stage<2?HawkState.Soar:stage<3?HawkState.Dive:HawkState.Ground;
                if(_poseIndex==9) h=24*Mathf.Clamp(Mathf.Min(stage,3-stage),0,1);
                var p=Hawk.PoseOf(state,d,t,h,rare,0,stage%1,stage%1);
                p.Lado=side;
                p.Inclinacao=bank;
                p.Guides=_bonesArt;
                if(_shadeArt) FalcaoArt.Sombra(this,p);
                FalcaoArt.Ave(this,p);
            }
            else
            {
                var art=new AveArt(_family-1,rare,side,d,_bonesArt);
                if(_family==2)
                {
                    if(_shadeArt) FaisaoArt.Sombra(this,h,1+.18f*Mathf.Sin(t*26));
                    art.Pheasant(new FaisaoPose {Fase=lift<1?FaisaoFase.Decolando:FaisaoFase.Voando,Altura=h,Impulso=lift,Rumo=d,Bank=bank,Lado=side,T=t,CaudaDeFogo=rare},false);
                }
                else
                {
                    if(_shadeArt) PatoArt.Sombra(this,h,1+.15f*Mathf.Sin(t*17));
                    art.Duck(new PatoPose {Fase=PatoFase.Voando,Altura=h,Rumo=d,Bank=bank,Lado=side,T=t,Jade=rare},false);
                }
                art.Paint(this,0,h);
            }
            if(_bonesArt)
            {
                Vector2 o=new(0,-h-7);
                DrawLine(o-d*10,o+d*12,guide);
            }
        }
    }
}

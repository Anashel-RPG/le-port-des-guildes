using System;
namespace Port {
    public enum Vue { Marche, Construction, Tenue }
    public sealed class ReglesQuai {
        public Vue Mode {get; private set;}
        public int Teinte {get; private set;}
        public void Changer(Vue vue) { Mode = Mode == vue ? Vue.Marche : vue; }
        internal void RetablirTeinte(int i)=>Teinte=i>=0&&i<3?i:0;
        public void Decaler(int pas) { if(Mode==Vue.Tenue) Teinte=((Teinte+pas)%3+3)%3; }
        public const float Degagement=.87f;
        public static bool Emplacement(float x,float z,float px,float pz) {
            return Math.Abs(x)<=3.1f && Math.Abs(z)<=5f &&
                   (Math.Abs(px-x)>Degagement || Math.Abs(pz-z)>Degagement);
        }
    }
}

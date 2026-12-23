using UnityEngine;
using static UnityEngine.Mathf;
namespace Port {
 // Petites boucles locales, indépendantes du framerate.
 public sealed class Sons:MonoBehaviour {
    AudioSource ressac,pluie,effets;
    AudioClip pas,pose,cloche,prelude;
    // Une courte phrase de cordes pincées. Laisser le ressac seul au repos.
    static readonly float[] notes={196,293.665f,392,440,493.88f,587.33f,392,329.63f,293.665f,392};
    static readonly float[] temps={0,.48f,.95f,1.47f,2.12f,2.86f,3.90f,4.48f,5.15f,5.95f};
    static float Motif(float t){
        float y=0;
        for(int n=0;n<notes.Length;n++){
            float u=t-temps[n];
            if(u<0)break;
            if(u>2.96f)continue;
            float angle=u*notes[n]*2*PI;
            float attaque=Min(1,u*46);
            float souffle=Exp(-1.85f*u)*attaque*Min(1,(2.96f-u)*12);
            float corde=.48f*Sin(angle)+.31f*Sin(angle*1.0014f)+.18f*Sin(angle*2.002f)*Exp(-3*u);
            y+=souffle*(corde+.16f*Sin(.5f*angle));
        }
        return y;
    }
    const int rate=24000;
    static AudioClip Son(string id,float duree,int type){
        int n=RoundToInt(rate*duree);
        float[] e=new float[n];
        var alea=new System.Random(11+type);
        float a=0,b=0,c=0;
        for(int i=0;i<n;i++){
            float t=(float)i/rate;
            float v=(float)alea.NextDouble()*2-1;
            a+=.068f*(v-a);b+=.32f*(v-b);c+=.014f*(v-c);
            float souffle=.6f+.22f*Sin(2*PI*t/4)+.16f*Cos(2*PI*t/3);
            float x;
            switch(type){
                case 0:x=(.64f*a+.51f*c+.11f*b)*souffle;break;
                case 1:x=(.31f*b+.051f*v+.43f*a)*(.77f+.14f*Sin(t*PI));break;
                case 2:x=(.21f*Sin(701*t)+.35f*b)*Exp(-26*t)+.11f*v*Exp(-150*Abs(t-.087f));break;
                case 3:x=(.29f*Sin(454*t)+.15f*Sin(712*t)+.15f*a)*Exp(-14*t)+.24f*b*Exp(-100*Abs(t-.053f));break;
                case 5:x=Motif(t);break;
                default:x=0;
                    for(int j=0;j<3;j++){
                        float u=t-.142f*j;
                        float w=2*PI*(j==0?392:j==1?493.88f:587.33f);
                        if(u>0)x+=Min(1,u*180)*(.24f*Sin(w*u)*Exp(-2.1f*u)+.075f*Sin(2.006f*w*u)*Exp(-4*u)+.045f*Sin(3.98f*w*u)*Exp(-6*u));
                    }break;
            }
            e[i]=x*Min(1,Min(t*(type<2?6:1200),(duree-t)*18));
        }
        #if PORT_ESSAI
        banque[type]=e;
#endif
        var clip=AudioClip.Create(id,n,1,rate,false);clip.SetData(e,0);return clip;
    }
    public static Sons Creer(Camera cam){
        if(!cam.TryGetComponent<AudioListener>(out _))cam.gameObject.AddComponent<AudioListener>();
        var a=cam.gameObject.AddComponent<Sons>();
        AudioSource Source(){var s=cam.gameObject.AddComponent<AudioSource>();s.playOnAwake=false;s.spatialBlend=0;return s;}
        a.ressac=Source();a.pluie=Source();a.effets=Source();
        a.ressac.clip=Son("Ressac",12,0);a.ressac.loop=true;a.ressac.volume=.41f;a.ressac.Play();
        a.pluie.clip=Son("Averse",8,1);a.pluie.loop=true;a.pluie.volume=0;a.pluie.Play();
        a.pas=Son("Pas",.32f,2);a.pose=Son("Bois",.53f,3);a.cloche=Son("Cloche de bord",2.45f,4);
        a.prelude=Son("Arrivée au marché",8.94f,5);
        return a;
    }
    internal void Ambiance(float p,bool muet){ressac.volume=muet?0:.41f;pluie.volume=muet?0:.52f*p;effets.mute=muet;}
    internal void Pas(float v)=>Jouer(pas,2,.43f+.045f*v);
    internal void Pose()=>Jouer(pose,3,.56f);
    internal void Prelude()=>Jouer(prelude,5,.17f);
    internal void Cloche()=>Jouer(cloche,4,.38f);
    void Jouer(AudioClip clip,int type,float gain){
        effets.PlayOneShot(clip,gain);
#if PORT_ESSAI
        float[] source=banque[type];
        for(int i=0;i<source.Length&&i+index<piste.Length;i++)piste[index+i]+=source[i]*gain;
#endif
    }
#if PORT_ESSAI
    internal static float[] piste=new float[rate*24];
    internal static int index;
    static readonly float[][] banque=new float[6][];
    internal void Piste(){
        for(int j=index;j<index+800;j++)piste[j]+=banque[0][j%banque[0].Length]*ressac.volume+banque[1][j%banque[1].Length]*pluie.volume;
    }
#endif
 }
}

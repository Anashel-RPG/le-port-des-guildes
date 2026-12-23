using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;
using static Port.Forme;
namespace Port {
 internal sealed partial class Rade {
    readonly System.Random rng=new System.Random(203);
    float A(float a,float b)=>a+(b-a)*(float)rng.NextDouble();
    int Pick(params int[] c)=>c[rng.Next(c.Length)];
    const int Acajou=0x87432a,Chene=0xb96b36,Ombre=0x492833,Blanc=0xffe6ae,Rouge=0xc3283b,Miel=0xe8ab45,Bleu=0x166986;
    Material peinture,voilure;
    public readonly Material pierre;
    readonly Reflets reflets;
    public readonly Patine patine;
    public void Finition(int niveau)=>peinture.SetFloat("_Finition",niveau);
    readonly Transform port; public readonly Material pigment;
    public readonly Transform grandVoile, bateau;
    public readonly Light soleil;
    readonly Transform[] oiseaux=new Transform[8],ailes=new Transform[16];
    readonly Transform[] pavillons=new Transform[7];

    float pluie,soir;
    public float Pluie=>pluie;
    public Rade(Camera cam,Transform caisse){
        port=Node("La rade",null,V.zero);
        QualitySettings.antiAliasing=4;
        QualitySettings.shadows=ShadowQuality.All;QualitySettings.shadowDistance=34;
        QualitySettings.shadowResolution=ShadowResolution.VeryHigh;
        QualitySettings.shadowProjection=ShadowProjection.StableFit;
        QualitySettings.shadowCascades=2;QualitySettings.shadowCascade2Split=.32f;
        QualitySettings.vSyncCount=1;Application.targetFrameRate=60;
        cam.allowHDR=false;cam.allowMSAA=true;cam.renderingPath=RenderingPath.Forward;cam.nearClipPlane=.055f;
        cam.farClipPlane=155;cam.clearFlags=CameraClearFlags.Skybox;
        pigment=new Material(Resources.Load<Shader>("Pigment"));
        var brosse=Resources.Load<TextAsset>("Pigments");
        var brosseFine=new Texture2D(1024,1024,TextureFormat.RGBA32,true,true){
            name="Aplats, reprises, taches et éclats",wrapMode=TextureWrapMode.Repeat,
            filterMode=FilterMode.Trilinear,anisoLevel=4};
        // Le fichier contient le niveau de base. Unity calcule les niveaux réduits.
        brosseFine.SetPixelData(brosse.bytes,0);
        brosseFine.Apply(true,true);
        Shader.SetGlobalTexture("_Pigments",brosseFine);
        Shader.SetGlobalTexture("_PortAtelier",Resources.Load<Texture2D>("Atelier"));
        Shader.SetGlobalTexture("_PortEtoffes",Resources.Load<Texture2D>("Voilure"));
        RenderSettings.skybox=new Material(Resources.Load<Shader>("Air"));
        soleil=GameObject.Find("Soleil").GetComponent<Light>();
        soleil.shadowNearPlane=.12f;soleil.shadowBias=.035f;soleil.shadowNormalBias=.24f;soleil.shadows=LightShadows.Soft;
        RenderSettings.sun=soleil;
        var eau=GameObject.Find("Eau");eau.GetComponent<Renderer>().sharedMaterial=new Material(Resources.Load<Shader>("Mer"));
        eau.transform.position=new V(0,-.875f,0);
        foreach(var f in Object.FindObjectsByType<MeshCollider>())
            if(f.TryGetComponent<Renderer>(out var rr))rr.enabled=false;
        var fC=new Forme();Caisse(fC,V.zero,.74f);fC.Finish("Pin et laiton",caisse,pigment).localScale=V.one/.74f;
        caisse.GetComponent<Renderer>().enabled=false;
        pigment.SetTexture("_Paves",Resources.Load<Texture2D>("Paves"));
        pigment.SetTexture("_Relief",Resources.Load<Texture2D>("Relief"));
        pigment.SetTexture("_Bois",Resources.Load<Texture2D>("Matieres"));
        voilure=new Material(pigment);
        voilure.SetFloat("_Gonfle",1f);
        pierre=new Material(Resources.Load<Shader>("Greve"));
        pierre.SetTexture("_GrainCalcaire",Resources.Load<Texture2D>("GrainCalcaire"));
        pierre.SetTexture("_FailleCalcaire",Resources.Load<Texture2D>("FailleCalcaire"));
        pierre.SetTexture("_Veine",Resources.Load<Texture2D>("Fleur-de-sel"));
        reflets=cam.gameObject.AddComponent<Reflets>();
        reflets.Lier(pierre,eau.GetComponent<Renderer>());
        patine=cam.gameObject.AddComponent<Patine>();
        Quai();Maisons();Lointain();Chantier();
        Dalles();Floraison();Escales();Houle(eau);
        bateau=Node("La Linotte",port,P(4.39f,-.78f,20.8f));
        bateau.localRotation=R(0,14,0);
        bateau.localScale=V.one*1.22f;grandVoile=Navire(bateau,true);
        Accastillage(bateau);
        for(int i=0;i<3;i++){
            var barque=Node("Gabare",port,i==0?P(26,-.74f,31):i==1?P(-16,-.75f,-12):P(26,-.76f,-12));
            barque.localRotation=R(0,i*77-18);barque.localScale=V.one*(i==0?.64f:.44f);
            Navire(barque,false);
        }
        CreerSternes();
    }
    public void Animer(float t,float dt,float lever,bool pleut,bool couchant){
        pluie=MoveTowards(pluie,pleut?1:0,dt*.72f);soir=MoveTowards(soir,couchant?1:0,dt*.65f);
        AnimerDevantures(t,pluie);
        reflets.Intensite(pluie);
        pierre.SetFloat("_Temps",t);
        soleil.transform.rotation=Q.Slerp(R(39,-72),R(16,162),soir);
        soleil.intensity=1f;soleil.shadowStrength=.92f-.61f*pluie;
        Shader.SetGlobalFloat("_Pluie",pluie);Shader.SetGlobalFloat("_Soir",soir);
        Shader.SetGlobalVector("_Astre",-soleil.transform.forward);
        bateau.localPosition=P(4.39f,-.78f+.055f*Sin(t*1.6f),20.8f);
        bateau.localRotation=R(.6f*Sin(.96f*t),14,.65f*Sin(t*1.28f));
        grandVoile.localScale=P(1,.78f+.22f*lever,.74f+.26f*lever+.05f*Sin(t*2));
        for(int i=0;i<pavillons.Length;i++)if(pavillons[i])
            pavillons[i].localRotation=R(0,7*Sin(t*2+i)+2*Cos(t*5+i),0);

        Voler(t);
    }
    const float Travee=4.35f;
    void Quai(){
        var f=new Forme();
        f.Box(P(-1.45f,-.7f,2),P(12.66f,1.32f,34),0x80685f,Pierre);
        // Le lit de mortier reste quatre centimètres sous les pierres près de Maëlle.
        void PlanDistant(float x0,float z0,float x1,float z1){
            f.Face(P(x0,0,z0),P(x0,0,z1),P(x1,0,z1),P(x1,0,z0),0xffffff,12,V.up);
        }
        PlanDistant(-7.78f,-15,4.88f,-11.94f);
        PlanDistant(-7.78f,11.94f,4.88f,19);
        PlanDistant(-7.78f,-11.94f,-5.16f,11.94f);
        PlanDistant(4.61f,-11.94f,4.88f,11.94f);
        // Le FBX original reste sous l'axe de marche. Deux bandes prolongent le sol de chaque côté.
        for(int s=-1;s<=1;s+=2){
            var rive=Node("Bord du quai",port,P(s*3.445f,-.14f,0));
            rive.gameObject.AddComponent<BoxCollider>().size=P(2.87f,.28f,12);
        }
        for(int k=-15;k<19;k++){
            // Les pierres sont tracées dans Escales. Garder la séquence des accessoires.
            for(int h=0;h<3;h++)rng.Next(4);
            if(k%2==0)for(int i=0;i<4;i++)f.Bloc(P(-4.94f-i*.27f,.045f,k+.5f),P(.26f,.1f,.99f),.02f,T(Chene,A(.72f,1.12f)),Bois);
        }
        for(int i=-2;i<=6;i++){
            V p=P(4.94f,0,-5.68f+3.21f*i);
            // Escales pose un seul pieu carré et son amarre à cet emplacement.
            if(i%4==3)Lanterne(f,p+V.up*.85f,.7f);
            else if(i%3==1)Tonneau(f,p+P(-.676f,0,-.42f),.82f);
        }
        for(int side=-1;side<=1;side+=2){
            float z=6.32f*side;
            for(int i=-1;i<=1;i+=2){
                V p=P(i*3.44f,0,z);
                f.Band(p+V.up*.33f,.089f,.87f,Acajou,Bois);
                f.Band(p+V.up*.755f,.106f,.046f,Miel,Or);
                // Côté marché, rejoindre le montant de l'étal et libérer l'axe du seuil.
                V retour=i<0?P(-5.27f+.48f,0,side*(2*Travee-1.57f)):P(4.795f,0,z);
                if(i>0){
                    f.Band(retour+V.up*.342f,.086f,.836f,Acajou,Bois);
                    f.Band(retour+V.up*.758f,.102f,.047f,Miel,Or);
                }
                f.Band(retour+V.up*.678f,.095f,.109f,0x513540,Or);
                f.Band(retour+V.up*.712f,.099f,.009f,Miel,Or);
                f.Band(retour+V.up*.642f,.099f,.009f,Miel,Or);
                MainCourante(f,p+V.up*.6f,retour+V.up*.678f,.13f);
            }
            if(side==-1)MainCourante(f,P(-3.44f,.61f,z),P(3.44f,.61f,z),.29f);
        }
        f.Repere(P(1.78f,0,0));
        for(int i=0;i<2;i++){
            float y=.34f;
            f.Box(P(-.57f+1.14f*i,y,5.98f),P(.17f,.62f,.2f),Acajou,Bois);
        }
        f.Rod(P(-.7f,.52f,5.98f),P(.7f,.52f,5.98f),.14f,.14f,0x67301d,Bois,14);
        for(int i=-6;i<=6;i++)f.Rod(P(.065f*i,.52f,5.98f),P(.065f*i+.059f,.52f,5.98f),.17f,.17f,0xe0af65,Toile,14);
        f.Rope(P(0,.62f,6),P(3.45f,.95f,19.3f),.44f,.028f);
        f.Finish("Dallage et amarres",port,pigment);
        f=new Forme();
        for(int i=-2;i<=3;i++){
            if(i==3||i==0)continue;
            f.Repere(P(-5.27f,0,i*Travee),90);
            Etable(f,i+4);
        }
        f.Repere(V.zero);

        Caisse(f,P(-4.37f,.34f,5.17f),.68f);Caisse(f,P(-4.37f,.871f,5.17f),.39f);
#if PORT_ESSAI
        fruitsSurBois=f.fruitsBas;fruitsEmpiles=f.fruitsHauts;
#endif
        f.Finish("Marché aux épices",port,pigment);
        for(int i=-2;i<=2;i++){
            var bouquet=new Forme();
            if(i==0||i==-1)continue;
            V pot=P(-4.4f,0,i==2?5.812f:i==1?2.945f:i*2.67f+.5f);
            Pot(bouquet,pot,.74f);
            if(i==2)PanierFleuri(bouquet,pot+V.up*.296f);
            if(i==1)Pot(bouquet,P(4.49f,.02f,i*2.65f-.42f),.66f);
            bouquet.Finish("Capucines et marguerites",port,pigment);
        }
    }
    void Lanterne(Forme f,V p,float scale){
        V U=V.up*scale;
        f.Rod(p,p+U*.08f,.19f*scale,.14f*scale,0x52344a,Or,6);
        f.Rod(p+U*.08f,p+U*.38f,.122f*scale,.16f*scale,0xffbd61,Lumiere,6);
        f.Rod(p+U*.38f,p+U*.54f,.235f*scale,.044f*scale,0x33384c,Or,6);
        for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2){
            V d=P(.09f*i,0,.09f*j)*scale;
            f.Bar(p+d,p+d*1.37f+U*.39f,.024f*scale,0x4e3042,Or);
        }
        f.Band(p+U*.4f,.217f*scale,.03f*scale,Miel,Or,6);
    }
    void Caisse(Forme f,V p,float s){
        f.Box(p,V.one*(s*.94f),0x572e21,Bois);
        for(int i=-1;i<=1;i+=2){
            for(int k=-2;k<=2;k++){
                f.Box(p+P(k*.18f,0,.47f*i)*s,P(.168f,.91f,.02f)*s,T(Chene,A(.72f,1.1f)),Bois);
                f.Box(p+P(i*.47f,0,k*.18f)*s,P(.02f,.91f,.168f)*s,T(Chene,A(.76f,1.14f)),Bois);
            }
            f.Bar(p+P(-.39f,-.39f,.49f*i)*s,p+P(.39f,.39f,.49f*i)*s,.095f*s,0xe09246,Bois,.04f*s);
            for(int j=-1;j<=1;j+=2){
                f.Box(p+P(.45f*i,0,.45f*j)*s,P(.129f,1,.129f)*s,0xd98a43,Bois);
                f.Box(p+P(0,.445f*i,.46f*j)*s,P(.99f,.108f,.115f)*s,0xd1823f,Bois);
                f.Box(p+P(.46f*i,.445f*j,0)*s,P(.1f,.108f,.975f)*s,0xd68941,Bois);
                f.Box(p+P(.445f*i,.445f,.46f*j)*s,P(.15f,.112f,.125f)*s,Miel,Or);
            }
        }
        for(int i=-2;i<3;i++)f.Box(p+P(i*.177f,.477f,0)*s,P(.168f,.033f,.83f)*s,Chene,Bois);
        Embleme(f,p+V.back*.518f*s,s*.46f,0xffd07d,false);
    }
    void Tonneau(Forme f,V p,float k){
        float[] r={.28f,.32f,.34f,.32f,.28f};
        for(int i=0;i<4;i++){
            f.Rod(p+V.up*(i*.215f*k),p+V.up*((i+1)*.215f*k),r[i]*k,r[i+1]*k,T(Chene,1-.08f*(3-i)),Bois,13);
            if(i!=2)f.Band(p+V.up*((i*.215f+.04f)*k),(r[i]+.025f)*k,.053f*k,0x575063,Or,13);
        }
        f.Band(p+V.up*(.84f*k),.3f*k,.053f*k,0x574151,Or,13);
        f.Band(p+V.up*(.874f*k),.26f*k,.02f*k,0xd7934b,Bois,13);
        for(int i=0;i<13;i++){
            float a=i*2*PI/13;V d=P(Sin(a),0,Cos(a));
            for(int j=0;j<4;j++)f.Bar(p+k*d*r[j]+V.up*(j*.215f*k),p+k*d*r[j+1]+V.up*((j+1)*.215f*k),.009f,0x703a26);
            for(int j=0;j<4;j++){
                float y=j==3?.84f:j==2?.685f:.04f+.215f*j;
                float rayon=j==3?.301f:j==0?.305f:.347f;
                f.Ball(p+(d*rayon+V.up*y)*k,V.one*.014f*k,0xd99e56,Or,6);
            }
        }
        for(int i=-3;i<=3;i++){
            float decal=i*.071f;
            float portee=2*Sqrt(.247f*.247f-decal*decal);
            f.Bloc(p+P(decal,.893f,0)*k,P(.067f,.022f,portee)*k,.006f,T(0xab6a35,.98f+.123f*Sin(i*4.7f)),Bois);
        }
        for(int i=0;i<28;i++){
            V Cercle(int j)=>p+k*P(.309f*Cos(j*2*PI/28),.749f+.067f*Sin(j*2*PI/28),.309f*Sin(j*2*PI/28));
            f.Rod(Cercle(i),Cercle(i+1),.023f*k,.023f*k,0xefbd76,Toile,6,false);
        }
    }
    // Les douze lés et les deux chevrons partagent la même courbe.
    static V ToileEtal(float a,float t,int i){
        float pli=.014f*Cos(24*PI*a)-.056f*Sin(PI*a)-.013f*Sin(PI*4*a+i);
        return P((a-.5f)*3.36f,2.431f+.56f*Pow(t,1.64f)+(1-t)*pli,1.25f-2.11f*t+.021f*Sin(4*a*PI)*(1-t));
    }
    void Etable(Forme f,int i){
        int stripe=i==6?0xf1b64d:Rouge;
        if(i==6){
            f.Bar(P(1.486f,1.921f,.47f),P(1.804f,1.921f,.47f),.034f,Acajou);
            Tresse(f,P(1.688f,1.921f,.535f),true);
        }
        for(int j=-1;j<=1;j+=2){
            Montant(f,j);
            V Appui(float t)=>ToileEtal(.5f+1.57f*j/3.36f,t,i)-V.up*.064f;
            V bout=Appui(.034f);
            for(int k=0;k<7;k++){
                V a=k==0?bout:Appui(k/7f),b=Appui((k+1)/7f);
                f.Bar(a,b+(b-a).normalized*.012f,.08f,Chene);
            }
            f.Bar(P(1.57f*j,1.84f,.48f),P(1.57f*j,2.304f,1.163f),.063f,Acajou);
            f.Rod(P(j*1.536f,2.304f,1.163f),P(j*1.621f,2.304f,1.163f),.024f,.024f,Miel,Or,8);
            f.Box(P(j*1.57f,.127f,.48f),P(.171f,.254f,.18f),0x846653,Pierre);
        }
        f.Bloc(P(0,2.304f,1.163f),P(3.317f,.08f,.094f),.009f,Acajou,Bois);
        // Muralière sous la sablière. Elle reçoit les deux abouts de chevron.
        f.Bloc(P(0,2.957f,-.915f),P(3.334f,.158f,.124f),.009f,Acajou,Bois);
        for(int k=-1;k<=1;k++)f.Ball(P(k*1.43f,2.92f,-.852f),V.one*.016f,0x422c29,Or,7);

        for(int j=0;j<12;j++){
            int c=j%2==0?Blanc:stripe;
            V S(float u,float t)=>ToileEtal((j+u)/12,t,i);
            V Bord(float u)=>S(u,0)+P(0,-.174f-.064f*Sin(PI*u),.022f*Sin(2*PI*u+.97f*j)+.036f);
            for(int k=0;k<6;k++){
                float a=k/6f,b=(k+1)/6f;
                for(int m=0;m<7;m++)
                    f.Face(S(a,m/7f),S(b,m/7f),S(b,(m+1)/7f),S(a,(m+1)/7f),c,Toile);
                V A=S(a,0),B=S(b,0),C=Bord(b),D=Bord(a);
                f.Face(A,D,C,B,T(c,.939f+.045f*Cos(6*a)),Toile);
                f.Rod(C,D,.007f,.007f,T(c,.79f),Toile,5,false);
                if(j%2==1)f.Rod(V.Lerp(A,D,.87f),V.Lerp(B,C,.87f),.003f,.003f,0xffce83,Toile,5,false);
            }
        }
        f.Box(P(0,.39f,-.035f),P(2.98f,.78f,.78f),0x633325,Bois);
        for(int j=0;j<17;j++)f.Bloc(P((j-8)*.174f,.38f,.378f),P(.167f,.752f,.076f),.012f,T(0xb06a3c,A(.73f,1.04f)),27);
        f.Bloc(P(0,.779f,-.06f),P(3.08f,.105f,.97f),.013f,0xaf713c,28);
        for(int m=0;m<4;m++){
            float x=(m-1.5f)*.745f;
            for(int j=0;j<2;j++){
                f.Bloc(P(x,.824f+.092f*j,.398f),P(.736f,.089f,.069f),.008f,T(0xc18349,1+.095f*Sin(i*m+j*2.3f)),28);
            }
            f.Box(P(x,.918f,.39f),P(.729f,.013f,.089f),0xe2a566,28);
            for(int j=-1;j<=1;j+=2){
                f.Bloc(P(x+j*.324f,.865f,.437f),P(.041f,.183f,.022f),.005f,0x694330,Or);
                for(int h=-1;h<=1;h+=2)f.Ball(P(x+j*.324f,.869f+.064f*h,.451f),V.one*.012f,0xe5ab64,Or,9);
                f.Bloc(P(x+j*.354f,.882f,.028f),P(.03f,.096f,.737f),.006f,Chene,28);
            }
            int genre=(i+m)%4;
            int teinte=genre==0?0xffac11:genre==1?0xe52c21:genre==2?0xbacd33:0x7d376b;
            int modele=genre==0?25:genre==1?23:genre==2?24:26;
            f.Cageot(P(x,.8315f,.109f));
            for(int l=0;l<17;l++){
                float phase=l*4.01f+i*1.47f+3.93f*m;
                float dim=A(.91f,1.045f);
                V p=P(x+(l%4-1.5f)*.165f+A(-.008f,.008f),.921f+A(-.005f,.011f),.29f-l/4*.164f);
                if(l>11)p+=P(.015f,.123f+.012f*Cos(phase),.249f);
                if(l==16)p=P(x+.005f,1.038f,.207f);
                if(genre==2)p.y+=.02f;
                f.Fruit(p,modele,T(teinte,1+.093f*Sin(phase)),dim,phase,i>=5,l>11);
            }
            if(i==6&&genre==0){
                V pied=P(x+.231f,1.019f,-.312f);
                f.Band(pied-P(0,.172f,0),.133f,.035f,Acajou,Bois);
                f.Rod(pied-P(0,.158f,0),pied,.089f,.069f,Chene,Bois);
                f.Band(pied-P(0,.012f,0),.123f,.036f,Miel,Bois);
                f.Rod(pied,pied+V.up*.102f,.169f,.204f,0xb37643,Bois,20);
                f.Cageot(pied+V.up*.102f);
                for(int j=0;j<6;j++){
                    float a=j*PI/3;
                    f.Band(pied+V.up*(j*.019f+.014f),.175f+.006f*j,.011f,j%2==0?0xe8ad60:0x9a592c,Bois,21);
                    f.Fruit(pied+P(.129f*Cos(a),.133f,.129f*Sin(a)),25,0xffad16,.81f,a,true);
                }
                f.Fruit(pied+V.up*.211f,25,0xffbe2c,1.053f,1.27f,true,true);
            }
        }
    }
    void Pot(Forme f,V p,float s){
        f.Rod(p,p+V.up*.39f*s,.161f*s,.282f*s,0xbb5433,Pierre,12);
        f.Band(p+V.up*(.4f*s),.307f*s,.085f*s,0xe67f4f,Pierre,12);
        f.Band(p+V.up*(.325f*s),.268f*s,.027f*s,0xffbd56,Or,12);
        Bouquet(f,p+V.up*(.4f*s),s);
    }
    void Bouquet(Forme f,V p,float s){
        for(int k=0;k<29;k++){
            float a=k*2.39996f;V d=P(Sin(a),0,Cos(a));
            V m=p+(d*A(.10f,.39f)+V.up*A(.11f,.38f))*s;
            V b=m+V.up*(s*A(.068f,.224f));
            f.Rod(p,m,.009f*s,.007f*s,0x4f792c,Feuille,5,false);
            f.Rod(m,b,.007f*s,.006f*s,0x4f792c,Feuille,5,false);
            f.Ball(m,P(.065f,.17f,.038f)*s,Pick(0x328445,0x93bc37,0x579836,0x1c7151),Feuille,6,R(52,a*Rad2Deg,A(-40,40)));
            if(k%3==0)continue;
            Q rot=R(A(-34,34),a*Rad2Deg,A(-57,64));
            int c=Pick(0xf44961,0xffdeed,0xffad20,0xfb6e3c,0xb759d9,0xfffbce);
            f.Rosette(b,rot*V.up,.086f*s,c,5,a,false);
        }
    }
    void Maisons(){
        for(int k=-4;k<=3;k++){
            var f=new Forme();
            if(k==0){
                var halle=Object.Instantiate(Resources.Load<GameObject>("Primeurs"),port);
                halle.name="Maison des primeurs";
                halle.transform.localPosition=P(-6.59f,0,0);
                halle.transform.localRotation=R(0,90,0);
                halle.transform.localScale=P(.9f,1,1);
                // La tringle et les supports sont ceux de la boutique modélisée dans Blender.
                Tenture(P(-5.809f,5.221f,.094f),P(1.045f,1.306f,.64f),90);
                peinture=new Material(Resources.Load<Shader>("Etal"));
                peinture.SetTexture("_Peinture",Resources.Load<Texture2D>("Facade"));
                peinture.SetTexture("_Matiere",Resources.Load<Texture2D>("Matieres"));
                foreach(var rendu in halle.GetComponentsInChildren<MeshRenderer>()){
                    rendu.sharedMaterial=peinture;
                    rendu.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.TwoSided;
                    var mesh=rendu.GetComponent<MeshFilter>().sharedMesh;
                    if(!mesh.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.TexCoord2))
                        throw new System.InvalidOperationException("UV des matières absents");
                }
                f.Box(P(-8.64f,2.69f,0),P(3.04f,5.39f,4.33f),0xe5b379,Pierre);
                f.Box(P(-9.24f,6.39f,0),P(2.54f,.194f,4.33f),0xb34922,Pierre,R(0,0,29));
                // L'import du modèle ne crée ce point que si la lanterne d'origine a été retirée.
                var crochet=halle.transform.Find("Crochet du fanal");
                if(crochet)Fanal(f,port.InverseTransformPoint(crochet.position),.855f,65f);
                f.Finish("Arrière de la halle",port,pigment);
                continue;
            }
            f.Repere(P(-6.65f,0,-k*Travee),90);
            Devanture(f,-k);
            f.Finish("Façade du marché",port,pigment);
        }
    }
    void Maison(Forme f,float w,float h,int col){
        float d=w*1.1f;
        f.Box(P(0,h/2,-d/2),P(w,h,d),col,Pierre);
        int tuile=Pick(0xe05023,0xad3c2c,0xcc4722,0xdb6126);
        float height=.49f*w;
        f.Tri(P(-w*.5f,h,0),P(w*.5f,h,0),P(0,h+height,0),col,Pierre,V.forward);
        for(int s=-1;s<=1;s+=2){
            float a=Atan2(height,.5f*w);
            float len=w*.56f/Cos(a);
            f.Box(P(s*w*.257f,h+height*.48f,-d/2),P(len,.16f,d+.48f),tuile,Pierre,R(0,0,-s*a*Rad2Deg));
            f.Bar(P(s*w*.54f,h-.07f,.17f),P(0,h+height+.04f,.17f),.15f,Acajou);
            f.Box(P(s*(w*.5f-.08f),h*.5f,.025f),P(.14f,h,.14f),0x703634,Bois);
        }
        f.Box(P(.26f*w,h+height*.69f,-d*.6f),P(.16f*w,w*.6f,.168f*w),col,Pierre);
        f.Box(P(.26f*w,h+height,-d*.6f),P(.21f*w,.18f,.23f*w),tuile,Pierre);
        for(int k=0;k<2;k++){
            float y=h*(.23f+.53f*k);
            if(y>h-.26f)break;
            f.Box(P(0,y-.89f,.02f),P(w,.14f,.11f),Acajou,Bois);
            for(int i=-1;i<=1;i+=2){
                float x=i*.24f*w,u=Min(.82f,w*.205f);
                f.Box(P(x,y,.01f),P(u,1.31f*u,.115f),0x302b44);
                f.Box(P(x,y,.089f),P(.055f,1.31f*u,.08f),Chene);
                f.Box(P(x,y+.14f,.089f),P(u,.056f,.08f),Chene);
                f.Box(P(x,y-u*.68f,.06f),P(u*1.3f,.095f,.23f),col);
                for(int r=-1;r<=1;r+=2){
                    f.Box(P(x+r*u*.697f,y,.076f),P(.26f*u,1.29f*u,.074f),Pick(Bleu,Acajou,Chene),Bois);
                    f.Box(P(x+r*.216f*u,y+.27f*u,.075f),P(.38f*u,.31f*u,.032f),0xf1b146,Lumiere);
                }
                if(i==1)f.Box(P(x,y-u*.66f,.14f),P(1.13f,.16f,.24f),0x728633,Feuille);
            }
        }
    }
    void Lointain(){
        var l=new Forme();
        for(int k=0;k<45;k++){
            float a=k*6.2832f/45;
            float x=Sin(a)*A(49,69),z=Cos(a)*A(54,66),h=A(5,14)+4*Sin(a*6);
            // Consommer quatre tirages par rocher pour garder la suite du décor stable.
            if(a<1.74f){
                if(k<=3||k>=9)for(int i=0;i<28;i++)rng.NextDouble();
            }else{
                V taille=P(A(7,15),h,A(9,17));
                int ton=Pick(0x6595b2,0x63999a,0x7284a4,0x75a6ad);
                if(k>=20)Massif(l,P(x,0,z),taille,ton,k);
            }
        }
        RecifsDuLarge(l);
        for(int k=-6;k<1;k++){
            float x=k*3.68f-4,z=34+Cos(k)*2;
            int c=Pick(0xc88966,0xf3ce9a,0xf5b983,0xffe4bc);
            l.Repere(P(x,-.95f,z),180+A(-20,20));
            Maison(l,3.43f,A(3.2f,7f),c);
        }
        l.Repere(V.zero);
        l.Box(P(-13,-1,34),P(32,2.2f,4),0xbe916f,Pierre);
        Corniche(l);
        Citadelle(l);
        // Les mêmes toits sont visibles depuis l'eau et dans la vue du dessus.
        l.Repere(V.zero);
        l.Box(P(-19.9f,-1.13f,5),P(24.55f,2.2f,42),0xa39375,Pierre);
        l.Face(P(-32,.009f,-16),P(-32,.009f,26),P(-7.7f,.009f,26),P(-7.7f,.009f,-16),0xffffff,12,V.up);
        l.Box(P(-4.25f,-.86f,21),P(8.76f,1.69f,7.1f),0x9b897e,Pierre);
        l.Face(P(-8.62f,.008f,17.45f),P(-8.62f,.008f,24.54f),P(.13f,.008f,24.54f),P(.13f,.008f,17.45f),0xffffff,12,V.up);
        for(int k=0;k<2;k++){
            l.Repere(P(-6.03f+3.69f*k,.014f,20.48f),180);
            float hauteur=2.87f+.43f*k;
            Maison(l,3.51f,hauteur,k==0?0xf8dfb6:0x81c6bb);
            Logis(l,hauteur,k);
        }
        l.Repere(V.zero);
        for(int row=0;row<3;row++)for(int k=-3;k<=4;k++){
            float x=-13.45f-5.87f*row,z=k*4.91f;
            if(k==row||k==3&&row==1){
                l.Repere(V.zero);
                l.Band(P(x,1.37f,z),.27f,3.14f,Acajou,Bois);
                for(int i=0;i<9;i++)l.Ball(P(x+A(-1,1),A(2.71f,5.48f),z+A(-1.34f,1.34f)),P(1.54f,1.32f,1.5f),Pick(0x91b343,0x538535,0x37815b),Feuille,10);
            }else{
                l.Repere(P(x,0,z),90);
                Maison(l,4.36f,A(3.04f,5.69f),Pick(0xf1c478,0xe88e58,0xfbe0ae,0x88c9b3));
            }
        }
        l.Repere(V.zero);
        for(int j=-3;j<7;j++){
            l.Repere(P(j*4,-.16f,-20+Cos(j)),A(-8,6));ContreQuai(l,j,A(3.1f,6),Pick(0x90cbc5,0xf3a665,Blanc));
        }
        RetourDuMarche(l);
        for(int i=0;i<49;i++){
            float z=i*.77f-14.4f;
            float h=A(.19f,.55f);
            float x=A(5.04f,5.27f),profondeur=A(.36f,.71f);
            int c=Pick(0x475363,0x646554,0x65806a,0x636776);
            if(z>3.87f&&z<7.35f)continue;
            Enrochement(l,P(x,-.81f,z),h,profondeur,c);
            Ressac(x,z,.467f,profondeur*.97f);
        }
        l.Finish("Citadelle et falaises",port,pigment,V.zero,false);
    }
    Transform Navire(Transform root,bool principal){
        var f=new Forme();
        V Coque(float u,float v,float side){
            float x=(u-.5f)*9.6f;
            float w=Sin(Pow(u,1.39f)*PI)*1.23f+.31f;
            return P(x*(.84f+v*.16f),-.59f+v*1.86f+Pow(Abs(2*u-1),3)*(.32f+.61f*v),side*w*(.69f+.31f*v));
        }
        for(int i=0;i<24;i++){
            float a=i/24f,b=(i+1)/24f;
            for(int s=-1;s<=1;s+=2){
                for(int j=0;j<10;j++){
                    float v=j*.1f;
                    f.Face(Coque(a,v,s),Coque(b,v,s),Coque(b,v+.099f,s),Coque(a,v+.099f,s),j==8?Bleu:T(j==7||j==9?Miel:Acajou,A(.76f,1.1f)),j==7||j==9?Or:Bois,P((a-.58f)*.94f,.1f,s).normalized);
                }
                V c=Coque(a,1,s),d=Coque(b,1,s);
                f.Bar(c,d,.13f,Chene);f.Bar(c,c+V.up*.36f,.081f,Chene);f.Bar(c+V.up*.36f,d+V.up*.36f,.076f,Miel);
                if(i%3==0)f.Bar(Coque(a,.29f,s),c,.099f,0x603422);
                if(i%3==1)f.Box(Coque(a,.72f,s),P(.237f,.237f,.14f),0x372434);
            }
            f.Face(Coque(a,.935f,-1),Coque(a,.935f,1),Coque(b,.935f,1),Coque(b,.935f,-1),Chene,Bois,V.up);
        }
        f.Bar(P(3.2f,1.61f,0),P(6.5f,3.48f,0),.122f,Chene);
        for(int i=0;i<6;i++)f.Rod(P(-4.65f,1.22f+i*.12f,0),P(-4.56f,1.33f+i*.12f,0),.42f,.43f,Acajou,Bois,9);
        f.Box(P(-3,1.62f,0),P(1.72f,.83f,1.27f),0x692c22,Bois);
        f.Box(P(-3,2.09f,0),P(1.95f,.14f,1.53f),Miel,Or);
        for(int i=0;i<4;i++)f.Box(P(-3.59f+i*.365f,1.76f,-.67f),P(.26f,.32f,.1f),0xf5aa40,Lumiere);
        Transform principale=null;
        for(int i=0;i<3;i++){
            float x=(i-1)*2.78f,h=i==1?7.4f:i==0?6.28f:5.31f,w=i==1?2.99f:2.29f,l=i==1?3.51f:2.25f;
            f.Rod(P(x,1.14f,0),P(x,h+.44f,0),.1f,.046f,Chene,Bois);
            f.Band(P(x,h+.42f,0),.094f,.14f,Miel,Or);
            f.Bar(P(x-w*.56f,h-.52f,-.1f),P(x+w*.56f,h-.52f,-.1f),.091f,Acajou);
            for(int j=-1;j<=1;j+=2){
                if(!principal)f.Rope(P(x,h+.05f,0),P(x+j*1.55f,1.53f,-1.12f),.12f,.015f);
                f.Rope(P(x,h+.08f,0),P(x+j*w*.54f,h-.53f,-.1f),.045f,.018f);
            }
            if(i!=2)f.Rope(P(x,h+.22f,0),P(x+2.78f,i==0?7.54f:5.47f,0),.24f,.014f);
            var pav=new Forme();
            for(int j=0;j<2;j++)f.Band(P(x,h-.061f+.411f*j,0),.063f,.032f,Miel,Or,10);
            pav.Rod(V.zero,V.up*.45f,.012f,.012f,Blanc,Toile,6);
            pav.Tri(P(0,0,0),P(0,.45f,0),P(1.31f,.27f,-.09f),i==1?Miel:Rouge,Toile,V.back);
            Transform fl=pav.Finish("Flamme",root,pigment,P(x,h-.08f,-.05f));
            if(principal)pavillons[i]=fl;
            var voile=new Forme();
            V S(float u,float v){
                float gonfle=Sin(v*PI),tire=Sin(u*PI);
                float plis=.027f*Sin(9*PI*u+v*1.58f)+.014f*Cos(17*PI*u-v*2.7f);
                return P((u-.5f)*w*(1+.058f*v-.078f*gonfle)-v*w*.153f,
                    -v*l+.237f*v*tire-.104f*v*v*(1-u)-.04f*gonfle*u,
                    -.69f*gonfle*(.81f+.19f*tire)-.28f*v*u-.21f*v*tire+plis*(.42f*gonfle+v));
            }
            int color=principal?Rouge:Blanc;
            int n=principal?32:12;
            float pas=1f/n;
            for(int k=0;k<n;k++)for(int j=0;j<n;j++){
                float u=k*pas,v=j*pas;
                V a=S(u,v),b=S(u+pas,v),c=S(u+pas,v+pas),d=S(u,v+pas);
                float nuance=.943f+.064f*Sin(2.9f*(k/4))-.104f*v+.072f*Sin(u*PI);
                voile.Face(a,b,c,d,k==0||k==n-1?T(color,.718f):T(color,nuance),Toile);
                if(k==1||k==n-1)voile.Rod(a,d,.012f,.012f,0xe59f44,Toile,5,false);
                if(k%4==0&&principal)voile.Rod(a,d,.006f,.006f,T(color,.71f),Toile,4,false);
                if(j==n-1)voile.Bar(d,c,.025f,0xdb9e5c,Toile);
            }
            for(int k=0;k<=n;k+=4){
                V point=P(x+S(k*pas,0).x,h-.58f,-.18f);
                f.Rod(point-V.up*.012f,point+P(0,.098f,.085f),.023f,.021f,0xd4984e,Toile,7);
                f.Ball(point,V.one*.033f,0xf2bd60,Or,7);
            }
            if(principal){
                // Le renard épouse la courbure de la voile.
                V D(float u,float v)=>S(.5f+u*.628f,.506f-v*.584f)+V.back*.038f;
                Ecusson(voile,D,Blanc,V.back,3);
            }
            var vT=voile.Finish("Voile de lin",root,voilure,P(x,h-.58f,-.18f));if(i==1)principale=vT;
            var toile=vT.GetComponent<MeshFilter>().sharedMesh;
            var volume=toile.bounds;volume.Expand(.53f);toile.bounds=volume;
        }
        f.Rope(P(2.78f,5.45f,0),P(6.49f,3.53f,0),.12f,.025f);
        f.Finish("Coque et gréement",root,pigment);
        return principale;
    }
 }
}

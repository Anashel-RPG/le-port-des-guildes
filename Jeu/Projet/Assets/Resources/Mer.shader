Shader "Port/Mer" {
 Properties { _Digue("Profil du rivage",2D)="black"{}
              _RefletMarin("Reflet du port",2D)="black"{}
              _VerreMarin("Calme de l'eau",Float)=0 }
 SubShader {
 Tags {"Queue"="Geometry+1" "RenderType"="Opaque"} Cull Off
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma target 3.0
 #include "UnityCG.cginc"
 float _Pluie,_Soir;
 sampler2D _Digue,_RefletMarin;
 float _VerreMarin,_EchelleReflet;
 float4 _Astre;
 struct O {float4 pos:SV_POSITION;float3 p:TEXCOORD0;float4 ecran:TEXCOORD1;};
 O vert(appdata_base v){
   O o;
   o.p=mul(unity_ObjectToWorld,v.vertex).xyz;
   float2 p=o.p.xz;
   float t=_Time.y;
   float vague=.036*sin(dot(p,float2(1.84,2.42))+2.37*t+.74*sin(.983*p.y+t*.83));
   vague+=.026*sin(dot(p,float2(1.91,-1.71))-1.78*t);
   vague+=.012*sin(dot(p,float2(4.67,-2.45))+t*3.11);
   o.p.y+=vague*(1.+.23*_Pluie)*(1.-smoothstep(16.,42.,length(p-float2(9,6))));
   o.pos=UnityWorldToClipPos(o.p);
   o.ecran=ComputeScreenPos(o.pos);
   return o;
 }
 float graine(float2 p){
   float3 q=frac(float3(p.xyx)*.1031);
   q+=dot(q,q.yzx+33.33);
   return frac((q.x+q.y)*q.z);
 }
 float grain(float2 p){
   float2 q=floor(p),w=frac(p);
   w=w*w*(3.-2.*w);
   return lerp(lerp(graine(q),graine(q+float2(1,0)),w.x),
               lerp(graine(q+float2(0,1)),graine(q+float2(1,1)),w.x),w.y);
 }
 float dalle(float2 p,float2 rayon){
   return length(max(abs(p)-rayon,0.));
 }
 // Pilotis de la jetée et pieux le long du quai de pierre.
 float piliers(float2 p){
   float n=clamp(floor((p.x-.5)/1.46+.5),0.,9.);
   float k=clamp(floor((p.y+5.68)/3.21+.5),-2.,6.);
   float pieu=length(p-float2(4.94,-5.68+k*3.21))-.14;
   float pilot=length(float2(p.x-.5-n*1.46,abs(p.y-15.9)-2.38))-.104;
   return min(pieu,pilot);
 }
 float carene(float2 p){
   // La Linotte, à la flottaison. Reprendre le profil transversal de Navire.
   float2 q=(p-float2(4.39,20.8))/1.22;
   float2 coque=float2(dot(q,float2(.970296,-.241922)),dot(q,float2(.241922,.970296)));
   float u=saturate(.5+coque.x/8.46);
   float v=saturate((.555-.32*pow(abs(2.*u-1.),3.))/(1.86+.61*pow(abs(2.*u-1.),3.)));
   float largeur=(.31+1.23*sin(3.141593*pow(u,1.39)))*(.69+.31*v);
   return 1.22*dalle(coque,float2(4.8*(.84+.16*v),largeur));
 }
 // Trois distances de houle. À l'horizon, fondre les crêtes plus fines qu'un pixel.
 float sommet(float angle,float largeur,float empreinte){
   float ecart=abs(frac(angle*.15915494+.5)-.5)*6.2831853;
   float epaisseur=largeur+empreinte*.56;
   return (1.-smoothstep(0.,epaisseur,ecart))*(largeur/epaisseur);
 }
 float cercles(float2 p,float temps,float pixel){
   float2 q=p*2.6;
   float2 id=floor(q);
   float depart=graine(id);
   float vie=frac(temps*1.83+depart*7.);
   float2 centre=.35+.3*float2(depart,graine(id+37.));
   float rayon=length(frac(q)-centre);
   return (1.-smoothstep(.009,.038+pixel*1.5,abs(rayon-vie*.33)))*
          smoothstep(.05,.18,vie)*(1.-smoothstep(.34,.99,vie));
 }
 float4 frag(O i):SV_Target {
   float2 p=i.p.xz;
   float t=_Time.y;
   float3 vue=i.p-_WorldSpaceCameraPos;
   float d=max(.01,length(vue));
   float pixel=max(length(ddx(p)),length(ddy(p)));
   float proche=1.-smoothstep(.046,.22,pixel);
   float2 regard=vue.xz/max(.01,length(vue.xz));
   float2 soleil=_Astre.xz/max(.01,length(_Astre.xz));
   float contrejour=saturate(dot(regard,soleil));
   float route=pow(contrejour,14.);
   float clair=1.-_Pluie;

   // Le vent pousse la houle vers la jetée. Le ressac brise ses longues lignes.
   float2 axe=float2(dot(p,float2(.608,.794)),dot(p,float2(-.794,.608)));
   float lent=grain(p*.324+float2(.07,-.1)*t);
   float courant=grain(axe*float2(1.14,.85)+float2(.49,.19)*t);
   float remous=grain(p*1.83+float2(-.41,.26)*t);
   float2 ride=axe*float2(4.65,2.41)+float2(1.23,-.18)*t;
   float ecaille=grain(ride+1.6*courant);
   float fin=grain(ride*2.19+float2(1.4,.76)*t);
   float houle=axe.x*4.15+t*2.37+lent*6.5+courant*2.06;
   float retour=dot(p,float2(6.61,-2.72))-t*3.2+remous*1.31-lent*5.4;
   float chatoiement=(ecaille-.5)*proche;
   float cassure=houle+chatoiement*1.08;
   float onde=sin(houle)*.59+sin(retour)*.29+(courant-.5)*.82+chatoiement*.48;
   float face=smoothstep(-.42,.59,onde);
   float facette=smoothstep(.18,.31,onde+.29*remous);
   float2 angles=float2(cassure,retour+.89*chatoiement);
   float2 taille=fwidth(angles);
   float lame=sommet(angles.x,.71,taille.x);
   float traverse=sommet(angles.y,.57,taille.y);
   float2 fond=p+float2(onde,courant)*.18;
   float quai=min(dalle(p-float2(-1.45,2.),float2(6.33,17.)),
                  dalle(p-float2(4.84,2.),float2(.21,17.)));
   float roc=tex2D(_Digue,float2((p.y+15)/34,.5)).r;
   float cote=length(float2(max(0.,abs(p.y-2.)-17.),max(0.,abs(p.x-4.84)-.21-roc)));
   quai=min(quai,cote);
   quai=min(quai,dalle(p-float2(5.705,5.411),float2(.655,1.29)));
   float bateau=carene(p);
   float bois=piliers(p);
   float contact=min(quai,min(bois,bateau));
   float jetee=dalle(fond-float2(7.08,15.9),float2(7.15,2.48));
   float estacade=1.-smoothstep(0.,1.46,jetee);
   float ombre=max(.69*estacade,.95*(1.-smoothstep(.02,1.62,bateau)));
   ombre=max(ombre,.81*(1.-smoothstep(.06,1.25,quai)));
   ombre=max(ombre,.9*(1.-smoothstep(.01,.51,bois)));
   float profondeur=smoothstep(2.,18.,min(quai,min(jetee,bateau))+3.6*lent);
   float3 sombre=lerp(float3(.013,.353,.52),float3(.021,.204,.476),profondeur);
   float3 turquoise=lerp(float3(.052,.696,.75),float3(.024,.453,.755),profondeur);
   float3 eau=lerp(sombre,turquoise,.16+.51*face+.23*facette);
   eau+=float3(.023,.083,.09)*((courant-.5)+.61*chatoiement+traverse*.58);
   float bris=grain(ride*float2(2.83,1.17)+ecaille*.97-t*.892);
   float reflet=.267*lame+.15*traverse+.18*smoothstep(.68,.86,ecaille)*proche;
   reflet*=.47+.79*bris;
   eau=lerp(eau,float3(.29,.84,.97),reflet);
   float ciel=saturate(1.-abs(vue.y)/d);
   eau+=float3(.032,.061,.105)*pow(ciel,4.);
   float3 soir=eau*float3(.98,.52,.79)+float3(.114,.026,.064);
   soir+=float3(.52,.22,.09)*route*(.32+.54*face+.68*reflet);
   eau=lerp(eau,soir,_Soir);
   eau=lerp(eau,float3(.069,.157,.238)+eau*float3(.64,.51,.52),_Pluie);
   eau*=1.-ombre*float3(.56,.60,.39);
   eau+=float3(.053,.126,.151)*lame*ombre;

   // La voile, le bois et les fanions se rompent sur des rides de trois tailles.
   UNITY_BRANCH if(_VerreMarin>.001){
      float2 uv=i.ecran.xy/i.ecran.w;
      float2 rideUV=float2(.016*onde+.026*(remous-.5)+.009*(fin-.5),
                           .031*onde+.042*(ecaille-.5)+.048*(bris-.5));
      float2 bordImage=min(uv,1.-uv);
      float visible=smoothstep(.0,.041,min(bordImage.x,bordImage.y));
      float3 port=tex2D(_RefletMarin,saturate((uv+rideUV)*float2(1.,_EchelleReflet))).rgb;
      float rouge=smoothstep(.042,.238,port.r-port.g);
      float cielBleu=smoothstep(.058,.33,port.b-port.r);
      float3 metal=port*float3(.87,.86,.972)+float3(.0,.035,.051);
      metal+=rouge*float3(.205,.071,.037);
      float vernis=saturate(.22+.44*ciel*ciel+.154*rouge+.33*(bris-.5)-.114*face);
      eau*=lerp(float3(1.,1.,1.),float3(.91,.838,.925),_VerreMarin*visible);
      eau=lerp(eau,metal,
            vernis*(1.-.46*cielBleu)*visible*_VerreMarin*(1.-smoothstep(26.,52.,d)));
   }

   // Les blancs se groupent sur une partie des crêtes. Les touches courtes
   // disparaissent avant les reflets les plus amples quand la vue devient rasante.
   float relief=courant*.48+remous*.29+lerp(.5,ecaille,.35+.65*proche)*.23;
   float seuil=.615-.092*route-.045*_Pluie;
   float pointe=sommet(angles.x,.285,taille.x)*smoothstep(seuil-.09,seuil+.071,relief);
   float ecume=sommet(angles.y,.245,taille.y)*smoothstep(.57,.72,1.-relief);
   float feu=smoothstep(.67-.08*route,.79,ecaille*.55+fin*.31+remous*.14);
   float eclats=saturate((pointe+.86*ecume)*1.45+feu*proche*(.34+1.2*lame+.72*route));
   eclats*=.11+.89*smoothstep(.28,.59,bris*.77+fin*.23);
   eclats=saturate(eclats+smoothstep(.69,.766,.52*bris+.33*fin+.15*ecaille)*proche*.836);
   float3 blanc=lerp(float3(.94,1.,1.),float3(1.,.69,.35),_Soir);
   eau=lerp(eau,blanc,eclats*(.45+.55*clair)*(1.-.8*ombre));
   eau+=float3(1.,.85,.51)*route*clair*eclats*.47;

   // Frange blanche discontinue, seconde vague et anneaux autour des pieux.
   float bruit=ecaille*.63+fin*.37;
   float vaEtVient=.11+.053*sin(t*2.38+lent*10.)+.073*courant;
   pixel=min(pixel,.23);
   float bord=contact+.246*(bruit-.5)-vaEtVient;
   float filet=1.-smoothstep(.021,.116+.32*pixel,abs(bord));
   float dentelle=(1.-smoothstep(.01,.063+.3*pixel,abs(bord-.23-remous*.127)))*
                   smoothstep(.36,.68,bruit);
   float flux=1.-smoothstep(-.02,.31,bord);
   float halo=(1.-smoothstep(.18,.94,bois))*sommet(bois*13.-t*3.44+bruit*1.6,.83,pixel*13.);
   float mousse=flux*smoothstep(.27,.73,bruit)+filet*.9+dentelle*.87+halo*.8;
   float bulles=grain(p*28.+1.82*ecaille-.91*t);
   mousse*=1.+proche*((bulles-.5)*.903+(bris-.5)*.52);
   mousse+=.76*smoothstep(.56,.708,bulles*.68+bris*.32)*proche*flux;
   mousse+=1.11*smoothstep(.576,.785,bruit*.39+bulles*.61)*proche*(1.-smoothstep(.15,.94,bord));
   float3 sel=lerp(float3(.79,.97,1.),float3(1.,.78,.57),_Soir);
   eau=lerp(eau,sel,saturate(mousse)*(.74+.26*proche)*(1.-.22*ombre-.15*_Pluie));
   UNITY_BRANCH if(_Pluie>.002 && proche>.01){
      eau+=_Pluie*proche*(.06*(fin-.5)+cercles(p,t,pixel)*float3(.17,.27,.30));
   }
   float3 horizon=lerp(float3(.66,.873,.99),float3(.993,.726,.54),_Soir);
   horizon=lerp(horizon,float3(.585,.705,.812),_Pluie);
   float brume=smoothstep(16.,92.,d)*(.92+.08*_Pluie);
   return float4(lerp(eau,horizon,brume),1.);
 }
 ENDCG
 }
 }
}

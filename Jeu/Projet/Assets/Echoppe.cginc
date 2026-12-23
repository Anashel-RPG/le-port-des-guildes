// Pieds des pots et ombre portée sur le lambris. Les coordonnées reprennent la
// disposition des deux niveaux dans Devanture, y compris les pots en retrait.
float appuiCruches(float3 p){
  float facade=round(p.z/4.35);
  float axe=facade*4.35-p.z;
  float numero=clamp(round(axe/.264),-4.,4.);
  float ecart=axe-.264*numero;
  float retrait=p.x+6.65-(.313+.015*cos(facade-numero));
  float hauteur=p.y-1.14-.538*step(1.592,p.y);
  float pied=1.-smoothstep(.053,.154,length(float2(ecart,retrait)));
  float pose=pied*(1.-smoothstep(.004,.054,abs(hauteur)));
  float dessus=1.-smoothstep(.048,.178,length(float2(ecart-.031,(retrait+.044)*.91)));
  pose=max(pose,dessus*.59*(1.-smoothstep(.016,.054,abs(hauteur))));
  float creux=(1.-smoothstep(.055,.169,abs(ecart-.041)))*(1.-smoothstep(.128,.268,abs(hauteur-.133)));
  creux*=1.-smoothstep(-.153,-.06,retrait);
  return saturate(.76*pose+.532*creux)*step(.5,abs(facade))*(1.-smoothstep(1.12,1.32,abs(axe)));
}
// Lumière de la ruelle et lumière diffuse renvoyée par les toiles du marché.
float3 halle(float3 col,float t,float3 p,float3 base,float3 n,float3 vue,float soleil,float occlusion){
  float2 face=float2(p.z,p.y);
  float2 surface=abs(n.y)>.67?p.xz:abs(n.x)>.51?face:p.xy;
  float jour=1.-.816*_Pluie;
  float3 rayon=normalize(float3(.723,.845,-.353));
  float3 reflet=normalize(rayon+vue);
  float eclaire=saturate(dot(n,rayon));
  float luisant=saturate(dot(n,reflet));
  float2 grainP=surface*17.+.097*p.z;
  float patine=noiseP(grainP)+.61*noiseP(grainP*2.7)+.25*noiseP(grainP*6.2)-.93;
  // Une seule ombre de feuillage projetée sur les madriers, les voussoirs et les étals.
  float2 sousBois=face+float2(.485,-.778)*(p.x+6.3);
  float trouee=noiseP(sousBois*2.88)+.42*noiseP(sousBois*6.4)+.13*noiseP(sousBois*16.5);
  float taches=smoothstep(.666,.884,trouee);
  float jambage=p.z-2.04-round((p.z-2.04)/4.35)*4.35;
  float bandeau=sousBois.x+.316*sousBois.y+.032*(trouee-.76);
  float rai=1.-smoothstep(.072,.111,abs(frac(bandeau*.889+.317)-.5));
  float droit=smoothstep(.31,.504,jambage+.197*p.y+.154*(trouee-.61));
  float trou=saturate(.127+.74*droit+.52*taches+.305*soleil-.43*rai);
  float clairiere=saturate(.388*soleil+.475*taches+.149*(1.-rai));
  float printemps=jour*(1.-.78*_Soir);
  float3 rebond=float3(1.,.866,.711);
  if(t==17||t==18||t==19||(t>=23&&t<=26)){
    bool fruit=t>=23;
    bool cruche=t==17;
    float peau=cruche?.227:t==24?.214:.121;
    float brillance=cruche?.421:t==19?.132:t==24?.243:t==23?.681:.451;
    float3 couleur=base*(1.+peau*patine);
    float ciel=saturate(n.y*.5+.5);
    float3 ombre=lerp(float3(.406,.25,.206),float3(.868,.813,.937),ciel);
    float diffus=.52*eclaire+.48*smoothstep(-.19,.66,dot(n,rayon));
    float lumiere=jour*(.683+.23*clairiere)*(cruche?.64:.992);
    float3 c=couleur*(ombre*.86+rebond*lumiere*diffus);
    float3 bord=lerp(float3(.361,.474,.612),float3(.981,.755,.511),ciel);
    float env=pow(1.-saturate(dot(n,vue)),3.);
    c+=env*bord*(cruche?.202:.138);
    float fenetre=smoothstep(.965,.981,luisant);
    float brume=pow(luisant,cruche?23.:16.)*.15;
    float eclat=pow(luisant,cruche?156.:112.)+.144*fenetre;
    float renvoi=pow(saturate(dot(n,normalize(vue+float3(.23,.68,.61)))),85);
    c+=(rebond*(.77*eclat+brume)+float3(.53,.71,.914)*renvoi*.43)*brillance*(.67+.39*jour);
    if(cruche){
       float etage=fmod(max(0.,p.y-1.138),.538);
       c*=.576+.4*smoothstep(0.,.11,etage);
       c*=.736+.178*taches;
       c+=float3(.027,.013,.005);
       c+=float3(.045,.067,.088)*ciel*pow(luisant,6.);
       c+=float3(.71,.817,1.)*pow(saturate(dot(n,normalize(vue+float3(.24,.829,-.451)))),172.)*.36*jour;
    }
    if(fruit){
       c*=.635+.306*smoothstep(.895,1.089,p.y);
       c*=.695+.292*clairiere;
       float peauFine=noiseP((p.xy+p.z*float2(.851,-.731))*143.);
       float rousseur=noiseP((p.xy+p.z*float2(-.49,.512))*63.);
       c*=.961+.091*peauFine+.157*(rousseur-.5);
       c+=float3(.206,.171,.04)*smoothstep(.857,.963,peauFine);
       c+=rebond*pow(luisant,252.)*(t==23?.632:.232);
       c+=float3(.203,.161,.138)*smoothstep(.72,.91,rousseur)*pow(luisant,17.);
       c+=float3(.054,.012,.008)*(1.-ciel);
    }
    col=c*occlusion;
  }else if(t==20||t==27||t==28){
     float2 coord=surface;
     float2 bois=t==28?coord:coord.yx;
     float z=bois.y;
     float perche=floor((z+.01)*(t==20?6.8493:5.768));
     float teinte=hashP(float2(perche,5.32));
     float2 uv=float2(bois.x*.857+teinte,bois.y*1.87+teinte*4.13);
     uv.y+=.016*noiseP(uv*4.5)+.009*sin(9.*uv.x);
     float3 boisNet=chene(uv);
     float boisClair=lumiereMatiere(boisNet)-.442;
     float marques=noiseP(uv*float2(9.,106.))-.5;
     float3 b=base*(1.+.82*boisClair+.135*marques+.161*patine);
     b=lerp(b,boisNet*(t==20?.87:1.04),.167);
     float relief=saturate(.54*n.y+.42*n.x+.27);
     float3 c=b*(float3(.567,.491,.476)+.163*relief);
     c+=b*rebond*(.148+.607*clairiere)*jour*eclaire;
     float ecorce=smoothstep(.399,.591,patine);
     c-=b*.226*ecorce;
     float2 entree=float2(p.z+.43*p.y+.265*p.x,p.y-.276*p.x);
     float dent=noiseP(entree*4.31)+.378*noiseP(entree*9.43);
     float feuilles=smoothstep(.628,.748,dent);
     c*=1.-printemps*.18*feuilles;
     c+=b*rebond*printemps*.088*(1.-feuilles);
     if(t!=20){
         float lumiere=saturate(.893-.57*rai-.57*feuilles+.159*taches);
         c*=lerp(float3(1.,1.,1.),lerp(float3(.705,.707,.834),float3(1.247,1.178,1.128),lumiere),printemps);
         if(t==27){
             float eclaircie=1.-smoothstep(.033,.065,abs(frac(p.z*4.63+.02*p.y+.044*trouee)-.74));
             c+=eclaircie*b*printemps*(.14+.29*taches);
         }
     }
     if(t==20){
        float zrel=p.z-2.04-round((p.z-2.04)/4.35)*4.35;
        float bande=abs(frac((zrel+.073)/.146)-.5)*2.;
        float gonds=min(abs(p.y-.526),abs(p.y-1.444));
        float seuil=1.-.33*(1.-smoothstep(.024,.114,gonds))*smoothstep(-.302,-.19,zrel);
        c*=seuil*(1.-.23*smoothstep(.87,1.,bande));
        c*=1.-.24*smoothstep(.419,.528,abs(zrel));
        c*=(.726+.274*smoothstep(.257,.513,p.y))*float3(.738,.844,.962);
        float fenetreBois=smoothstep(.266,.353,jambage+.107*p.y+(trouee-.755)*.185);
        c+=b*rebond*fenetreBois*printemps*(.436+.362*taches-.41*rai);
        c+=float3(.021,.033,.045);
        float fer=min(abs(p.y-.502),abs(p.y-1.42));
        float penture=(1.-smoothstep(.046,.083,fer))*smoothstep(-.351,-.237,jambage);
        float trace=abs(length(float2(jambage+.213,p.y-.831))-.104);
        float heurtoir=1.-smoothstep(.007,.052,trace);
        float jeu=1.-smoothstep(.008,.069,.508-abs(jambage));
        c*=1.-(1.-_Temoin)*saturate(.37*penture+.26*heurtoir+.34*jeu);
     }
     col=c*occlusion;
  }else if(t==21){
     float3 taille=ciseau(.91*surface+patine*.026);
     float3 b=lerp(base,taille,.418);
     b+=.051*patine+.097*(taille-float3(.812,.743,.674));
     float3 ombre=lerp(float3(.474,.412,.501),float3(.839,.828,.926),saturate(.671+.47*n.y));
     float3 c=b*(ombre*float3(.874,.919,1.014)+rebond*printemps*eclaire*(.128+.714*trou));
     float2 refletFeuilles=float2(sousBois.x+.58*sousBois.y,sousBois.y-.2*sousBois.x);
     float dentelle=noiseP(refletFeuilles*5.7)+.35*noiseP(refletFeuilles*13.51);
     float abri=smoothstep(.765,.911,dentelle);
     c*=1.-printemps*abri*float3(.217,.186,.121);
     float lignePied=1.-smoothstep(.0,.117,p.y-.17);
     float humidite=smoothstep(.5,.772,patine+.318*lignePied)*lignePied;
     c=lerp(c,c*float3(.65,.779,.48),humidite);
     c*=.865+.135*taches;
     c*=.73+.27*smoothstep(-6.483,-6.173,p.x);
     c*=.89+.11*smoothstep(.14,.313,p.y);
     col=c*occlusion;
  }else if(t==22){
     float2 q=float2(p.z-2.04,p.y-1.732);
     q.x-=round(q.x/4.35)*4.35;
     float verre=saturate(.95-length(q)*1.07+patine*.168+.273*(taches-.35)-.04);
     col=lerp(float3(.719,.203,.037),float3(1.06,.851,.356),verre)*float3(1.17,1.,1.);
  }
  if(t==1&&p.x< -5.91&&p.y<2.88){
     float auvent=smoothstep(2.17,2.45,p.y);
     float tablette=min(abs(p.y-1.064),abs(p.y-1.602));
     float etagere=smoothstep(.79,1.06,abs(jambage));
     float ombrePlanche=(1.-smoothstep(0.,.092,tablette))*etagere*(1.-smoothstep(-6.506,-6.232,p.x));
     col=col*float3(1.079,1.088,1.035)+float3(.021,.018,.019);
     col*=1.-.438*ombrePlanche;
     if(p.y>.96&&p.y<2.244)col*=1.-(1.-_Temoin)*.729*appuiCruches(p);
     col+=base*rebond*printemps*(.041+.085*taches+.31*auvent*taches);
  }
  if(t==3&&p.y<2.77&&p.x< -5.68){
     float chaud=step(.46,base.r);
     col+=(.054+.19*eclaire)*base*rebond*jour+(.25*pow(luisant,31.)+.47*pow(luisant,87.))*(.376+.6*chaud)*rebond;
  }
  return col;
}

#ifndef PORT_FENESTRAGE
#define PORT_FENESTRAGE
// Le repère de projection est celui de la maçonnerie. La couleur reste en place
// quand la caméra longe les étages, y compris dans le reflet des fenêtres.
float bruitMenuiserie(float2 p){
    float2 q=p*float2(5.,74.);
    return .75*noiseP(q)+.25*noiseP(q*2.71);
}
float3 matiereHaute(float3 c, float3 base, float t, float3 p, float3 n, float3 v, float ombre, float d, float relief) {
    float jour=1.-.83*_Pluie;
    float2 mur=abs(n.x)>.59?p.zy:p.xy;
    if(abs(n.y)>.68)mur=p.xz;
    float3 rayon=normalize(float3(.83,.93,-.37));
    float soleil=saturate(dot(n,rayon)*.7+.32);
    float2 projection=float2(p.z+.41*p.x,p.y-.74*p.x);
    float fleck=noiseP(projection*2.96)+.4*noiseP(7.48*projection)+.174*noiseP(17.1*projection);
    float clair=smoothstep(.53,.941,fleck);
    float froid=saturate(.3+.41*n.y+.21*ombre);
    float journee=saturate(.14+.44*ombre+.52*clair)*jour;
    float3 lumiere=lerp(float3(.42,.306,.34),float3(.648,.621,.705),froid)+float3(.72,.592,.429)*soleil*journee;
    float2 uv=mur+.29;
    float fin=1.-smoothstep(7.,18.,d);
    if(t==33){
        // La coordonnée du creux suit le toron jusque dans les nœuds.
        float rive=saturate((relief-.66)/.34);
        float longueur=p.z+p.x*.74+p.y*.38;
        float doux=noiseP(float2(longueur*14.,rive*3.6));
        float trame=rive*8.6+longueur*3.47+doux;
        float lisse=1.-smoothstep(.21,.73,fwidth(trame));
        float fibre=noiseP(float2(longueur*38.,trame*1.8));
        float duvet=noiseP(float2(longueur*63.,rive*11.75));
        float soie=pow(saturate(dot(n,normalize(v+rayon))),10.)*.105;
        c=lerp(c,base*lumiere,.55);
        c*=.95+.105*soleil*jour+.283*(doux-.5)+.263*(duvet-.5)*fin;
        c*=1.+(.139*sin(6.283*trame)+.814*(fibre-.5))*lisse;
        c+=float3(1.,.84,.48)*soie*(.24+.76*ombre)*jour;
        c*=lerp(float3(.54,.431,.384),float3(1.146,1.123,1.09),smoothstep(.003,.72,rive));
    }else if(t==6){
        float3 bord=float3(1.,.85,.449);
        float etage=step(2.72,p.y);
        float l=lumiereMatiere(base);
        float etincelle=pow(saturate(dot(n,normalize(v+rayon))),12.);
        c*=lerp(.89,1.17,clair)*float3(1.044,1.028,.954);
        c+=base*(.107+.19*etage)*journee*(.26+soleil);
        c+=bord*(.036+.096*l)*etincelle*jour;
    }else{
        float2 q=uv*float2(2.71,3.76);
        float lavis=noiseP(q)+.485*noiseP(uv*9.4)+.239*noiseP(uv*25.9);
        float aplat=floor(lavis*7.)/7.-.762;
        float3 teinte=base;
        if(t==29){
            // Verre soufflé. Reflets de ciel interrompus par les plombs et lumière du fond.
            float2 vitre=uv*float2(6.1,3.7);
            float eclat=.85*noiseP(vitre)+.15*noiseP(vitre*3.8);
            float miel=noiseP(vitre*.367+float2(3.7,1.23));
            float verre=.124+aplat*.163+eclat*.49+(base.g-.71)*1.48+.331*miel;
            float decal=uv.x-.29*uv.y+.021*aplat-.049*dot(v,float3(.5,.22,.71));
            float reflet=1.-smoothstep(.006,.032,abs(frac(decal*1.36)-.38));
            float rayonFin=1.-smoothstep(.0,.011,abs(frac(decal*1.36)-.322));
            float jourVitres=1.-.64*_Pluie;
            float raie=smoothstep(.42,.74,abs(frac(.84*decal)*2.-1.)+.17*aplat);
            float3 fond=lerp(float3(.995,.442,.081),float3(1.235,.969,.452),saturate(verre));
            fond+=float3(.111,.142,.115)*raie*jourVitres;
            fond+=float3(.218,.252,.198)*(reflet+.52*rayonFin)*jourVitres*fin;
            c=fond*float3(1.1,1.014,.873)*(.961+.107*miel+.073*aplat);
            c+=float3(.116,.066,.014)*(1.-fin);
        }else if(t==30){
            float2 sens=abs(n.y)>.67?uv:uv.yx;
            sens.y+=.023*noiseP(uv*4.3)+.014*sin(sens.x*5.88);
            float3 veine=chene(sens*float2(1.215,.941));
            float grain=bruitMenuiserie(sens);
            float usure=smoothstep(.684,.818,grain+.225*aplat);
            teinte=lerp(base,veine*(.47+.791*base.r),.41);
            teinte*=.97+.342*(grain-.46)+.22*aplat;
            teinte+=float3(.181,.12,.065)*usure;
            c=teinte*lumiere;
            c+=float3(.1,.059,.03)*journee*saturate(n.y);
        }else{
            float3 patine=t==32?terreCuite(uv+.024*lavis):enduit(uv+.018*lavis);
            float depot=lumiereMatiere(patine)-(t==32?.493:.822);
            float mouche=noiseP(uv*68.5+lavis*.71);
            teinte*=1.+.314*aplat+.963*depot+.114*(mouche-.5)*fin;
            float terre=smoothstep(.47,.739,-aplat+.37*mouche);
            teinte*=lerp(float3(1,1,1),float3(.876,.713,.582),terre*.63);
            teinte+=float3(.133,.113,.101)*smoothstep(.75,.861,mouche+.28*aplat)*fin;
            c=teinte*(lumiere+float3(.117,.117,.105));
        }
        if(t!=29)c=lerp(c,poser(c,empreinte(uv*1.28,uv.yx),t==30,t!=30,.87),fin);
    }
    return c;
}
#endif

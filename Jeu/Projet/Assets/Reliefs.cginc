#ifndef PORT_RELIEFS
#define PORT_RELIEFS
// Couverture en terre cuite. La lèvre est modelée et le talon ombré par sommet.
float3 toitPeint(float3 c,float3 base,float3 p,float3 n,float3 v,float oc,float direct,float d){
    float2 q=p.xz+p.y*float2(.37,-.49);
    float lave=noiseP(q*4.8);
    float grain=noiseP(q*31.6+.53*lave);
    float teinte=lumiereMatiere(terreCuite(q*1.28+lave*.04))-.472;
    float trace=floor((lave+grain*.49)*7.)*.143-.684;
    float3 argile=base*float3(1.013,1.084,.942);
    argile*=1.+trace*.236+teinte*.75;
    float3 ciel=lerp(float3(.542,.451,.513),float3(.862,.827,.856),saturate(n.y));
    float soleil=saturate(dot(n,normalize(float3(.74,.959,-.67))));
    float3 jour=ciel+float3(.421,.359,.256)*soleil*(.36+.64*direct)*(1.-.89*_Pluie);
    c=lerp(c,argile*jour*oc,.67);
    c+=float3(.018,.056,.033)*smoothstep(.428,.74,lave+.049*trace)*saturate(n.y);
    float sec=smoothstep(.691,.886,grain+trace*.285);
    float liseret=saturate(dot(v,n))*.62+.38;
    c+=float3(.096,.082,.041)*(sec+.41*trace)*saturate(n.y)*liseret*(1.-_Pluie);
    return c;
}
// Le grain des murs est ancré aux reliefs. Les traits étroits disparaissent
// avec la distance, sans faire disparaître les grands aplats de couleur.
float3 remparts(float3 c,float3 base,float3 p,float3 n,float3 v,float t,float d,float ombre){
    float2 uv=brosseUV(p,n);
    float2 verticale=float2(p.x+.513*p.z,p.y);
    float a=noiseP(uv*1.247);
    float b=noiseP(uv*6.48+.711*a);
    float ciseauFin=noiseP(uv*19.4+.459*b);
    float geste=floor((a+.44*b+.22*ciseauFin)*6.)/6.-.748;
    float eclat=saturate(dot(n,normalize(float3(.73,.913,-.445))));
    float jour=1.-.814*_Pluie;
    float3 soleil=float3(1.,.855,.617)*(.47+.53*ombre)*jour;
    float3 fond=lerp(float3(.474,.416,.499),float3(.725,.755,.921),saturate(.43+.55*n.y));
    float3 lum=fond+soleil*(.091+.652*eclat);
    if(t==35){
        float2 assise=verticale*float2(2.54,4.6);
        assise.x+=floor(assise.y)*.5;
        float2 localBloc=frac(assise);
        float2 delta=min(localBloc,1.-localBloc);
        float bord=1.-smoothstep(.009,.073,min(delta.x,delta.y));
        float ton=hashP(floor(assise));
        float3 chaux=base*(1.+.227*geste+.139*(ton-.5)-.212*bord);
        chaux+=float3(.119,.078,.022)*smoothstep(.632,.842,ciseauFin+.377*geste);
        c=chaux*(lum+float3(.084,.077,.07));
    }else if(t==36){
        float r=atan2(n.x,n.z+1e-6);
        float rang=floor(p.y*4.76);
        float tile=r*3.81972+rang*.5;
        float entaille=smoothstep(.403,.498,abs(frac(tile)-.5));
        float ton=hashP(float2(floor(tile),rang))-.5;
        float3 ardoise=base*(1.+.287*ton+.168*geste-.183*entaille);
        c=ardoise*(lum+.034)+float3(.127,.119,.101)*smoothstep(.678,.958,b+.214*geste)*eclat;
    }else if(t==37){
        float2 faille=float2(uv.x*2.89+.228*uv.y,uv.y*.76);
        float scie=noiseP(faille+.185*a);
        float cassure=1.-smoothstep(.003,.067,abs(scie-.465));
        float3 calcaire=lerp(base*float3(.553,.62,.907),base*float3(1.23,1.168,1.088),
             smoothstep(.12,.913,scie+.413*geste));
        calcaire*=.97+.451*geste-.307*cassure;
        float lichen=smoothstep(.64,.92,a+.29*b+.15*geste)*smoothstep(.05,.361,n.y+.136);
        calcaire=lerp(calcaire,float3(.393,.469,.121),lichen);
        c=calcaire*lum*float3(.977,1.,1.19);
    }else if(t==38){
        float mouille=1.-smoothstep(-.834,-.377,p.y+.156*(a-.5));
        float algue=smoothstep(.623,.871,.593*a+.378*b+.203*ciseauFin+.076*n.y);
        float pores=noiseP(uv*116.+ciseauFin);
        float sel=smoothstep(.837,.969,.46*ciseauFin+.721*pores+.193*geste);
        float3 roche=lerp(base*float3(.633,.655,.723),float3(.291,.294,.108),algue);
        roche*=.967+.512*geste+.362*(pores-.5);
        roche=lerp(roche,roche*float3(.446,.682,.804),mouille);
        c=roche*lum+float3(.414,.389,.303)*sel*(.27+.68*eclat);
        c+=float3(.229,.357,.446)*pow(saturate(dot(n,normalize(v+float3(.63,.927,-.344)))),14.)*(.44+.46*mouille);
    }else{
        float3 q=p*float3(6.87,10.27,5.44);
        float feuillage=noiseP(q.xy+q.z*.6)+.45*noiseP(q.zy*2.);
        float tache=floor(5.*feuillage)*.2-.63;
        float3 fondVert=lerp(float3(.073,.153,.121),base,.76);
        c=fondVert*(lum+.031)*(.938+.647*tache+.112*b);
        c+=float3(.227,.181,.063)*smoothstep(.96,1.27,feuillage)*eclat;
    }
    return c;
}
#endif

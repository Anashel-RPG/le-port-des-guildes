#ifndef PORT_GOUACHE
#define PORT_GOUACHE
// Les aplats suivent les mètres du modèle. Les petites marques s'estompent
// par réduction de texture, sans bruit lié à la caméra ou au temps.
sampler2D _Pigments;
float _Temoin;
float2 brosseUV(float3 p,float3 n){
    float3 a=abs(n);
    return a.y>max(a.x,a.z)?p.xz:a.x>a.z?p.zy:p.xy;
}
float4 empreinte(float2 uv,float2 fibre){
    float4 a=tex2D(_Pigments,uv*.668);
    float2 q=float2(.822*uv.x+.57*uv.y,.822*uv.y-.57*uv.x);
    float4 b=tex2D(_Pigments,1.193*q+float2(.347,.215));
    float4 h=tex2D(_Pigments,fibre*float2(.723,1.18)+float2(.697,.41));
    return float4(.69*a.r+.31*b.r-.499,h.g-.5,
                  max(.64*a.b,b.b)*(.659+.409*h.r),max(a.a,.7*b.a));
}
float3 poser(float3 c,float4 m,float bois,float pierre,float richesse){
    float l=dot(c,float3(.281,.576,.143));
    float s=m.x*(.479+.067*pierre)+m.y*(.034+.24*bois);
    float tache=smoothstep(.331,.617,m.z+.139*m.x);
    float poudre=smoothstep(.352,.677,m.w);
    float argile=smoothstep(-.11,.194,m.x-.16*m.y);
    // Des reprises couleur de terre et des écailles de chaux plus claires.
    float3 ocre=lerp(float3(.859,.68,.552),float3(.856,.802,.697),pierre);
    float3 residu=lerp(float3(.505,.416,.445),float3(.527,.485,.421),pierre);
    float3 nuance=lerp(float3(.315,.238,.39),ocre,argile);
    float3 couleur=c*(1.+s);
    couleur+=float3(.095,.036,-.061)*m.x*min(1.,l*2.);
    couleur=lerp(couleur,couleur*.728+nuance*l*.642,.32*tache);
    couleur*=1.-.259*tache*(1.-.71*argile);
    couleur=lerp(couleur,residu*l,.337*poudre);
    couleur+=(.146+.084*pierre)*ocre*poudre*step(.064,m.y);
    return lerp(c,couleur,richesse*(1.-_Temoin));
}
float3 glacisSurface(float3 c,float3 p,float3 n,float t,float distanceVue){
    float bois=(t==1||t==20||t==27||t==28);
    float pierre=(t==2||t==12||t==14||t==21);
    float pot=(t==17);
    float fer=(t==3);
    float fruit=(t>=23&&t<=26||t==18);
    float force=1.-smoothstep(8.,25.,distanceVue);
    if(force<.002||t==7||t==9||_Temoin>.5)return c;
    float2 uv=brosseUV(p,n);
    float2 fibre=(t==20||t==27||t==1&&abs(n.y)<.52)?uv.yx:uv;
    // Sur les surfaces de révolution, pas de couture de projection près de l'anse.
    if(fruit)uv=float2(p.z+.61*p.x,p.y+.43*p.x)*1.42;
    float4 m=empreinte(uv+float2(.148,.155),fibre);
    if(pot){
        float poids=smoothstep(.28,.91,abs(n.x));
        m=lerp(empreinte(p.xy*1.797,p.xy),empreinte(p.zy*1.797,p.zy),poids);
    }
    float q=bois?.797:pierre?.722:pot?.793:fer?.511:fruit?.286:t==15?.643:t==6?.38:.294;
    float3 b=poser(c,m,bois,pierre,q*force);
    if(pot){
        float eclat=smoothstep(.226,.438,m.x+.204*m.z);
        b+=eclat*float3(.151,.136,.104);
        b*=1.+.133*m.y;
    }
    if(fer){
        b=lerp(b,float3(.369,.188,.083),force*.292*smoothstep(.427,.68,m.z));
    }
    return b;
}
#endif

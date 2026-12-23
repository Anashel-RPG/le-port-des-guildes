#ifndef PORT_TISSAGE
#define PORT_TISSAGE
// Demi-pixel et marge intérieure pour que les niveaux réduits ne prennent pas la cellule voisine.
sampler2D _PortAtelier,_PortEtoffes;
float2 plage(float2 coord,float2 caseUV){
    float2 p=1.-abs(2.*frac(.5*coord)-1.);
    return caseUV*.5+.021+.458*p;
}
float3 enduit(float2 p){
    return tex2D(_PortAtelier,plage(p*float2(.51,.92),float2(0,1))).rgb;
}
float3 terreCuite(float2 p){
    return tex2D(_PortAtelier,plage(p*float2(.86,1.53),float2(1,1))).rgb;
}
float3 ciseau(float2 p){
    return tex2D(_PortAtelier,plage(p*float2(.875,1.556),float2(1,0))).rgb;
}
float3 chene(float2 p){
    return tex2D(_PortAtelier,plage(p*float2(.69,2.29),float2(0,0))).rgb;
}
float3 lin(float2 p){
    return tex2D(_PortEtoffes,plage(p*float2(.787,1.402),float2(0,1))).rgb;
}
float3 basane(float2 p){
    return tex2D(_PortEtoffes,plage(p*float2(1.72,3.06),float2(1,1))).rgb;
}
float3 laiton(float2 p){
    return tex2D(_PortEtoffes,plage(p*float2(1.41,2.51),float2(0,0))).rgb;
}
float3 pieu(float2 p){
    return tex2D(_PortEtoffes,plage(p*float2(.67,2.06),float2(1,0))).rgb;
}
float lumiereMatiere(float3 c){
    return dot(c,float3(.285,.595,.12));
}
#endif

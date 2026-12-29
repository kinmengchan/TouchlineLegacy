Shader "Touchline/Stadium"
{
    Properties {
        _Tint("Tint", Color)=(1,1,1,1)
        _Player("Kit lighting", Float)=0
        [HideInInspector] _ClubShirt("Club shirt", Vector)=(0,0,0,0)
        [HideInInspector] _ClubTrim("Club trim", Vector)=(0,0,0,0)
        [HideInInspector] _ClubNumber("Club number", Vector)=(0,0,0,0)
        [HideInInspector] _Crowd("Turnout and reactions", Vector)=(1,0,0,0)
        [HideInInspector] _Ground("Stand design and motion", Vector)=(0,0,0,0)
        [HideInInspector] _Visitors("Away supporters", Vector)=(0,0,0,0)
        _Everyday("Casual palette", Float)=0
        _PearlTrim("Pearl accents", Float)=0
        _CyanTrim("Winger boot and armband trim", Float)=0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Tint, _ClubShirt, _ClubTrim, _ClubNumber, _Ground, _Visitors, _Crowd;
            float _Player, _CyanTrim, _Everyday, _PearlTrim;
            float4 _LookSkin, _LookHair, _LookEye;
            CBUFFER_END
            struct V { float4 clip:SV_POSITION; float3 normal:TEXCOORD0; float3 view:TEXCOORD1; float3 world:TEXCOORD2; float4 kit:COLOR; };
            V vert(float3 pos:POSITION,float3 normal:NORMAL,float4 kit:COLOR)
            {
                V o;
                // Vertex alpha identifies colour regions. Keep the source mesh shared.
                if(_LookSkin.a>.5)
                {
                    if(abs(kit.a-.5)<.01 || abs(kit.a-.66)<.01) kit.rgb=_LookSkin.rgb;
                    if(abs(kit.a-.74)<.01)
                    {
                        kit.rgb*=lerp(1,_LookSkin.rgb/float3(.905,.381,.171),.66);
                        kit.a=1;
                    }
                    if(_LookHair.a>.5 && abs(kit.a-.84)<.01)
                        kit.rgb=_LookHair.rgb*(.90+kit.r*9);
                    if(_LookHair.a>.5 && abs(kit.a-.88)<.01)
                        kit.rgb=_LookHair.rgb*1.35+float3(.08,.07,.09);
                    if(abs(kit.a-.92)<.01) kit.rgb=_LookEye.rgb;
                }
                // Glasswater07 has matching gold boots and captain's band (#FFC345).
                if ((_CyanTrim>.5 || _PearlTrim>.5) && kit.r>.97 && abs(kit.g-.546)<.04 && kit.b<.09)
                    kit.rgb=_CyanTrim>.5 ? float3(.005,.61,.95) : float3(.96,.94,.85);
                // Match the authored winger fabric swatches in linear colour space.
                // Skin, hair and eyes use lower vertex alpha and never take the dye.
                if (_ClubShirt.a>.5 && kit.a>.98 && _Everyday<.5)
                {
                    if (kit.r<.03 && abs(kit.b-.402)<.03) kit.rgb=_ClubShirt.rgb;
                    else if (kit.r<.05 && kit.g>.8 && kit.b>.5) kit.rgb=_ClubTrim.rgb;
                    else if (abs(kit.r-.085)<.012 && abs(kit.b-.738)<.025) kit.rgb=_ClubTrim.rgb;
                    else if (kit.r>.98 && abs(kit.g-.93)<.016 && abs(kit.b-.799)<.02) kit.rgb=_ClubNumber.rgb;
                }
                // Only the off-duty preview remaps the authored blue and mint fabric.
                if (_Everyday>.5 && kit.a>.98)
                {
                    if (kit.r<.03 && abs(kit.b-.402)<.03)
                        kit.rgb=_Everyday<1.5 ? float3(.74,.125,.08) : float3(.15,.44,.29);
                    else if (kit.r<.05 && kit.g>.8 && kit.b>.5)
                        kit.rgb=float3(.95,.87,.69);
                }
                o.kit=kit;
                o.clip=TransformObjectToHClip(pos);
                o.normal=TransformObjectToWorldNormal(normal);
                o.world=TransformObjectToWorld(pos);
                o.view=GetWorldSpaceViewDir(o.world);
                return o;
            }
            float4 frag(V i):SV_Target
            {
                float3 n=normalize(i.normal);
                // Seat and supporter silhouettes share the existing terrace draw calls.
                float3 w=i.world;
                if (_Player>1.5)
                {
                    float2 uv=float2(w.x,w.y-41.25);
                    float r=length(uv);
                    float slash=frac((uv.x+uv.y*.52)*1.9);
                    float3 paper=lerp(float3(.004,.014,.046),float3(.006,.27,.34),saturate(1-r*.42));
                    paper+=float3(.008,.039,.045)*step(.88,slash);
                    return float4(paper+float3(.04,.35,.33)*step(abs(r-1.13),.008),1);
                }
                if (_Player>.5)
                {
                    float3 view=normalize(i.view);
                    float wrap=dot(n,normalize(float3(-.61,.77,.21)));
                    float3 light=lerp(float3(.30,.29,.44),float3(.69,.67,.79),smoothstep(-.28,-.245,wrap));
                    light=lerp(light,float3(1.06,1.01,.96),smoothstep(.12,.15,wrap));
                    light+=float3(.12,.1,.065)*smoothstep(.78,.81,wrap);
                    if(i.kit.a<.8)
                    {
                        light=lerp(float3(.63,.54,.64),float3(1.04,1,.96),smoothstep(-.29,.17,wrap));
                        light+=float3(.14,.14,.18)*smoothstep(.68,.78,wrap);
                    }
                    float facing=abs(dot(n,view));
                    float rim=(1-smoothstep(.17,.38,facing))*smoothstep(.18,.55,dot(n,float3(.8,.58,-.22)));
                    float3 lit=i.kit.rgb*light+float3(.20,.41,.47)*rim;
                    float ink=1-smoothstep(.075,.155,facing);
                    return float4(lerp(lit,float3(.006,.009,.026),ink*.94),1);
                }
                bool endStand=abs(w.z)>55.2 && abs(n.z)>.95;
                bool sideStand=abs(w.x)>38.4 && abs(n.x)>.95;
                float along=endStand ? w.x : w.z;
                // The visiting block sits in one corner regardless of the half.
                bool guests=(endStand && w.z<0 && w.x>20) || (sideStand && w.x>0 && w.z<-32);
                float3 primary=guests ? _Visitors.rgb : _ClubShirt.rgb;
                float3 accent=guests ? float3(.96,.95,.88) : _ClubTrim.rgb;
                if(_Ground.x>.5)
                {
                    if(!endStand && !sideStand) return float4(.012,.034,.066,1);
                    if(w.y<1.18 || w.y>8.32 || (w.y>4.79 && w.y<5.95))
                    {
                        float y=frac((w.y+.02)/1.2);
                        float x=frac(along/(3+fmod(_Ground.x,4)));
                        float weave=_Ground.x<4.5 ? x : abs(x*2-1);
                        float band=step(.65,frac(weave+.46*y));
                        float3 flag=lerp(primary,accent,band);
                        flag=lerp(accent,flag,step(.1,y)*step(y,.9));
                        return float4(flag*(.86+.14*abs(2*x-1)),1);
                    }
                }
                if ((endStand || sideStand) && w.y>1.18 && w.y<8.32)
                {
                    float2 uv=float2((endStand ? w.x : w.z)*1.53,w.y*1.68);
                    uv.x+=.5*fmod(floor(uv.y),2);
                    float2 id=floor(uv);
                    float pick=frac(52.982*frac(dot(id,float2(.06711,.00584))));
                    float2 c=frac(uv)-.5;
                    float3 crowd=lerp(float3(.013,.052,.12),float3(.01,.48,.46),step(.5,pick));
                    crowd=lerp(crowd,float3(.85,.85,.72),step(.84,pick));
                    crowd=lerp(crowd,float3(.96,.19,.07),step(.93,pick));
                    float scarf=0,arms=0;
                    if(_Ground.x>.5)
                    {
                        crowd=lerp(primary,accent,step(.68,pick));
                        crowd*=.58+.42*frac(pick*7);
                        // Stable seat assignment, independent of shirt colour and animation.
                        float seat=frac(31.27*frac(dot(id,float2(.371,.719))));
                        if(seat>=_Crowd.x) return float4(.009,.031,.065,1);
                        float lift=guests ? _Crowd.z : _Crowd.y;
                        float wave=sin(.38*id.x+_Time.y*_Ground.y*(2+.13*_Ground.x+1.2*_Crowd.w));
                        c.y-=(.05+.075*lift)*wave;
                        scarf=step(.92-.8*lift,pick)*step(abs(c.y-.36),.048+.035*lift)*step(abs(c.x),.45);
                        // Raise hands to the scarf in the celebrating end, with stable gaps between fans.
                        float reach=step(.92-.8*lift,pick)*step(.02,c.y)*step(c.y,.36);
                        arms=reach*step(abs(abs(c.x)-(.22+.42*c.y)),.05);
                        crowd=lerp(crowd,accent,.26*lift);
                    }
                    float3 base=float3(.008,.029,.061);
                    float body=step(abs(c.x),.33)*step(c.y,.04);
                    float head=step(length(c-float2(0,.18)),.17);
                    float3 terrace=lerp(base,crowd,body);
                    terrace=lerp(terrace,float3(.42,.22,.12),head);
                    terrace=lerp(terrace,float3(.51,.29,.16),arms);
                    terrace=lerp(terrace,accent,scarf);
                    return float4(lerp(terrace,float3(.01,.07,.11),.22+step(.9,frac(w.y/1.2))*.7),1);
                }
                float key=dot(n,normalize(float3(-.55,.82,-.38)));
                float3 band=lerp(float3(.33,.43,.61),float3(.72,.78,.86),step(-.14,key));
                band=lerp(band,float3(1,1,1),step(.48,key));
                float edge=abs(dot(n,normalize(i.view)));
                float rim=step(edge,.27)*step(.33,key)*step(abs(n.y),.96);
                float3 baseTint=_Tint.rgb*i.kit.rgb;
                return float4(baseTint*band+rim*float3(.14,.18,.17),1);
            }
            ENDHLSL
        }
    }
}

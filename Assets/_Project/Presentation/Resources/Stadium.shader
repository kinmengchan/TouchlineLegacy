Shader "Touchline/Stadium"
{
    Properties {
        _Tint("Tint", Color)=(1,1,1,1)
        [HideInInspector] _Surface("Ground surface", Float)=0
        [HideInInspector] _KaiSkin("No. 7 skin", 2D)="white"{}
        _Player("Kit lighting", Float)=0
        [HideInInspector] _ClubShirt("Club shirt", Vector)=(0,0,0,0)
        [HideInInspector] _ClubTrim("Club trim", Vector)=(0,0,0,0)
        [HideInInspector] _ClubNumber("Club number", Vector)=(0,0,0,0)
        [HideInInspector] _Crowd("Turnout and reactions", Vector)=(1,0,0,0)
        [HideInInspector] _Ground("Stand design and motion", Vector)=(0,0,0,0)
        [HideInInspector] _Visitors("Away supporters", Vector)=(0,0,0,0)
        _Everyday("Casual palette", Float)=0
        [HideInInspector] _ShirtPrint("Custom shirt", 2D)="black"{}
        [HideInInspector] _CustomNumber("Custom number", Float)=0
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
            TEXTURE2D(_KaiSkin);
            SAMPLER(sampler_KaiSkin);
            TEXTURE2D(_ShirtPrint);
            SAMPLER(sampler_ShirtPrint);
            CBUFFER_START(UnityPerMaterial)
            float4 _Tint, _ClubShirt, _ClubTrim, _ClubNumber, _Ground, _Visitors, _Crowd;
            float _Surface, _Player, _CyanTrim, _Everyday, _PearlTrim;
            float _CustomNumber;
            float4 _LookSkin, _LookHair, _LookEye;
            CBUFFER_END
            struct V { float4 clip:SV_POSITION; float3 normal:TEXCOORD0; float3 view:TEXCOORD1; float3 world:TEXCOORD2; float4 kit:COLOR; float2 local:TEXCOORD3; float3 fabric:TEXCOORD4; };
            V vert(float3 pos:POSITION,float3 normal:NORMAL,float4 kit:COLOR,float2 uv:TEXCOORD0)
            {
                V o;
                // Vertex alpha identifies colour regions. Keep the source mesh shared.
                // Player heads carry socket, temple and nose shading in a reserved
                // alpha range. Retain that detail under every saved complexion.
                if(kit.a>.23 && kit.a<.46)
                {
                    float occlusion=saturate((.44-kit.a)*3.5);
                    float3 baseSkin=_LookSkin.a>.5 ? _LookSkin.rgb : kit.rgb;
                    kit.rgb=baseSkin*(1-occlusion*float3(.72,.97,1));
                }
                if(_LookSkin.a>.5)
                {
                    if(abs(kit.a-.5)<.01 || abs(kit.a-.66)<.01) kit.rgb=_LookSkin.rgb;
                    if(abs(kit.a-.74)<.01)
                    {
                        kit.rgb*=lerp(1,_LookSkin.rgb/float3(.905,.381,.171),.66);
                        kit.a=1;
                    }
                    if(_LookHair.a>.5 && abs(kit.a-.84)<.01)
                        kit.rgb=_LookHair.rgb*(.68+kit.r*11);
                    if(_LookHair.a>.5 && abs(kit.a-.88)<.01)
                        kit.rgb=_LookHair.rgb*1.28+float3(.034,.032,.044);
                    if(abs(kit.a-.92)<.01) kit.rgb=_LookEye.rgb;
                }
                // Decode shirt panels separately from skin, eye and hair tags.
                bool panel=kit.a>.938 && kit.a<.986;
                float dye=panel ? lerp(.57,1.055,saturate((kit.a*255-241)/9)) : 1;
                // The skinned jersey carries a cylindrical print. Rigid squad
                // torsos use their local coordinates in the same metre scale.
                o.fabric=float3(any(uv!=0) ? uv-float2(.5,0) : pos.xy,panel ? 1 : 0);
                if(abs(kit.a-.18)<.01)
                    o.fabric=float3(uv,0);
                if(abs(kit.a-.84)<.01 && uv.y>1.9)
                    o.fabric=float3(uv,-1);
                if(panel) kit.a=1;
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
                kit.rgb*=dye;
                o.kit=kit;
                o.clip=TransformObjectToHClip(pos);
                if(_CustomNumber>.5 && uv.x< -1.5) o.clip=float4(0,0,0,1);
                o.normal=TransformObjectToWorldNormal(normal);
                o.world=TransformObjectToWorld(pos);
                o.local=_Surface>5.5 ? o.world.xz-TransformObjectToWorld(float3(0,0,0)).xz : pos.xz;
                o.view=GetWorldSpaceViewDir(o.world);
                return o;
            }
            float grain(float2 cell)
            {
                float3 h=frac(cell.xyx*float3(.1031,.1030,.0973));
                h+=dot(h,h.yzx+33.33);
                return frac((h.x+h.y)*h.z);
            }
            float noise2(float2 p)
            {
                float2 id=floor(p),f=frac(p);
                f=f*f*(3-2*f);
                return lerp(lerp(grain(id),grain(id+float2(1,0)),f.x),
                    lerp(grain(id+float2(0,1)),grain(id+1),f.x),f.y);
            }
            float3 grass(float2 p,float distanceToEye)
            {
                float stripe=smoothstep(-.06,.06, sin(p.y*.60415));
                float crossCut=smoothstep(-.18,.18,sin(p.x*.462));
                float3 turf=lerp(float3(.021,.174,.063),float3(.045,.273,.089),stripe);
                // Anchor tapered tufts to pitch coordinates. Fade before individual
                // blades become subpixel, including at grazing camera angles.
                float2 tuft=float2(p.x+.32*p.y,p.y)*float2(37,15);
                float detail=(1-smoothstep(4,14,distanceToEye))*(1-smoothstep(.32,1,length(fwidth(tuft))));
                float seed=grain(floor(tuft));
                // Scatter tips inside their cells without changing the world seed.
                float2 cell=frac(tuft);
                cell.x+=.48*(frac(seed*17)-.5);
                cell.y+=.27*(frac(seed*31)-.5);
                float lean=(seed-.5)*.64;
                float blade=1-smoothstep(.025,.21,abs(cell.x-.5-lean*(cell.y-.5))+.14*cell.y);
                blade*=smoothstep(0,.27,cell.y)*(1-smoothstep(.65,1,cell.y));
                float wear=1-smoothstep(.7,5,length(float2(p.x*.74,abs(p.y)-51)));
                wear+=.32*(1-smoothstep(.3,2.9,length(p)));
                turf=lerp(turf,float3(.18,.198,.074),wear*(.18+.50*noise2(p*2.1)));
                float sun=1-.35*smoothstep(23,30,p.x+sin(p.y*.071)*3);
                // Break up large flat areas without noisy blades in distant views.
                sun*=.92+.14*noise2(p*.146);
                sun*=1-.22*smoothstep(44,48,p.y+.18*p.x);
                // Soft roof shadow with repeating truss gaps along the sideline.
                float roof=p.x+.23*p.y;
                float truss=abs(frac((p.y-.23*p.x)/5.8)-.5);
                sun*=1-.13*smoothstep(20,22,roof)*(1-smoothstep(.02,.08,truss));
                turf*=sun*(.85+.093*crossCut+.19*noise2(p*.84)+detail*(.23*(seed-.5)+.32*blade));
                turf+=float3(.021,.038,.006)*detail*blade*seed;
                return lerp(turf,float3(.16,.35,.3),.35*smoothstep(12,74,distanceToEye));
            }
            float4 frag(V i):SV_Target
            {
                float3 n=normalize(i.normal);
                // Seat and supporter silhouettes share the existing terrace draw calls.
                float3 w=i.world;
                if(_Surface>5.5)
                {
                    // Soft contact and a short directional shadow, independent of actor yaw.
                    float2 delta=i.local;
                    float2 axis=float2(.83,-.56);
                    float along=clamp(dot(delta,axis),0,.83);
                    float shade=1-smoothstep(.11,.36,length(delta-axis*along));
                    float foot=1-smoothstep(.09,.48,length(delta));
                    float opacity=max(foot,shade*.71);
                    if(opacity<.003) discard;
                    float3 tint=lerp(float3(1,1,1),float3(.28,.38,.52),opacity);
                    return float4(grass(w.xz,length(i.view))*tint,1);
                }
                if(_Surface>2.5)
                {
                    float3 ray=-normalize(i.view);
                    if(_Surface>4.5)
                    {
                        float2 lamp=frac(w.zy*float2(1.5,1.8))-.5;
                        return float4(lerp(float3(.075,.13,.19),float3(1,1,.93),
                            1-smoothstep(.32,.49,length(lamp))),1);
                    }
                    if(_Surface>3.5)
                    {
                        float along=abs(w.z)>54 ? w.x : w.z;
                        float ribs=smoothstep(.43,.49,abs(frac(along*.33)-.5));
                        return float4(lerp(float3(.048,.092,.16),float3(.19,.27,.36),ribs),1);
                    }
                    float3 sky=lerp(float3(.7,.88,1),float3(.032,.237,.64),smoothstep(.02,.62,ray.y));
                    float2 uv=ray.xz/max(.055,ray.y);
                    float cloud=noise2(uv*1.2)+.38*noise2(uv*3.6);
                    sky=lerp(sky,float3(.99,.975,.945),smoothstep(.79,1.1,cloud)*.84*smoothstep(.04,.18,ray.y));
                    float sunDisc=saturate(dot(ray,normalize(float3(-.55,.79,.38))));
                    return float4(sky+float3(1,.82,.54)*pow(sunDisc,32)*.63,1);
                }
                if(_Surface>.5)
                {
                    float3 turf=grass(w.xz,length(i.view));
                    if(_Surface>1.5)
                    {
                        float contact=1-smoothstep(.08,.49,length(i.local));
                        turf*=lerp(float3(1,1,1),float3(.29,.39,.51),contact);
                    }
                    return float4(turf,1);
                }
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
                    // Broad key, sky fill and warm reflected light. Keep the kit bands
                    // distinct but soften transitions across curved skin and sleeves.
                    float3 sun=normalize(float3(-.55,.79,.38));
                    float wrap=dot(n,sun);
                    float facing=saturate(abs(dot(n,view)));
                    float3 light=lerp(float3(.38,.42,.55),float3(.72,.78,.89),smoothstep(-.45,-.13,wrap));
                    light=lerp(light,float3(1.05,1.01,.93),smoothstep(.07,.26,wrap));
                    light+=.11*smoothstep(.58,.92,wrap);
                    bool skin=i.kit.a<.8;
                    if(skin)
                    {
                        light=lerp(float3(.48,.36,.42),float3(1.05,.98,.93),smoothstep(-.45,.56,wrap));
                        light+=float3(.09,.055,.045)*smoothstep(.55,.83,wrap);
                    }
                    float glint=saturate(dot(n,normalize(sun+view)));
                    float rim=(1-smoothstep(.04,.44,facing))*smoothstep(.1,.84,dot(n,float3(.79,.62,-.2)));
                    // Retain colour on bright away strips and round out sleeve silhouettes.
                    light*=lerp(.78,1.0,smoothstep(.08,.74,facing));
                    if(i.fabric.z>.5)
                    {
                        float2 cloth=i.fabric.xy;
                        if(_CustomNumber>.5)
                        {
                            // The back of the cylindrical UV wraps at the centre seam.
                            float2 printUV=float2(frac(cloth.x)-.5,cloth.y-.25)*float2(4,3.5)+.5;
                            float ink=SAMPLE_TEXTURE2D(_ShirtPrint,sampler_ShirtPrint,printUV).r;
                            i.kit.rgb=lerp(i.kit.rgb,_ClubNumber.a>.5 ? _ClubNumber.rgb : float3(1,.93,.8),ink);
                        }
                        float diagonal=cloth.y-.58*abs(cloth.x);
                        float stripe=abs(frac(diagonal*14)-.5);
                        float width=max(.01,fwidth(diagonal)*14);
                        float printFade=1-smoothstep(.14,.48,width);
                        float band=1-smoothstep(.11-width,.11+width,stripe);
                        float seam=1-smoothstep(.003,.012,abs(abs(cloth.x)-.169));
                        float hem=1-smoothstep(.002,.006,abs(cloth.y+.028));
                        light*=1+printFade*(.012-.058*band-.13*seam-.14*hem);
                        // Diffuse fabric sheen picks up grazing light on the rib cage.
                        light*=.8+.25*smoothstep(-.22,.45,wrap)+.19*glint*glint;
                        light*=1-.23*smoothstep(.135,.18,abs(cloth.x))*
                            (1-smoothstep(.18,.26,abs(cloth.x)));
                    }
                    if(abs(i.kit.a-.18)<.01)
                    {
                        // Warm key and cooler reflected light on the facial planes.
                        light=lerp(float3(.32,.32,.42),float3(1.01,1.04,1.12),smoothstep(-.54,.82,wrap));
                        light+=float3(.13,.16,.22)*saturate(-n.x*.4-n.y);
                        // The frontal diffuse map fades out at the temples. Use
                        // shared appearance colours for the scalp, ears and neck.
                        float2 faceUV=i.fabric.xy;
                        float3 albedo=SAMPLE_TEXTURE2D(_KaiSkin,sampler_KaiSkin,faceUV).rgb;
                        float3 tone=_LookSkin.a>.5 ? _LookSkin.rgb : float3(.73,.29,.13);
                        float2 px=float2(abs(faceUV.x-.5),1-faceUV.y)*1254;
                        float3 skinColour=albedo*tone/float3(.66,.276,.143);
                        float iris=1-smoothstep(30,36,length(px-float2(178,502)));
                        float eye=i.kit.g;
                        float lash=smoothstep(.32,.97,i.kit.b);
                        // Preserve the dark pupil and specular catchlight when tinting the iris.
                        float3 irisColour=lerp(albedo,_LookEye.rgb*min(.38,albedo.r*4),.77);
                        irisColour=lerp(irisColour,albedo,smoothstep(.16,.36,albedo.r));
                        // One small stadium reflection, fixed to the cornea as lids move.
                        float2 highlight=px-float2(178-sign(faceUV.x-.5)*10,497);
                        float shine=1-smoothstep(1,5+min(fwidth(px.y),3),length(highlight));
                        float3 cornea=lerp(albedo,irisColour,iris)+float3(.37,.42,.5)*shine;
                        skinColour=lerp(skinColour,cornea,eye);
                        skinColour=lerp(skinColour,float3(.035,.013,.01),lash*.87);
                        float mouth=(1-smoothstep(3,6,abs(px.y-927-4*saturate(px.x*px.x/22500))))*
                            (1-smoothstep(119,154,px.x));
                        skinColour=lerp(skinColour,float3(.047,.011,.014),mouth);
                        float influence=i.kit.r;
                        i.kit.rgb=lerp(tone,skinColour,influence);
                        light=lerp(lerp(float3(.48,.36,.42),float3(1.05,.98,.93),
                            smoothstep(-.45,.56,wrap)),light,influence);
                        light=lerp(light,1,eye*.85);
                    }
                    float3 lit=i.kit.rgb*light+float3(.18,.24,.3)*rim;
                    if(i.kit.a>.81 && i.kit.a<.91)
                    {
                        // A broad cool reflection across the crown, with dark roots.
                        float gloss=smoothstep(.42,.69,n.y)*(1-smoothstep(.72,.97,n.y));
                        lit*=.72+.32*saturate(n.y+.35);
                        lit+=float3(.016,.021,.032)*gloss*max(.18,wrap);
                    }
                    if(i.fabric.z<-.5)
                    {
                        float fibre=i.fabric.x*9+.17*sin(7*i.fabric.y);
                        float fade=1-smoothstep(.15,.6,fwidth(fibre));
                        float streak=sin(6.283*fibre)+.46*sin(11.7*fibre);
                        lit*=.81+.36*fade*streak;
                        lit+=float3(.024,.031,.047)*fade*max(0,streak)*saturate(wrap+.28);
                        lit*=.72+.39*smoothstep(2,2.5,i.fabric.y);
                        lit+=float3(.03,.042,.064)*smoothstep(.49,.97,glint)*(.8+.25*fade*streak);
                    }
                    if(skin)
                        lit+=float3(.034,.013,.006)*saturate(1-facing)*saturate(wrap+.3);
                    lit+=float3(1,.91,.76)*pow(glint,24)*(skin ? .029 : i.fabric.z<-.5 ? .008 : i.kit.a<.91 ? .054 : .017);
                    lit-=.48*max(lit-.76,0);
                    float ink=1-smoothstep(.028,.106,facing);
                    return float4(lerp(lit,float3(.008,.014,.032),ink*.68),1);
                }
                bool endStand=abs(w.z)>55.2 && abs(n.z)>.95;
                bool sideStand=abs(w.x)>38.4 && abs(n.x)>.95;
                float along=endStand ? w.x : w.z;
                // The visiting block sits in one corner regardless of the half.
                bool guests=(endStand && w.z<0 && w.x>20) || (sideStand && w.x>0 && w.z<-32);
                float3 primary=guests ? _Visitors.rgb : _ClubShirt.rgb;
                float3 accent=guests ? float3(.96,.95,.88) : _ClubTrim.rgb;
                // Use the same terrace geometry for neutral and club grounds.
                // Keep a dark, continuous background behind the white net.
                if((endStand || sideStand) && w.y<1.18 && w.y>=0)
                {
                    float2 board=float2(frac(along/7.5),w.y/1.18);
                    float3 paint=_Ground.x>.5 ? primary : float3(.01,.37,.49);
                    float3 panel=lerp(float3(.006,.023,.061),paint*.34,board.x);
                    float arrow=board.x+.085*abs(board.y-.5);
                    float mark=step(abs(arrow-.43),.018)+step(abs(arrow-.49),.018);
                    float rail=step(.92,board.y)+step(board.y,.055);
                    float dash=step(abs(board.y-.5),.021)*step(.6,board.x)*step(board.x,.92);
                    panel+=float3(.22,.55,.57)*(mark*step(abs(board.y-.5),.28)+.6*dash);
                    return float4(lerp(panel,float3(.055,.09,.14),rail),1);
                }
                if(_Ground.x>.5)
                {
                    if(!endStand && !sideStand) return float4(.012,.034,.066,1);
                    if(w.y<1.18 || w.y>8.32 || (w.y>4.79 && w.y<5.95))
                    {
                        float y=frac((w.y+.02)/1.2);
                        float x=frac(along/(3+fmod(_Ground.x,4)));
                        float weave=_Ground.x<4.5 ? x : abs(x*2-1);
                        float band=step(.65,frac(weave+.46*y));
                        // Pleats and a moving edge shade give the fabric depth.
                        float fold=sin(31.416*x+1.3*y+_Time.y*_Ground.y);
                        float3 flag=lerp(primary,accent,band);
                        flag=lerp(accent,flag,step(.1,y)*step(y,.9));
                        return float4(flag*(.39+.13*abs(2*x-1)+.072*fold)+float3(.034,.062,.105),1);
                    }
                }
                if ((endStand || sideStand) && w.y>1.18 && w.y<8.32)
                {
                    float aisle=abs(frac(along/13.5)-.5);
                    if(aisle<.041)
                    {
                        float stair=.075+.064*step(.76,frac(w.y*5));
                        return float4(float3(.78,.89,1)*stair,1);
                    }
                    float tier=frac((w.y+.02)/1.2);
                    if(tier<.055) return float4(.047,.076,.116,1);
                    // Alternate the spacing by row to break up the regular grid.
                    float row=floor(w.y*1.68);
                    float2 uv=float2(along*(1.96+.17*frac(row*.618)),w.y*1.68);
                    uv.x+=.5*fmod(floor(uv.y),2);
                    float2 id=floor(uv);
                    float pick=frac(52.982*frac(dot(id,float2(.06711,.00584))));
                    float2 c=frac(uv)-.5;
                    float variation=grain(id);
                    c.x+=.13*(variation-.5);
                    c.y+=.15*(frac(variation*11)-.5);
                    float3 crowd=lerp(float3(.013,.052,.12),float3(.01,.48,.46),step(.5,pick));
                    crowd=lerp(crowd,float3(.85,.85,.72),step(.84,pick));
                    crowd=lerp(crowd,float3(.96,.19,.07),step(.93,pick));
                    float scarf=0,arms=0;
                    float3 scarfColour=float3(.16,.74,.8);
                    float lift=0;
                    float3 block=lerp(float3(.014,.19,.23),float3(.035,.082,.16),
                                      step(.5,frac(floor(along/13.5)*.618)));
                    crowd=lerp(crowd,block,.28);
                    if(_Ground.x>.5)
                    {
                        crowd=lerp(primary,accent,step(.68,pick));
                        crowd*=.58+.42*frac(pick*7);
                        // Stable seat assignment, independent of shirt colour and animation.
                        float seat=frac(31.27*frac(dot(id,float2(.371,.719))));
                        if(seat>=_Crowd.x) return float4(.009,.031,.065,1);
                        scarfColour=accent;
                        lift=guests ? _Crowd.z : _Crowd.y;
                        float wave=sin(.38*id.x+_Time.y*_Ground.y*(2+.13*_Ground.x+1.2*_Crowd.w));
                        c.y-=(.05+.075*lift)*wave;
                        crowd=lerp(crowd,accent,.26*lift);
                    }
                    // Keep seat selection fixed as groups lift scarves together.
                    float raised=step(.89-.73*lift,frac(variation*17));
                    float scarfY=.33+.045*lift+(variation-.5)*.16*c.x;
                    scarf=raised*step(abs(c.y-scarfY),.056)*step(abs(c.x),.43);
                    arms=raised*step(.02,c.y)*step(c.y,scarfY)*step(abs(abs(c.x)-(.22+.42*c.y)),.05);
                    scarfColour=lerp(scarfColour,crowd,step(.29,abs(c.x)));
                    float3 base=float3(.008,.029,.061);
                    float shoulder=length(float2(c.x*(.84+.22*variation),max(c.y+.21,0)));
                    // Blended shirt sleeves, collar and a narrow shoulder stripe.
                    float chest=abs(c.x)*.64-c.y;
                    crowd=lerp(crowd,float3(.55,.63,.66),.25*step(abs(chest-.19),.032));
                    crowd*=.66+.34*smoothstep(-.45,.06,c.y);
                    float body=1-smoothstep(.295,.384,shoulder);
                    float head=1-smoothstep(.135,.19,length(float2(c.x*1.15,c.y-.18)));
                    float3 spectator=lerp(float3(.14,.061,.038),float3(.76,.45,.27),variation);
                    float3 cap=lerp(float3(.019,.015,.025),crowd,step(.78,variation));
                    float3 terrace=lerp(base,crowd*(.49+.4*variation),body);
                    terrace=lerp(terrace,lerp(spectator,cap,smoothstep(.19,.27,c.y)),head);
                    terrace=lerp(terrace,spectator,arms);
                    terrace=lerp(terrace,scarfColour,scarf);
                    // A continuous shadow under the roof and a shaft of daylight
                    // across the lower seats. Keep the goal background subdued.
                    terrace*=.78+.39*smoothstep(-.5,.5,sin(.17*along+.42*w.y))*(1-smoothstep(6,8,w.y));
                    float shade=.22+.39*smoothstep(1.3,8.3,w.y);
                    shade+=.09*smoothstep(22,85,length(i.view));
                    float3 haze=float3(.022,.046,.088);
                    return float4(lerp(terrace,haze,shade+.19*step(.9,frac(w.y/1.2))),1);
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

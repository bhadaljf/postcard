Shader "Postcard/HotspotGlow"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        [HideInInspector] _RendererColor ("RendererColor", Color) = (1,1,1,1)
        [HideInInspector] _Flip ("Flip", Vector) = (1,1,1,1)
        [PerRendererData] _AlphaTex ("External Alpha", 2D) = "white" {}
        [PerRendererData] _EnableExternalAlpha ("Enable External Alpha", Float) = 0
        _GlowBounds ("World Region", Vector) = (0,0,1,1)
        _WholeSprite ("Whole Sprite", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" "CanUseSpriteAtlas"="True" }
        Cull Off Lighting Off ZWrite Off
        Blend One OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ ETC1_EXTERNAL_ALPHA
            #include "UnitySprites.cginc"
            float4 _GlowBounds;
            float _WholeSprite;
            struct GlowOutput { float4 vertex : SV_POSITION; fixed4 color : COLOR; float2 uv : TEXCOORD0; float2 world : TEXCOORD1; };
            GlowOutput vert(appdata_t input)
            {
                v2f sprite = SpriteVert(input);
                GlowOutput output;
                output.vertex = sprite.vertex; output.color = sprite.color; output.uv = sprite.texcoord;
                output.world = mul(unity_ObjectToWorld, UnityFlipSprite(input.vertex, _Flip)).xy;
                return output;
            }
            float4 frag(GlowOutput input) : SV_Target
            {
                float4 color = SampleSpriteTexture(input.uv) * input.color;
                float radius = length((input.world - _GlowBounds.xy) / max(_GlowBounds.zw, float2(.01,.01)));
                float region = 1 - smoothstep(.5, 1.12, radius);
                float mask = lerp(region, 1, _WholeSprite);
                float rim = smoothstep(.65, .85, radius) * (1 - smoothstep(.85, 1.12, radius)) * (1 - _WholeSprite);
                color.rgb = lerp(color.rgb, color.rgb * 1.35 + float3(.14,.08,.015), mask * .85);
                color.rgb = lerp(color.rgb, float3(1,.69,.28), rim * .28);
                color.rgb *= color.a;
                return color;
            }
            ENDCG
        }
    }
}

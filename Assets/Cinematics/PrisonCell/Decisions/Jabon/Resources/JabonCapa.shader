Shader "LeavingTheLockup/JabonCapa"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        _Color ("Color", Color) = (1,1,1,1)
        [HideInInspector] _RendererColor ("Renderer Color", Color) = (1,1,1,1)
        [HideInInspector] _Flip ("Flip", Vector) = (1,1,1,1)
        [PerRendererData] _AlphaTex ("External Alpha", 2D) = "white" {}
        [PerRendererData] _EnableExternalAlpha ("External Alpha Enabled", Float) = 0
        _Capa ("Coverage", Range(0,1)) = 0
        _Corte ("Neck", Float) = 0
        _Parte ("Sprite part", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "CanUseSpriteAtlas"="True" }
        Cull Off
        Lighting Off
        ZWrite Off
        Blend One OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ ETC1_EXTERNAL_ALPHA
            #include "UnitySprites.cginc"

            float _Capa, _Corte, _Parte;

            struct Pixel
            {
                float4 position : SV_POSITION;
                fixed4 color : COLOR;
                float2 uv : TEXCOORD0;
                float localY : TEXCOORD1;
            };

            Pixel vert(appdata_t input)
            {
                v2f sprite = SpriteVert(input);
                Pixel output;
                output.position = sprite.vertex;
                output.color = sprite.color;
                output.uv = sprite.texcoord;
                output.localY = input.vertex.y * _Flip.y;
                return output;
            }

            fixed4 frag(Pixel input) : SV_Target
            {
                clip((input.localY - _Corte) * _Parte);
                fixed4 ink = SampleSpriteTexture(input.uv);
                ink.a *= smoothstep(.02, .17, ink.a);
                float2 offset = max(fwidth(input.uv), float2(0.00001, 0.00001)) * 0.65;
                float halo = max(
                    max(SampleSpriteTexture(input.uv + float2(offset.x, 0)).a,
                        SampleSpriteTexture(input.uv - float2(offset.x, 0)).a),
                    max(SampleSpriteTexture(input.uv + float2(0, offset.y)).a,
                        SampleSpriteTexture(input.uv - float2(0, offset.y)).a));
                float band = sin(input.localY * 14 + input.uv.x * 62) * .5 + .5;
                fixed3 pink = lerp(fixed3(.83, .16, .47), fixed3(1, .61, .79), band);
                float coverage = saturate(_Capa + input.localY * .14 * sin(_Capa * UNITY_PI));
                fixed3 color = lerp(ink.rgb, pink, coverage * .9);
                float rim = max(0, halo - ink.a) * coverage * .88;
                float alpha = saturate(ink.a + rim);
                fixed3 premultiplied = color * ink.a + fixed3(.74, .10, .40) * rim;
                return fixed4(premultiplied * input.color.rgb * input.color.a, alpha * input.color.a);
            }
            ENDCG
        }
    }
}

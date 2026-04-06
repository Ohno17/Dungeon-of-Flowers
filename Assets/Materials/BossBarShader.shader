Shader "Custom/HealthBar"
{
    Properties
    {
        _MainTex ("Sprite Texture", 2D) = "white" {}
        _NoiseTex ("Noise Texture", 2D) = "white" {}
        _Percentage ("Health Percentage", Range(0, 1)) = 1.0
        _EdgeWidth ("Edge Transition Width", Range(0.01, 0.2)) = 0.05
        _EdgeGlow ("Edge Glow Intensity", Range(0, 2)) = 0.5
        _NoiseScale ("Noise Scale", Range(0.5, 5)) = 2.0
        _BarColor ("Bar Color", Color) = (1, 1, 1, 1)
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" }
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            sampler2D _NoiseTex;
            float4 _NoiseTex_ST;
            float _Percentage;
            float _EdgeWidth;
            float _EdgeGlow;
            float _NoiseScale;
            fixed4 _BarColor;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _NoiseTex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float noise = tex2D(_NoiseTex, i.uv * _NoiseScale).r;
                
                noise += sin(i.uv.y * 10.0 + _Time.y * 2.0) * 0.2;
                noise = frac(noise);
                
                float fillThreshold = _Percentage;
                float edgeNoise = noise * _EdgeWidth;
                float fillMask = 1.0 - smoothstep(fillThreshold - _EdgeWidth + edgeNoise, fillThreshold + edgeNoise, i.uv.x);
                
                float edgeDistance = abs(i.uv.x - fillThreshold);
                float edgeGlow = exp(-edgeDistance * edgeDistance / (_EdgeWidth * _EdgeWidth)) * _EdgeGlow;
                
                fixed4 col = _BarColor * fillMask;
                
                fixed4 glowColor = fixed4(1, 1, 1, 1) * edgeGlow;
                col += glowColor * fillMask;
                
                return col;
            }
            ENDCG
        }
    }
}

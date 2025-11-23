Shader "Custom/BurningShader"
{
    Properties
    {
        _Intensity ("Intensity", Range(0, 1)) = 1
        _Color ("Color Tint", Color) = (1,1,1,1)
        _NoiseTex ("Noise Texture", 2D) = "gray" {}
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        LOD 100

        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off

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

            sampler2D _MainTex;
            float4 _MainTex_ST;

            sampler2D _NoiseTex;
            float4 _NoiseTex_ST;

            float _Intensity;
            fixed4 _Color;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv);

                float2 noiseUV = TRANSFORM_TEX(i.uv + _Time, _NoiseTex);

                float2 scrollOffset1 = float2(0, fmod(-_Time.y * 1.4, 1.0));
                float2 scrollOffset2 = float2(0, fmod(-_Time.y * 0.9, 1.0));

                fixed4 noiseValue1 = tex2D(_NoiseTex, noiseUV + scrollOffset1);
                fixed4 noiseValue2 = tex2D(_NoiseTex, noiseUV * 0.3 + scrollOffset2);
                fixed4 noiseValue = noiseValue1 + noiseValue2;

                fixed4 fireColor = noiseValue * _Color * i.uv.y * 2;
                fireColor = lerp(fixed4(1, 1, 1, 1), fireColor, _Intensity);

                return col * fireColor;
            }
            ENDCG
        }
    }
}
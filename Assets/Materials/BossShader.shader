Shader "Custom/BossShader"
{
    Properties
    {
        _NoiseTex ("Noise Texture (R)", 2D) = "gray" {}
        _WobbleSpeed ("Wobble Speed", Range(0.1, 5.0)) = 1.0
        _WobbleStrength ("Wobble Strength", Range(0.001, 0.1)) = 0.05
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

            float _WobbleSpeed;
            float _WobbleStrength;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex); 
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float wobble = sin(_Time.y * _WobbleSpeed + i.uv.x * 10.0);
                float noise_val = tex2D(_NoiseTex, i.uv * 4.0).r * 2.0 - 1.0;
                float displacement = (wobble + noise_val) * _WobbleStrength;
                float2 wobbly_uv = i.uv + float2(displacement, displacement * 0.5);

                fixed4 col = tex2D(_MainTex, wobbly_uv);
                col.a *= i.uv.y;
                return col;
            }
            ENDCG
        }
    }
}
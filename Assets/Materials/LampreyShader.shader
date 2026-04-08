Shader "Custom/LampreyShader"
{
    Properties
    {
        _MainTex ("Worm Texture", 2D) = "white" {}
        _TilesPerUnit ("Texture Tiles Per Unit", Range(0.1, 5)) = 0.2
        _UndulateAmount ("Undulation Amount", Range(0, 0.5)) = 0.1
        _UndulateFrequency ("Undulation Frequency", Range(0.1, 10)) = 2
        _UndulateSpeed ("Undulation Speed", Range(0, 5)) = 1
    }
    SubShader
    {
        Tags { "RenderType"="Transparent""Queue"="Transparent" }
        LOD 100
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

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

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float _TilesPerUnit;
            float _UndulateAmount;
            float _UndulateFrequency;
            float _UndulateSpeed;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float wave = sin(i.uv.x * _UndulateFrequency * 3.14159 * 2 + _Time.y * _UndulateSpeed) * _UndulateAmount;
                
                float t = saturate((i.uv.x - 0.8) / 0.2);
                float taper = lerp(1.0, 0.01, smoothstep(0, 1, t));
                float alpha = lerp(0.01, 1.0, saturate(i.uv.x / 0.1));

                float taperedY = 0.5 + (i.uv.y - 0.5) / taper + wave;

                clip(min(1.0 - taperedY, taperedY) * 100.0 - 0.5);

                float2 uv = float2(taperedY, frac(i.uv.x * _TilesPerUnit));
                
                fixed4 col = fixed4(tex2D(_MainTex, uv).rgb, alpha);
                return col;
            }
            ENDCG
        }
    }
}

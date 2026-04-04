Shader "Custom/ShieldShader"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Color", Color) = (1, 1, 1, 1)
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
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
                UNITY_FOG_COORDS(1)
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                UNITY_TRANSFER_FOG(o,o.vertex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // Calculate distance from center for circle
                float2 centerUV = i.uv - float2(0.5, 0.5);
                float distFromCenter = length(centerUV) * 1.08;
                
                // Create smooth circle mask
                float circleMask = smoothstep(0.55, 0.45, distFromCenter);
                
                // Alpha decreases as Y approaches center
                float yFromCenter = abs(centerUV.y);
                float yAlpha = yFromCenter / 0.5; // More transparent toward center
                yAlpha = clamp(yAlpha, 0.0, 1.0);
                
                // Sample scrolling Perlin noise texture
                float2 scrollingUV = i.uv + float2(_Time.y * 0.2, _Time.y * 0.15);
                fixed4 noise = tex2D(_MainTex, scrollingUV);
                
                // Combine all effects
                float finalAlpha = circleMask * yAlpha * distFromCenter;
                finalAlpha *= (0.8 + noise.r * 0.5); // Subtle noise variation
                
                // Apply fog
                fixed4 col = _Color;
                col.a = finalAlpha;
                UNITY_APPLY_FOG(i.fogCoord, col);
                
                return col;
            }
            ENDCG
        }
    }
}

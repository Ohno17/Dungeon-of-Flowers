Shader "Custom/BlastShader"
{
    Properties
    {
        _MainTex ("Perlin Noise Texture", 2D) = "white" {}
        _Color ("Tint Color", Color) = (1, 1, 1, 1)
        _Speed ("Scroll Speed", Float) = 1.0
        _Alpha ("Overall Alpha", Range(0, 1)) = 1.0
        _LightDir ("Light Direction", Vector) = (1, 1, 1, 0)
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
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
                float3 normal : NORMAL;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float3 normal : TEXCOORD1;
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;
            float _Speed;
            float _Alpha;
            float3 _LightDir;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.normal = UnityObjectToWorldNormal(v.normal);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float2 scrolledUV = i.uv + float2(_Time.y * _Speed, _Time.y * _Speed * 0.7);
                
                fixed4 noise = tex2D(_MainTex, scrolledUV);
                
                float alpha = step(0.2, noise.r) * _Alpha;
                
                float3 normal = normalize(i.normal);
                float3 lightDir = normalize(_LightDir);
                float shade = dot(normal, lightDir);
                shade = shade * 0.5 + 0.5;
                
                fixed4 col = _Color;
                col.rgb *= shade;
                col.a = alpha;
                
                return col;
            }
            ENDCG
        }
    }
}

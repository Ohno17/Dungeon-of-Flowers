Shader "Custom/DirectionalShader"
{
    Properties
    {
        _Alpha ("Alpha", float) = 1
        _Color ("Color", Color) = (1, 1, 1)
        _WiggleSpeed ("Wiggle Speed", float) = 1000
        _Wiggle ("Wiggle Amplitude", Range(0, 1)) = 7
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        LOD 100
        
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off 

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            
            #include "UnityCG.cginc"

            fixed _Wiggle;
            fixed _WiggleSpeed;
            
            fixed _Alpha;
            fixed3 _Color;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0; 
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv; 
                return o;
            }
            
            fixed4 frag (v2f i) : SV_Target
            {
                float wiggle_factor = 1 + _Wiggle * (1 + sin(_Time * _WiggleSpeed));
                float vertical_dist = abs(i.uv.y - 0.5) * wiggle_factor;

                clip(i.uv.x * 0.5 - vertical_dist);

                fixed final_alpha = i.uv.x * (1 - i.uv.x);

                return fixed4(_Color, final_alpha * _Alpha);
            }
            ENDCG
        }
    }
}
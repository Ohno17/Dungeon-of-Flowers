Shader "Custom/FirewandShader"
{
    Properties
    {
        _Alpha ("Master Alpha", Range(0, 1)) = 1.0
        _EdgeColor ("Edge Color", Color) = (1, 1, 1)
        _CenterColor ("Center Color", Color) = (1, 1, 1)
        _WaveFrequency ("Wave Frequency", Range(1, 100)) = 7
        _WaveSpeed ("Wave Speed", Range(0, 20)) = 15
        _LineRadius ("Line Radius (0-0.5)", Range(0.01, 0.5)) = 0.35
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

            fixed _Alpha;

            fixed3 _EdgeColor;
            fixed3 _CenterColor;

            float _WaveFrequency;
            float _WaveSpeed;
            float _LineRadius;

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
                float wave_input = (i.uv.x * _WaveFrequency) - (_Time.y * _WaveSpeed);
                float wave = (sin(wave_input * 0.65) + 1.0) * 0.5; 
                
                float safe_range = 0.5 - (_LineRadius * 2.0);
                float bottom_offset = (1.0 - safe_range) * 0.5;
                float wave_y_center = (wave * safe_range) + bottom_offset;

                float dist_from_center = abs(i.uv.y - wave_y_center);
                clip(_LineRadius - dist_from_center); 
                
                float center_dist = abs(i.uv.y - wave_y_center);
                float lerp_val = (0.5 - center_dist) * 1.0;

                fixed3 col = lerp(_EdgeColor, _CenterColor, lerp_val);
                fixed final_alpha = _Alpha * i.uv.x * 0.2;
                return fixed4(col, final_alpha);
            }
            ENDCG
        }
    }
}
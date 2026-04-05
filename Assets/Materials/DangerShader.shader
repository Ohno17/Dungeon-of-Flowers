Shader "Custom/DangerShader"
{
    Properties
    {
        _Color ("Line Color", Color) = (1, 0, 0, 1)
        _ScrollSpeed ("Scroll Speed", Float) = 1.0
        _Alpha ("Alpha", Range(0, 1)) = 1.0
        _LineWidth ("Line Width", Range(0, 1)) = 0.1
        _LineSpacing ("Line Spacing", Range(0.01, 1)) = 0.2
        _TilingX ("Tiling X", Float) = 1.0
        _TilingY ("Tiling Y", Float) = 1.0
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        LOD 100
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off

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

            float4 _Color;
            float _ScrollSpeed;
            float _Alpha;
            float _LineWidth;
            float _LineSpacing;
            float _TilingX;
            float _TilingY;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // Apply tiling to UVs
                float2 tiledUV = i.uv * float2(_TilingX, _TilingY);
                
                float scrollOffset = _Time.y * _ScrollSpeed;

                float diagonal = tiledUV.x + tiledUV.y + scrollOffset;
                float pattern = fmod(diagonal / _LineSpacing, 1.0);
                float lineIntensity = smoothstep(_LineWidth + 0.05, _LineWidth - 0.05, pattern);
                
                fixed4 col = fixed4(_Color.rgb, lineIntensity * _Color.a * _Alpha);
                return col;
            }
            ENDCG
        }
    }
}

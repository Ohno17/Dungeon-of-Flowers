Shader "Custom/RoundboxShader"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint Color", Color) = (1,1,1,1)
        
        [Header(Rounding Parameters)]
        _Radius ("Corner Radius", Float) = 0.1
        _Width ("Rect Width", Float) = 1.0
        _Height ("Rect Height", Float) = 1.0
    }

    SubShader
    {
        Tags
        { 
            "Queue"="Transparent" 
            "IgnoreProjector"="True" 
            "RenderType"="Transparent" 
            "PreviewType"="Plane"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _Color;

            float _Radius;
            float _Width;
            float _Height;

            v2f vert (appdata_t v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.color = v.color * _Color;
                return o;
            }

            float roundedBoxSDF(float2 p, float2 size, float radius)
            {
                float2 halfSize = size - float2(radius, radius);
                float2 d = abs(p) - halfSize;
                float outsideDist = length(max(d, 0.0));

                return outsideDist + min(max(d.x, d.y), 0.0) - radius;
            }

            float4 frag (v2f i) : SV_Target
            {
                float2 rectCoords = (i.uv - 0.5) * float2(_Width, _Height);
                float2 size = float2(_Width, _Height) * 0.5;
                float dist = roundedBoxSDF(rectCoords, size, _Radius);

                if (dist > 0.0) discard;
                float4 texColor = tex2D(_MainTex, i.uv);
                return i.color * texColor;
            }
            ENDCG
        }
    }
}
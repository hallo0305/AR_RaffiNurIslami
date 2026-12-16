Shader "Custom/ARShadowReceiver"
{
    Properties { _ShadowColor ("Warna Bayangan", Color) = (0.08,0.08,0.08,0.55) }
    SubShader
    {
        Tags { "Queue"="AlphaTest" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Pass
        {
            Tags { "LightMode"="ForwardBase" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite On
            Cull Back
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fwdbase
            #include "UnityCG.cginc"
            #include "AutoLight.cginc"
            fixed4 _ShadowColor;
            struct v2f { float4 pos : SV_POSITION; SHADOW_COORDS(0) };
            v2f vert(appdata_base v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                TRANSFER_SHADOW(o);
                return o;
            }
            fixed4 frag(v2f i) : SV_Target
            {
                UNITY_LIGHT_ATTENUATION(attenuation, i, float3(0,0,0));
                fixed4 col = _ShadowColor;
                col.a *= (1.0 - attenuation);
                return col;
            }
            ENDCG
        }
    }
    Fallback "Transparent/Cutout/VertexLit"
}

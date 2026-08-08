Shader "VFX/SmokeParticle"
{
    Properties
    {
        _MainTex ("Texture Sheet (Optional)", 2D) = "white" {}
        _Color ("Base Color", Color) = (0.6, 0.6, 0.6, 0.8)
        _Softness ("Softness (0-1)", Range(0, 1)) = 0.5
        _InvFade ("Soft Factor", Range(0.1, 3.0)) = 1.0
    }

    SubShader
    {
        Tags 
        { 
            "Queue" = "Transparent" 
            "IgnoreProjector" = "True" 
            "RenderType" = "Transparent" 
            "PreviewType" = "Plane"
        }
        
        Lighting Off
        Cull Off
        ZWrite Off
        Fog { Mode Off }
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0

            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex : POSITION;
                fixed4 color : COLOR;
                float2 texcoord : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float2 texcoord : TEXCOORD0;
                float4 texcoord1 : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            sampler2D _MainTex;
            fixed4 _Color;
            float _Softness;
            float _InvFade;

            v2f vert(appdata_t v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                
                // Позиция вершины
                o.vertex = UnityObjectToClipPos(v.vertex);
                
                // Цвет с учетом прозрачности
                o.color = v.color * _Color;
                
                // Текстура
                o.texcoord = v.texcoord;
                
                // Для soft particles (опционально)
                #ifdef SOFTPARTICLES_ON
                o.texcoord1 = ComputeScreenPos(o.vertex);
                COMPUTE_EYEDEPTH(o.texcoord1.z);
                #endif
                
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                // Сэмплирование текстуры
                fixed4 col = tex2D(_MainTex, i.texcoord);
                
                // Мягкие частицы (если включено)
                #ifdef SOFTPARTICLES_ON
                float sceneZ = LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_PROJ(_CameraDepthTexture, UNITY_PROJ_COORD(i.texcoord1)));
                float partZ = i.texcoord1.z;
                float fade = saturate(_InvFade * (sceneZ - partZ));
                col.a *= fade;
                #endif
                
                // Применяем цвет и прозрачность
                col.rgb *= i.color.rgb;
                col.a *= i.color.a;
                
                // Дополнительная мягкость по краям
                if (_Softness > 0)
                {
                    float dist = distance(i.texcoord, float2(0.5, 0.5));
                    float softEdge = smoothstep(0.5 - _Softness * 0.5, 0.5, dist);
                    col.a *= (1.0 - softEdge);
                }
                
                clip(col.a - 0.01);
                
                return col;
            }
            ENDCG
        }
    }
    
    FallBack "Particles/Alpha Blended"
}

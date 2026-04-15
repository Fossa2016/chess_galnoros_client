Shader "Custom/VolumeFog"
{
    Properties
    {
        _FogColor ("Fog Color", Color) = (0.5, 0.5, 0.5, 1)
        _Density ("Density", Range(0, 10)) = 2.0
    }
    
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        
        // Pass 1: записываем глубину передней стенки в буфер
        // (невидимый проход)
        
        // Pass 2: рендерим заднюю стенку, считаем толщину
        
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        
        Pass
        {
            Cull Front // рендерим задние грани
            
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            
            struct appdata
            {
                float4 vertex : POSITION;
            };
            
            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 worldPos : TEXCOORD0;
                float4 screenPos : TEXCOORD1;
                float3 objectPos : TEXCOORD2;
            };
            
            float4 _FogColor;
            float _Density;
            
            sampler2D _CameraDepthTexture;
            
            // Проверяем находится ли точка внутри unit cube
            float insideBox(float3 p)
            {
                float3 d = abs(p) - 0.5;
                return step(max(d.x, max(d.y, d.z)), 0.0);
            }
            
            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.screenPos = ComputeScreenPos(o.pos);
                o.objectPos = v.vertex.xyz;
                return o;
            }
            
            fixed4 frag (v2f i) : SV_Target
            {
                float2 screenUV = i.screenPos.xy / i.screenPos.w;
                
                // Глубина сцены
                float sceneDepth = LinearEyeDepth(
                    SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, screenUV));
                
                // Задняя стенка куба (текущий фрагмент)
                float backDepth = i.screenPos.w;
                
                // Позиция камеры в object space куба
                float3 camObjPos = mul(unity_WorldToObject, 
                    float4(_WorldSpaceCameraPos, 1.0)).xyz;
                
                // Направление луча в object space
                float3 rayDir = normalize(
                    mul(unity_WorldToObject, 
                    float4(i.worldPos - _WorldSpaceCameraPos, 0.0)).xyz);
                
                // Raycast через AABB куба (-0.5 to 0.5)
                float3 invDir = 1.0 / rayDir;
                float3 t0 = (-0.5 - camObjPos) * invDir;
                float3 t1 = (0.5 - camObjPos) * invDir;
                
                float3 tmin = min(t0, t1);
                float3 tmax = max(t0, t1);
                
                float enter = max(max(tmin.x, tmin.y), tmin.z);
                float exit = min(min(tmax.x, tmax.y), tmax.z);
                
                // Камера внутри куба ? enter < 0 ? начинаем с 0
                enter = max(enter, 0.0);
                
                // Конвертируем в eye depth
                float3 enterWorld = _WorldSpaceCameraPos + 
                    normalize(i.worldPos - _WorldSpaceCameraPos) * enter;
                float3 exitWorld = _WorldSpaceCameraPos + 
                    normalize(i.worldPos - _WorldSpaceCameraPos) * exit;
                
                float enterEyeDepth = length(enterWorld - _WorldSpaceCameraPos) 
                    * dot(normalize(i.worldPos - _WorldSpaceCameraPos), 
                          -UNITY_MATRIX_V[2].xyz);
                float exitEyeDepth = backDepth;
                
                // Объект внутри тумана обрезает толщину
                float effectiveEnd = min(sceneDepth, exitEyeDepth);
                float effectiveStart = max(enterEyeDepth, 0);
                
                float thickness = max(0, effectiveEnd - effectiveStart);
                
                // Экспоненциальный туман по толщине
                float fog = 1.0 - exp(-_Density * thickness * 0.05);
                fog = saturate(fog);
                
                return float4(_FogColor.rgb, _FogColor.a * fog);
            }
            ENDCG
        }
    }
}
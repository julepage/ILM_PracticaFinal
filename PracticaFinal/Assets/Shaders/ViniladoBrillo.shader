Shader "Custom/URP_SingleColor_Lit"
{
    Properties
    {
        _WorkflowMode("WorkflowMode", Float) = 1.0

        [MainTexture] _BaseMap("Textura Albedo", 2D) = "white" {}
        [MainColor] _BaseColor("Color Principal", Color) = (1,1,1,1)

        // Configurado de fábrica a tus valores: Metálico 0 y Brillo (Smoothness) 1
        _Smoothness("Smoothness", Range(0.0, 1.0)) = 1.0
        _Metallic("Metallic", Range(0.0, 1.0)) = 0.0

        [HideInInspector] _Surface("__surface", Float) = 0.0
        [HideInInspector] _Blend("__blend", Float) = 0.0
        [HideInInspector] _Cull("__cull", Float) = 2.0
        [HideInInspector] _ZWrite("__zw", Float) = 1.0
    }

    SubShader
    {
        Tags 
        { 
            "RenderType" = "Opaque" 
            "RenderPipeline" = "UniversalPipeline"
        }
        LOD 300

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma target 3.0 

            #pragma vertex vert
            #pragma fragment frag
            
            // Keywords de iluminación nativos de URP
            #pragma shader_feature_local_fragment _METALLICSPECGLOSSMAP
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT

            // INCLUDES OFICIALES DE URP
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS   : POSITION;
                float3 normalOS     : NORMAL;
                float2 uv           : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS   : SV_POSITION;
                float3 positionWS   : TEXCOORD0;
                float3 normalWS     : TEXCOORD1;
                float2 uv           : TEXCOORD2;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                VertexPositionInputs vertexInput = GetVertexPositionInputs(input.positionOS.xyz);
                output.positionCS = vertexInput.positionCS;
                output.positionWS = vertexInput.positionWS;
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.uv = input.uv;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                // 1. Muestrear la textura base (si tiene)
                half4 albedoTex = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv);

                // 2. Aplicar el ÚNICO color modificado por los sliders
                half3 albedoFinal = _BaseColor.rgb * albedoTex.rgb;

                // 3. Inicializar datos de luces para el entorno
                InputData inputData;
                ZERO_INITIALIZE(InputData, inputData); 
                
                inputData.positionWS = input.positionWS;
                inputData.normalWS = normalize(input.normalWS);
                inputData.viewDirectionWS = SafeNormalize(GetCameraPositionWS() - input.positionWS);
                
                #if defined(_MAIN_LIGHT_SHADOWS) || defined(_MAIN_LIGHT_SHADOWS_CASCADE)
                inputData.shadowCoord = TransformWorldToShadowCoord(input.positionWS);
                #else
                inputData.shadowCoord = float4(0, 0, 0, 0);
                #endif
                
                inputData.bakedGI = SampleSH(inputData.normalWS);

                // 4. Inicializar propiedades físicas de la superficie (Metallic 0, Smoothness 1)
                SurfaceData surfaceData;
                ZERO_INITIALIZE(SurfaceData, surfaceData); 
                
                surfaceData.albedo = albedoFinal;
                surfaceData.metallic = _Metallic;
                surfaceData.smoothness = _Smoothness;
                surfaceData.normalTS = half3(0, 0, 1);
                surfaceData.occlusion = 1.0;
                surfaceData.alpha = albedoTex.a * _BaseColor.a;

                // 5. Renderizado seguro con el cálculo PBR directo
                return UniversalFragmentPBR(inputData, surfaceData);
            }
            ENDHLSL
        }

        // Pase para que el coche proyecte sombras reales en la pista
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
    }
    
    FallBack "Universal Render Pipeline/Lit"
}
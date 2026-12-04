// Mancha de sangue numa parede ou num móvel (usada pelo MarcasDeSangue): um quadrado colado na superfície que recorta
// a borda irregular com o mesmo ruído das poças do chão (CampoDeSangue.Ruido), na mesma conta do ManchasDeSangue.Contem.
// O uv vai de -1 a 1 e cobre a borda mais larga: raio × (1 + variação).
Shader "ColetorDeCristais/ManchaDeSangue"
{
    Properties
    {
        _Cor ("Cor", Color) = (0.3529412, 0.05882353, 0.07843138, 1)
        _Brilho ("Brilho", Range(0, 2)) = 0.6
        _Dureza ("Dureza do brilho", Range(4, 256)) = 64
        _Base ("Luz mínima", Range(0, 2)) = 0.8
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent-9" }

        Pass
        {
            Name "Mancha"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            Offset -1, -1

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Cor;
                half _Brilho;
                half _Dureza;
                half _Base;
            CBUFFER_END

            // Vêm do MaterialPropertyBlock de cada mancha: as três fases da borda e a variação.
            float4 _Fases;
            float _VariacaoDaBorda;

            struct Atributos
            {
                float4 posicaoOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct Variacoes
            {
                float4 posicaoCS : SV_POSITION;
                float3 posicaoWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
            };

            Variacoes Vert(Atributos entrada)
            {
                Variacoes saida;
                saida.posicaoWS = TransformObjectToWorld(entrada.posicaoOS.xyz);
                saida.posicaoCS = TransformWorldToHClip(saida.posicaoWS);
                saida.normalWS = TransformObjectToWorldNormal(entrada.normalOS);
                saida.uv = entrada.uv;
                return saida;
            }

            half4 Frag(Variacoes entrada) : SV_Target
            {
                // Em raios: a borda fica em 1 + variação × ruído, como no chão.
                float2 uv = entrada.uv;
                float emRaios = length(uv) * (1 + _VariacaoDaBorda);
                float angulo = atan2(uv.y, uv.x);
                float ruido = 0.5 * sin(3 * angulo + _Fases.x) + 0.3 * sin(5 * angulo + _Fases.y)
                    + 0.2 * sin(7 * angulo + _Fases.z);
                float limite = 1 + _VariacaoDaBorda * ruido;
                float largura = max(fwidth(emRaios), 1e-4);
                half cobertura = saturate((limite - emRaios) / largura + 0.5);
                clip(cobertura - 0.001);

                // A cor da paleta fica reconhecível: uma parte dela sempre, o resto com a luz, e um brilho de líquido.
                float3 normal = normalize(entrada.normalWS);
                Light luz = GetMainLight(TransformWorldToShadowCoord(entrada.posicaoWS));
                float3 olhar = GetWorldSpaceNormalizeViewDir(entrada.posicaoWS);
                half sombra = luz.shadowAttenuation * luz.distanceAttenuation;
                half difusa = saturate(dot(normal, luz.direction)) * sombra;
                half3 meio = normalize(luz.direction + olhar);
                half especular = pow(saturate(dot(normal, meio)), _Dureza) * _Brilho * sombra;
                half3 cor = _Cor.rgb * (_Base + difusa * luz.color + 0.3 * SampleSH(normal)) + luz.color * especular;
                return half4(cor, cobertura * _Cor.a);
            }
            ENDHLSL
        }
    }
}

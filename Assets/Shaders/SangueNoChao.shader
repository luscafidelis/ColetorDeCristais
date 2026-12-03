// Sangue do chão (usado pelo SangueNoChao): um plano rente ao chão em que cada pixel soma as contribuições das poças,
// com a mesma conta do CampoDeSangue. Onde o campo chega a 1 há sangue; poças próximas se unem por uma ponte.
// A borda tem uma pequena elevação (o menisco) para o brilho da luz principal parecer de líquido.
Shader "ColetorDeCristais/SangueNoChao"
{
    Properties
    {
        _Cor ("Cor", Color) = (0.3529412, 0.05882353, 0.07843138, 1)
        _Brilho ("Brilho", Range(0, 2)) = 0.8
        _Dureza ("Dureza do brilho", Range(4, 256)) = 96
        _AlturaDaBorda ("Elevação da borda", Range(0, 1)) = 0.25
        _Base ("Luz mínima", Range(0, 2)) = 0.8
        _Reflexo ("Reflexo na borda", Range(0, 0.5)) = 0.08
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent-10" }

        Pass
        {
            Name "Sangue"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Back

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            #define MAXIMO_DE_POCAS 32

            CBUFFER_START(UnityPerMaterial)
                half4 _Cor;
                half _Brilho;
                half _Dureza;
                half _AlturaDaBorda;
                half _Base;
                half _Reflexo;
            CBUFFER_END

            // Vêm do MaterialPropertyBlock do SangueNoChao: (x, z, raio, 0) e as três fases da borda.
            float4 _Pocas[MAXIMO_DE_POCAS];
            float4 _Fases[MAXIMO_DE_POCAS];
            float _QuantidadeDePocas;
            float _Suporte;
            float _VariacaoDaBorda;

            struct Atributos
            {
                float4 posicaoOS : POSITION;
            };

            struct Variacoes
            {
                float4 posicaoCS : SV_POSITION;
                float3 posicaoWS : TEXCOORD0;
            };

            Variacoes Vert(Atributos entrada)
            {
                Variacoes saida;
                saida.posicaoWS = TransformObjectToWorld(entrada.posicaoOS.xyz);
                saida.posicaoCS = TransformWorldToHClip(saida.posicaoWS);
                return saida;
            }

            float Contribuicao(float emRaios)
            {
                if (emRaios >= _Suporte)
                {
                    return 0;
                }

                float resto = 1 - emRaios * emRaios / (_Suporte * _Suporte);
                return resto * resto * resto;
            }

            // O mesmo campo do CampoDeSangue.Campo: 1 na borda de uma poça sozinha. A borda irregular entra no limiar.
            float Campo(float2 ponto)
            {
                float soma = 0;
                float ruidoTotal = 0;
                int quantidade = (int)_QuantidadeDePocas;
                for (int i = 0; i < MAXIMO_DE_POCAS; i++)
                {
                    if (i >= quantidade)
                    {
                        break;
                    }

                    float4 poca = _Pocas[i];
                    if (poca.z <= 0)
                    {
                        continue;
                    }

                    float2 diferenca = ponto - poca.xy;
                    float contribuicao = Contribuicao(length(diferenca) / poca.z);
                    if (contribuicao <= 0)
                    {
                        continue;
                    }

                    float angulo = atan2(diferenca.y, diferenca.x);
                    float3 fases = _Fases[i].xyz;
                    float ruido = 0.5 * sin(3 * angulo + fases.x) + 0.3 * sin(5 * angulo + fases.y)
                        + 0.2 * sin(7 * angulo + fases.z);
                    soma += contribuicao;
                    ruidoTotal += contribuicao * ruido;
                }

                if (soma <= 0)
                {
                    return 0;
                }

                return soma / Contribuicao(1 + _VariacaoDaBorda * ruidoTotal / soma);
            }

            half4 Frag(Variacoes entrada) : SV_Target
            {
                float2 ponto = entrada.posicaoWS.xz;
                float campo = Campo(ponto);
                float largura = max(fwidth(campo), 1e-4);
                half cobertura = saturate((campo - 1) / largura + 0.5);
                clip(cobertura - 0.001);

                // Menisco: a superfície sobe perto da borda e fica plana por dentro; a normal sai da inclinação.
                const float passo = 0.02;
                float alturaAqui = saturate((campo - 1) * 4);
                float alturaX = saturate((Campo(ponto + float2(passo, 0)) - 1) * 4);
                float alturaZ = saturate((Campo(ponto + float2(0, passo)) - 1) * 4);
                float3 normal = normalize(float3(-(alturaX - alturaAqui) / passo * _AlturaDaBorda * 0.1, 1,
                    -(alturaZ - alturaAqui) / passo * _AlturaDaBorda * 0.1));

                // A cor da paleta fica reconhecível: uma parte dela sempre, o resto com a luz. Na borda, um reflexo
                // fino de líquido; no meio, o brilho da luz principal.
                Light luz = GetMainLight(TransformWorldToShadowCoord(entrada.posicaoWS));
                float3 olhar = GetWorldSpaceNormalizeViewDir(entrada.posicaoWS);
                half sombra = luz.shadowAttenuation * luz.distanceAttenuation;
                half difusa = saturate(dot(normal, luz.direction)) * sombra;
                half3 meio = normalize(luz.direction + olhar);
                half especular = pow(saturate(dot(normal, meio)), _Dureza) * _Brilho * sombra;
                half reflexo = saturate(1 - (campo - 1) * 3) * _Reflexo * (0.5 + 0.5 * sombra);
                half3 cor = _Cor.rgb * (_Base + difusa * luz.color + 0.3 * SampleSH(normal))
                    + luz.color * especular + reflexo;
                return half4(cor, cobertura * _Cor.a);
            }
            ENDHLSL
        }
    }
}

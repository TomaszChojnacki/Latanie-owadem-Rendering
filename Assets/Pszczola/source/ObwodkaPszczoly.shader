Shader "WlasneEfekty/ObwodkaPszczoly"
{
    Properties
    {
        [HDR] _KolorObwodki
            ("Kolor obwodki", Color) =
                (1, 0.65, 0.25, 1)

        _SilaObwodki
            ("Sila obwodki", Range(0, 2)) = 0.35

        _PotegaFresnela
            ("Potega Fresnela", Range(0.5, 10)) = 3

        _ProgObwodki
            ("Prog obwodki", Range(0, 1)) = 0.3

        _MiekkoscObwodki
            ("Miekkosc obwodki", Range(0.01, 1)) = 0.4
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Opaque"
            "Queue" = "Geometry"
        }

        Pass
        {
            Name "DodatkowaObwodka"

            Tags
            {
                "LightMode" = "UniversalForward"
            }

            // Nie zmieniamy kolorow bazowych.
            // Dodajemy tylko kolor obwodki.
            Blend One One

            // Nie nadpisujemy glebi modelu.
            ZWrite Off

            // Obwodka nie powinna byc widoczna
            // przez sciany i meble.
            ZTest LEqual

            Cull Back

            HLSLPROGRAM

            #pragma vertex Wierzcholki
            #pragma fragment Fragmenty

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)

                float4 _KolorObwodki;
                float _SilaObwodki;
                float _PotegaFresnela;
                float _ProgObwodki;
                float _MiekkoscObwodki;

            CBUFFER_END

            struct DaneWierzcholka
            {
                float4 pozycjaOS : POSITION;
                float3 normalnaOS : NORMAL;
            };

            struct DaneFragmentu
            {
                float4 pozycjaHCS : SV_POSITION;
                float3 pozycjaWS : TEXCOORD0;
                float3 normalnaWS : TEXCOORD1;
            };

            DaneFragmentu Wierzcholki(
                DaneWierzcholka dane
            )
            {
                DaneFragmentu wynik;

                VertexPositionInputs pozycja =
                    GetVertexPositionInputs(
                        dane.pozycjaOS.xyz
                    );

                wynik.pozycjaHCS =
                    pozycja.positionCS;

                wynik.pozycjaWS =
                    pozycja.positionWS;

                wynik.normalnaWS =
                    TransformObjectToWorldNormal(
                        dane.normalnaOS
                    );

                return wynik;
            }

            half4 Fragmenty(
                DaneFragmentu dane
            ) : SV_Target
            {
                // Normalna powierzchni.
                float3 normalna = normalize(
                    dane.normalnaWS
                );

                // Kierunek od powierzchni do kamery.
                float3 kierunekKamery = normalize(
                    GetCameraPositionWS()
                    - dane.pozycjaWS
                );

                // Obliczenie Fresnela.
                float fresnel = pow(
                    1.0 - saturate(
                        dot(normalna, kierunekKamery)
                    ),
                    max(0.01, _PotegaFresnela)
                );

                // Tworzenie miekkiej maski obwodki.
                float szerokosc = max(
                    0.01,
                    _MiekkoscObwodki
                );

                float maska = smoothstep(
                    _ProgObwodki,
                    _ProgObwodki + szerokosc,
                    fresnel
                );

                // Obliczenie dodatkowego swiecenia.
                float3 kolor = (
                    _KolorObwodki.rgb
                    * maska
                    * _SilaObwodki
                );

                return half4(kolor, 1.0);
            }

            ENDHLSL
        }
    }

    FallBack Off
}

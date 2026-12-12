
using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class KameraOwada : MonoBehaviour
{
    [Header("Obiekt sledzony")]
    public Transform owad;
    public Rigidbody cialoOwada;

    [Header("Ustawienia kamery")]
    public float odleglosc = 1.5f;
    public float wysokosc = 0.35f;

    [Header("Plynnosc")]
    public float szybkoscPodazania = 8f;
    public float szybkoscPowrotu = 3f;

    [Header("Sterowanie mysza")]
    public float czuloscMyszy = 0.15f;
    public float maksymalnePochylenie = 75f;
    public bool wymagajPrawegoPrzycisku = true;

    [Header("Wykrywanie lotu")]
    public float progRozpoczeciaLotu = 0.2f;
    public float progZakonczeniaLotu = 0.1f;

    private float obrotPoziomy;
    private float obrotPionowy;
    private bool czyLeci;

    private void Start()
    {
        if (owad == null)
        {
            Debug.LogError(
                "KameraOwada: Nie przypisano OwadGracz!"
            );

            enabled = false;
            return;
        }

        if (cialoOwada == null)
            cialoOwada = owad.GetComponent<Rigidbody>();

        if (cialoOwada == null)
        {
            Debug.LogError(
                "KameraOwada: Brak Rigidbody owada!"
            );

            enabled = false;
            return;
        }

        transform.position =
            ObliczPozycjeKamery(owad.rotation);

        transform.rotation = owad.rotation;
    }

    private void LateUpdate()
    {
        if (owad == null || cialoOwada == null)
            return;

        float czas = Time.deltaTime;

        // ====================================
        // 1. SPRAWDZENIE RUCHU PSZCZOLY
        // ====================================

        float predkosc =
            cialoOwada.linearVelocity.magnitude;

        if (!czyLeci && predkosc > progRozpoczeciaLotu)
            czyLeci = true;
        else if (czyLeci && predkosc < progZakonczeniaLotu)
            czyLeci = false;

        // ====================================
        // 2. STEROWANIE MYSZA
        // ====================================

        if (!czyLeci)
        {
            bool moznaObracac = !wymagajPrawegoPrzycisku;

            Vector2 ruchMyszy = Vector2.zero;

#if ENABLE_INPUT_SYSTEM
            Mouse mysz = Mouse.current;

            if (mysz != null)
            {
                if (!wymagajPrawegoPrzycisku ||
                    mysz.rightButton.isPressed)
                {
                    moznaObracac = true;
                }

                if (moznaObracac)
                    ruchMyszy = mysz.delta.ReadValue();
            }

#elif ENABLE_LEGACY_INPUT_MANAGER
            if (!wymagajPrawegoPrzycisku ||
                Input.GetMouseButton(1))
            {
                moznaObracac = true;
            }

            if (moznaObracac)
            {
                // Osie Mouse X/Y w starym systemie
                // maja inna skale niz delta myszy.
                ruchMyszy = new Vector2(
                    Input.GetAxis("Mouse X") * 15f,
                    Input.GetAxis("Mouse Y") * 15f
                );
            }
#endif

            if (moznaObracac)
            {
                obrotPoziomy +=
                    ruchMyszy.x * czuloscMyszy;

                obrotPionowy -=
                    ruchMyszy.y * czuloscMyszy;

                obrotPionowy = Mathf.Clamp(
                    obrotPionowy,
                    -maksymalnePochylenie,
                    maksymalnePochylenie
                );
            }
        }
        else
        {
            // ====================================
            // 3. PLYNNY POWROT PODCZAS LOTU
            // ====================================

            float wspolczynnik = 1f - Mathf.Exp(
                -szybkoscPowrotu * czas
            );

            obrotPoziomy = Mathf.LerpAngle(
                obrotPoziomy,
                0f,
                wspolczynnik
            );

            obrotPionowy = Mathf.Lerp(
                obrotPionowy,
                0f,
                wspolczynnik
            );

            if (Mathf.Abs(
                Mathf.DeltaAngle(obrotPoziomy, 0f)
            ) < 0.05f)
                obrotPoziomy = 0f;

            if (Mathf.Abs(obrotPionowy) < 0.05f)
                obrotPionowy = 0f;
        }

        // ====================================
        // 4. WYZNACZENIE OBROTU KAMERY
        // ====================================

        Quaternion dodatkowyObrot =
            Quaternion.Euler(
                obrotPionowy,
                obrotPoziomy,
                0f
            );

        Quaternion docelowyObrot =
            owad.rotation * dodatkowyObrot;

        // ====================================
        // 5. PLYNNE PODAZANIE ZA OWadem
        // ====================================

        Vector3 pozycjaDocelowa =
            ObliczPozycjeKamery(docelowyObrot);

        float wygladzanie = 1f - Mathf.Exp(
            -szybkoscPodazania * czas
        );

        transform.position = Vector3.Lerp(
            transform.position,
            pozycjaDocelowa,
            wygladzanie
        );

        transform.rotation = docelowyObrot;
    }

    private Vector3 ObliczPozycjeKamery(
        Quaternion orientacja)
    {
        Vector3 przesuniecie = new Vector3(
            0f,
            wysokosc,
            -odleglosc
        );

        return owad.position + orientacja * przesuniecie;
    }
}

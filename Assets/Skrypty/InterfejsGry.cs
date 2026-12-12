
using UnityEngine;
using TMPro;

public class InterfejsGry : MonoBehaviour
{
    [Header("Gracz")]
    [SerializeField] private Transform owad;

    [Header("Cel punktowy")]
    [SerializeField] private int wymaganePunkty = 4;

    [Header("Teksty punktacji")]
    [SerializeField] private TextMeshProUGUI tekstPunktow;
    [SerializeField] private TextMeshProUGUI tekstPozostalo;

    [Header("Tekst czasu")]
    [SerializeField] private TextMeshProUGUI tekstCzasu;

    [Header("Diagnostyka obrotow")]
    [SerializeField] private TextMeshProUGUI tekstObrotow;
    [SerializeField] private TextMeshProUGUI tekstOsi;
    [SerializeField] private TextMeshProUGUI tekstProstopadlosci;

    // Czas liczony od rozpoczecia rozgrywki.
    private float czasRozgrywki = 0f;

    // Czy gracz osiagnal wymagany wynik?
    private bool celOsiagniety = false;

    private void Start()
    {
        AktualizujInterfejs();
    }

    private void Update()
    {
        if (!celOsiagniety)
        {
            // Liczymy czas tylko podczas gry.
            czasRozgrywki += Time.deltaTime;

            // Sprawdzamy warunek ukonczenia.
            if (SwiecacyPunktKontrolny.WynikCalkowity
                >= wymaganePunkty)
            {
                celOsiagniety = true;

                Debug.Log(
                    "Osiagnieto wymagany wynik! " +
                    "Czas: " + czasRozgrywki
                );
            }
        }

        AktualizujInterfejs();
    }

    private void AktualizujInterfejs()
    {
        AktualizujPunkty();
        AktualizujCzas();
        AktualizujDiagnostyke();
    }

    // ========================================
    // LICZNIK PUNKTOW
    // ========================================

    private void AktualizujPunkty()
    {
        // Wynik z istniejacego skryptu
        // SwiecacyPunktKontrolny.cs.
        int punkty =
            SwiecacyPunktKontrolny.WynikCalkowity;

        int pozostalo = Mathf.Max(
            0,
            wymaganePunkty - punkty
        );

        if (tekstPunktow != null)
        {
            tekstPunktow.text =
                "PUNKTY: " + punkty;
        }

        if (tekstPozostalo != null)
        {
            if (celOsiagniety)
            {
                tekstPozostalo.text =
                    "CEL OSIAGNIETY!";
            }
            else
            {
                tekstPozostalo.text =
                    "Do celu: " + pozostalo + " pkt";
            }
        }
    }

    // ========================================
    // LICZNIK CZASU
    // ========================================

    private void AktualizujCzas()
    {
        int wszystkieSekundy =
            Mathf.FloorToInt(czasRozgrywki);

        int minuty = wszystkieSekundy / 60;
        int sekundy = wszystkieSekundy % 60;

        if (tekstCzasu != null)
        {
            tekstCzasu.text =
                "CZAS LOTU: " +
                minuty.ToString("00") + ":" +
                sekundy.ToString("00");
        }
    }

    // ========================================
    // DIAGNOSTYKA KWATERNIONOW
    // ========================================

    private void AktualizujDiagnostyke()
    {
        if (owad == null)
            return;

        // Katowe przedstawienie aktualnego
        // obrotu owada, tylko do wyswietlania.
        Vector3 katy =
            owad.rotation.eulerAngles;

        if (tekstObrotow != null)
        {
            tekstObrotow.text =
                "OBROT OWADA:\n" +
                "X: " + katy.x.ToString("F1") +
                "  Y: " + katy.y.ToString("F1") +
                "  Z: " + katy.z.ToString("F1");
        }

        // Lokalne osie owada w swiecie.
        Vector3 prawo = owad.right;
        Vector3 gora = owad.up;
        Vector3 przod = owad.forward;

        if (tekstOsi != null)
        {
            tekstOsi.text =
                "OSIE:\n" +
                "Prawo Oœ: x:  " + ZapiszWektor(prawo) +
                "\nGora   Oœ: y:  " + ZapiszWektor(gora) +
                "\nPrzod Oœ: z:   " + ZapiszWektor(przod);
        }

        // Iloczyny skalarne osi.
        float prawogora = Mathf.Abs(
            Vector3.Dot(prawo, gora)
        );

        float prawoprzod = Mathf.Abs(
            Vector3.Dot(prawo, przod)
        );

        float goraprzod = Mathf.Abs(
            Vector3.Dot(gora, przod)
        );

    }

    private string ZapiszWektor(Vector3 wektor)
    {
        return "(" +
            wektor.x.ToString("F2") + ", " +
            wektor.y.ToString("F2") + ", " +
            wektor.z.ToString("F2") + ")";
    }

    // Mozemy wykorzystac te dane
    // na przyszlym ekranie konca gry.
    public float PobierzCzasRozgrywki()
    {
        return czasRozgrywki;
    }

    public bool CzyCelOsiagniety()
    {
        return celOsiagniety;
    }
}

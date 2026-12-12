
using UnityEngine;

public class KameraOwada : MonoBehaviour
{
    [Header("Obiekt sledzony")]
    public Transform owad;

    [Header("Pozycja kamery")]
    public float odleglosc = 1.5f;
    public float wysokosc = 0.35f;

    [Header("Plynnosc ruchu")]
    public float szybkoscPodazania = 8f;

    void Start()
    {
        if (owad == null)
        {
            Debug.LogError(
                "Nie przypisano owada do kamery!"
            );

            enabled = false;
            return;
        }

        // Ustawienie pozycji poczatkowej.
        transform.position = ObliczPozycjeKamery();

        // Orientacja zgodna z owadem.
        transform.rotation = owad.rotation;
    }

    void LateUpdate()
    {
        if (owad == null)
            return;

        // Obliczamy miejsce, w ktorym
        // kamera powinna sie znajdowac.
        Vector3 pozycjaDocelowa =
            ObliczPozycjeKamery();

        // Wspolczynnik plynnego przesuwania.
        float wspolczynnik =
            Mathf.Clamp01(
                szybkoscPodazania * Time.deltaTime
            );

        // Wlasne obliczenie przesuniecia.
        Vector3 roznica =
            pozycjaDocelowa - transform.position;

        transform.position +=
            roznica * wspolczynnik;

        // Kamera przyjmuje orientacje owada.
        // Zachowujemy wszystkie trzy osie
        // obrotu, takze przechylenie Z.
        transform.rotation = owad.rotation;
    }

    Vector3 ObliczPozycjeKamery()
    {
        // Pozycja owada.
        Vector3 pozycjaOwada = owad.position;

        // Lokalny kierunek do gory.
        Vector3 kierunekGory = owad.up;

        // Lokalny kierunek do przodu.
        Vector3 kierunekPrzodu = owad.forward;

        // Kamera jest za owadem
        // i nieco powyzej jego tulowia.
        return pozycjaOwada
            - kierunekPrzodu * odleglosc
            + kierunekGory * wysokosc;
    }
}

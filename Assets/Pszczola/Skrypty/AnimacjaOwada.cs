
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class AnimacjaOwada : MonoBehaviour
{
    [Header("Animator pszczoly")]
    public Animator animatorOwada;

    [Header("Wykrywanie ruchu")]
    public float progLotu = 0.2f;

    [Header("Wykrywanie siedzenia")]
    public float maksymalnaPredkoscLadowania = 0.3f;

    [Range(0f, 1f)]
    public float minimalnaNormalnaPodloza = 0.6f;

    public float czasPamieciKontaktu = 0.1f;

    private Rigidbody cialoOwada;

    // 0 - Idle
    // 1 - Zawis
    // 2 - Lot
    private int stanAnimacji = -1;

    private float ostatniKontaktZPodlozem = -100f;

    void Start()
    {
        cialoOwada = GetComponent<Rigidbody>();

        if (animatorOwada == null)
        {
            Debug.LogError(
                "Nie przypisano Animatora pszczoly!"
            );

            enabled = false;
            return;
        }

        // Animacja nie steruje ruchem calego modelu.
        animatorOwada.applyRootMotion = false;

        // Nie przerywamy animacji poza kamera.
        animatorOwada.cullingMode =
            AnimatorCullingMode.AlwaysAnimate;

        // Na poczatku owad jest w zawisie,
        // chyba ze fizyka wykryje podloze.
        UstawAnimacje(1);
    }

    void Update()
    {
        float predkosc =
            cialoOwada.linearVelocity.magnitude;

        // Sprawdzamy, czy owad niedawno
        // dotykal powierzchni od dolu.
        bool dotykaPodloza =
            Time.time - ostatniKontaktZPodlozem
            <= czasPamieciKontaktu;

        // Stan 0 - siedzenie na powierzchni.
        if (dotykaPodloza &&
            predkosc < maksymalnaPredkoscLadowania)
        {
            UstawAnimacje(0);
        }

        // Stan 2 - aktywny lot.
        else if (predkosc > progLotu)
        {
            UstawAnimacje(2);
        }

        // Stan 1 - zawis w powietrzu.
        else
        {
            UstawAnimacje(1);
        }
    }

    // Wywolywane podczas kontaktu
    // fizycznego z innym obiektem.
    void OnCollisionStay(Collision kolizja)
    {
        // Sprawdzamy wszystkie punkty kontaktu.
        for (int i = 0; i < kolizja.contactCount; i++)
        {
            ContactPoint kontakt =
                kolizja.GetContact(i);

            // Normalna skierowana odpowiednio
            // ku gorze oznacza podloze,
            // a nie pionowa sciane.
            if (kontakt.normal.y >=
                minimalnaNormalnaPodloza)
            {
                ostatniKontaktZPodlozem =
                    Time.time;

                break;
            }
        }
    }

    // Przekazujemy stan do Animatora.
    void UstawAnimacje(int nowyStan)
    {
        if (stanAnimacji == nowyStan)
            return;

        stanAnimacji = nowyStan;

        animatorOwada.SetInteger(
            "StanAnimacji",
            stanAnimacji
        );
    }

    // Podglad aktualnego stanu
    // w Inspectorze podczas gry.
    public string PobierzStanAnimacji()
    {
        if (stanAnimacji == 0)
            return "Idle - siedzi";

        if (stanAnimacji == 1)
            return "Zawis - w powietrzu";

        if (stanAnimacji == 2)
            return "Lot - przemieszcza sie";

        return "Nieznany";
    }
}

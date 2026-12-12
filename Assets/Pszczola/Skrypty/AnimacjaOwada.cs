
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class AnimacjaOwada : MonoBehaviour
{
    [Header("Animator pszczoly")]
    public Animator animatorOwada;

    [Header("Czujnik nog")]
    public Transform czujnikNog;

    [Header("Wykrywanie powierzchni")]
    public float zasiegCzujnika = 0.3f;

    [Range(0f, 1f)]
    public float zgodnoscNogZPowierzchnia = 0.7f;

    [Header("Predkosc")]
    public float progLotu = 0.2f;
    public float maksymalnaPredkoscLadowania = 0.3f;

    private Rigidbody cialoOwada;

    // Zapamietujemy powierzchnie,
    // z ktorymi owad ma kontakt.
    private HashSet<Collider> dotykanePowierzchnie =
        new HashSet<Collider>();

    // 0 - Idle
    // 1 - Zawis
    // 2 - Lot
    private int stanAnimacji = -1;

    void Start()
    {
        cialoOwada = GetComponent<Rigidbody>();

        if (animatorOwada == null ||
            czujnikNog == null)
        {
            Debug.LogError(
                "Przypisz Animator i CzujnikNog!"
            );

            enabled = false;
            return;
        }

        animatorOwada.applyRootMotion = false;

        UstawAnimacje(1);
    }

    void Update()
    {
        float predkosc =
            cialoOwada.linearVelocity.magnitude;

        bool probujeLeciec =
            Input.GetKey(KeyCode.W) ||
            Input.GetKey(KeyCode.S) ||
            Input.GetKey(KeyCode.A) ||
            Input.GetKey(KeyCode.D) ||
            Input.GetKey(KeyCode.Space) ||
            Input.GetKey(KeyCode.LeftControl) ||
            Input.GetKey(KeyCode.RightControl);

        // Sprawdzamy, czy nogi sa
        // prawidlowo skierowane do powierzchni.
        bool mozeSiedziec = SprawdzNogi();

        // 0 - Owadowi udalo sie usiasc.
        if (mozeSiedziec &&
            predkosc < maksymalnaPredkoscLadowania &&
            !probujeLeciec)
        {
            UstawAnimacje(0);
        }

        // 2 - Owad aktywnie leci.
        else if (probujeLeciec ||
                 predkosc > progLotu)
        {
            UstawAnimacje(2);
        }

        // 1 - Zawis w powietrzu.
        else
        {
            UstawAnimacje(1);
        }
    }

    bool SprawdzNogi()
    {
        if (dotykanePowierzchnie.Count == 0)
            return false;

        // Kierunek od tulowia do nog.
        Vector3 kierunekNog =
            -czujnikNog.up;

        // Szukamy powierzchni w tym kierunku.
        RaycastHit[] trafienia = Physics.RaycastAll(
            czujnikNog.position,
            kierunekNog,
            zasiegCzujnika,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore
        );

        foreach (RaycastHit trafienie in trafienia)
        {
            // Ignorujemy obiekty, z ktorymi
            // owad nie ma kontaktu fizycznego.
            if (!dotykanePowierzchnie.Contains(
                trafienie.collider))
            {
                continue;
            }

            // Normalna powierzchni powinna
            // wskazywac od powierzchni
            // w strone tulowia owada.
            float zgodnosc = Vector3.Dot(
                trafienie.normal,
                czujnikNog.up
            );

            if (zgodnosc >=
                zgodnoscNogZPowierzchnia)
            {
                return true;
            }
        }

        return false;
    }

    void OnCollisionEnter(Collision kolizja)
    {
        dotykanePowierzchnie.Add(
            kolizja.collider
        );
    }

    void OnCollisionStay(Collision kolizja)
    {
        dotykanePowierzchnie.Add(
            kolizja.collider
        );
    }

    void OnCollisionExit(Collision kolizja)
    {
        dotykanePowierzchnie.Remove(
            kolizja.collider
        );
    }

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

    // Rysowanie czujnika w Scene View.
    void OnDrawGizmosSelected()
    {
        if (czujnikNog == null)
            return;

        Gizmos.color = Color.green;

        Vector3 poczatekPromienia =
            czujnikNog.position;

        Vector3 koniecPromienia =
            poczatekPromienia
            - czujnikNog.up * zasiegCzujnika;

        Gizmos.DrawLine(
            poczatekPromienia,
            koniecPromienia
        );

        Gizmos.DrawSphere(
            koniecPromienia,
            0.015f
        );
    }
}

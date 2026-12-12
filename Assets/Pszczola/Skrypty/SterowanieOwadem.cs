
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class SterowanieOwadem : MonoBehaviour
{
    [Header("Predkosc")]
    public float predkoscLotu = 3f;
    public float predkoscObrotu = 90f;

    private Rigidbody cialoOwada;

    private Vector3 ruch;
    private Vector3 obrot;

    // Wlasna struktura kwaternionu.
    private struct KwaternionOwada
    {
        public float x, y, z, w;

        public KwaternionOwada(
            float x, float y, float z, float w)
        {
            this.x = x;
            this.y = y;
            this.z = z;
            this.w = w;
        }
    }

    void Start()
    {
        cialoOwada = GetComponent<Rigidbody>();

        cialoOwada.useGravity = false;
        cialoOwada.isKinematic = false;

        // Fizyka nie obraca samoczynnie owada.
        // Rotacja jest sterowana naszym kodem.
        cialoOwada.freezeRotation = true;

        cialoOwada.interpolation =
            RigidbodyInterpolation.Interpolate;

        cialoOwada.collisionDetectionMode =
            CollisionDetectionMode.ContinuousDynamic;
    }

    // Odczyt klawiatury.
    void Update()
    {
        ruch = Vector3.zero;
        obrot = Vector3.zero;

        // Lot.
        if (Input.GetKey(KeyCode.W))
            ruch.z += 1f;

        if (Input.GetKey(KeyCode.S))
            ruch.z -= 1f;

        if (Input.GetKey(KeyCode.A))
            ruch.x -= 1f;

        if (Input.GetKey(KeyCode.D))
            ruch.x += 1f;

        if (Input.GetKey(KeyCode.Space))
            ruch.y += 1f;

        if (Input.GetKey(KeyCode.LeftControl))
            ruch.y -= 1f;

        // Obroty wokol osi X.
        if (Input.GetKey(KeyCode.UpArrow))
            obrot.x -= 1f;

        if (Input.GetKey(KeyCode.DownArrow))
            obrot.x += 1f;

        // Obroty wokol osi Y.
        if (Input.GetKey(KeyCode.LeftArrow))
            obrot.y -= 1f;

        if (Input.GetKey(KeyCode.RightArrow))
            obrot.y += 1f;

        // Obroty wokol osi Z.
        if (Input.GetKey(KeyCode.Q))
            obrot.z += 1f;

        if (Input.GetKey(KeyCode.E))
            obrot.z -= 1f;

        // Stala predkosc rowniez po przekatnej.
        ruch = Vector3.ClampMagnitude(ruch, 1f);
    }

    // Wlasne tworzenie kwaternionu z osi i kata.
    private KwaternionOwada UtworzKwaternion(
        float x, float y, float z, float kat)
    {
        float polowa = kat * Mathf.PI / 360f;

        float sinus = Mathf.Sin(polowa);
        float cosinus = Mathf.Cos(polowa);

        return new KwaternionOwada(
            x * sinus,
            y * sinus,
            z * sinus,
            cosinus
        );
    }

    // Wlasne mnozenie kwaternionow.
    private KwaternionOwada Pomnoz(
        KwaternionOwada a, KwaternionOwada b)
    {
        return new KwaternionOwada(
            a.w * b.x + a.x * b.w
                + a.y * b.z - a.z * b.y,

            a.w * b.y - a.x * b.z
                + a.y * b.w + a.z * b.x,

            a.w * b.z + a.x * b.y
                - a.y * b.x + a.z * b.w,

            a.w * b.w - a.x * b.x
                - a.y * b.y - a.z * b.z
        );
    }

    // Normalizacja kwaternionu.
    private KwaternionOwada Normalizuj(
        KwaternionOwada q)
    {
        float dlugosc = Mathf.Sqrt(
            q.x * q.x + q.y * q.y +
            q.z * q.z + q.w * q.w
        );

        if (dlugosc < 0.000001f)
            return new KwaternionOwada(0, 0, 0, 1);

        return new KwaternionOwada(
            q.x / dlugosc,
            q.y / dlugosc,
            q.z / dlugosc,
            q.w / dlugosc
        );
    }

    // Aktualizacja fizyki.
    void FixedUpdate()
    {
        float czas = Time.fixedDeltaTime;
        float kat = predkoscObrotu * czas;

        // Aktualna orientacja owada.
        Quaternion aktualnyObrot = cialoOwada.rotation;

        KwaternionOwada orientacja =
            new KwaternionOwada(
                aktualnyObrot.x,
                aktualnyObrot.y,
                aktualnyObrot.z,
                aktualnyObrot.w
            );

        // Obroty wokol trzech osi.
        KwaternionOwada qX =
            UtworzKwaternion(
                1, 0, 0, obrot.x * kat
            );

        KwaternionOwada qY =
            UtworzKwaternion(
                0, 1, 0, obrot.y * kat
            );

        KwaternionOwada qZ =
            UtworzKwaternion(
                0, 0, 1, obrot.z * kat
            );

        // Wlasne skladanie kwaternionow.
        orientacja = Pomnoz(orientacja, qX);
        orientacja = Pomnoz(orientacja, qY);
        orientacja = Pomnoz(orientacja, qZ);

        orientacja = Normalizuj(orientacja);

        Quaternion nowyObrot = new Quaternion(
            orientacja.x,
            orientacja.y,
            orientacja.z,
            orientacja.w
        );

        // Rotacja przez Rigidbody.
        cialoOwada.MoveRotation(nowyObrot);

        // Kierunek lotu w lokalnych osiach owada.
        Vector3 kierunek =
            nowyObrot * ruch;

        // Fizyczna predkosc lotu.
        cialoOwada.linearVelocity =
            kierunek * predkoscLotu;
    }
}

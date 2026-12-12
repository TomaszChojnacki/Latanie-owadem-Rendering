
using UnityEngine;

public class DiagnostykaObrotowOwada : MonoBehaviour
{
    [Header("Ustawienia panelu")]
    public bool pokazPanel = true;

    private GUIStyle stylTekstu;
    private GUIStyle stylTytulu;

    void Start()
    {
        stylTekstu = new GUIStyle();
        stylTekstu.fontSize = 15;
        stylTekstu.normal.textColor = Color.white;

        stylTytulu = new GUIStyle();
        stylTytulu.fontSize = 16;
        stylTytulu.fontStyle = FontStyle.Bold;
        stylTytulu.normal.textColor = Color.yellow;
    }

    void OnGUI()
    {
        if (!pokazPanel)
            return;

        // Aktualna orientacja owada.
        Quaternion obrot = transform.rotation;

        // Kat Eulera sluzy tylko do podgladu.
        Vector3 katy = obrot.eulerAngles;

        // Lokalna os X w przestrzeni swiata.
        Vector3 osX = transform.right;

        // Lokalna os Y w przestrzeni swiata.
        Vector3 osY = transform.up;

        // Lokalna os Z w przestrzeni swiata.
        Vector3 osZ = transform.forward;

        // Sprawdzamy wzajemna prostopadlosc osi.
        float xy = Vector3.Dot(osX, osY);
        float xz = Vector3.Dot(osX, osZ);
        float yz = Vector3.Dot(osY, osZ);

        bool osieProstopadle =
            Mathf.Abs(xy) < 0.001f &&
            Mathf.Abs(xz) < 0.001f &&
            Mathf.Abs(yz) < 0.001f;

        // Polozenie panelu w lewym dolnym rogu.
        float x = 15f;
        float y = Screen.height - 260f;

        GUI.Box(
            new Rect(x, y, 400, 245),
            ""
        );

        GUI.Label(
            new Rect(x + 10, y + 10, 380, 25),
            "DIAGNOSTYKA OBROTOW OWADA",
            stylTytulu
        );

        GUI.Label(
            new Rect(x + 10, y + 40, 380, 25),
            "Rotacja X: " + katy.x.ToString("F1"),
            stylTekstu
        );

        GUI.Label(
            new Rect(x + 10, y + 65, 380, 25),
            "Rotacja Y: " + katy.y.ToString("F1"),
            stylTekstu
        );

        GUI.Label(
            new Rect(x + 10, y + 90, 380, 25),
            "Rotacja Z: " + katy.z.ToString("F1"),
            stylTekstu
        );

        GUI.Label(
            new Rect(x + 10, y + 120, 380, 25),
            "Os X: " + osX.ToString("F2"),
            stylTekstu
        );

        GUI.Label(
            new Rect(x + 10, y + 145, 380, 25),
            "Os Y: " + osY.ToString("F2"),
            stylTekstu
        );

        GUI.Label(
            new Rect(x + 10, y + 170, 380, 25),
            "Os Z: " + osZ.ToString("F2"),
            stylTekstu
        );

        string wynik = osieProstopadle
            ? "Osie prostopadle: TAK"
            : "Osie prostopadle: NIE";

        GUI.Label(
            new Rect(x + 10, y + 195, 380, 25),
            wynik,
            stylTekstu
        );

        GUI.Label(
            new Rect(x + 10, y + 220, 380, 25),
            "Sterowanie: KWATERNIONY",
            stylTytulu
        );
    }

    // Rysowanie lokalnych osi w edytorze.
    void OnDrawGizmos()
    {
        float dlugosc = 1f;

        // X - czerwony.
        Gizmos.color = Color.red;
        Gizmos.DrawLine(
            transform.position,
            transform.position + transform.right * dlugosc
        );

        // Y - zielony.
        Gizmos.color = Color.green;
        Gizmos.DrawLine(
            transform.position,
            transform.position + transform.up * dlugosc
        );

        // Z - niebieski.
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(
            transform.position,
            transform.position + transform.forward * dlugosc
        );
    }
}


using UnityEngine;
using UnityEngine.SceneManagement;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class MenuGlowne : MonoBehaviour
{
    [Header("Scena gry")]
    [SerializeField] private string nazwaScenyGry = "ScenaGry";

    // Uruchomienie gry po nacisnieciu START.
    public void RozpocznijGre()
    {
        // Przywracamy normalny uplyw czasu.
        Time.timeScale = 1f;

        // Wczytujemy scene z gra.
        SceneManager.LoadScene(nazwaScenyGry);
    }

    // Zamkniecie gry po nacisnieciu WYJSCIE.
    public void WyjdzZGry()
    {
        Debug.Log("Zamykanie gry...");

#if UNITY_EDITOR
        // W edytorze Unity zatrzymujemy Play Mode.
        EditorApplication.isPlaying = false;
#else
        // W gotowej grze zamykamy aplikacje.
        Application.Quit();
#endif
    }
}

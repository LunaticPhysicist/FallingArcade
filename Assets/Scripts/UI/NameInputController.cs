using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class NameInputController : MonoBehaviour
{
    public TMP_InputField nameInput;

    public void OnPlayPressed()
    {
        string n = nameInput ? nameInput.text.Trim() : "";
        if (string.IsNullOrEmpty(n)) n = "Jugador";
        GameManager.I.SetPlayerName(n);
        SceneManager.LoadScene("Game");
    }
}

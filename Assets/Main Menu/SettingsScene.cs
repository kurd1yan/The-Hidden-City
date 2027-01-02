using UnityEngine;
using UnityEngine.SceneManagement;

public class SettingsScene : MonoBehaviour
{
    public void NextScene()
    {
        SceneManager.LoadScene("Settings");
    }
}
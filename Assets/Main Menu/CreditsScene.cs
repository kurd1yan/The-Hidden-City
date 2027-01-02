using UnityEngine;
using UnityEngine.SceneManagement;

public class CreditsScene : MonoBehaviour
{
    public void NextScene()
    {
        SceneManager.LoadScene("Credits");
    }
}
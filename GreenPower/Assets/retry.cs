using UnityEngine;
using UnityEngine.SceneManagement;

public class retry : MonoBehaviour
{
    public void RestartScene()
    {
        // Reloads the currently active scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}

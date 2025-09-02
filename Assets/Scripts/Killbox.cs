using UnityEngine;
using UnityEngine.SceneManagement; // Needed to reload the scene

public class Killbox : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Reload the current active scene
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);

            Debug.Log("Player fell into killbox! Restarting scene...");
        }
    }
}

using UnityEngine;
using UnityEngine.SceneManagement; // Required for scene management


public class LoseScript : MonoBehaviour
{
    // Name of the scene you want to load
    public string LoseScene; 
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Check if the object we collided with has the correct tag
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Collision detected with Player! Loading new scene: " + LoseScene);
            // Load the specified scene
            SceneManager.LoadScene(LoseScene);
        }
    }
}

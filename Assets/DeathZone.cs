using UnityEngine;

public class DeathZone : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ball"))
        {
            Debug.Log("O‘yin tugadi!");
            UnityEngine.SceneManagement.SceneManager.LoadScene(0); // Sahna qayta yuklanadi
             //SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}

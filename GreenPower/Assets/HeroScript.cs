using UnityEngine;

public class HeroScript : MonoBehaviour
{
    public float speed = 1f;
    public float speed2 = 1f;

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.x >= -8f && transform.position.x <= 8f)
        {
            float a = Input.GetAxis("Horizontal");
            Vector3 movement = new Vector3(a, 0f, 0f) * speed * Time.deltaTime;
            transform.position += movement;
        }
        else
        {
            float a = Input.GetAxis("Horizontal");
            Vector3 movement = new Vector3(a, 0f, 0f) * speed2 * Time.deltaTime;
            transform.position += movement;
        }

    }


    public GameObject gameOverUI; // Assign your Game Over UI panel here

    void OnCollisionEnter2D(Collision2D collision) // For 2D games
    {
        if (collision.gameObject.CompareTag("bad"))
        {
            // Trigger Game Over
            Time.timeScale = 0f; // Stop time (pause game)
            gameOverUI.SetActive(true); // Show the game over UI
            // Or, if you want to reload the scene:
            // SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}

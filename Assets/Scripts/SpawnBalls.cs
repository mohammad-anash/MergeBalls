using UnityEngine;
using UnityEngine.InputSystem;

public class SpawnBalls : MonoBehaviour
{
    [SerializeField]
    private GameObject[] balls;

    [SerializeField]
    private float maxTime = 1.5f;

    private float timer = 0f;
    private GameObject currentBall;

    private GameManagerScript GameManager;

    void Start()
    {

        GameManager = FindFirstObjectByType<GameManagerScript>();

        if (GameManager == null)
        {
            Debug.LogError("GameManagerScript not found in the scene!");
        }

        SpawnNextBall();
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (Mouse.current.leftButton.wasPressedThisFrame && GameManager != null && GameManager.isGameStart)
        {
            if (timer > maxTime && currentBall != null)
            {
                DropCurrentBall();
                SpawnNextBall();
                timer = 0f;
            }
        }
    }

    void SpawnNextBall()
    {
        int randomIndex = Random.Range(0, balls.Length);

        currentBall = Instantiate(balls[randomIndex], transform.position, Quaternion.identity);

        currentBall.transform.parent = transform;

        currentBall.GetComponent<Rigidbody2D>().simulated = false;
    }

    void DropCurrentBall()
    {
        currentBall.transform.parent = null;
        currentBall.GetComponent<Rigidbody2D>().simulated = true;
    }
}

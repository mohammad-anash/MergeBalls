using UnityEngine;
using UnityEngine.SceneManagement;

public class MakeBalls : MonoBehaviour
{
    [SerializeField]
    private GameObject GreenBall;

    [SerializeField]
    private GameObject LightBlue_Ball;

    [SerializeField]
    private GameObject YellowGreen_Ball;

    [SerializeField]
    private GameObject BlueBall;

    [SerializeField]
    private GameObject LightPurple_Ball;

    [SerializeField]
    private GameObject Purple_Ball;

    private int currentScore = 0;

    private GameManagerScript game_Manager;

    void Start()
    {
        game_Manager = GameObject.Find("GameManager").GetComponent<GameManagerScript>();
    }

    void Update()
    {
        if (transform.transform.position.y < -5)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    void OnCollisionEnter2D(Collision2D target)
    {
        string mytag = gameObject.tag;
        string othertag = target.gameObject.tag;

        if (gameObject.GetInstanceID() < target.gameObject.GetInstanceID())
        {
            if (mytag == "Green_Ball" && othertag == "Green_Ball")
            {
                Destroy(gameObject);
                Destroy(target.gameObject);
                Instantiate(LightBlue_Ball, transform.position, transform.rotation);
                game_Manager.AddScore(8);
            }
            else if (mytag == "YellowGreen_Ball" && othertag == "YellowGreen_Ball")
            {
                Destroy(gameObject);
                Destroy(target.gameObject);
                Instantiate(GreenBall, transform.position, transform.rotation);
                game_Manager.AddScore(4);
            }
            else if (mytag == "LightBlue_Ball" && othertag == "LightBlue_Ball")
            {
                Destroy(gameObject);
                Destroy(target.gameObject);
                Instantiate(BlueBall, transform.position, transform.rotation);
                game_Manager.AddScore(16);
            }
            else if (mytag == "Blue_Ball" && othertag == "Blue_Ball")
            {
                Destroy(gameObject);
                Destroy(target.gameObject);
                Instantiate(LightPurple_Ball, transform.position, transform.rotation);
                game_Manager.AddScore(32);
            }
            else if (mytag == "LightPurple_Ball" && othertag == "LightPurple_Ball")
            {
                Destroy(gameObject);
                Destroy(target.gameObject);
                Instantiate(Purple_Ball, transform.position, transform.rotation);
                game_Manager.AddScore(64);
            }
            else if (mytag == "Purple_Ball" && othertag == "Purple_Ball")
            {
                Destroy(gameObject);
                Destroy(target.gameObject);
                game_Manager.AddScore(128);
            }
        }
    }
}

using UnityEngine;
using UnityEngine.SceneManagement;

public class GoalManager : MonoBehaviour
{
    public GameObject ball;

    public int player1Score = 0;
    public int player2Score = 0;

    public float minimumTimeSinceTouch = 3f;

    private BallManager ballManager;
    private bool goalScored = false;

    private void Start()
    {
        ballManager = ball.GetComponent<BallManager>();
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.attachedRigidbody != ball.GetComponent<Rigidbody>())
            return;

        if (goalScored)
            return;

        int playerWithPossession = ballManager.lastPlayerTouched;

        if (playerWithPossession == 0)
            return;

        int scorer;

        if (ballManager.GetTimeSinceFirstTouch() >= minimumTimeSinceTouch)
        {
            scorer = playerWithPossession;
        }
        else
        {
            // Si no han pasado 3 segundos, es gol del contrario
            scorer = playerWithPossession == 1 ? 2 : 1;
        }

        if (scorer == 1)
        {
            player1Score++;
            Debug.Log("¡Gol del jugador 1! " + player1Score + " - " + player2Score);
        }
        else
        {
            player2Score++;
            Debug.Log("¡Gol del jugador 2! " + player1Score + " - " + player2Score);
        }

        goalScored = true;
        AudioManager.Instance.ReproducirCelebracionGol();

        if (player1Score >= 5 || player2Score >= 5)
        {
            Debug.Log("¡Partida terminada!");
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        else
        {
            ResetBall();
        }
    }


    private void ResetBall()
    {
        Rigidbody rb = ball.GetComponent<Rigidbody>();

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        ball.transform.position = new Vector3(0, 10, 0);

        ballManager.ResetPossession();

        goalScored = false;
    }
}

using UnityEngine;
using UnityEngine.InputSystem;

public class BallManager : MonoBehaviour
{

    [Header("reference")]
    [SerializeField] private Transform paddleTransform; // input Paddle yang diikuti bola sebelum launch
    [SerializeField] private Ball ballPrefab; //Prefab Ball yang akan di-spawn

    [Header("attach setting")]
    [SerializeField] private Vector2 offsetAbovePaddle = new Vector2(0f, 0.6f);
    [Header("Launch setting")]
    [SerializeField] private float launchSpeed = 10f;
    [SerializeField] private float randomXRange = 0.7f;

    public System.Action BallLost; //Event: BallManager memberi tahu GameManager bola jatuh

    private Ball currentBall;
    private bool waitingForLaunch = true; // bola sedang tidak menunggu launch

    private void Update()
    {
        if (waitingForLaunch == false)
        {
            // Debug.Log("on going seharusnya");
            return;
        }
        else
        {
            AttachBallToPaddle();
        }

        if (IsLaunchPressed())
        {
            LaunchBall();
        }
    }
    private void Start()
    {
        PrepareBall();
    }

    public void PrepareBall()
    {
        if (currentBall == null)
        {
            currentBall = Instantiate(ballPrefab); //spawn bola dari prefab
            currentBall.OnBallLost += HandleBallLost; //Subscribe event jatuh dari Ball
        }
        currentBall.SetLaunched(false); //pastikan bola berhenti
        waitingForLaunch = true;
        AttachBallToPaddle();
    }
    private void AttachBallToPaddle()
    {
        if (currentBall == null || paddleTransform == null)
        {
            // Debug.Log();
            return;
        }
        Vector3 p = paddleTransform.position; //ambil posisi paddle
        currentBall.transform.position = new Vector3( //set posisi bola
            p.x + offsetAbovePaddle.x,
            p.y + offsetAbovePaddle.y,
            0f
        );
    }
    private bool IsLaunchPressed()
    {
        bool mouseClick = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame; //klik kiri
        bool spaceKey = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame; //space
        return mouseClick || spaceKey;
    }

    private void LaunchBall()
    {
        if (currentBall == null)
        {
            // Debug.Log("tidak ada curr ball");
            PrepareBall();
            return;
        }
        waitingForLaunch = false;
        float randomX = Random.Range(-randomXRange, randomXRange); //random arah x
        Vector2 direction = new Vector2(randomX, 1f).normalized; //Arah selalu ke atas + sedikit variasi
        currentBall.Launch(direction, launchSpeed); //Set velocity awal bola

    }
    private void HandleBallLost()
    {
        BallLost?.Invoke(); //teruskan ke gamemanager
    }

}
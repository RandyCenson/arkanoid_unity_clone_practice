using UnityEngine;
using UnityEngine.InputSystem;


public class Paddle : MonoBehaviour
{
    private Camera mainCamera;
    private float fixedPaddleY;
    private float halfPaddleWidth;
    private float leftLimitWorld;
    private float rightLimitWorld;

    private void Start()
    {
        // tag "MainCamera"
        mainCamera = Camera.main;
        if (mainCamera == null)
        {
            Debug.Log("MainCamera tidak ditemukan");
            enabled = false;
        }
        // hitung lebar paddle
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        halfPaddleWidth = sr.bounds.extents.x;
        CalculateScreenBounds();


        fixedPaddleY = transform.position.y;
    }

    private void CalculateScreenBounds()
    {
        Vector3 leftScreen = new Vector3(
            0,
            0,
            -mainCamera.transform.position.z
        );
        Vector3 rightScreen = new Vector3(
            Screen.width,
            0,
            -mainCamera.transform.position.z
        );
        // konversi ke world space
        leftLimitWorld = mainCamera.ScreenToWorldPoint(leftScreen).x;
        rightLimitWorld = mainCamera.ScreenToWorldPoint(rightScreen).x;
    }

    private void Update()
    {
        PaddleMovement();
    }


    private void PaddleMovement()
    {
        if (Mouse.current == null)
        {
            Debug.Log(" mouse tidak ketemu ");
        }

        // ambil posisi mouse di screen
        Vector2 mouseScreen = Mouse.current.position.ReadValue();

        // ubah posisi mouse jadi 3D, Z diisi dengan - posisi camera
        Vector3 mouseScreen_v3 = new Vector3(
            mouseScreen.x,
            mouseScreen.y,
            -mainCamera.transform.position.z
            );
        // konversi posisi mouse dari screen space ke world space
        Vector3 mouseWorldPosition = mainCamera.ScreenToWorldPoint(mouseScreen_v3);

        // clamp
        float clampedX = Mathf.Clamp(
            mouseWorldPosition.x,
            leftLimitWorld + halfPaddleWidth,
            rightLimitWorld - halfPaddleWidth
        );

        // pindah paddle
        transform.position = new Vector3(
            clampedX,
            fixedPaddleY,
            0f
        );



    }

}

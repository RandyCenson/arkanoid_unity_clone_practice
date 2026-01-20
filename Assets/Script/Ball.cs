using System;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))] //memastika gameobject wajib ada ini
public class Ball : MonoBehaviour
{
    [Header("Speed settings")]
    [SerializeField] private float constantSpeed = 10f;
    public event Action OnBallLost; //Event: memberi tahu pihak lain ketika bola jatuh

    private Rigidbody2D rb; //Simpan komponen Rigidbody2D untuk mengatur velocity
    private bool isLaunched = false;

    private void Awake() //dipanggil saat object dibuat sebelum start
    {
        rb = GetComponent<Rigidbody2D>(); //ambil rigid dari game obj yg sama
        rb.gravityScale = 0f;
        rb.linearDamping = 0f; // hambatan linear 
        rb.angularDamping = 0f; //hambatan rotasi
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous; //kurangin resiko tembus collider
        rb.interpolation = RigidbodyInterpolation2D.Interpolate; //gerak lebih halus

    }

    private void FixedUpdate() //Update khusus physics (lebih stabil untuk Rigidbody)
    {
        if (isLaunched == false)
        {
            // Debug.Log("not launced");
            return;
        }
        Vector2 v = rb.linearVelocity; //ambil nilai vel curr
        if (v.sqrMagnitude < 0.0001f) //kalau hampir 0, asumsi bola mati
        {
            rb.linearVelocity = Vector2.up * constantSpeed;
            return;
        }
        rb.linearVelocity = v.normalized * constantSpeed; // paksa speed magnitude tetap sama

    }

    public void SetLaunched(bool value)
    {
        isLaunched = value;
        if (!value)
        {
            rb.linearVelocity = Vector2.zero; //stop bola
            rb.angularVelocity = 0f; //stop rotasi
        }
    }

    public void Launch(Vector2 direction, float launchSpeed)
    {
        isLaunched = true;
        rb.linearVelocity = direction.normalized * launchSpeed; //Set velocity awal
    }

    private void OnTriggerEnter2D(Collider2D collision) //Dipanggil saat masuk collider trigger
    {
        if (collision.CompareTag("DeadZone"))
        {
            OnBallLost?.Invoke(); //panggil event
        }
    }


}
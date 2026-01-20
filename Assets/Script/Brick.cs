using UnityEngine;
using System;

// hit destroy dan scoring
[RequireComponent(typeof(BoxCollider2D))]
public class Brick : MonoBehaviour
{
    [Header(" Brick Stats")]
    [SerializeField] private int hitPoints = 1;
    [SerializeField] private int scoreValue = 10;

    public event Action<Brick> OnBrickDestroyed; //Event untuk BrickGridManager
    public int ScoreValue => scoreValue; //baca score tanpa bisa diubah dari luar

    public void Init(int hp, int score)
    {
        hitPoints = hp;
        scoreValue = score;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag("Ball")) return; //kalau tidak ditabrak ball

        hitPoints--;

        if (hitPoints <= 0)
        {
            OnBrickDestroyed?.Invoke(this); // kasih tau manager brick bahwa brick hancur
            Destroy(gameObject);
        }
    }


}

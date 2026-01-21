using UnityEngine;
using System;
using Unity.VisualScripting;

// hit destroy dan scoring
[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class Brick : MonoBehaviour
{
    [Header(" Brick Stats")]
    [SerializeField] private int hitPoints = 1;
    [SerializeField] private int scoreValue = 10;

    [Header("damage color")]
    [SerializeField] private Color[] damageColor;

    public event Action<Brick> OnBrickDestroyed; //Event untuk BrickGridManager
    public int ScoreValue => scoreValue; //baca score tanpa bisa diubah dari luar
    private SpriteRenderer sr;

    public void Init(int hp, int score)
    {
        hitPoints = hp;
        scoreValue = score;
    }
    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();

    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag("Ball")) return; //kalau tidak ditabrak ball

        hitPoints--;
        UpdateColor();

        if (hitPoints <= 0)
        {
            OnBrickDestroyed?.Invoke(this); // kasih tau manager brick bahwa brick hancur
            Destroy(gameObject);
        }
    }
    private void UpdateColor()
    {
        if (damageColor == null) return;
        if (damageColor.Length == 0) return;
        int index = Mathf.Clamp(damageColor.Length - hitPoints, 0, damageColor.Length - 1);
        sr.color = damageColor[index];
        Debug.Log($"{name} index={index}, color={damageColor[index]}");
    }

}

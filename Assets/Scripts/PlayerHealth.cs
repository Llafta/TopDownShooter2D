using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHp = 3;
    [SerializeField] private float invincibleDuration = 1f;

    public int CurrentHp { get; private set; }
    private float nextDamageTime;

    private void Awake()
    {
        CurrentHp = maxHp;
    }

    private void Start()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.UpdateHpUI(CurrentHp);
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Enemy")) return;
        if (Time.time < nextDamageTime) return;

        TakeDamage(1);
        nextDamageTime = Time.time + invincibleDuration;
    }

    public void TakeDamage(int amount)
    {
        CurrentHp -= amount;
        if (CurrentHp < 0) CurrentHp = 0;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.UpdateHpUI(CurrentHp);
            if (CurrentHp > 0) GameManager.Instance.PlayPlayerHitSfx();
        }

        Debug.Log("Player HP: " + CurrentHp);

        if (CurrentHp <= 0 && GameManager.Instance != null)
        {
            GameManager.Instance.GameOver();
        }
    }
}
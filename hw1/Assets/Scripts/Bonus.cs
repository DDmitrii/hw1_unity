using UnityEngine;

public class Bonus : MonoBehaviour
{
    public enum BonusType { Heal, Invincibility }

    [SerializeField] private BonusType type = BonusType.Heal;
    [SerializeField] private int healAmount = 1;
    [SerializeField] private float invincibleTime = 3f;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        var player = other.GetComponent<PlayerController>();
        if (player == null) return;

        switch (type)
        {
            case BonusType.Heal:
                player.Heal(healAmount);
                break;
            case BonusType.Invincibility:
                player.MakeInvincible(invincibleTime);
                break;
        }

        Destroy(gameObject);
    }
}

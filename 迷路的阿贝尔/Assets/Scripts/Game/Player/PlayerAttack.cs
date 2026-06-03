using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    private IDamageable targetOfAttack;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        collision.TryGetComponent(out targetOfAttack);
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        targetOfAttack = null;
    }
    public void TriggerAttack(float damage)
    {
        targetOfAttack?.Damage(damage);
    }
}
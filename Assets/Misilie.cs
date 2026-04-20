using UnityEngine;

public class Missile : MonoBehaviour
{
    public int damage = 20;

    void OnTriggerEnter2D(Collider2D other)
    {
        // Verifica el TAG del enemigo, no del misil
        if (other.CompareTag("Enemy"))
        {
            EnemyMovement enemy = other.GetComponent<EnemyMovement>();

            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }
        }
    }
}
using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{
    public Image healthBarFill;                 // Asignar en Inspector
    public EnemyMovement enemyMovement;         // Preferible asignar en Inspector

    private float maxHealth;

    void Start()
    {
        // Si no asignaste por Inspector, intenta buscar por tag
        if (enemyMovement == null)
        {
            GameObject e = GameObject.FindWithTag("Enemy");
            if (e != null)
                enemyMovement = e.GetComponent<EnemyMovement>();
        }

        if (enemyMovement == null)
        {
            Debug.LogError("EnemyMovement no encontrado. Asigna enemyMovement en el Inspector o añade tag 'Enemy'.");
            enabled = false; // desactiva este script para evitar más errores
            return;
        }

        if (healthBarFill == null)
        {
            Debug.LogError("healthBarFill no asignado en el Inspector.");
            enabled = false;
            return;
        }

        maxHealth = enemyMovement.vidamaxima;
    }

    void Update()
    {
        if (enemyMovement == null || healthBarFill == null) return;

        // Convertir a float para evitar división entera
        healthBarFill.fillAmount = (float)enemyMovement.vidamaxima / (float)maxHealth;
    }
}

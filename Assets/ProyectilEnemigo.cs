using UnityEngine;

public class ProyectilEnemigo : MonoBehaviour
{
    public float speed = 10f; // 🔥 ahora sí funciona

    void Update()
    {
        transform.position += Vector3.down * speed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Boundery"))
        {
            Destroy(gameObject);
        }
    }
}
using UnityEngine;
using UnityEngine.Video;

public class EnemyMovement : MonoBehaviour
{
    public float speed = 3f;
    public int vidamaxima = 100;
    private float leftLimit;
    private float rightLimit;


    void Start()
    {
        // Obtener límites de la cámara
        Camera cam = Camera.main;

        float screenHalfWidth = cam.orthographicSize * cam.aspect;

        leftLimit = cam.transform.position.x - screenHalfWidth;
        rightLimit = cam.transform.position.x + screenHalfWidth;
    }

    void Update()
    {
        // Movimiento horizontal
        transform.Translate(Vector2.right * speed * Time.deltaTime);

        // Detectar límites y cambiar dirección
        if (transform.position.x > rightLimit)
        {
            speed *= -1;
            transform.position = new Vector2(rightLimit, transform.position.y);
        }
        else if (transform.position.x < leftLimit)
        {
            speed *= -1;
            transform.position = new Vector2(leftLimit, transform.position.y);
        }
    }

    public void TakeDamage(int damage)
    {
        vidamaxima -= damage;
        if (vidamaxima < 0)
        {
            Destroy(gameObject);
        }
    }
}
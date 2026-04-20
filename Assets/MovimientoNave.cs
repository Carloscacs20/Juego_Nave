using UnityEngine;

public class MovimientoNave : MonoBehaviour
{
    public float velocidad = 5f;
    private Rigidbody2D rb;
    private float movimiento;

    private float limite;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        float altura = Camera.main.orthographicSize;
        float ancho = altura * Camera.main.aspect;

        limite = ancho - 0.5f;

        Debug.Log("Derecha: " + limite);
        Debug.Log("Izquierda: " + -limite);
    }

    void Update()
    {
        movimiento = Input.GetAxis("Horizontal");
    }

    void FixedUpdate()
    {
        // Movimiento con física
        rb.linearVelocity = new Vector2(movimiento * velocidad, rb.linearVelocity.y);

        // Limitar posición
        float posX = Mathf.Clamp(rb.position.x, -limite, limite);

        rb.position = new Vector2(posX, rb.position.y);
    }
}
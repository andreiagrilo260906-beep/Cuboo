using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float velocidadeFrente = 5f;
    public float velocidadeLateral = 6f;
    public float limiteLateral = 4.5f;

    private Rigidbody rb;
    private Vector3 posicaoInicial;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        posicaoInicial = transform.position;
    }

    void FixedUpdate()
    {
        float horizontal = 0f;

        if (Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed)
            horizontal = -1f;
        if (Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed)
            horizontal = 1f;

        rb.linearVelocity = new Vector3(
            horizontal * velocidadeLateral,
            rb.linearVelocity.y,
            velocidadeFrente
        );

        Vector3 pos = rb.position;
        pos.x = Mathf.Clamp(pos.x, -limiteLateral, limiteLateral);
        rb.position = pos;
    }

    void OnCollisionEnter(Collision collision)
    {
        VerificarBarreira(collision);
    }

    void OnCollisionStay(Collision collision)
    {
        VerificarBarreira(collision);
    }

    void VerificarBarreira(Collision collision)
    {
        string nome = collision.collider.name;

        if (nome.StartsWith("Barreira") || collision.collider.CompareTag("Barreira"))
        {
            VoltarAoInicio();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Moeda"))
        {
            Destroy(other.gameObject);
        }
    }

    void VoltarAoInicio()
    {
        rb.linearVelocity = Vector3.zero;
        rb.position = posicaoInicial;
        transform.position = posicaoInicial;
    }
}
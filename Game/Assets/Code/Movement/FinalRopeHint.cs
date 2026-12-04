using UnityEngine;
using UnityEngine.InputSystem;

public class FinalRopeHint : MonoBehaviour
{
    public float tiempoEsperaInicial = 1.5f;
    public float tiempoEspera = 0.5f;
    public float distanciaBajada = 0.4f;
    public float velocidad = 1.5f;
    public Color colorPista = new Color(0.5f, 0f, 1f); // Morado
    public Renderer rend;

    Color colorOriginal;
    Rigidbody playerRb;

    bool attached = false;
    bool bajando = false;
    bool subiendo = false;
    bool firstTime = true;

    float timer = 0f;
    float yInicial;

    void Start()
    {
        if (rend == null)
        {
            rend = GetComponentInChildren<Renderer>();
        }
        colorOriginal = rend.material.color;
    }

    void OnTriggerStay(Collider obj)
    {
        if (attached)
            return;
        if (!obj.CompareTag("Player")) 
            return;

        playerRb = obj.attachedRigidbody;
        attached = true;
    }

    void Update()
    {
        if (!attached) 
            return;

        // Resetear tiempo si tira de la cuerda
        if (Mouse.current.leftButton.isPressed)
        {
            timer = 0f;
            bajando = false;
            subiendo = false;
            rend.material.color = colorPista;
            return;
        }

        // Empieza cronometro
        if (!bajando && !subiendo)
        {
            rend.material.color = colorOriginal;
            timer += Time.deltaTime;

            if (firstTime && timer >= tiempoEsperaInicial)
            {
                timer = 0f;
                yInicial = transform.position.y;
                bajando = true;
                firstTime = false;
            }

            if (!firstTime && timer >= tiempoEspera) {
                timer = 0f;
                yInicial = transform.position.y;
                bajando = true;
            }
        }
        else if (bajando)
        {
            rend.material.color = colorPista;

            float objetivo = yInicial - distanciaBajada;
            float newY = Mathf.MoveTowards(transform.position.y, objetivo, velocidad * Time.deltaTime);
            float move = transform.position.y - newY;

            transform.position += Vector3.down * move;
            playerRb.position += Vector3.down * move;

            if (transform.position.y <= objetivo)
            {
                bajando = false;
                subiendo = true;
            }
        }
        else if (subiendo)
        {
            float newY = Mathf.MoveTowards(transform.position.y, yInicial, velocidad * Time.deltaTime);
            float move = newY - transform.position.y;

            transform.position += Vector3.up * move;
            playerRb.position += Vector3.up * move;

            if (transform.position.y >= yInicial)
            {
                subiendo = false;
                rend.material.color = colorOriginal;
            }
        }
    }
}

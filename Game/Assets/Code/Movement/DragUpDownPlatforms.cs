using UnityEngine;
using UnityEngine.InputSystem;

public class DragUpDownPlatforms : MonoBehaviour
{
    public float inputBuffer = 0.1f;        // tiempo hasta que se para de arrastrar
    public float maxSpeed = 3f;             // unidades/segundo (ahora sí es velocidad real)
    public float recorridoNegativo = 0f;    // cuánto puede bajar
    public float recorridoPositivo = 2.1f;  // cuánto puede subir

    System.Collections.Generic.Dictionary<Rigidbody, float> posInicialY =
        new System.Collections.Generic.Dictionary<Rigidbody, float>();

    float time;
    Camera cam;
    bool active = false;
    bool botonPulsado;
    Rigidbody rb;
    float dragDepth;
    float minY, maxY;
    float offsetY;      // diferencia entre el punto agarrado y el centro de la plataforma

    void Start()
    {
        cam = Camera.main;
        if (cam == null)
            Debug.LogError("DragUpDownPlatforms no ha encontrado cámara");
    }

    void Update()
    {
        botonPulsado = Mouse.current.leftButton.isPressed;

        if (!active)
            rb = GetObject();

        if (rb != null && botonPulsado)
        {
            if (!active)
            {
                active = true;
                dragDepth = cam.WorldToScreenPoint(rb.position).z;

                if (!posInicialY.ContainsKey(rb))
                    posInicialY[rb] = rb.position.y;

                minY = posInicialY[rb] - recorridoNegativo;
                maxY = posInicialY[rb] + recorridoPositivo;

                // Evita el salto brusco al agarrar por un punto distinto del centro
                offsetY = rb.position.y - MouseWorldY();
            }
            time = inputBuffer;
        }
        else if (time >= 0 && active)
        {
            time -= Time.deltaTime;
        }
        else if (active)
        {
            active = false;
            rb = null;
        }
    }

    void FixedUpdate()
    {
        if (active && rb != null && botonPulsado)
            MoveToMouse();
    }

    float MouseWorldY()
    {
        Vector3 mouse = Mouse.current.position.ReadValue();
        mouse.z = dragDepth;
        return cam.ScreenToWorldPoint(mouse).y;
    }

    void MoveToMouse()
    {
        float objetivoY = Mathf.Clamp(MouseWorldY() + offsetY, minY, maxY);

        // Avanza hacia el objetivo a velocidad limitada
        float nuevaY = Mathf.MoveTowards(rb.position.y, objetivoY, maxSpeed * Time.fixedDeltaTime);

        rb.MovePosition(new Vector3(rb.position.x, nuevaY, rb.position.z));
    }

    Rigidbody GetObject()
    {

        Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            Rigidbody body = hit.collider.GetComponent<Rigidbody>();
            if (body != null && hit.collider.CompareTag("UpDown"))
                return body;
        }
        return null;
    }
}

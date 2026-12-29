using UnityEngine;

public class sixseven : MonoBehaviour
{
    public Transform numero6;
    public Transform numero7;

    [Header("Ajustes del movimiento")]
    public float velocidad = 4f;
    public float altura = 0.25f;
    public float giroHilo = 8f; //  como si colgaran de una cuerda

    private Vector3 posInicial6, posInicial7;
    private Quaternion rotInicial6, rotInicial7;

    void Start()
    {
        if (numero6 != null)
        {
            posInicial6 = numero6.localPosition;
            rotInicial6 = numero6.localRotation;
        }
        if (numero7 != null)
        {
            posInicial7 = numero7.localPosition;
            rotInicial7 = numero7.localRotation;
        }
    }

    void Update()
    {
        float onda = Mathf.Sin(Time.time * velocidad);

        if (numero6 != null)
        {
            numero6.localPosition = posInicial6 + Vector3.up * (onda * altura);
            numero6.localRotation = rotInicial6 * Quaternion.Euler(0f, onda * giroHilo, 0f);
        }

        if (numero7 != null)
        {
            // Si el 6 baja el 7 sube
            numero7.localPosition = posInicial7 + Vector3.up * (-onda * altura);
            numero7.localRotation = rotInicial7 * Quaternion.Euler(0f, -onda * giroHilo, 0f);
        }
    }
}

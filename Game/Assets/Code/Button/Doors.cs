using UnityEngine;

public class Doors : MonoBehaviour
{
    [SerializeField] private PushDownButton boton;

    [SerializeField] private Transform bisagra;              // objeto vacío colocado en el borde
    [SerializeField] private Vector3 ejeGiro = Vector3.up;   // eje del mundo
    [SerializeField] private float angulo = 90f;
    [SerializeField] private float duracion = 1f;

    private float anguloActual = 0f;   // grados girados desde cerrada (0 a angulo)

    void Update()
    {
        float objetivo = boton.Activado ? angulo : 0f;
        float velocidad = Mathf.Abs(angulo) / duracion;

        float nuevo = Mathf.MoveTowards(anguloActual, objetivo, velocidad * Time.deltaTime);
        float delta = nuevo - anguloActual;

        if (delta != 0f)
            transform.RotateAround(bisagra.position, ejeGiro, delta);

        anguloActual = nuevo;
    }
}

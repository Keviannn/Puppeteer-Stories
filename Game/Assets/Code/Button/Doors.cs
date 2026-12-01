using UnityEngine;

public class Doors : MonoBehaviour
{
    [SerializeField] private PushDownButton boton1;
    [SerializeField] private PushDownButton boton2;

    [SerializeField] private Transform bisagra;              // objeto vacío colocado en el borde
    [SerializeField] private Vector3 ejeGiro = Vector3.up;   // eje del mundo
    [SerializeField] private float angulo = 90f;
    [SerializeField] private float duracion = 1f;

    private float anguloActual = 0f;   // grados girados desde cerrada (0 a angulo)

    void Update()
    {
        float objetivo = 0f;
        if (boton2 == null){
            if(boton1.Activado){
                objetivo = angulo;
            }
            else{
                objetivo = 0f;
            }
        }
        else{
            if(boton1.Activado || boton2.Activado){
                objetivo = angulo;
            }
            else{
                objetivo = 0f;
            }
        }
        
        
        float velocidad = Mathf.Abs(angulo) / duracion;

        float nuevo = Mathf.MoveTowards(anguloActual, objetivo, velocidad * Time.deltaTime);
        float delta = nuevo - anguloActual;

        if (delta != 0f)
            transform.RotateAround(bisagra.position, ejeGiro, delta);

        anguloActual = nuevo;
    }
}

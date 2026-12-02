using UnityEngine;

public class PushDownButton : MonoBehaviour
{
    [SerializeField] private string tagActivador = "";   

    [SerializeField] private Transform visual;           

    private int objetosEncima = 0;
    private Vector3 posArriba;
    private Vector3 posAbajo;

    public bool Activado => objetosEncima > 0;


    void Start()
    {
        if (visual == null) visual = transform;   
        posArriba = visual.localPosition;
        posAbajo = posArriba + Vector3.down * 0.3f;
    }

    void Update()
    {
        Vector3 objetivo = Activado ? posAbajo : posArriba;
        float velocidad = 0.3f / 1f;

        visual.localPosition = Vector3.MoveTowards(
            visual.localPosition, objetivo, velocidad * Time.deltaTime);
    }

    private bool EsValido(Collider other)
    {
        if (other.isTrigger) return false;
        if (tagActivador != "" && !other.CompareTag(tagActivador)) return false;
        return true;
    }

    void OnTriggerEnter(Collider other) { 
        if (EsValido(other)){
            objetosEncima++; 
         }
    }
    void OnTriggerExit(Collider other)  { 
        if (EsValido(other)){
         objetosEncima = Mathf.Max(0, objetosEncima - 1); 
        }
    }
}

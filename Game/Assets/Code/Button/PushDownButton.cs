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

    private bool EsValido(Collision col)
    {
        if (tagActivador != "" && !col.collider.CompareTag(tagActivador)) return false;

        // Solo cuenta si el objeto está ENCIMA (la normal del contacto apunta hacia arriba)
        foreach (ContactPoint contacto in col.contacts)
        {
            if (contacto.normal.y < -0.5f) return true;   // normal desde el punto de vista del botón
        }
        return false;
    }

    void OnCollisionEnter(Collision other)
    {
        if (EsValido(other)) objetosEncima++;
    }

    void OnCollisionExit(Collision col)
    {
        if (tagActivador != "" && !col.collider.CompareTag(tagActivador)) return;
        objetosEncima = Mathf.Max(0, objetosEncima - 1);
    }
}

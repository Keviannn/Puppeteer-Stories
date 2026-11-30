using UnityEngine;

public class Fusion : MonoBehaviour
{
    [Header("Rope Settings")]
    public bool esCuerda = false;
    public float radioDeteccion = 1.5f;
    public KeyCode teclaAgarrar = KeyCode.F;

    private FixedJoint jointVertical;
    private HingeJoint jointCuerda;
    private Rigidbody rb;
    private Collider col;
    private bool siendoArrastrado = false;

    private static Fusion cuerdaActual;
    private static int ultimoFrameCuerda = -1;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();
    }

    void Update()
    {
        if (esCuerda)
        {
            ManejarCuerda();
        }
        
        if (Input.GetMouseButtonDown(0) && Camera.main != null)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.rigidbody == rb)
                {
                    siendoArrastrado = true;
                }
            }
        }

        //It only creates the joint if the object is selected with the mouse.
        if (!Input.GetMouseButton(0))
        {
            siendoArrastrado = false;
            if (jointVertical != null)
            {
                Destroy(jointVertical);
                jointVertical = null;
            }
        }

        //If the player moves, the joint disappears
        if (jointVertical != null && jointVertical.connectedBody != null)
        {
            if (jointVertical.connectedBody.CompareTag("Player"))
            {
                if (Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.D) || 
                    Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.RightArrow))
                {
                    Destroy(jointVertical);
                    jointVertical = null;
                }
            }
        }
    }

    // Handles grab and release input for the rope
    void ManejarCuerda()
    {
        
        if (ultimoFrameCuerda == Time.frameCount) return;

        // Toggle grab/release when pressing the assigned key (F)
        if (Input.GetKeyDown(teclaAgarrar))
        {
            if (cuerdaActual == this)
            {
                SoltarCuerda();
            }
            else if (cuerdaActual == null)
            {
                IntentarAgarrarJugador();
            }
        }

        
        if (cuerdaActual == this && Input.GetKeyDown(KeyCode.Space))
        {
            SoltarCuerda();
        }
    }
    // Checks if the player is within range and attaches them to the closest point on the rope
   void IntentarAgarrarJugador()
    {
       GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) 
        return;

        Rigidbody playerRb = player.GetComponent<Rigidbody>();
        if (playerRb == null) 
        return;

        // Find the closest point on the rope collider to allow grabbing anywhere along its length
        Vector3 puntoAgarre = transform.position;
        if (col != null)
        {
            puntoAgarre = col.ClosestPoint(player.transform.position);
        }

        float distancia = Vector3.Distance(puntoAgarre, player.transform.position);

        if (distancia <= radioDeteccion)
        {
            // Create a HingeJoint
            jointCuerda = gameObject.AddComponent<HingeJoint>();
            jointCuerda.anchor = transform.InverseTransformPoint(puntoAgarre);
            jointCuerda.axis = Vector3.forward;
            jointCuerda.connectedBody = playerRb;

            cuerdaActual = this;
            ultimoFrameCuerda = Time.frameCount;
        }
    }

    // Destroys the HingeJoint and clears the active rope reference
    void SoltarCuerda()
    {
        if (jointCuerda != null)
        {
            Destroy(jointCuerda);
            jointCuerda = null;
        }

        if (cuerdaActual == this)
        {
            cuerdaActual = null;
            ultimoFrameCuerda = Time.frameCount;
        }
    }

    void OnDestroy()
    {
        if (cuerdaActual == this)
        {
            cuerdaActual = null;
        }
    }


    //the joint is created
    void OnCollisionStay(Collision collision)
    {
        
        if (!siendoArrastrado || jointVertical != null || collision.rigidbody == null) 
        return;

        
        if (collision.transform.position.y > transform.position.y + 0.4f)
        {
            
            if (collision.gameObject.CompareTag("Player"))
            {
                if (Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.D) || 
                    Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.RightArrow))
                {
                    return;
                }
            }

            
            jointVertical = gameObject.AddComponent<FixedJoint>();
            jointVertical.connectedBody = collision.rigidbody;
        }
    }
}

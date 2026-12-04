using UnityEngine;
using UnityEngine.InputSystem;

public class FallDownWhenClick : MonoBehaviour
{
    private Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Mouse.current.leftButton.isPressed && Camera.main != null)
        {
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.rigidbody == rb)
                {
                    rb.useGravity = true;
                }
            }
        }
    }
}

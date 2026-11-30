using UnityEngine;
using UnityEngine.InputSystem;

public class FinalRope : MonoBehaviour
{
    public float pullDist = 3f; //Distancia que tiene que moverse para finalizar el nivel
    public float slideSpeed = 3f;

    Camera cam;
    Rigidbody playerRb;
    Player2_5D playerScript;
    bool attached = false;
    float lowestY; //El punto y donde finaliza el nivel

    void Start()
    {
        cam = Camera.main;
        lowestY = transform.position.y - pullDist;
    }

    void OnTriggerStay(Collider obj)
    {
        if (attached) return;
        if (!obj.CompareTag("Player")) return;

        playerRb = obj.attachedRigidbody;
        playerScript = playerRb.GetComponent<Player2_5D>();

        playerScript.enabled = false;
        playerRb.isKinematic = true;

        Vector3 pos = playerRb.position;
        pos.x = transform.position.x;
        playerRb.position = pos;

        attached = true;
    }

    void Update()
    {
        if (!attached) return;

        if (!Mouse.current.leftButton.isPressed) return;

        Vector2 mouse = Mouse.current.position.ReadValue();
        float depth = cam.WorldToScreenPoint(playerRb.position).z;
        float mouseY = cam.ScreenToWorldPoint(new Vector3(mouse.x, mouse.y, depth)).y;

        Vector3 pos = playerRb.position;
        if (mouseY >= pos.y) return;

        float newY = Mathf.MoveTowards(pos.y, mouseY, slideSpeed * Time.deltaTime);
        float move = pos.y - newY;

        pos.y -= move;
        playerRb.position = pos;
        transform.position += Vector3.down * move;

        if (transform.position.y <= lowestY + 0.001f)
        {
            FinishLevel();
        }
    }

    void FinishLevel()
    {
        attached = false;
        Debug.Log("Nivel terminado");

    }
}
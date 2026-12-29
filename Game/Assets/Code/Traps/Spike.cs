using UnityEngine;

public class Spike : MonoBehaviour
{
    private void OnTriggerEnter(Collider player)
    {
        if (player.CompareTag("Player"))
        {
            Death death = player.GetComponent<Death>();
            death.Die(player);
        }
    }
}
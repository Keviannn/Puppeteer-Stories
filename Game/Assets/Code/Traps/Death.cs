using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Runtime.CompilerServices;
public class Death : MonoBehaviour
{

    Rigidbody playerRb;
    Player2_5D playerScript;

    public float respawnDelay = 0.5f;

    private bool isDead = false;

    public void Die(Collider player)
    {
        if (isDead){return;}

        isDead = true;

        playerRb = player.attachedRigidbody;
        playerScript = playerRb.GetComponent<Player2_5D>();

        playerScript.enabled = false;
        playerRb.isKinematic = true;

        StartCoroutine(SceneChange());
    }

    private IEnumerator SceneChange(){
    yield return new WaitForSeconds(respawnDelay);
    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
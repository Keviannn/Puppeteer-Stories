using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    public float timer = 0f;
    public Text textoTimer;

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        textoTimer.text = "" + timer.ToString("f2");
    }
}

using UnityEngine;
using UnityEngine.InputSystem; 
using UnityEngine.SceneManagement;

public class PausarJuego : MonoBehaviour
{   
    public GameObject menuPausa;
    public bool juegoPausado = false;

    // Update is called once per frame
    void Update()
    {
        if(Keyboard.current.pKey.wasPressedThisFrame){
            ReanudarYPausar();
        }
    }
    public void ReanudarYPausar(){
        if(juegoPausado){
            menuPausa.SetActive(false);
            Time.timeScale = 1;
            juegoPausado = false;
        }
        else{
            menuPausa.SetActive(true);
            Time.timeScale = 0;
            juegoPausado = true;
        }
    }

    public void Cerrar(){
        Application.Quit();

        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

    public void RestartLevel()
    {
        Scene currentScene = SceneManager.GetActiveScene();

        // Scenes outside Build Settings cannot be reloaded with SceneManager
        if (currentScene.buildIndex < 0)
        {
            Debug.LogWarning("Cannot restart '" + currentScene.name + "' because it is not in Build Settings.");
            return;
        }

        // Make sure a paused game cannot keep the new scene paused
        Time.timeScale = 1f;
        SceneManager.LoadScene(currentScene.buildIndex);
    }
}

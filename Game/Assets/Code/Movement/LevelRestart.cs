using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class LevelRestart : MonoBehaviour
{
    [Header("Restart")]
    [SerializeField, Min(0.1f)] private float holdDuration = 1f;
    [SerializeField] private bool showProgressBar = true;

    // Static so it survives the scene reload and prevents chained restarts.
    private static bool waitingForRelease;

    private const float BarWidth = 280f;
    private const float BarHeight = 16f;
    private const float BarBottomMargin = 56f;

    private float holdTimer;

    public bool reset = false; //No hace nada, solo sirve para los UnityTest
    private GUIStyle progressLabelStyle;

    // Reset static state when entering Play Mode with domain reload disabled
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        waitingForRelease = false;
    }

    // Handle restart input
    private void Update()
    {
        if (Keyboard.current == null)
            return;

        // Wait for the player to release R before listening for another restart
        if (waitingForRelease)
        {
            if (!Keyboard.current.rKey.isPressed)
                waitingForRelease = false;

            return;
        }

        // Hold R to fill the restart timer
        if (Keyboard.current.rKey.isPressed)
        {
            holdTimer += Time.unscaledDeltaTime;

            if (holdTimer >= holdDuration)
            {
                holdTimer = 0f;
                waitingForRelease = true;
                reset = false;
                RestartLevel();
            }
        }
        else
        {
            holdTimer = 0f;
        }
    }

    // Reload the current level
    private void RestartLevel()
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
        reset = true;
    }

    // Draw a small progress bar while R is held
    private void OnGUI()
    {
        if (!showProgressBar || holdTimer <= 0f)
            return;

        // Create the label style once, after GUI.skin is available
        if (progressLabelStyle == null)
        {
            progressLabelStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 14,
                fontStyle = FontStyle.Bold
            };

            progressLabelStyle.normal.textColor = Color.white;
        }

        float progress = Mathf.Clamp01(holdTimer / holdDuration);
        float x = (Screen.width - BarWidth) * 0.5f;
        float y = Screen.height - BarBottomMargin;

        // Background
        GUI.color = new Color(0f, 0f, 0f, 0.65f);
        GUI.DrawTexture(new Rect(x, y, BarWidth, BarHeight), Texture2D.whiteTexture);

        // Fill
        GUI.color = new Color(0.72f, 0.5f, 1f, 0.95f);
        GUI.DrawTexture(new Rect(x + 2f, y + 2f, (BarWidth - 4f) * progress, BarHeight - 4f), Texture2D.whiteTexture);

        // Label
        GUI.color = Color.white;
        GUI.Label(new Rect(x, y - 24f, BarWidth, 22f), "Reiniciando nivel...", progressLabelStyle);
    }
}

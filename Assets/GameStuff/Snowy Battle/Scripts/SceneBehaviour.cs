using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement; // This is necessary in certain cases. // Not this one though for some reason.

public class SceneBehaviour : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        SceneLoader();
    }

    private void SceneLoader()
            {
        // Loads the main menu
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("UI_menu");
        }
    }
}

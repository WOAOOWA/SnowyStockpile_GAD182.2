using UnityEngine;
using UnityEngine.InputSystem;

public class SceneBehaviour : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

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

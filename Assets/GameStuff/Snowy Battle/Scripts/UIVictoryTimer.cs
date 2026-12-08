using UnityEngine;
using TMPro;

public class UIVictoryTimer : MonoBehaviour
{
    [SerializeField] float timer = 60f;
    [SerializeField] private TextMeshProUGUI victoryTimerUI;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timer -= Time.deltaTime;

        UpdateTimer();

        if (timer <= 0f)
        {
              Debug.Log("Victory!");
              Time.timeScale = 0f; // Freezes. // Why it doesnt freeze the cannon :sob:
            
        }
        
    }

    private void UpdateTimer()
    {
        victoryTimerUI.text = timer.ToString("F1") + " Seconds left";
    }
}

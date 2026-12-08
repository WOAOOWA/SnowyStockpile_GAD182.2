using TMPro;
using UnityEngine;

public class UIBehaviour : MonoBehaviour
{
    [SerializeField] private AimNShoot aimNShoot;

    [SerializeField] private TextMeshProUGUI LoadingUI;

    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        LoadingUI.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (aimNShoot.timer <= 0)
        {
            LoadingUI.enabled = false;
        }
        else
        {
            LoadingUI.enabled = true;
        }
    }
}

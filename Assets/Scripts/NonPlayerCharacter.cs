using JetBrains.Annotations;
using UnityEngine;

public class NonPlayerCharacter : MonoBehaviour
{
    public float displayTime = 4f;
    GameObject dialogBox;
    float timerDisplay;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dialogBox = transform.GetChild(0).gameObject;
        dialogBox.SetActive(false);
        timerDisplay = -1f;

    }

    // Update is called once per frame
    void Update()
    {
        if (timerDisplay >= 0)
        {
            timerDisplay -= Time.deltaTime;
            if (timerDisplay < 0)
            {
                dialogBox.SetActive(false);
            }
        }

    }
    public void DisplayDialog()
        {
            timerDisplay = displayTime;
            dialogBox.SetActive(true);
        }
}

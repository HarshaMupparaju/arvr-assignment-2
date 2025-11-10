using UnityEngine;
using TMPro;

public class FrameRate: MonoBehaviour
{
    private TextMeshProUGUI textMeshPro;
    private int frameCount = 0;
    private float elapsedTime = 0f; 

    private void Awake()
    {
        textMeshPro = GetComponent<TextMeshProUGUI>();
    }

    private void Update()
    {
        frameCount++;
        elapsedTime += Time.unscaledDeltaTime;

        float currentFps = 1.0f/Time.unscaledDeltaTime;
        float averageFps = frameCount/elapsedTime;

        textMeshPro.text = "FPS= " + (int)currentFps + ", " + "Avg FPS= " + (int)averageFps; 
    }
}

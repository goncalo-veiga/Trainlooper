using TMPro;
using UnityEngine;

public class UI_LapProgress : MonoBehaviour
{
    [SerializeField] Train train;
    [SerializeField] TextMeshProUGUI lapText;
    [SerializeField] UnityEngine.UI.Slider slider;   // optional nice bar

    void Update()
    {
        if (!train) return;

        int lap = train.CompletedLaps;
        float progress = train.LapProgress01;

        lapText.text = $"Lap {lap}";
        if (slider) slider.value = progress;
    }
}
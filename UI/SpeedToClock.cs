using UnityEngine;

[RequireComponent(typeof(ClockSlider))]
public class SpeedToClock : MonoBehaviour
{
    ClockSlider slider;
    Train train;

    void Awake()
    {
        slider = GetComponent<ClockSlider>();
        train = FindObjectOfType<Train>();
    }

    void Update()
    {
        if (train != null)
            slider.Value = Mathf.Clamp01(train.speedKmh / 230f); // 0‥100 km/h → 0‥1
    }
}
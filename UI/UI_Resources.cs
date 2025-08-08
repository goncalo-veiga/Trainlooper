using TMPro;
using UnityEngine;
using System.Linq;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class UI_Resources : MonoBehaviour
{

    [SerializeField] TextMeshProUGUI passengersText;

    [SerializeField] TextMeshProUGUI coalText;
    [SerializeField] UnityEngine.UI.Slider coalSlider;

    [SerializeField] TextMeshProUGUI foodText;
    [SerializeField] UnityEngine.UI.Slider foodSlider;

    [SerializeField] TextMeshProUGUI waterText;
    [SerializeField] UnityEngine.UI.Slider waterSlider;

    [SerializeField] TextMeshProUGUI woodText;
    [SerializeField] UnityEngine.UI.Slider woodSlider;

    [SerializeField] UnityEngine.UI.Slider damageSlider;
    [SerializeField] GameObject pausePanel;

    void Update()
    {
        var gm = GameManager.I;
        passengersText.text = "" + gm.passengers.current;
        foodText.text = $"{gm.food.current}/{gm.food.max} {gm.food.perSecond:F2}/s";
        woodText.text = $"{gm.wood.current}/{gm.wood.max} {gm.wood.perSecond:F2}/s";
        coalText.text = $"{gm.coal.current}/{gm.coal.max} {gm.coal.perSecond:F2}/s";
        waterText.text = $"{gm.water.current}/{gm.water.max} {gm.water.perSecond:F2}/s";

        damageSlider.value = Mathf.Clamp01(gm.damage / 100f);
        foodSlider.value = Mathf.Clamp01((float) gm.food.current / (float) gm.food.max);
        coalSlider.value = Mathf.Clamp01((float) gm.coal.current/ (float) gm.coal.max);
        woodSlider.value = Mathf.Clamp01((float) gm.wood.current / (float) gm.wood.max);
        foodSlider.value = Mathf.Clamp01((float) gm.food.current / (float)gm.food.max);
        waterSlider.value = Mathf.Clamp01((float) gm.water.current / (float)gm.water.max);
    }

    public void PauseUI()
    {
        //pausePanel.SetActive(true);
        Time.timeScale = 0f;
    }
    public void ResumeUI()
    {
        //pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }
}
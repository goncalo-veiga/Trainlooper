using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StationUI : MonoBehaviour
{
    public static StationUI I;

    [Header("UI cards")]
    public TextMeshProUGUI leftText;
    public TextMeshProUGUI middleText;
    public TextMeshProUGUI rightText;

    public Image lImage;
    public Image mImage;
    public Image rImage;
    Canvas canvas;
    WagonType leftType, middleType, rightType;

    void Awake()
    {
        I = this;
        canvas = GetComponent<Canvas>();
        canvas.enabled = false;
    }

    public void Open()
    {
        PickRandomTypes();
        leftText.text = leftType.ToString();
        middleText.text = middleType.ToString();
        rightText.text = rightType.ToString();

        canvas.enabled = true;
        Time.timeScale = 0f;
        MusicManager.I.SetLoopingEffect(false);
    }

    void PickRandomTypes()
    {
        var table = Train.I.wagonTable;
        var shuffled = table.OrderBy(_ => Random.value).Take(3).ToArray();
        leftType = shuffled[0].type;
        middleType = shuffled[1].type;
        rightType = shuffled[2].type;
        lImage.sprite = shuffled[0].sprite;
        mImage.sprite = shuffled[1].sprite;
        rImage.sprite = shuffled[2].sprite;
    }

    public void OnChooseLeft() { Train.I.AddWagon(leftType); Close(); }
    public void OnChooseMiddle() { Train.I.AddWagon(middleType); Close(); }
    public void OnChooseRight() { Train.I.AddWagon(rightType); Close(); }

    void Close()
    {
        canvas.enabled = false;
        Time.timeScale = 1f;
        MusicManager.I.SetLoopingEffect(true);
    }
}
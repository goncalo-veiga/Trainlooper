using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
public class GearSlider : MonoBehaviour
{

    [SerializeField]
    public UnityEngine.UI.Slider gearSlider;

    public void GearChange()
    {

        switch (gearSlider.value)
        {

            case 0f:
                Train.I.storedSpeed = Train.I.speedKmh;
                Train.I.speedKmh = 0f;
                MusicManager.I.SetLoopingEffect(false);
                break;
            case 1f:
                MusicManager.I.SetLoopingEffect(true);
                Train.I.speedKmh = Train.I.storedSpeed;
                break;
            case 2f:
                if (Train.I.speedKmh == 0f)
                {
                    MusicManager.I.SetLoopingEffect(true);
                    Train.I.speedKmh = Train.I.storedSpeed;
                    break;
                }
                Train.I.storedSpeed = Train.I.speedKmh;
                Train.I.speedKmh = Train.I.boostedspeed;
                break;
        }

        
    }
}

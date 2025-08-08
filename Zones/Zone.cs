using System.Linq;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class Zone : MonoBehaviour
{
    public MonoBehaviour zoneEffect;
    private IZoneEffect effect;
    [SerializeField]
    public string zoneName;

    void Reset() => GetComponent<Collider>().isTrigger = true;

    void Awake()
    {
        if (zoneEffect != null)
            effect = zoneEffect as IZoneEffect;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Train"))
            return; 
        if (effect == null) 
            return;

        GameObject uiGO = GameObject.Find("CurrentZoneUI");
        TextMeshProUGUI tmp = uiGO.GetComponent<TextMeshProUGUI>();
        tmp.text = zoneName;

        GameObject uiTip = GameObject.Find("zoneTipUI");
        TextMeshProUGUI tmpTip = uiTip.GetComponent<TextMeshProUGUI>();
        switch (zoneName)
        {
            case "Forest":
                tmpTip.text = "The wood might be handy";
                break;
            case "Alien":
                tmpTip.text = "Look outside, wait around then go";
                break;
            case "Reservoire":
                tmpTip.text = "Water refills here";
                break;
            case "Mines":
                tmpTip.text = "Just coal";
                break;
            case "Station":
                tmpTip.text = "New Wagons might give new effects";
                break;
            default:
                break;
        }

        if (GameManager.I.canBuzzSaw && zoneName == "Forest")
        {
            GameManager.I.Add(ResourceType.Wood, 25);
            GameManager.I.canBuzzSaw = false;
        }
        effect.ApplyEffect();
        
        //gameObject.SetActive(false);   // one-time; remove line if you want repeat
    }

    void OnDrawGizmos()
    {
        Color c = Color.white;
        if (zoneEffect is ZoneAddResource) c = Color.green;
        if (zoneEffect is ZoneMinusResource) c = Color.red;
        Gizmos.color = c;
        Gizmos.DrawWireCube(transform.position, transform.lossyScale);
    }

}
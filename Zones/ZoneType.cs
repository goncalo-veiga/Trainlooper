using UnityEngine;

[System.Serializable]
public abstract class ZoneType : ScriptableObject
{
    [Tooltip("Purely for your eyes in the Inspector")]
    public string zoneName;

    /* Common attributes every zone might need */
    public bool oneTimeOnly = false;

    public abstract void ApplyEffect();
}
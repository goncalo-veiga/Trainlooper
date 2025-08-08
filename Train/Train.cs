using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Splines;

public class Train : MonoBehaviour
{
    public static Train I;

    [Header("Movement")]
    public float speedKmh = 80f;
    public float boostedspeed;
    public float storedSpeed;

    [Header("Wagons")]
    public Transform wagonRoot;
    public float wagonSpacing = 10f;
    public WagonEntry[] wagonTable;   // ← all prefabs here

    RailMapSpline map;
    float distanceTravelled;
    float totalKm;
    public readonly List<Transform> wagons = new();

    void Awake() => I = this;

    void Start()
    {
        map = RailMapSpline.I;
        transform.position = map.GetPosition(0);
        storedSpeed = speedKmh;
    }

    void Update()
    {
        boostedspeed = speedKmh*1.2f;
        
        float metresThisFrame = speedKmh * 1000f / 3600f * Time.deltaTime;
        distanceTravelled += metresThisFrame;
        totalKm += metresThisFrame / 1000f;

        

        float t = Mathf.Repeat(distanceTravelled / map.Length, 1f);
        transform.position = map.GetPosition(t);
        transform.rotation = Quaternion.LookRotation(map.GetDirection(t));
    }

    void LateUpdate()
    {
        float cumulative = 0f;
        foreach (Transform wagon in wagons)
        {
            cumulative += wagonSpacing;
            float wagonT = Mathf.Repeat((distanceTravelled - cumulative) / map.Length, 1f);
            Vector3 pos = map.GetPosition(wagonT);
            Vector3 fwd = map.GetDirection(wagonT);
            Vector3 right = Vector3.Cross(fwd, Vector3.up).normalized;
            Vector3 up = Vector3.Cross(right, fwd);

            wagon.position = pos;
            wagon.rotation = Quaternion.LookRotation(fwd, up);
        }
    }

    /* Called by StationUI */
    public void AddWagon(WagonType type)
    {
        var entry = System.Array.Find(wagonTable, e => e.type == type);
        if (entry == null || entry.prefab == null) return;

        float dist = distanceTravelled - (wagons.Count + 1) * wagonSpacing;
        float t = Mathf.Repeat(dist / map.Length, 1f);
        Vector3 pos = map.GetPosition(t);
        Quaternion rot = Quaternion.LookRotation(map.GetDirection(t));

        Transform wagon = Instantiate(entry.prefab, pos, rot, wagonRoot).transform;
        wagons.Add(wagon);
        GameManager.I.coal.perSecond += 0.2f;
    }

    public float DistanceTravelled => distanceTravelled;
    public float TrackLength => map.Length;
    public float LapProgress01 => (distanceTravelled % map.Length)/map.Length;
    public int CompletedLaps => Mathf.FloorToInt((distanceTravelled / map.Length)%100);
}
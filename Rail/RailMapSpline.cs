using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Splines;

[RequireComponent(typeof(SplineContainer))]
public class RailMapSpline : MonoBehaviour
{
    public static RailMapSpline I { get; private set; }

    SplineContainer container;
    Spline spline;

    void Awake()
    {
        I = this;
        container = GetComponent<SplineContainer>();
        spline = container.Spline;
    }

    /* -------- Public helpers -------- */
    public Vector3 GetPosition(float t) =>
    (Vector3)spline.EvaluatePosition(t);

    public Vector3 GetDirection(float t) =>
        Vector3.Normalize((Vector3)spline.EvaluateTangent(t));

    public float Length =>
        spline.GetLength();     // cached internally by Splines package
}
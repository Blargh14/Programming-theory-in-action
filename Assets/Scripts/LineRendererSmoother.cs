// Credit: https://github.com/llamacademy/line-renderer-bezier-path
﻿using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class LineRendererSmoother : MonoBehaviour
{
    public LineRenderer Line;
    public Vector3[] InitialState = new Vector3[1];
    public float SmoothingLength = 1f;
    public int SmoothingSections = 10;
}
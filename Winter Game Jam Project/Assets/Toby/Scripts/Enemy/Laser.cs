using UnityEngine;
using System.Collections.Generic;
[RequireComponent(typeof(EdgeCollider2D))]
public class Laser : MonoBehaviour
{
    private EdgeCollider2D edgeCollider;
    private LineRenderer laser;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        edgeCollider = this.GetComponent<EdgeCollider2D>();
        laser = this.GetComponent<LineRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        SetEdgeCollider(laser);
    }

    public void SetEdgeCollider(LineRenderer line)
    {
        List<Vector2> edges = new List<Vector2>();

        for (int point = 0; point<line.positionCount; point++)
        {
            Vector3 lineRendererPoint = line.GetPosition(point);
            edges.Add(new Vector2(lineRendererPoint.x, lineRendererPoint.y));
        }

        edgeCollider.SetPoints(edges);
    }
}

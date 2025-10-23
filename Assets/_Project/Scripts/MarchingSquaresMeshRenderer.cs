using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class MarchingSquaresMeshRenderer : MonoBehaviour
{
    [SerializeField] private MeshFilter meshFilter;
    [SerializeField] private MarchingSquaresGenerator marchingSquaresGenerator;

    [SerializeField] private bool debugRenderCorners = true;
    [SerializeField] private bool debugRenderMidPoints = true;
    
    private List<GameObject> debugRenderItems = new List<GameObject>();
    
    private Mesh mesh;
    List<Vector3> meshVertices = new();
    List<int> meshTriangles = new();

    private void OnEnable()
    {
        MarchingSquaresGenerator.OnChanged += GenerateMesh;

        mesh = new Mesh { name = "MarchingSquares_Mesh" };
        meshFilter.mesh = mesh;
        GenerateMesh();
    }

    private void OnDisable()
    {
        MarchingSquaresGenerator.OnChanged -= GenerateMesh;
        mesh.Clear();
    }

    private void GenerateMesh()
    {
        Debug.Log("Generating Mesh");
        meshVertices.Clear();
        meshTriangles.Clear();

        foreach (GameObject debugRenderItem in debugRenderItems)
        {
            Destroy(debugRenderItem);
        }
        debugRenderItems.Clear();

        for (int y = 0; y < marchingSquaresGenerator.squareGrid.squares.GetLength(1); y++)
        {
            for (int x = 0; x < marchingSquaresGenerator.squareGrid.squares.GetLength(0); x++)
            {
                Square currentSquare = marchingSquaresGenerator.squareGrid.squares[x, y];

                if (debugRenderCorners)
                {
                    GameObject cornerSphereTopLeft = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    cornerSphereTopLeft.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
                    cornerSphereTopLeft.transform.name = $"{x},{y}: TopLeft";
                    cornerSphereTopLeft.transform.position = currentSquare.topLeft.position;
                    debugRenderItems.Add(cornerSphereTopLeft);

                    GameObject cornerSphereTopRight = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    cornerSphereTopRight.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
                    cornerSphereTopRight.transform.name = $"{x},{y}: TopRight";
                    cornerSphereTopRight.transform.position = currentSquare.topRight.position;
                    debugRenderItems.Add(cornerSphereTopRight);

                    GameObject cornerSphereBottomRight = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    cornerSphereBottomRight.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
                    cornerSphereBottomRight.transform.name = $"{x},{y}: BottomRight";
                    cornerSphereBottomRight.transform.position = currentSquare.bottomRight.position;
                    debugRenderItems.Add(cornerSphereBottomRight);

                    GameObject cornerSphereBottomLeft = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    cornerSphereBottomLeft.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
                    cornerSphereBottomLeft.transform.name = $"{x},{y}: BottomLeft";
                    cornerSphereBottomLeft.transform.position = currentSquare.bottomLeft.position;
                    debugRenderItems.Add(cornerSphereBottomLeft);
                }

                if (debugRenderMidPoints)
                {
                    GameObject midPointTop = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    midPointTop.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                    midPointTop.transform.name = $"{x},{y}: MidPointTop";
                    midPointTop.transform.position = currentSquare.midPoints[(int)Square.EdgePosition.Top].position;
                    debugRenderItems.Add(midPointTop);

                    GameObject midPointRight = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    midPointRight.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                    midPointRight.transform.name = $"{x},{y}: MidPointRight";
                    midPointRight.transform.position = currentSquare.midPoints[(int)Square.EdgePosition.Right].position;
                    debugRenderItems.Add(midPointRight);

                    GameObject midPointBottom = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    midPointBottom.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                    midPointBottom.transform.name = $"{x},{y}: MidPointBottom";
                    midPointBottom.transform.position = currentSquare.midPoints[(int)Square.EdgePosition.Bottom].position;
                    debugRenderItems.Add(midPointBottom);

                    GameObject midPointLeft = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    midPointLeft.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                    midPointLeft.transform.name = $"{x},{y}: MidPointLeft";
                    midPointLeft.transform.position = currentSquare.midPoints[(int)Square.EdgePosition.Left].position;
                    debugRenderItems.Add(midPointLeft);
                }

                int caseIndex = currentSquare.GetConfig(marchingSquaresGenerator.threshold);

                // Skip empty or full cells
                if (caseIndex is 0)
                {
                    Debug.Log("Skipping Case " + caseIndex);
                    continue;
                }

                Vector3 topLeft = currentSquare.topLeft.position;
                Vector3 topRight = currentSquare.topRight.position;
                Vector3 bottomRight = currentSquare.bottomRight.position;
                Vector3 bottomLeft = currentSquare.bottomLeft.position;

                Vector3 midTop = currentSquare.midPoints[(int)Square.EdgePosition.Top].position;
                Vector3 midRight = currentSquare.midPoints[(int)Square.EdgePosition.Right].position;
                Vector3 midBottom = currentSquare.midPoints[(int)Square.EdgePosition.Bottom].position;
                Vector3 midLeft = currentSquare.midPoints[(int)Square.EdgePosition.Left].position;

                List<Vector3> polygon = new List<Vector3>();
                switch (caseIndex)
                {
                    case 1:
                        polygon.AddRange(new[] { midBottom, bottomLeft, midLeft });
                        break;
                    case 2:
                        polygon.AddRange(new[] { midRight, bottomRight, midBottom });
                        break;
                    case 3:
                        polygon.AddRange(new[] { midRight, bottomRight, bottomLeft, midLeft });
                        break;
                    case 4:
                        polygon.AddRange(new[] { midTop, topRight, midRight });
                        break;
                    case 5:
                        polygon.AddRange(new[] { midTop, topRight, midRight, midBottom, bottomLeft, midLeft });
                        break;
                    case 6:
                        polygon.AddRange(new[] { midTop, topRight, bottomRight, midBottom });
                        break;
                    case 7:
                        polygon.AddRange(new[] { midTop, topRight, bottomRight, bottomLeft, midLeft });
                        break;
                    case 8:
                        polygon.AddRange(new[] { topLeft, midTop, midLeft });
                        break;
                    case 9:
                        polygon.AddRange(new[] { topLeft, midTop, midBottom, bottomLeft });
                        break;
                    case 10:
                        polygon.AddRange(new[] { topLeft, midTop, midRight, bottomRight, midBottom, midLeft });
                        break;
                    case 11:
                        polygon.AddRange(new[] { topLeft, midTop, midRight, bottomRight, bottomLeft });
                        break;
                    case 12:
                        polygon.AddRange(new[] { topLeft, topRight, midRight, midLeft });
                        break;
                    case 13:
                        polygon.AddRange(new[] { topLeft, topRight, midRight, midBottom, bottomLeft });
                        break;
                    case 14:
                        polygon.AddRange(new[] { topLeft, topRight, bottomRight, midBottom, midLeft });
                        break;
                    case 15:
                        polygon.AddRange(new[] { bottomLeft, bottomRight, topRight, topLeft });
                        break;
                }

                PopulateMeshData(polygon.ToArray());
            }
        }

        mesh.Clear();
        mesh.vertices = meshVertices.ToArray();
        mesh.triangles = meshTriangles.ToArray();
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

    }
    
    private void PopulateMeshData(params Vector3[] vertices)
    {
        int startIndex = meshVertices.Count;

        meshVertices.AddRange(vertices);
        
        // Assuming we have a Min of 3 vertices to atleast make a triangle.
        for (int i = 1; i < vertices.Length - 1; i++)
        {
            meshTriangles.Add(startIndex);       
            meshTriangles.Add(startIndex + i);
            meshTriangles.Add(startIndex + i + 1);
        }
    }
}
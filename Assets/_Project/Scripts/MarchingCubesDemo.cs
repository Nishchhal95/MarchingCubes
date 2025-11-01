using System.Collections.Generic;
using UnityEngine;

public class MarchingCubesDemo : MonoBehaviour
{
    // SINGLE CUBE BLOCK DEMO

    [SerializeField] private int surfaceLevel = 4;
    [SerializeField] private float cubeSize = 1f;
    [SerializeField] private Vector3 startingPoint = Vector3.zero;
    [SerializeField] private CornerNodeInt[] cornerNodes;
    [SerializeField] private CornerNodeController[] cornerNodesGOs;
    [SerializeField] private Material onMat, offMat;
    [SerializeField] private CornerNodeController cornerNodePrefab;
    [SerializeField] private LineRenderer lineRenderer;
    [SerializeField] private MeshFilter meshFilter;

    [SerializeField] private List<Vector3> meshVertices = new();
    [SerializeField] private List<int> meshTriangles = new();
    private Mesh mesh;
    
    private void Awake()
    {
        meshFilter = GetComponent<MeshFilter>();
        GenerateCornerNodes();
    }

    private void GenerateCornerNodes()
    {
        /*
         *   4--------5
         *  /|       /|
         * 7--------6 |
         * | |      | |
         * | 0------|-1
         * |/       |/
         * 3--------2
         */

        cornerNodes = new CornerNodeInt[8];
        cornerNodesGOs = new CornerNodeController[8];
        mesh = new Mesh {name = "Marching Cubes Mesh"};
        meshFilter.mesh = mesh;
        
        cornerNodes[0] = new CornerNodeInt(startingPoint, 0);
        cornerNodes[1] = new CornerNodeInt(startingPoint + Vector3.right * cubeSize, 0);
        cornerNodes[2] = new CornerNodeInt(cornerNodes[1].position + Vector3.back * cubeSize, 0);
        cornerNodes[3] = new CornerNodeInt(cornerNodes[2].position + Vector3.left * cubeSize, 0);
        
        cornerNodes[4] = new CornerNodeInt(startingPoint + Vector3.up * cubeSize, 0);
        cornerNodes[5] = new CornerNodeInt(cornerNodes[4].position + Vector3.right * cubeSize, 0);
        cornerNodes[6] = new CornerNodeInt(cornerNodes[5].position + Vector3.back * cubeSize, 0);
        cornerNodes[7] = new CornerNodeInt(cornerNodes[6].position + Vector3.left * cubeSize, 0);

        for (var i = 0; i < cornerNodes.Length; i++)
        {
            var cornerNode = cornerNodes[i];
            CornerNodeController cornerNodeController = Instantiate(cornerNodePrefab, cornerNode.position, Quaternion.identity, transform);
            cornerNodeController.gameObject.GetComponentInChildren<MeshRenderer>().material =
                cornerNode.density == 0 ? offMat : onMat;
            var x = i;
            cornerNodeController.OnCornerNodeClicked += () => OnCornerNodeClicked(x);
            cornerNodesGOs[i] = cornerNodeController;
        }

        ConnectCornerPoints();
        CreateMesh();
    }

    private void CreateMesh()
    {
        meshVertices.Clear();
        meshTriangles.Clear();
        
        int caseIndex = GetConfig(cornerNodes);
        Debug.Log("Case Index: " + caseIndex);

        int[] edgesToJoin = GetRowFrom2DArray(MarchingCubesTables.TriangleTable, caseIndex);

        for (int i = 0; i < edgesToJoin.Length; i++)
        {
            int currentEdgeIndex = edgesToJoin[i];
            if (currentEdgeIndex == -1)
            {
                continue;
            }
            
            int cornerIndexA = Cube.EdgeConnection[currentEdgeIndex, 0];
            int cornerIndexB = Cube.EdgeConnection[currentEdgeIndex, 1];

            Vector3 midPoint = Vector3.Lerp(cornerNodes[cornerIndexA].position, cornerNodes[cornerIndexB].position, 0.5f);
            Debug.Log($"Edge {currentEdgeIndex} is made up of Corner Indexes {cornerIndexA} and {cornerIndexB} with a MidPoint {midPoint}");
            meshTriangles.Add(meshVertices.Count);
            meshVertices.Add(midPoint);
        }
        
        mesh.Clear();
        mesh.vertices = meshVertices.ToArray();
        mesh.triangles = meshTriangles.ToArray();
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
    }

    private void ConnectCornerPoints()
    {
        lineRenderer.positionCount = 16;
        
        lineRenderer.SetPosition(0, cornerNodes[0].position);
        lineRenderer.SetPosition(1, cornerNodes[1].position);
        lineRenderer.SetPosition(2, cornerNodes[2].position);
        lineRenderer.SetPosition(3, cornerNodes[3].position);
        lineRenderer.SetPosition(4, cornerNodes[0].position);
        
        lineRenderer.SetPosition(5, cornerNodes[4].position);
        lineRenderer.SetPosition(6, cornerNodes[5].position);
        lineRenderer.SetPosition(7, cornerNodes[6].position);
        lineRenderer.SetPosition(8, cornerNodes[7].position);
        lineRenderer.SetPosition(9, cornerNodes[4].position);
        
        lineRenderer.SetPosition(10, cornerNodes[7].position);
        lineRenderer.SetPosition(11, cornerNodes[3].position);
        lineRenderer.SetPosition(12, cornerNodes[2].position);
        lineRenderer.SetPosition(13, cornerNodes[6].position);
        lineRenderer.SetPosition(14, cornerNodes[5].position);
        lineRenderer.SetPosition(15, cornerNodes[1].position);
    }

    private void OnCornerNodeClicked(int index)
    {
        cornerNodes[index].density = cornerNodes[index].density == 0 ? 1 : 0;
        cornerNodesGOs[index].gameObject.GetComponentInChildren<MeshRenderer>().material =
            cornerNodes[index].density == 0 ? offMat : onMat;
        
        CreateMesh();
    }

    private void OnDrawGizmos()
    {
        return;
        // if (!cornerNodesGenerated)
        // {
        //     return;
        // }

        foreach (var cornerNode in cornerNodes)
        {
            Gizmos.color = cornerNode.density == 0 ? Color.black : Color.white;
            Gizmos.DrawSphere(cornerNode.position, 0.02f);
        }
        
        Gizmos.color = Color.gray;
        // bottom edges
        Gizmos.DrawLine(cornerNodes[0].position, cornerNodes[1].position);
        Gizmos.DrawLine(cornerNodes[1].position, cornerNodes[2].position);
        Gizmos.DrawLine(cornerNodes[2].position, cornerNodes[3].position);
        Gizmos.DrawLine(cornerNodes[3].position, cornerNodes[0].position);

        // top edges
        Gizmos.DrawLine(cornerNodes[4].position, cornerNodes[5].position);
        Gizmos.DrawLine(cornerNodes[5].position, cornerNodes[6].position);
        Gizmos.DrawLine(cornerNodes[6].position, cornerNodes[7].position);
        Gizmos.DrawLine(cornerNodes[7].position, cornerNodes[4].position);

        // vertical edges
        Gizmos.DrawLine(cornerNodes[0].position, cornerNodes[4].position);
        Gizmos.DrawLine(cornerNodes[1].position, cornerNodes[5].position);
        Gizmos.DrawLine(cornerNodes[2].position, cornerNodes[6].position);
        Gizmos.DrawLine(cornerNodes[3].position, cornerNodes[7].position);
    }

    private int GetConfig(CornerNodeInt[] corners)
    {
        int index = 0;
        for (int i = 0; i < 8; i++)
        {
            if (corners[i].density == 1)
                index |= (1 << i);
        }
        return index;
    }
    
    private int[] GetRowFrom2DArray(int[,] arrayTwoDimensional, int rowIndex)
    {
        int columns = arrayTwoDimensional.GetLength(1);
        int[] row = new int[columns];

        for (int i = 0; i < columns; i++)
        {
            row[i] = arrayTwoDimensional[rowIndex, i];
        }

        return row;
    }
}

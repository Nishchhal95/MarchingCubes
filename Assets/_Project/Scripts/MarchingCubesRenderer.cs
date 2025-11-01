using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class MarchingCubesRenderer : MonoBehaviour
{
    [SerializeField] private MarchingCubesGenerator marchingCubesGenerator;
    [SerializeField] private MeshFilter meshFilter;
    
    public int forceConfig = -1;
    
    private Mesh mesh;
    List<Vector3> meshVertices = new();
    List<int> meshTriangles = new();
    
    private void OnEnable()
    {
        MarchingCubesGenerator.OnChanged += GenerateMesh;
        
        mesh = new Mesh { name = "MarchingSquares_Mesh" };
        meshFilter.mesh = mesh;
        GenerateMesh();
    }

    private void OnDisable()
    {
        MarchingCubesGenerator.OnChanged -= GenerateMesh;
    }

    private void GenerateMesh()
    {
        Debug.Log("Generating Mesh");
        meshTriangles.Clear();
        meshVertices.Clear();

        for (int z = 0; z < marchingCubesGenerator.cubeGrid.depth; z++)
        {
            for (int y = 0; y < marchingCubesGenerator.cubeGrid.height; y++)
            {
                for (int x = 0; x < marchingCubesGenerator.cubeGrid.width; x++)
                {
                    Cube currentCube = marchingCubesGenerator.cubeGrid.cubes[x, y, z];
                    float[] cubeDensities = new float[8];
                    Vector3[] cornerPositions = new Vector3[8];

                    for (int i = 0; i < 8; i++)
                    {
                        cubeDensities[i] = currentCube.corners[i].density;
                        cornerPositions[i] = currentCube.corners[i].position;
                    }
                    
                    int cubeIndex = forceConfig == -1 ? currentCube.GetConfig(marchingCubesGenerator.threshold) : forceConfig;
                    
                    int edgeMask = MarchingCubesTables.EdgeTable[cubeIndex];
                    if (edgeMask == 0)
                        continue;

                    Vector3[] edgeVertices = new Vector3[12];
                    for (int i = 0; i < 12; i++)
                    {
                        if ((edgeMask & (1 << i)) != 0)
                        {
                            int a = Cube.EdgeConnection[i, 0];
                            int b = Cube.EdgeConnection[i, 1];
                            float valA = cubeDensities[a];
                            float valB = cubeDensities[b];

                            float t = Mathf.InverseLerp(valA, valB, marchingCubesGenerator.threshold);
                            edgeVertices[i] = Vector3.Lerp(cornerPositions[a], cornerPositions[b], t);
                        }
                    }

                    for (int i = 0; MarchingCubesTables.TriangleTable[cubeIndex, i] != -1; i += 3)
                    {
                        int a = MarchingCubesTables.TriangleTable[cubeIndex, i];
                        int b = MarchingCubesTables.TriangleTable[cubeIndex, i + 1];
                        int c = MarchingCubesTables.TriangleTable[cubeIndex, i + 2];

                        int vertIndex = meshVertices.Count;

                        meshVertices.Add(edgeVertices[a]);
                        meshVertices.Add(edgeVertices[b]);
                        meshVertices.Add(edgeVertices[c]);

                        meshTriangles.Add(vertIndex);
                        meshTriangles.Add(vertIndex + 1);
                        meshTriangles.Add(vertIndex + 2);
                    }
                }
            }
        }

        mesh.Clear();
        mesh.vertices = meshVertices.ToArray();
        mesh.triangles = meshTriangles.ToArray();
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
    }
}
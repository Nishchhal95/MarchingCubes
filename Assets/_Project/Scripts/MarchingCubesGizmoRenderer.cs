using UnityEngine;

public class MarchingCubesGizmoRenderer : MonoBehaviour
{
    public MarchingCubesGenerator generator;

    [Header("Gizmos Settings")]
    public float cornerNodeSize = 0.05f;
    public float edgeMidPointSize = 0.07f;
    public Color cornerColor = Color.yellow;
    public Color edgeColor = Color.cyan;
    public Color connectionColor = Color.green;
    public Color cubeLineColor = Color.green;
    public bool drawConnections = true;
    public float threshold = 0.5f;
    public int forceConfig = -1;

    private void OnDrawGizmos()
    {
        if (generator == null || generator.cubeGrid == null) return;

        CubeGrid grid = generator.cubeGrid;

        for (int z = 0; z < grid.depth; z++)
        {
            for (int y = 0; y < grid.height; y++)
            {
                for (int x = 0; x < grid.width; x++)
                {
                    Cube cube = grid.cubes[x, y, z];

                    // Draw corner nodes
                    Gizmos.color = cornerColor;
                    foreach (var corner in cube.corners)
                    {
                        Gizmos.DrawSphere(corner.position, cornerNodeSize);
                    }

                    // Draw edge midpoints
                    Gizmos.color = edgeColor;
                    foreach (var mid in cube.edgeMidPoints)
                    {
                        Gizmos.DrawSphere(mid.position, edgeMidPointSize);
                    }

                    // Draw connections between midpoints based on cube configuration
                    if (drawConnections)
                    {
                        int config = forceConfig == -1 ? cube.GetConfig(threshold) : forceConfig;
                        int edges = MarchingCubesTables.EdgeTable[config];

                        Gizmos.color = connectionColor;
                        for (int i = 0; i < 12; i++)
                        {
                            if ((edges & (1 << i)) != 0)
                            {
                                Vector3 start = cube.edgeMidPoints[i].position;
                                Vector3 end = cube.edgeMidPoints[i].position; // placeholder
                                // Connect midpoints of edges that share a triangle
                                for (int t = 0; t < 16; t += 3)
                                {
                                    int triIndex = MarchingCubesTables.TriangleTable[config, t];
                                    if (triIndex == -1) break;
                                    int triIndex2 = MarchingCubesTables.TriangleTable[config, t + 1];
                                    int triIndex3 = MarchingCubesTables.TriangleTable[config, t + 2];

                                    if (triIndex == i || triIndex2 == i || triIndex3 == i)
                                    {
                                        Vector3 a = cube.edgeMidPoints[triIndex].position;
                                        Vector3 b = cube.edgeMidPoints[triIndex2].position;
                                        Vector3 c = cube.edgeMidPoints[triIndex3].position;

                                        Gizmos.DrawLine(a, b);
                                        Gizmos.DrawLine(b, c);
                                        Gizmos.DrawLine(c, a);
                                        break;
                                    }
                                }
                            }
                        }
                    }

                    // Optional: draw cube wireframe
                    DrawCubeWireframe(cube);
                }
            }
        }
    }

    private void DrawCubeWireframe(Cube cube)
    {
        Vector3[] corners = new Vector3[8];
        for (int i = 0; i < 8; i++) corners[i] = cube.corners[i].position;

        Gizmos.color = cubeLineColor;
        // bottom edges
        Gizmos.DrawLine(corners[0], corners[1]);
        Gizmos.DrawLine(corners[1], corners[2]);
        Gizmos.DrawLine(corners[2], corners[3]);
        Gizmos.DrawLine(corners[3], corners[0]);

        // top edges
        Gizmos.DrawLine(corners[4], corners[5]);
        Gizmos.DrawLine(corners[5], corners[6]);
        Gizmos.DrawLine(corners[6], corners[7]);
        Gizmos.DrawLine(corners[7], corners[4]);

        // vertical edges
        Gizmos.DrawLine(corners[0], corners[4]);
        Gizmos.DrawLine(corners[1], corners[5]);
        Gizmos.DrawLine(corners[2], corners[6]);
        Gizmos.DrawLine(corners[3], corners[7]);
    }
}

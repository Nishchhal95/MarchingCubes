using UnityEngine;

public class MarchingSquaresGizmoRenderer : MonoBehaviour
{
    [SerializeField] private MarchingSquaresGenerator marchingSquaresGenerator;

    [SerializeField] private bool renderCorners = true;
    [SerializeField] private bool renderMidPoints = true;
    [SerializeField] private bool renderCases = true;
    
    private void OnDrawGizmos()
    {
        if (marchingSquaresGenerator == null || marchingSquaresGenerator.squareGrid == null)
        {
            return;
        }

        float threshold = marchingSquaresGenerator.threshold;
        for (int y = 0; y < marchingSquaresGenerator.squareGrid.squares.GetLength(1); y++)
        {
            for (int x = 0; x < marchingSquaresGenerator.squareGrid.squares.GetLength(0); x++)
            {
                Square currentSquare = marchingSquaresGenerator.squareGrid.squares[x, y];

                if (renderCorners)
                {
                    Gizmos.color = currentSquare.topLeft.density > threshold ? Color.black : Color.white;
                    Gizmos.DrawSphere(currentSquare.topLeft.position, .1f);
                    Gizmos.color = currentSquare.topRight.density > threshold ? Color.black : Color.white;
                    Gizmos.DrawSphere(currentSquare.topRight.position, .1f);
                    Gizmos.color = currentSquare.bottomRight.density > threshold ? Color.black : Color.white;
                    Gizmos.DrawSphere(currentSquare.bottomRight.position, .1f);
                    Gizmos.color = currentSquare.bottomLeft.density > threshold ? Color.black : Color.white;
                    Gizmos.DrawSphere(currentSquare.bottomLeft.position, .1f);
                }

                if (renderMidPoints)
                {
                    Gizmos.color = Color.green;
                    Gizmos.DrawSphere(currentSquare.midPoints[(int)Square.EdgePosition.Top].position, 0.05f);
                    Gizmos.DrawSphere(currentSquare.midPoints[(int)Square.EdgePosition.Right].position, 0.05f);
                    Gizmos.DrawSphere(currentSquare.midPoints[(int)Square.EdgePosition.Bottom].position, 0.05f);
                    Gizmos.DrawSphere(currentSquare.midPoints[(int)Square.EdgePosition.Left].position, 0.05f);
                }

                if (renderCases)
                {
                    int configIndex = currentSquare.GetConfig(threshold);
                
                    if (MarchingSquaresGenerator.EdgeTable.TryGetValue(configIndex, out var edges))
                    {
                        Gizmos.color = Color.red;

                        for (int i = 0; i < edges.Length; i += 2)
                        {
                            Square.EdgePosition firstEdgePosition = edges[i];
                            Square.EdgePosition secondEdgePosition = edges[i + 1];
                            Node midPointA = currentSquare.midPoints[(int)firstEdgePosition];
                            Node midPointB = currentSquare.midPoints[(int)secondEdgePosition];
                            Gizmos.DrawLine(midPointA.position, midPointB.position);
                        }
                    }
                }
            }
        }
    }
}

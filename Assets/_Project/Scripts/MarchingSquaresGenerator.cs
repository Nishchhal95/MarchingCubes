using System;
using System.Collections.Generic;
using UnityEngine;

public class MarchingSquaresGenerator : MonoBehaviour
{
    public static event Action OnChanged;
    
    [Tooltip("Number of Squares to show Horizontally")]
    [SerializeField] private int gridWidth;
    [Tooltip("Number of Squares to show Vertically")]
    [SerializeField] private int gridHeight;
    
    [SerializeField] private float squareSize = 1;
    [SerializeField] private float noiseXScale = 1;
    [SerializeField] private float noiseYScale = 1;
    public float threshold = .5f;
    
    public SquareGrid squareGrid;
    
    public static readonly Dictionary<int, Square.EdgePosition[]> EdgeTable = new()
    {
        { 0,  new Square.EdgePosition[] { } },
        { 1,  new[] { Square.EdgePosition.Left, Square.EdgePosition.Bottom } },
        { 2,  new[] { Square.EdgePosition.Bottom, Square.EdgePosition.Right } },
        { 3,  new[] { Square.EdgePosition.Left, Square.EdgePosition.Right } },
        { 4,  new[] { Square.EdgePosition.Top, Square.EdgePosition.Right } },
        { 5,  new[] { Square.EdgePosition.Top, Square.EdgePosition.Left, Square.EdgePosition.Bottom, Square.EdgePosition.Right } }, // saddle
        { 6,  new[] { Square.EdgePosition.Top, Square.EdgePosition.Bottom } },
        { 7,  new[] { Square.EdgePosition.Top, Square.EdgePosition.Left } },
        { 8,  new[] { Square.EdgePosition.Top, Square.EdgePosition.Left } },
        { 9,  new[] { Square.EdgePosition.Top, Square.EdgePosition.Bottom } },
        { 10, new[] { Square.EdgePosition.Top, Square.EdgePosition.Right, Square.EdgePosition.Bottom, Square.EdgePosition.Left } }, // saddle
        { 11, new[] { Square.EdgePosition.Top, Square.EdgePosition.Right } },
        { 12, new[] { Square.EdgePosition.Left, Square.EdgePosition.Right } },
        { 13, new[] { Square.EdgePosition.Bottom, Square.EdgePosition.Right } },
        { 14, new[] { Square.EdgePosition.Left, Square.EdgePosition.Bottom } },
        { 15, new Square.EdgePosition[] { } }
    };

    private void Awake()
    {
        CreateSquareGrid();
    }

    private void OnEnable()
    {
        Interactor.OnMouseLeftClicked += ActivateCorner;
        Interactor.OnMouseRightClicked += DeActiveCorner;
    }

    private void OnDisable()
    {
        Interactor.OnMouseLeftClicked -= ActivateCorner;
        Interactor.OnMouseRightClicked -= DeActiveCorner;
    }
    
    private void ActivateCorner(Vector3 obj)
    {
        if (squareGrid == null)
        {
            return;
        }

        CornerNode cornerNode = FindClosestCornerTo(obj);
        if (cornerNode == null)
        {
            return;
        }
        cornerNode.density = 1;
        OnChanged?.Invoke();
    }
    
    private void DeActiveCorner(Vector3 obj)
    {
        if (squareGrid == null)
        {
            return;
        }
        
        CornerNode cornerNode = FindClosestCornerTo(obj);
        if (cornerNode == null)
        {
            return;
        }
        cornerNode.density = 0;
        OnChanged?.Invoke();
    }

    private CornerNode FindClosestCornerTo(Vector3 position)
    {
        float minimumThresholdDistance = 0.8f;
        List<CornerNode> cornerNodesWithinThreshold = new List<CornerNode>();
        for (int y = 0; y < squareGrid.squares.GetLength(1); y++)
        {
            for (int x = 0; x < squareGrid.squares.GetLength(0); x++)
            {
                Square currentSquare = squareGrid.squares[x, y];

                if (Vector3.Distance(currentSquare.topLeft.position, position) <= minimumThresholdDistance)
                {
                    cornerNodesWithinThreshold.Add(currentSquare.topLeft);
                }
                if (Vector3.Distance(currentSquare.topRight.position, position) <= minimumThresholdDistance)
                {
                    cornerNodesWithinThreshold.Add(currentSquare.topRight);
                }
                if (Vector3.Distance(currentSquare.bottomRight.position, position) <= minimumThresholdDistance)
                {
                    cornerNodesWithinThreshold.Add(currentSquare.bottomRight);
                }
                if (Vector3.Distance(currentSquare.bottomLeft.position, position) <= minimumThresholdDistance)
                {
                    cornerNodesWithinThreshold.Add(currentSquare.bottomLeft);
                }
            }
        }

        float minDistance = float.MaxValue;
        CornerNode closestCornerNode = null;
        foreach (CornerNode cornerNode in cornerNodesWithinThreshold)
        {
            float distance = Vector3.Distance(cornerNode.position, position);
            if (distance < minDistance)
            {
                minDistance = distance;
                closestCornerNode = cornerNode;
            }
        }
        
        return closestCornerNode;
    }

    private void OnValidate()
    {
#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            return;
        }
        
        CreateSquareGrid();
        OnChanged?.Invoke();
#endif
    }

    private void CreateSquareGrid()
    {
        squareGrid = new SquareGrid(gridWidth, gridHeight, squareSize, noiseXScale, noiseYScale);
    }
}

public class SquareGrid
{
    public Square[,] squares;
    public CornerNode[,] cornerNodes;

    public SquareGrid(int gridWidth, int gridHeight, float squareSize, float noiseXScale, float noiseYScale)
    {
        PopulateCornerNodes(gridWidth, gridHeight, squareSize, noiseXScale, noiseYScale);
        PopulateSquares(gridWidth, gridHeight);
    }

    private void PopulateCornerNodes(int gridWidth, int gridHeight, float squareSize, float noiseXScale, float noiseYScale)
    {
        cornerNodes = new CornerNode[gridWidth + 1, gridHeight + 1];
        for (int y = 0; y <= gridHeight; y++)
        {
            for (int x = 0; x <= gridWidth; x++)
            {
                float xPos = x * squareSize;
                float yPos = y * squareSize;
                float density = Mathf.PerlinNoise(x * noiseXScale, y * noiseYScale);
                cornerNodes[x, y] = new CornerNode(new Vector3(xPos, yPos), density);
            }
        }
    }

    private void PopulateSquares(int gridWidth, int gridHeight)
    {
        squares = new Square[gridWidth, gridHeight];
        for (int y = 0; y < gridHeight; y++)
        {
            for (int x = 0; x < gridWidth; x++)
            {
                squares[x, y] = new Square(
                    cornerNodes[x,y+1], 
                    cornerNodes[x+1,y+1], 
                    cornerNodes[x+1,y], 
                    cornerNodes[x,y]);
            }
        }
    }
}

public class Square
{
    public enum EdgePosition
    {
        Top = 0,
        Right = 1,
        Bottom = 2,
        Left = 3
    }
    
    public CornerNode topLeft;
    public CornerNode topRight;
    public CornerNode bottomRight;
    public CornerNode bottomLeft;

    // Order goes like TOP, RIGHT, BOTTOM, LEFT
    public Node[] midPoints = new Node[4];

    public Square(CornerNode topLeft, CornerNode topRight, CornerNode bottomRight, CornerNode bottomLeft)
    {
        this.topLeft = topLeft;
        this.topRight = topRight;
        this.bottomRight = bottomRight;
        this.bottomLeft = bottomLeft;

        midPoints[(int) EdgePosition.Top] = new Node((topLeft.position + topRight.position) / 2f);
        midPoints[(int) EdgePosition.Right] = new Node((topRight.position + bottomRight.position) / 2f);
        midPoints[(int) EdgePosition.Bottom] = new Node((bottomLeft.position + bottomRight.position) / 2f);
        midPoints[(int) EdgePosition.Left] = new Node((bottomLeft.position + topLeft.position) / 2f);
    }

    public int GetConfig(float threshold)
    {
        int configIndex = 0;
        if (topLeft.density > threshold)
        {
            configIndex |= 8;
        }
        if (topRight.density > threshold)
        {
            configIndex |= 4;
        }
        if (bottomRight.density > threshold)
        {
            configIndex |= 2;
        }
        if (bottomLeft.density > threshold)
        {
            configIndex |= 1;
        }

        return configIndex;
    }
}

[Serializable]
public class CornerNode : Node
{
    public float density = 0;

    // public CornerNode(Vector3 position, float density, float squareSize) : base(position)
    // {
    //     this.density = density;
    //     top = new Node(position + Vector3.up * squareSize / 2);
    //     right = new Node(position + Vector3.right * squareSize / 2);
    // }
    
    public CornerNode(Vector3 position, float density) : base(position)
    {
        this.density = density;
        // top = new Node(position + Vector3.up * squareSize / 2);
        // right = new Node(position + Vector3.right * squareSize / 2);
    }
}

[Serializable]
public class CornerNodeInt : Node
{
    public int density = 0;

    // public CornerNode(Vector3 position, float density, float squareSize) : base(position)
    // {
    //     this.density = density;
    //     top = new Node(position + Vector3.up * squareSize / 2);
    //     right = new Node(position + Vector3.right * squareSize / 2);
    // }
    
    public CornerNodeInt(Vector3 position, int density) : base(position)
    {
        this.density = density;
        // top = new Node(position + Vector3.up * squareSize / 2);
        // right = new Node(position + Vector3.right * squareSize / 2);
    }
}

public class Node
{
    public Vector3 position;

    public Node(Vector3 position)
    {
        this.position = position;
    }
}

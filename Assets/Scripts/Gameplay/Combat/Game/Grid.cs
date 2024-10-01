using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Grid : MonoBehaviour
{
    public GameObject NodePrefab;
    public float NodeSize;
    public int LineAmmount;
    public int ColumnAmmount;

    [Header("Layers")]
    public LayerMask PlayerLayer;
    public LayerMask EnemyLayer;

    private Node[,] nodes;

    private bool initialized = false;

    public static Grid Instance { private set; get; }

    public void Setup()
    {
        if (Instance == null)
            Instance = this;

        if (Instance != this)
            Destroy(gameObject);

        CreateGrid();
    }


    public void CreateGrid()
    {
        if (!initialized)
            CreateGridAndNodes();

    }

    private void CreateGridAndNodes()
    {
        initialized = true;

        nodes = new Node[LineAmmount, ColumnAmmount];

        for (int i = 0; i < LineAmmount; i++)
        {
            for (int j = 0; j < ColumnAmmount; j++)
            {
                Vector2 pos = new Vector2(transform.position.x + i * NodeSize, transform.position.y + j * NodeSize);
                var node = new Node(i, j, pos);

                var nodeObj = Instantiate(NodePrefab, transform);
                nodeObj.transform.position = pos;
                node.NodeObject = nodeObj;

                nodes[i, j] = node;
            }
        }
    }

    public void ResetGridColor()
    {
        for (int i = 0; i < LineAmmount; i++)
        {
            for (int j = 0; j < ColumnAmmount; j++)
            {
                nodes[i, j].SetColor(Color.white);
            }
        }

    }

    public bool IsNodeInsideGridArea(int keyX, int keyY)
    {
        if (keyX < 0 || keyY < 0 || keyX >= nodes.GetLength(0) || keyY >= nodes.GetLength(1))
        {
            return false;
        }

        return true;
    }
    public void SetColorFromNodesAround(int reach, Node startNode)
    {
        var keyX = startNode.KeyX;
        var keyY = startNode.KeyY;


        SearchNodes(true);
        SearchNodes(false);

        void SearchNodes(bool isHorizontal)
        {
            var nodeXY = TryGetNode(keyX, keyY);

            for (int i = -reach; i <= reach; i++)
            {
                if (!isHorizontal)
                    nodeXY = TryGetNode(keyX, keyY + i);
                else
                    nodeXY = TryGetNode(keyX + i, keyY);

                if (nodeXY != null)
                    nodeXY.SetColor(Color.green);

            }
        }
    }

    public void SetColorFromNodesAroundWithDiagonals(int reach, Node startNode)
    {
        var keyX = startNode.KeyX;
        var keyY = startNode.KeyY;

        int lines = 0;

        int linesModifier = 1;

        if (reach == 1)
        {
            lines = 1;
            linesModifier = 0;
        }

        for (int i = -reach; i <= reach; i++)
        {
            if (i == 0 && reach != 1) 
                linesModifier = -1;

            for (int j = -lines; j < lines + 1; j++)
            {
                var nodeXY = TryGetNode(keyX + i, keyY + j);

                if (nodeXY != null)
                {
                    nodeXY.SetColor(Color.green);
                }
            }

            lines += linesModifier;
        }
    }

   

    public Node TryGetNode(Vector2 worldPosition)
    {
        var keyX = Mathf.RoundToInt((worldPosition.x - transform.position.x) / NodeSize);
        var keyY = Mathf.RoundToInt((worldPosition.y - transform.position.y) / NodeSize);

        if (!IsNodeInsideGridArea(keyX, keyY))
            return null;

        return nodes[keyX, keyY];
    }

    public Node TryGetNode(int keyX, int keyY)
    {
        if (!IsNodeInsideGridArea(keyX, keyY))
            return null;

        return nodes[keyX, keyY];
    }

    public bool IsNodeEmptyForPlayerTower(Vector2 MousePosition)
    {
        var keyX = Mathf.RoundToInt((MousePosition.x - transform.position.x) / NodeSize);
        var keyY = Mathf.RoundToInt((MousePosition.y - transform.position.y) / NodeSize);

        if (!IsNodeInsideGridArea(keyX, keyY))
            return false;

        return nodes[keyX, keyY].IsNodeEmptyForPlayerTower();
    }


    public void GetAdjacenteNodes(Node startNode, ref Node[] adjacentsNodes, bool secondLoop = false)
    {
        int index = 0;

        if (secondLoop)
            index = 2;

        for (int i = -1; i <= 1; i++)
        {
            if (i == 0)
                continue;

            if (!secondLoop)
                adjacentsNodes[index] = TryGetNode(startNode.KeyX + i, startNode.KeyY);
            else
                adjacentsNodes[index] = TryGetNode(startNode.KeyX, startNode.KeyY + i);

            index++;
        }

        if (!secondLoop)
        {
            GetAdjacenteNodes(startNode, ref adjacentsNodes, true);
        }
        else
        {
            // diagonals
            adjacentsNodes[index + 1] = TryGetNode(startNode.KeyX - 1, startNode.KeyY + 1);
            adjacentsNodes[index + 2] = TryGetNode(startNode.KeyX - 1, startNode.KeyY - 1);
            adjacentsNodes[index + 3] = TryGetNode(startNode.KeyX + 1, startNode.KeyY + 1);
            adjacentsNodes[index + 4] = TryGetNode(startNode.KeyX + 1, startNode.KeyY - 1);
        }

    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        for (int i = 0; i < LineAmmount; i++)
        {
            for (int j = 0; j < ColumnAmmount; j++)
            {
                Vector2 pos = new Vector2(transform.position.x + i * NodeSize, transform.position.y + j * NodeSize);
                Gizmos.DrawWireCube(pos, Vector3.one * NodeSize);

            }
        }
    }

}
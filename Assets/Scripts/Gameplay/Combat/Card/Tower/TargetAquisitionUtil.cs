using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class TargetAquisitionUtil 
{
    private static Grid GetGrid()
    {
        return Grid.Instance;
    }
    public static void GetEnemyTargetInRAnge(ref IDamagable target, int reach, Node startNode)
    {
        var keyX = startNode.KeyX;
        var keyY = startNode.KeyY;

        for (int i = -reach; i < 0; i++)
        {
            var node = GetGrid().TryGetNode(keyX + i, keyY);
            if (node != null)
            {
                var collider = Physics2D.OverlapBox(node.WorldPosition, Vector2.one, 0, GetGrid().PlayerLayer);

                if (collider != null)
                {
                    target = collider.gameObject.GetComponent<IDamagable>();
                    if (target != null)
                    {
                        return;
                    }
                }
            }

        }
    }

    //Diagonal
    public static void GetPlayerTargetInRangeWithDiagonal(ref IDamagable target, int reach, Node startNode)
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
                var nodeXY = GetGrid().TryGetNode(keyX + i, keyY + j);

                if (nodeXY != null)
                {
                    var colliderXY = Physics2D.OverlapBox(nodeXY.WorldPosition, GetGrid().NodeSize * Vector2.one, 0, GetGrid().EnemyLayer);

                    if (colliderXY != null)
                    {
                        target = colliderXY.gameObject.GetComponent<IDamagable>();

                        if (target != null)
                        {
                            return;
                        }
                    }
                }
            }

            lines += linesModifier;
        }
    }

    public static void GetPlayerTargetInRange(ref IDamagable target, int reach, Node startNode)
    {
        var keyX = startNode.KeyX;
        var keyY = startNode.KeyY;

        if (SearchTarget(ref target, true))
            return;
        else
            SearchTarget(ref target, false);

        bool SearchTarget(ref IDamagable target, bool isHorizontal)
        {
            var nodeXY = GetGrid().TryGetNode(keyX, keyY);

            for (int i = -reach; i <= reach; i++)
            {

                if (!isHorizontal)
                    nodeXY = GetGrid().TryGetNode(keyX, keyY + i);
                else
                    nodeXY = GetGrid().TryGetNode(keyX + i, keyY);

                if (GetTarget(ref nodeXY, ref target))
                    return true;

            }

            return false;
        }

        bool GetTarget(ref Node nodeXY, ref IDamagable target)
        {
            if (nodeXY != null)
            {
                var colliderXY = Physics2D.OverlapBox(nodeXY.WorldPosition, GetGrid().NodeSize * Vector2.one, 0, GetGrid().EnemyLayer);

                if (colliderXY != null)
                {
                    target = colliderXY.gameObject.GetComponent<IDamagable>();

                    if (target != null)
                    {
                        return true;
                    }
                }
            }

            return false;
        }
    }

    private static Node[] adjacentNodes = new Node[9];
    public static LayerMask PlayerLayerMask = LayerMask.GetMask("Player");
    public static LayerMask EnemyLayerMask = LayerMask.GetMask("Enemy");

    public static bool CanTriggerArcaneLink(Node node)
    {
        var grid = Grid.Instance;
        grid.GetAdjacenteNodes(node, ref adjacentNodes);
        int mages = 0;

        for (int i = 0; i < adjacentNodes.Length; i++)
        {
            if (adjacentNodes[i] != null && adjacentNodes[i].playerTowerInstance != null)
            {
                if (adjacentNodes[i].playerTowerInstance.TowerTag.Contains(CardTag.Caster))
                    mages++;
            }
        }

        if (mages >= 2)
            return true;

        return false;

    }
    public static void GetPlayerTowerInAdjacentNodes(Node node, ref List<TowerInstance> instances, bool includeTargetNode = false)
    {
        var grid = Grid.Instance;

        ClerNodes();

        grid.GetAdjacenteNodes(node, ref adjacentNodes);

        if (includeTargetNode && node.playerTowerInstance != null)
            instances.Add(node.playerTowerInstance);


        for (int i = 0; i < adjacentNodes.Length; i++)
        {
            if (adjacentNodes[i] != null && adjacentNodes[i].playerTowerInstance != null)
            {
                instances.Add(adjacentNodes[i].playerTowerInstance);
            }
        }
    }

    public static void GetEnemiesInAdjacentNodes(Node node, ref List<TowerInstance> instances, bool includeTargetNode = false)
    {
        var grid = Grid.Instance;

        ClerNodes();

        grid.GetAdjacenteNodes(node, ref adjacentNodes);

        if (includeTargetNode)
            GetEnemysInNode(ref node, ref instances);

        for (int i = 0; i < adjacentNodes.Length; i++)
        {
            if (adjacentNodes[i] != null)
            {
                GetEnemysInNode(ref adjacentNodes[i], ref instances);
            }
        }
    }

    public static void GetEnemysInNode(ref Node currentNode, ref List<TowerInstance> instances)
    {
        Collider2D[] boxes = Physics2D.OverlapBoxAll(currentNode.WorldPosition, Grid.Instance.NodeSize * Vector2.one, 0, EnemyLayerMask);

        if (boxes == null)
            return;

        for (int j = 0; j < boxes.Length; j++)
        {
            var enemy = boxes[j].gameObject.GetComponent<TowerInstance>();

            if (enemy == null)
                continue;

            if (enemy.alliance == Alliance.Enemy && enemy.IsAlive())
                instances.Add(enemy);
        }
    }

    private static void ClerNodes()
    {
        for (int i = 0; i < adjacentNodes.Length; i++)
            adjacentNodes[i] = null;
    }


}

using System;
using System.Collections;
using UnityEngine;


public class Board : MonoBehaviour
{
    struct PriorityNode
    {
        public int x;
        public int y;
        public int size; // 집합에 포함된 원소 수(나 + 자식노드)
        // 나중에 여기 마지막 이동에 대한 정보도 넣어야함

        public PriorityNode(int x, int y)
        {
            this.x = x;
            this.y = y;
            size = 1;
            // 나중에 여기 마지막 이동에 대한 정보도 넣어야함
        }
    }

    [SerializeField] Grid grid;

    const int width = 8;
    const int height = 8;

    Piece[,] board = new Piece[width, height];

    [SerializeField] Piece PiecePrefab;

    int[] consecutiveCounts = new int[width];
    bool[,] matchMask = new bool[width, height];

    PriorityNode[,] parent = new PriorityNode[width, height]; // 나중에 여기 마지막 이동에 대한 정보도 넣어야함

    void InitParents()
    {
        ResetParent();
    }

    void ResetParent()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                parent[x, y] = new PriorityNode(x, y); // 나중에 여기 마지막 이동에 대한 정보도 넣어야함
            }
        }
    }

    PriorityNode Find(int x, int y)
    {
        // 나중에 여기 마지막 이동에 대한 정보도 넣어야함

        if (x != parent[x, y].x || y != parent[x, y].y)
        {
            parent[x, y] = Find(parent[x, y].x, parent[x, y].y);
        }
        return parent[x, y];
    }

    void Union(int x1, int y1, int x2, int y2)
    {
        PriorityNode a = Find(x1, y1);
        PriorityNode b = Find(x2, y2);

        if (a.x == b.x && a.y == b.y) return;

        if (Cmp(a, b))
        {
            parent[b.x, b.y] = a;
            parent[b.x, b.y].size = a.size + b.size;
        }
        else
        {
            parent[a.x, a.y] = b;
            parent[a.x, a.y].size = a.size + b.size;
        }
    }

    bool Cmp(PriorityNode a, PriorityNode b)
    {
        if (a.y != b.y) return a.y < b.y;
        return a.x < b.x;
    }

    void CreatePiece(int x, int y, int level)
    {
        Vector3Int cell = new Vector3Int(x, y, 0);

        Vector3 pos = grid.GetCellCenterWorld(cell);

        board[x, y] = Instantiate(PiecePrefab, pos, Quaternion.identity, transform);
        board[x, y].SetColor(level);
    }

    bool Match()
    {
        bool isMatched = false;

        ResetParent();
        Array.Clear(matchMask, 0, matchMask.Length); // false로 초기화

        // 세로줄 매치 확인
        for (int i = 0; i < width; i++)
        {
            Array.Fill(consecutiveCounts, 1); // 1로 초기화
            for (int j = 1; j < height; j++)
            {
                if (board[i, j].level == board[i, j - 1].level)
                {
                    consecutiveCounts[j] = consecutiveCounts[j - 1] + 1;
                }
                else if (consecutiveCounts[j - 1] >= 3)
                {
                    isMatched = true;
                    int count = consecutiveCounts[j - 1];
                    for (int k = 0; k < count; k++)
                    {
                        matchMask[i, j - 1 - k] = true;
                        Union(i, j - 1, i, j - 1 - k);
                    }
                }
            }
            
            if (consecutiveCounts[height - 1] >= 3)
            {
                isMatched = true;
                int count = consecutiveCounts[height - 1];
                for (int k = 0; k < count; k++)
                {
                    matchMask[i, height - 1 - k] = true;
                    Union(i, height - 1, i, height - 1 - k);
                }
            }
        }

        //가로줄 매치 확인
        for (int i = 0; i < height; i++)
        {
            Array.Fill(consecutiveCounts, 1); // 1로 초기화
            for (int j = 1; j < width; j++)
            {
                if (board[j, i].level == board[j - 1, i].level)
                {
                    consecutiveCounts[j] = consecutiveCounts[j - 1] + 1;
                }
                else if (consecutiveCounts[j - 1] >= 3)
                {
                    isMatched = true;
                    int count = consecutiveCounts[j - 1];
                    for (int k = 0; k < count; k++)
                    {
                        matchMask[j - 1 - k, i] = true;
                        Union(j - 1, i, j - 1 - k, i);
                    }
                }
            }
            if (consecutiveCounts[width - 1] >= 3)
            {
                isMatched = true;
                int count = consecutiveCounts[width - 1];
                for (int k = 0; k < count; k++)
                {
                    matchMask[width - 1 - k, i] = true;
                    Union(width - 1, i, width - 1 - k, i);
                }
            }
        }
        return isMatched;
    }

    IEnumerator MergeMatchedPieces()
    {
        yield return new WaitForSeconds(3f);

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (matchMask[x, y])
                {
                    Color color = board[x, y].sprRenderer.color;
                    color.a = 0.5f;
                    board[x, y].sprRenderer.color = color;
                }
            }
        }

        yield return new WaitForSeconds(3f);

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (matchMask[x, y])
                {
                    if (x == parent[x, y].x && y == parent[x, y].y)
                    {
                        int nextLevel = board[x, y].level + 1;
                        Destroy(board[x, y].gameObject);
                        CreatePiece(x, y, nextLevel);
                    }
                    else
                    {
                        Destroy(board[x, y].gameObject);
                        board[x, y] = null;
                    }
                }
            }
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InitParents();

        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                int level = UnityEngine.Random.Range(0, 4);
                CreatePiece(i, j, level);
            }
        }

        Match();

        StartCoroutine(MergeMatchedPieces());
    }

    // Update is called once per frame
    void Update()
    {

    }
}

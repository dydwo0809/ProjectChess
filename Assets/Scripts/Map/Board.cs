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

    Vector3 cellSize;

    Piece[,] board = new Piece[width, height];

    [SerializeField] Piece[] PiecePrefabs;
    [SerializeField] Transform ChessBoard;
    [SerializeField] GameObject BlackCellPrefab;
    [SerializeField] GameObject WhiteCellPrefab;

    int[] consecutiveCounts = new int[Mathf.Max(width, height)];
    bool[,] matchMask = new bool[width, height];

    PriorityNode[,] parent = new PriorityNode[width, height]; // 나중에 여기 마지막 이동에 대한 정보도 넣어야함

    bool isAutoProcessing = false;
    bool isSwapping = false;

    float dropDurationPerCell = 0.1f;
    float swapDuration = 0.1f;
    float mergeDuration = 0.3f;

    int movingPieceCount = 0;

    Vector3Int selectedCell;
    bool isDragging = false;

    Vector3 dragStartPos;
    Vector3 dragStartCellCenterPos;
    Vector3 dragOffset;

    float minBoardX;
    float maxBoardX;
    float minBoardY;
    float maxBoardY;

    [SerializeField] GameObject cellIndicator;

    bool CheckBoardRange(int x, int y)
    {
        return (0 <= x && x < width) && (0 <= y && y < height);
    }

    bool CanMerge(Piece p1, Piece p2)
    {
        if (p1.Tier == Piece.maxTier || p2.Tier == Piece.maxTier) return false;

        return p1.Type == p2.Type && p1.Tier == p2.Tier;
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
            a.size += b.size;
            parent[a.x, a.y] = a; // a는 복사본이라 루트에 따로 다시 저장해야함
            parent[b.x, b.y] = a;

        }
        else
        {
            b.size += a.size;
            parent[a.x, a.y] = b;
            parent[b.x, b.y] = b; // b는 복사본이라 루트에 따로 다시 저장해야함

        }
    }

    bool Cmp(PriorityNode a, PriorityNode b)
    {
        if (a.y != b.y) return a.y < b.y;
        return a.x < b.x;
    }

    void SetBackgroundCell(int x, int y)
    {
        Vector3Int cell = new Vector3Int(x, y, 0);

        Vector3 pos = grid.GetCellCenterWorld(cell);

        GameObject obj;
        if ((x + y) % 2 == 0)
        {
            obj = Instantiate(WhiteCellPrefab, pos, Quaternion.identity, ChessBoard);
        }
        else
        {
            obj = Instantiate(BlackCellPrefab, pos, Quaternion.identity, ChessBoard);
        }
        SpriteRenderer spr = obj.GetComponent<SpriteRenderer>();
        spr.sortingOrder = -1;
    }

    void CreatBackgroundCell()
    {
        for (int x = 0; x < width; x++)
        {
            for (int  y = 0; y < height; y++)
            {
                SetBackgroundCell(x, y);
            }
        }
    }

    void CreatePiece(int x, int y, int type, int interval = 0)
    {
        Vector3Int cell = new Vector3Int(x, y + interval, 0);

        Vector3 pos = grid.GetCellCenterWorld(cell);

        board[x, y] = Instantiate(PiecePrefabs[type], pos, Quaternion.identity, transform);
        board[x, y].SetColor(0);
        StartCoroutine(CoMovePiece(board[x, y], x, y, dropDurationPerCell * interval));
    }

    void CreateRandomPiece(int x, int y, int interval)
    {
        int type = UnityEngine.Random.Range(0, 6); // 지금은 킹도 임의 생성, 나중엔 하나만 생성
        CreatePiece(x, y, type, interval);
    }

    void ClearBoard()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (board[x, y] != null)
                {
                    Destroy(board[x, y].gameObject);
                    board[x, y] = null;
                }
            }
        }

        // 앞에부터 삭제하면 앞으로 땡겨지면서 문제 생김
        for (int i = ChessBoard.childCount - 1; i >= 0; i--)
        {
            Destroy(ChessBoard.GetChild(i).gameObject);
        }

        Array.Clear(matchMask, 0, matchMask.Length);
        Array.Clear(consecutiveCounts, 0, consecutiveCounts.Length);
        ResetParent();

        movingPieceCount = 0;
        isAutoProcessing = false;
        isSwapping = false;
    }

    void Init()
    {
        ClearBoard();

        CreatBackgroundCell();

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                CreateRandomPiece(x, y, height);
            }
        }
    }

    bool Match()
    {
        bool isMatched = false;

        ResetParent();
        Array.Clear(matchMask, 0, matchMask.Length); // false로 초기화

        // 세로줄 매치 확인
        for (int x = 0; x < width; x++)
        {
            Array.Fill(consecutiveCounts, 1); // 1로 초기화
            for (int y = 1; y < height; y++)
            {
                if (CanMerge(board[x, y], board[x, y - 1]))
                {
                    consecutiveCounts[y] = consecutiveCounts[y - 1] + 1;
                }
                else if (consecutiveCounts[y - 1] >= 3)
                {
                    isMatched = true;
                    int count = consecutiveCounts[y - 1];
                    for (int k = 0; k < count; k++)
                    {
                        matchMask[x, y - 1 - k] = true;
                        Union(x, y - 1, x, y - 1 - k);
                    }
                }
            }

            if (consecutiveCounts[height - 1] >= 3)
            {
                isMatched = true;
                int count = consecutiveCounts[height - 1];
                for (int k = 0; k < count; k++)
                {
                    matchMask[x, height - 1 - k] = true;
                    Union(x, height - 1, x, height - 1 - k);
                }
            }
        }

        //가로줄 매치 확인
        for (int y = 0; y < height; y++)
        {
            Array.Fill(consecutiveCounts, 1); // 1로 초기화
            for (int x = 1; x < width; x++)
            {
                if (CanMerge(board[x, y], board[x - 1, y]))
                {
                    consecutiveCounts[x] = consecutiveCounts[x - 1] + 1;
                }
                else if (consecutiveCounts[x - 1] >= 3)
                {
                    isMatched = true;
                    int count = consecutiveCounts[x - 1];
                    for (int k = 0; k < count; k++)
                    {
                        matchMask[x - 1 - k, y] = true;
                        Union(x - 1, y, x - 1 - k, y);
                    }
                }
            }
            if (consecutiveCounts[width - 1] >= 3)
            {
                isMatched = true;
                int count = consecutiveCounts[width - 1];
                for (int k = 0; k < count; k++)
                {
                    matchMask[width - 1 - k, y] = true;
                    Union(width - 1, y, width - 1 - k, y);
                }
            }
        }
        return isMatched;
    }

    IEnumerator CoMovePiece(Piece piece, int x, int y, float moveDuration)
    {
        movingPieceCount++;

        Vector3 targetPos = grid.GetCellCenterWorld(new Vector3Int(x, y, 0));

        Vector3 startPos = piece.transform.position;
        float t = 0f;

        while (t < moveDuration)
        {
            t += Time.deltaTime;
            piece.transform.position = Vector3.Lerp(startPos, targetPos, t / moveDuration);

            yield return null;
        }

        piece.transform.position = targetPos;

        movingPieceCount--;
    }

    IEnumerator CoConsumePiece(int x, int y, PriorityNode root, float duration)
    {
        board[x, y].sprRenderer.sortingOrder = -1;
        Color color = board[x, y].sprRenderer.color;
        color.a = 0.5f;
        board[x, y].sprRenderer.color = color;
        yield return StartCoroutine(CoMovePiece(board[x, y], root.x, root.y, duration));
        Destroy(board[x, y].gameObject);
        board[x, y] = null;
    }

    IEnumerator CoMergeMatchedPieces()
    {
        // 바로 머지되면 어색해서 넣어둔 잠깐의 대기 시간
        // 나중에 매치시 잠깐 깜빡인다거나 하는거 추가하면 변경
        yield return new WaitForSeconds(0.5f);

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (matchMask[x, y])
                {
                    PriorityNode root = Find(x, y);

                    if (x == root.x && y == root.y)
                    {
                        if (root.size > 3)
                        {
                            GameManager.Instance.AddSwapCount(root.size - 3);
                        }
                        board[x, y].Upgrade();
                    }
                    else
                    {
                        StartCoroutine(CoConsumePiece(x, y, root, mergeDuration));
                    }
                }
            }
        }
        while (movingPieceCount > 0)
        {
            yield return null;
        }
    }

    IEnumerator CoDropPieces()
    {
        for (int x = 0; x < width; x++)
        {
            int pointerNull = 0;
            int pointerPiece = 0;

            while (pointerNull < height && pointerPiece < height)
            {
                if (board[x, pointerNull] != null)
                {
                    pointerNull++;
                    continue;
                }
                if (board[x, pointerPiece] == null)
                {
                    pointerPiece++;
                    continue;
                }
                if (pointerNull >= pointerPiece)
                {
                    pointerPiece = pointerNull + 1;
                    continue;
                }
                Piece piece = board[x, pointerPiece];

                board[x, pointerNull] = piece;
                board[x, pointerPiece] = null;

                float moveDuration = dropDurationPerCell * (pointerPiece - pointerNull);
                StartCoroutine(CoMovePiece(piece, x, pointerNull, moveDuration));

                pointerNull++;
                pointerPiece++;
            }

            while (pointerNull < height && board[x, pointerNull] != null) pointerNull++;

            int interval = height - pointerNull;
            while (pointerNull < height)
            {
                CreateRandomPiece(x, pointerNull, interval);
                pointerNull++;
            }
        }

        while (movingPieceCount > 0)
        {
            yield return null;
        }
    }

    IEnumerator CoMatchingProcess()
    {
        if (isAutoProcessing) yield break;
        isAutoProcessing = true;

        // 움직이는 블록 없을때까지 대기하는 기능 여기보다는 이거 호출하는 부분에서 대기하고 호출하는게 의미상 맞는거 같아서 옮김

        while (Match())
        {
            yield return StartCoroutine(CoMergeMatchedPieces());
            yield return StartCoroutine(CoDropPieces());
        }

        isAutoProcessing = false;
    }

    IEnumerator CoGameStart()
    {
        isAutoProcessing = true;

        Init();

        while (movingPieceCount > 0)
        {
            yield return null;
        }

        isAutoProcessing = false;

        yield return StartCoroutine(CoMatchingProcess());
    }

    // 매치 되는거 없어도 스왑 가능
    IEnumerator CoSwapPiece(int x1, int y1, int x2, int y2)
    {
        if (isSwapping) yield break;
        isSwapping = true;

        UIManager.Instance.SetSwapCountText(GameManager.Instance.SwapCount);

        Piece temp = board[x1, y1];
        board[x1, y1] = board[x2, y2];
        board[x2, y2] = temp;

        StartCoroutine(CoMovePiece(board[x1, y1], x1, y1, swapDuration));
        StartCoroutine(CoMovePiece(board[x2, y2], x2, y2, swapDuration));

        while (movingPieceCount > 0)
        {
            yield return null;
        }

        yield return StartCoroutine(CoMatchingProcess());

        GameManager.Instance.UseSwap();
        isSwapping = false;
    }

    Vector3 ClampBoard(Vector3 pos)
    {
        return new Vector3(Mathf.Clamp(pos.x, minBoardX, maxBoardX), Mathf.Clamp(pos.y, minBoardY, maxBoardY), 0);
    }

    public void GameStart()
    {
        StopAllCoroutines();
        StartCoroutine(CoGameStart());
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cellIndicator.gameObject.SetActive(false);

        minBoardX = grid.GetCellCenterWorld(new Vector3Int(0, 0, 0)).x;
        minBoardY = grid.GetCellCenterWorld(new Vector3Int(0, 0, 0)).y;
        maxBoardX = grid.GetCellCenterWorld(new Vector3Int(width - 1, height - 1, 0)).x;
        maxBoardY = grid.GetCellCenterWorld(new Vector3Int(width - 1, height - 1, 0)).y;

        cellSize = grid.cellSize;
    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.Instance.State != GameManager.GameState.Puzzle) return;
        if (isAutoProcessing || isSwapping) return;

        Vector3Int gridPos = grid.WorldToCell(InputManager.Instance.MousePos);
        cellIndicator.gameObject.SetActive(CheckBoardRange(gridPos.x, gridPos.y));

        if (CheckBoardRange(gridPos.x, gridPos.y) && !InputManager.Instance.IsMousePressed)
        {
            cellIndicator.transform.position = grid.GetCellCenterWorld(gridPos);
        }
        
        if (InputManager.Instance.IsMouseDown)
        {
            if (!CheckBoardRange(gridPos.x, gridPos.y))
                return;

            selectedCell = gridPos;
            isDragging = true;
            dragStartPos = InputManager.Instance.MousePos;
            dragOffset = Vector3.zero;
            board[selectedCell.x, selectedCell.y].sprRenderer.sortingOrder = 1;
            dragStartCellCenterPos = grid.GetCellCenterWorld(selectedCell);
        }
        if (InputManager.Instance.IsMousePressed && isDragging)
        {
            Vector3 currPos = InputManager.Instance.MousePos;
            dragOffset = currPos - dragStartPos;
            if (Mathf.Abs(dragOffset.x) > Mathf.Abs(dragOffset.y))
            {
                dragOffset = new Vector3(Mathf.Clamp(dragOffset.x, -cellSize.x, cellSize.x), 0, 0);
            }
            else
            {
                dragOffset = new Vector3(0, Mathf.Clamp(dragOffset.y, -cellSize.y, cellSize.y), 0);
            }
            board[selectedCell.x, selectedCell.y].transform.position = ClampBoard(dragStartCellCenterPos + dragOffset);

        }
        if (InputManager.Instance.IsMouseUp && isDragging)
        {
            cellIndicator.gameObject.SetActive(false);
            board[selectedCell.x, selectedCell.y].sprRenderer.sortingOrder = 0;
            isDragging = false;

            Vector3Int dragEndPos = grid.WorldToCell(ClampBoard(dragStartCellCenterPos + dragOffset));
            if (selectedCell.x == dragEndPos.x &&  selectedCell.y == dragEndPos.y)
            {
                board[selectedCell.x, selectedCell.y].transform.position = dragStartCellCenterPos;
            }
            else 
            {
                if (GameManager.Instance.HasRemainingSwapCount())
                {
                    StartCoroutine(CoSwapPiece(selectedCell.x, selectedCell.y, dragEndPos.x, dragEndPos.y));
                }
            }
        }
    }
}

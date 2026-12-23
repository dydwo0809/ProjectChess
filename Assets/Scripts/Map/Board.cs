using UnityEngine;

public class Board : MonoBehaviour
{
    [SerializeField] Grid grid;

    const int rows = 8;
    const int cols = 8;

    GameObject[,] board = new GameObject[rows, cols];

    [SerializeField] GameObject PiecePrefab;

    void CreatePiece(int x, int y)
    {
        Vector3Int cell = new Vector3Int(x, y, 0);

        Vector3 pos = grid.GetCellCenterWorld(cell);

        board[x, y] = Instantiate(PiecePrefab, pos, Quaternion.identity, transform);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                CreatePiece(i, j);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

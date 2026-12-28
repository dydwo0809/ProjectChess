using UnityEngine;

public class Piece : MonoBehaviour
{
    public int level; // 기물 종류가 없어서 임시로 만든것 일단 이걸로 구분
    public SpriteRenderer sprRenderer;

    static public Color[] tempColor =
    {
        Color.red,                              // 빨강
        new Color(1f, 0.5f, 0f),               // 주황
        Color.yellow,                           // 노랑
        Color.green,                            // 초록
        Color.blue,                             // 파랑
        new Color(0.29f, 0f, 0.51f),            // 남색
        new Color(0.56f, 0f, 1f)                // 보라
    };

    public void SetColor(int colorNum)
    {
        level = colorNum;
        sprRenderer.color = tempColor[level];
    }

    public void Upgrade()
    {
        level++;
        SetColor(level);
    }

    void Awake()
    {
        sprRenderer = GetComponent<SpriteRenderer>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

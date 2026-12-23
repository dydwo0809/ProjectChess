using UnityEngine;

public class Piece : MonoBehaviour
{
    public int num; // 기물 종류가 없어서 임시로 만든것 일단 이걸로 구분
    public SpriteRenderer sprRenderer;

    Color[] tempColor =
    {
        Color.red,
        Color.green,
        Color.blue,
    };

    void Awake()
    {
        sprRenderer = GetComponent<SpriteRenderer>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int num = Random.Range(0, 3);
        sprRenderer.color = tempColor[num];
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

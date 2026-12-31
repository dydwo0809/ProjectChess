using UnityEngine;

public class Knight : Piece
{
    protected override void Awake()
    {
        base.Awake();
        Type = PieceType.Knight;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        base.Start();
        isAttackPiece = true;
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
    }
}

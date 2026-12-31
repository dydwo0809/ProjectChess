using UnityEngine;

public class Piece : MonoBehaviour
{
    public enum PieceType
    {
        Pawn,
        Knight,
        Bishop,
        Rook,
        Queen,
        King,
        Max
    }

    public PieceType Type { get; protected set; } // 자식은 변경 가능
    public int Tier;
    public static int maxTier = 3;

    public int AttackDamage;
    public float AttackSpeed;
    float attackInterval;
    float attackTimer;
    public int RequiredAttackCount;

    bool isAttackPiece;

    public SpriteRenderer sprRenderer;
    [SerializeField] Projectile BasicAttackProjectilePrefab;

    static public Color[] tempColor =
    {
         Color.red,                       // Tier 1 - 빨강
        new Color(1f, 0.5f, 0f),        // Tier 2 - 주황
        new Color(0.1f, 0.8f, 0.2f),   // Tier 3 - 초록
        Color.blue                       // Tier 4 - 파랑
    };

    public void SetColor(int tier)
    {
        sprRenderer.color = tempColor[tier];
    }

    public void Upgrade()
    {
        Tier++;
       SetColor(Tier);
    }

    protected virtual void BasicAttack(Monster target)
    {
        Projectile bullet = Instantiate(BasicAttackProjectilePrefab, transform.position, Quaternion.identity);
        bullet.Init(target, AttackDamage);
    }

    protected virtual void CastSkill()
    {

    }

    protected virtual void Awake()
    {
        sprRenderer = GetComponent<SpriteRenderer>();
        Tier = 0;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        AttackDamage = 1;
        AttackSpeed = 0.2f;
        attackInterval = AttackSpeed != 0 ? 1f / AttackSpeed : 9999f;
        attackTimer = 0;
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        attackTimer += Time.deltaTime;
        if (attackTimer >= attackInterval)
        {
            Monster target = FindFirstObjectByType<Monster>();

            if (target == null)
                return;

            attackTimer = 0;
            BasicAttack(target);
        }
    }
}

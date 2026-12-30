using UnityEngine;

public class Monster : MonoBehaviour
{
    [SerializeField] float _speed = 2.5f;
    [SerializeField] float _arriveDistance = 0.05f;
    [SerializeField] int _maxHp = 10;

    MonsterSpawner _spawner;
    Transform[] _waypoints;
    // 불필요한 자기 자신의 transform 저장 제거 - 용재
    int _next;
    int _hp;

    public bool IsDead { get; private set; } // 몬스터 사망 여부 추가 - 용재

    public void Init(MonsterSpawner spawner, Transform[] waypoints)
    {
        _spawner = spawner;
        _waypoints = waypoints;
        _next = 0;
        _hp = _maxHp;
        IsDead = false;
    }

    public void Move()
    {
        Vector3 targetPos = _waypoints[_next].position;
        float step = _speed * Time.deltaTime;

        Vector3 movePos = Vector3.MoveTowards(transform.position, targetPos, step);
        transform.position = movePos;
        float distSqr = (targetPos - movePos).sqrMagnitude; // 루트 연산 제거 - 용재

        if (distSqr > _arriveDistance * _arriveDistance)
        {                 
            return;
        }
        _next++;

        TakeDamage(4); //위치 도착마다 4데미지 확인용

        //TakeDamage에서 죽어서 비활성화 하더라도 뒷부분이 여전히 실행될 수 있음 - 용재

        if (!IsDead && _next >= _waypoints.Length) //죽었는지 확인 추가 - 용재
        {
            Arrive();
        }
    }

    void Arrive()
    {
        GameManager.Instance.LoseLife();
        Die(); // 통일 그냥 되돌리는게 아니라 죽여서 몬스터가 사라질 떄 상황을 통일 - 용재
    }

    public void TakeDamage(int damage)
    {
        if (IsDead)
        {
            return;
        }

        _hp -= damage;

        if(_hp <= 0)
        {
            Die();
        }
    }

    public void Die()
    {
        IsDead = true;
        _spawner.ReturnMonster(this);
    }

    void Update()
    {
        Move();
    }
}
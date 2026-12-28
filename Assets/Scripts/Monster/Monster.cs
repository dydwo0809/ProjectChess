using UnityEngine;

public class Monster : MonoBehaviour
{
    [SerializeField] float _speed = 2.5f;
    [SerializeField] float _arriveDistance = 0.05f;
    [SerializeField] int _maxHp = 10;

    MonsterSpawner _spawner;
    Transform[] _waypoints;
    Transform _transform;
    int _next;
    int _hp;

    public void Init(MonsterSpawner spawner, Transform[] waypoints)
    {
        _spawner = spawner;
        _waypoints = waypoints;
        _next = 0;
        _hp = _maxHp;
        _transform = transform;
    }

    public void Move()
    {
        Vector3 targetPos = _waypoints[_next].position;
        float step = _speed * Time.deltaTime;

        Vector3 movePos = Vector3.MoveTowards(_transform.position, targetPos, step);
        _transform.position = movePos;
        float distance = Vector3.Distance(movePos, targetPos);

        if (distance > _arriveDistance)
        {                 
            return;
        }
        _next++;

        //TakeDamage(5); //위치 도착마다 5데미지 확인용

        if (_next >= _waypoints.Length)
        {
            Arrive();
        }
    }

    void Arrive()
    {
        GameManager.Instance.LoseLife();
        _spawner.ReturnMonster(this);
    }

    public void TakeDamage(int damage)
    {
        if (!gameObject.activeSelf)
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
        _spawner.ReturnMonster(this);
    }

    void Update()
    {
        Move();
    }
}
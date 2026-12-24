using UnityEngine;

public class Monster : MonoBehaviour
{
    [SerializeField] float _speed = 2.5f;

    MonsterSpawner _spawner;
    Transform[] _waypoints;
    int _next;

    public void Init(MonsterSpawner spawner, Transform[] waypoints)
    {
        _spawner = spawner;
        _waypoints = waypoints;
        _next = 0;
        transform.position = _waypoints[0].position; //수정해야할것 (시작 위치를 웨이포인트의 0번으로 지정하면 웨이포인트 0번이 의미가 없음 그건 그냥 웨이포인트가 아니라 스폰 포인트임, 그리고 지금 그것도 제대로 안된다고 함 시작 하자마자 1번 웨이포인트로 순간이동 하는 버그가 있다고 함)
    }

    public void Move()
    {
        Vector3 target = _waypoints[_next].position; // 이름이 맘에 안듦. targetPos 또는 targetPosition으로 해주삼
        float step = _speed * Time.deltaTime;
        float distance = Vector3.Distance(transform.position, target);

        if (distance > step) // 이렇게 하면 도착 여부가 매 프레임마다 다른 기준으로 결정됨. step이 아니라 고정된 값으로 도착 여부를 판단해야 함
        {
            transform.position = Vector3.MoveTowards(transform.position, target, step);
            return;
        }

        transform.position = target;
        _next++;

        if (_next >= _waypoints.Length)
        {
            Arrive();
        }
    }

    void Arrive()
    {
        _spawner.ReturnMonster(this);
    }

    void Update()
    {
        Move();
    }
}
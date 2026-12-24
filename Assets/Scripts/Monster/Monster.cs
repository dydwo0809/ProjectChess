using UnityEngine;

public class Monster : MonoBehaviour
{
    [SerializeField] float _speed = 2.5f;
    [SerializeField] float _arriveDistance = 0.05f;

    MonsterSpawner _spawner;
    Transform[] _waypoints;
    int _next;

    public void Init(MonsterSpawner spawner, Transform[] waypoints)
    {
        _spawner = spawner;
        _waypoints = waypoints;
        _next = 0;
        
    }

    public void Move()
    {
        Vector3 targetPos = _waypoints[_next].position;
        float step = _speed * Time.deltaTime;

        transform.position = Vector3.MoveTowards(transform.position, targetPos, step);
        float distance = Vector3.Distance(transform.position, targetPos);

        if (distance > _arriveDistance)
        {
            return;
        }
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
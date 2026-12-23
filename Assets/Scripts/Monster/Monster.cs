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
        transform.position = _waypoints[0].position;
    }

    public void Move()
    {
        Vector3 target = _waypoints[_next].position;
        float step = _speed * Time.deltaTime;
        float distance = Vector3.Distance(transform.position, target);

        if (distance > step)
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
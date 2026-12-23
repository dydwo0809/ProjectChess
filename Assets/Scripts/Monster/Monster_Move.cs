using UnityEngine;

public class Monster_Move : MonoBehaviour
{
    [SerializeField] float _speed = 2.5f;
    [SerializeField] Transform[] _waypoints = null;

    int _next = 0;

    
    void Start()
    {
        transform.position = _waypoints[0].position;
        
    }
    public void Move()
    {
        if (_next >= _waypoints.Length)
        {
            return;
        }

        Vector3 target = _waypoints[_next].position;
        transform.position = Vector3.MoveTowards(transform.position, target, _speed * Time.deltaTime);

        if (transform.position == target)
        {
            _next++;
        }
    }

    void Update()
    {
        Move();
    }
}

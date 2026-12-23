using UnityEngine;

public class Monster : MonoBehaviour
{
    [SerializeField] float _speed = 2.5f;
    Transform[] _waypoints;

    int _next;


    public void Init(Transform[] waypoints)
    {
        _waypoints = waypoints;
        _next = 0; //
        transform.position = _waypoints[0].position;
        
    }
  
    public void Move()
    {
        if (_next >= _waypoints.Length) //스폰과 이동의 차이가 없음 스폰 따로 이동 따로 
        {
            gameObject.SetActive(false);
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

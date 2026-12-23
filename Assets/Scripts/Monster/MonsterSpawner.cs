using System.Collections.Generic;
using UnityEngine;

public class MonsterSpawner : MonoBehaviour
{
    [SerializeField] Monster _monsterPrefab;
    [SerializeField] Transform[] _waypoints;
    [SerializeField] int _monsterCount = 10;
    [SerializeField] float _spawnTime = 0.1f;

    int _spawned = 0;
    float _timer = 0f;
    List<Monster> _monsters = new List<Monster>();
    
    // Update is called once per frame
    void Update()   //코루틴으로 바꿀 예정 
    {
        if (_spawned >= _monsterCount)
        {
            return;
        }

        _timer += Time.deltaTime;

        if (_timer > _spawnTime)
        {
            _timer = 0f;
            SpawnMonster();
        }
    }

    public void SpawnMonster()
    {
        Monster monster = GetMonster();
        monster.Init(_waypoints);
        _spawned++;
    }

    Monster GetMonster()
    {
        return GetMonster();
    }
}

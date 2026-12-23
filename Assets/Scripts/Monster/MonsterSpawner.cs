using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class MonsterSpawner : MonoBehaviour
{
    [SerializeField] Monster _monsterPrefab;
    [SerializeField] Transform[] _waypoints;
    [SerializeField] int _monsterCount = 10;
    [SerializeField] float _spawnTime = 0.1f;

    int _spawned = 0;
    Queue<Monster> _pool = new Queue<Monster>();

    private void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        WaitForSeconds wait = new WaitForSeconds(_spawnTime);

        while (_spawned < _monsterCount)
        {
            SpawnMonster();
            yield return wait;
        }
    }

    public void SpawnMonster()
    {
        Monster monster = GetMonster();
        monster.Init(this, _waypoints);
        _spawned++;
    }

    Monster GetMonster()
    {
        if (_pool.Count > 0)
        {
            Monster monster = _pool.Dequeue();
            monster.gameObject.SetActive(true);
            return monster;
        }

        return Instantiate(_monsterPrefab);
    }

    public void ReturnMonster(Monster monster)
    {
        monster.gameObject.SetActive(false);
        _pool.Enqueue(monster);
    }
}
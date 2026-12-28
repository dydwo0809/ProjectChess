using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class MonsterSpawner : MonoBehaviour
{
    [SerializeField] Monster _monsterPrefab;
    [SerializeField] Transform _spawnPoint;
    [SerializeField] Transform[] _waypoints;
    [SerializeField] int _monsterCount;
    [SerializeField] float _spawnTime;
    [SerializeField] int _groupSize;
    [SerializeField] float _restTime;

    int _spawned = 0;
    Queue<Monster> _pool = new Queue<Monster>();

    private void Start()  
    {
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        WaitForSeconds wait = new WaitForSeconds(_spawnTime);
        WaitForSeconds rest = new WaitForSeconds(_restTime);

        while (_spawned < _monsterCount)
        {
            SpawnMonster();
            yield return wait;
            if(_spawned % _groupSize  == 0)
            {
                yield return rest;
            }
        }
    }

    public void SpawnMonster()
    {
        Monster monster = GetMonster();
        monster.transform.position = _spawnPoint.position;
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
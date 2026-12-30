using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class MonsterSpawner : MonoBehaviour
{
    [SerializeField] Monster _monsterPrefab;
    [SerializeField] Transform _spawnPoint;
    [SerializeField] Transform[] _waypoints;
    [SerializeField] float _spawnTime;
    [SerializeField] int _groupSize;
    [SerializeField] float _restTime;

    // 몬스터 스폰에 대한 정보는 GameManager보다는 스포너가 가지고 있는게 맞음 - 용재
    [SerializeField] int _firstMonsterCount = 20;
    [SerializeField] int _addMonsterCount = 10;

    Queue<Monster> _pool = new Queue<Monster>();

    int _alive;

    public void StartSpawn(int round) // 스폰할 마릿수가 아닌 웨이브 정보를 받아 몬스터 스폰 - 용재
    {
        int count = _firstMonsterCount + _addMonsterCount * (round - 1); // 라운드는 1부터 시작하니 round - 1로 변경 - 용재
        _alive = count;
        StartCoroutine(SpawnRoutine(count));
    }

    IEnumerator SpawnRoutine(int count)
    {
        WaitForSeconds wait = new WaitForSeconds(_spawnTime);
        WaitForSeconds rest = new WaitForSeconds(_restTime);

        int spawned = 0;

        while (spawned < count)
        {
            SpawnMonster();
            spawned++;
            yield return wait;
            if(spawned % _groupSize  == 0)
            {
                yield return rest;
            }
        }
        while(_alive > 0)
        {
            yield return null;
        }

        GameManager.Instance.EndWave();
    }

    public void SpawnMonster()
    {
        Monster monster = GetMonster();
        monster.transform.position = _spawnPoint.position;
        monster.Init(this, _waypoints);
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
        _alive--;
    }
}
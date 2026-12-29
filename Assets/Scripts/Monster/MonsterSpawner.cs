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

    Queue<Monster> _pool = new Queue<Monster>();

    int _alive;

    public void StartSpawn(int count)  
    {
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

    void OnGUI() //임시
    { //임시
        GUI.skin.box.fontSize = 40; //임시
        GUI.Box(new Rect(200, 90, 400, 60), "남은 몬스터 : " + _alive); //임시
    } //임시
}
using UnityEngine;
using UnityEngine.InputSystem; //임시

public class GameManager : MonoBehaviour
{

    enum GameState {Puzzle, Battle, Win, Lose}
    public static GameManager Instance;
    [SerializeField] int _baseSwapCount = 30;
    [SerializeField] int _maxLife = 5;
    [SerializeField] MonsterSpawner _spawner;
    [SerializeField] int _firstMonsterCount = 20;
    [SerializeField] int _addMonsterCount = 10;
    [SerializeField] int _maxWave = 10;

    int _swapCount;
    int _life;
    int _wave;

    Rect _startButton = new Rect(200, 160, 400, 60); //임시
    bool _canStart = true; //임시

    void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        _swapCount = _baseSwapCount;

        _life = _maxLife;
    }

    void Start() //임시
    {
      
    } 

    void Update() //임시
    { 
        Vector2 mousePos = Mouse.current.position.ReadValue(); 
        mousePos.y = Screen.height - mousePos.y; 
        if (_canStart && Mouse.current.leftButton.wasPressedThisFrame && _startButton.Contains(mousePos)) 
        { 
            _canStart = false; 
            StartWave(); 
        } 
    } 

    public void StartWave()
    {
        int count = _firstMonsterCount + _addMonsterCount * _wave;
        _spawner.StartSpawn(count);
    }

    public void EndWave()
    {
        _wave++;
        if(_wave >= _maxWave)
        {
            return;
        }
        _swapCount = _baseSwapCount;
        _canStart = true; //임시
        //StartWave(); //강제 웨이브 시작 임시 
    }

    void OnGUI() //임시
    { //임시
        GUI.skin.box.fontSize = 40; //임시
        GUI.Box(new Rect(200, 20, 400, 60), "웨이브 : " + (_wave + 1)); //임시
        GUI.Box(new Rect(200, 230, 400, 60), "기물 이동 횟수 : " + _swapCount); //임시
        if (_canStart) //임시
        { //임시
            GUI.Box(_startButton, "웨이브 시작"); //임시
        } //임시
    } //임시

    public bool UseSwap()
    {
        if (_swapCount <= 0)
        {
            return false;
        }

        _swapCount--;
        return true;
    }

    public void LoseLife()
    {

        if (_life <= 0)
        {
            return;
        }
        _life--;

        Debug.Log(_life); //임시
    }
}

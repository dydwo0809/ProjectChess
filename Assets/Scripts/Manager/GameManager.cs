using UnityEngine;
//using UnityEngine.InputSystem; //임시

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; } // 외부에서 변경할 수 없도록 - 용재

    public enum GameState {Puzzle, Battle, Win, Lose} // public으로 변경 - 용재
    
    [SerializeField] int _baseSwapCount = 30;
    [SerializeField] int _maxLife = 5;
    [SerializeField] MonsterSpawner _spawner;
    
    [SerializeField] int _maxWave = 10;

    public int SwapCount { get; private set; } // 외부에서 값을 읽을 수 있게 수정, 변경은 불가 - 용재
    int _life;
    int _wave;

    public GameState State;

    [SerializeField] Board _board;

    // Rect _startButton = new Rect(200, 160, 400, 60); //임시
    // bool _canStart = true; //임시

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
        SwapCount = _baseSwapCount;

        _life = _maxLife;
        State = GameState.Puzzle;
    }

    void Start()
    {
        _board.GameStart();
    }

    //void Update() //임시
    //{ 
    //    Vector2 mousePos = Mouse.current.position.ReadValue(); 
    //    mousePos.y = Screen.height - mousePos.y; 
    //    if (_canStart && Mouse.current.leftButton.wasPressedThisFrame && _startButton.Contains(mousePos)) 
    //    { 
    //        _canStart = false; 
    //        StartWave(); 
    //    } 
    //} 

    public void StartWave()
    {
        State = GameState.Battle;
        _spawner.StartSpawn(_wave); // 스폰할 마릿수가 아닌 웨이브 정보만 전달 - 용재
    }

    public void EndWave()
    {
        State = GameState.Puzzle;
        _wave++;
        if(_wave >= _maxWave)
        {
            return;
        }
        SwapCount = _baseSwapCount;
        //_canStart = true; //임시
        //StartWave(); //강제 웨이브 시작 임시 
    }

    //void OnGUI() //임시
    //{ //임시
    //    GUI.skin.box.fontSize = 40; //임시
    //    GUI.Box(new Rect(200, 20, 400, 60), "웨이브 : " + (_wave + 1)); //임시
    //    GUI.Box(new Rect(200, 230, 400, 60), "기물 이동 횟수 : " + SwapCount); //임시
    //    if (_canStart) //임시
    //    { //임시
    //        GUI.Box(_startButton, "웨이브 시작"); //임시
    //    } //임시
    //} //임시

    // 스왑 가능한지 확인하는 기능 따로 분리
    public bool HasRemainingSwapCount() 
    {
        return SwapCount > 0;
    }

    // 스왑 가능한지 확인하는 부분 따로 분리
    public void UseSwap()
    {
        if (!HasRemainingSwapCount()) // board에서 호출할 때 확인하긴 할건데 보험용으로 여기서도 확인
        {
            Debug.LogWarning("스왑이 안되는데 UseSwap 함수를 호출함");
            return;
        }
        SwapCount--;
        if (!HasRemainingSwapCount())
        {
            StartWave();
        }
    }

    public void LoseLife()
    {

        if (_life <= 0)
        {
            State = GameState.Lose;
            return;
        }
        _life--;
    }
}

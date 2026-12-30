using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; } // 외부에서 변경할 수 없도록 - 용재

    public enum GameState {Puzzle, Battle, Win, Lose} // public으로 변경 - 용재
    
    [SerializeField] int _baseSwapCount = 30;
    [SerializeField] int _maxLife = 5;
    [SerializeField] MonsterSpawner _spawner;
    
    [SerializeField] int _maxRound = 10;

    public int SwapCount { get; private set; } // 외부에서 값을 읽을 수 있게 수정, 변경은 불가 - 용재
    int _life;
    int _round; // wave -> round 변경

    public GameState State;

    [SerializeField] Board _board;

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
        _round = 1;
        _life = _maxLife;
        State = GameState.Puzzle;
    }

    void Start()
    {
        _board.GameStart();
        UIManager.Instance.SetSwapCountText(SwapCount);
        UIManager.Instance.SetRoundCountText(_round);
    }

    public void StartWave()
    {
        State = GameState.Battle;
        _spawner.StartSpawn(_round); // 스폰할 마릿수가 아닌 웨이브 정보만 전달 - 용재
    }

    public void EndWave()
    {
        State = GameState.Puzzle;
        _round++;
        UIManager.Instance.SetRoundCountText(_round);
        if(_round > _maxRound) // wave -> round 변경, round는 1부터 시작하니 >= 대신 >로 변경
        {
            return;
        }
        SwapCount = _baseSwapCount;
        UIManager.Instance.SetSwapCountText(SwapCount);
    }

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
        UIManager.Instance.SetSwapCountText(SwapCount);
        if (!HasRemainingSwapCount())
        {
            StartWave();
        }
    }

    public void AddSwapCount(int bonus)
    {
        SwapCount += bonus;
        UIManager.Instance.SetSwapCountText(SwapCount);
    }

    public void LoseLife()
    {
        _life--; // 피를 먼저 까고 사망 처리 - 용재

        if (_life <= 0)
        {
            State = GameState.Lose;
            return;
        }
    }
}

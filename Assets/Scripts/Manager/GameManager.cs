using UnityEngine;

public class GameManager : MonoBehaviour
{

    public static GameManager Instance;
    [SerializeField] int _maxSwapCount = 30;

    [SerializeField] int _maxLife = 5;

    int _swapCount;

    int _life;

    void Awake()
    {
        Instance = this;
        _swapCount = _maxSwapCount;

        _life = _maxLife;
    }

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

        Debug.Log(_life);
    }
}

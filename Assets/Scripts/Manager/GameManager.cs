using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] int _maxSwapCount = 30;

    int _swapCount;

    void Start()
    {
        _swapCount = _maxSwapCount;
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
}

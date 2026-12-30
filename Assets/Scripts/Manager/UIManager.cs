using UnityEngine;
using TMPro;
using Unity.VisualScripting;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [SerializeField] TMP_Text roundCountText;
    [SerializeField] TMP_Text swapCountText;

    public void SetRoundCountText(int round)
    {
        roundCountText.text = $"Round\n{round}";
    }

    public void SetSwapCountText(int swapCount)
    {
        swapCountText.text = $"{swapCount}";
    }
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }
}

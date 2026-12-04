using TMPro;
using UnityEngine;

// 상단 골드 칸에 현재 골드를 표시하는 UI 클래스.
public class UI_Currency : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _goldText;
    [SerializeField] private TextMeshProUGUI _gemText;

    private void Start()
    {
        // 골드 변경 이벤트를 구독한다.
        CurrencyManager.Instance.OnGoldChanged += Refresh;

        // 현재 골드로 표시를 한 번 맞춘다.
        Refresh();
    }

    private void OnDestroy()
    {
        // 인스턴스가 이미 사라졌으면 해제할 것이 없다.
        if (CurrencyManager.Instance == null)
        {
            return;
        }

        // 골드 변경 이벤트 구독을 해제한다.
        CurrencyManager.Instance.OnGoldChanged -= Refresh;
    }

    private void Refresh()
    {
        // 현재 골드를 천 단위 쉼표 형식으로 텍스트에 넣는다.
        _goldText.text = CurrencyManager.Instance.Gold.ToFormattedString();
    }
}
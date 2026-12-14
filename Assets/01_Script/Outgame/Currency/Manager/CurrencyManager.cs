using System;

// 골드와 젬 같은 재화를 관리하는 클래스.
public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    // 골드가 바뀔 때마다 호출되는 이벤트.
    public event Action OnGoldChanged;

    private double _gold;
    private double _gem;

    public double Gold => _gold;
    public double Gem => _gem;

    public void AddGold(double amount)
    {
        if (amount <= 0)
        {
            return;
        }

        _gold += amount;

        OnGoldChanged?.Invoke();
    }
}

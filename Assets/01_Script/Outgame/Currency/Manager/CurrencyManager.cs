using System;

// 골드와 젬 같은 재화를 관리하는 클래스.
public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    // 재화 종류별 잔액. 배열의 자리는 재화 종류의 값과 같다.
    private Currency[] _currencies;

    // 재화를 저장하고 불러오는 저장소.
    private ICurrencyRepository _repository;

    // 재화가 바뀔 때마다 바뀐 뒤의 잔액과 함께 호출되는 이벤트.
    public event Action<Currency> OnCurrencyChanged;

    protected override void OnAwake()
    {
        // PlayerPrefs 저장소를 만든다.
        _repository = new PlayerPrefsCurrencyRepository();

        // 재화 종류마다 자리를 만들고 저장된 잔액을 채운다.
        CurrencyType[] types = (CurrencyType[])Enum.GetValues(typeof(CurrencyType));
        _currencies = new Currency[types.Length];
        foreach (CurrencyType type in types)
        {
            _currencies[(int)type] = _repository.Load(type);
        }
    }

    // 재화 종류에 해당하는 잔액을 돌려준다.
    public Currency Get(CurrencyType type)
    {
        return _currencies[(int)type];
    }

    // 재화를 더하고 바뀐 뒤의 잔액을 알린다.
    public void Add(Currency currency)
    {
        // 더할 금액이 0이면 바뀌는 것이 없다.
        if (currency.IsZero)
        {
            return;
        }

        // 잔액에 더한 뒤 저장하고, 바뀐 잔액을 알린다.
        Currency balance = Get(currency.Type) + currency;
        _currencies[(int)currency.Type] = balance;
        _repository.Save(balance);
        OnCurrencyChanged?.Invoke(balance);
    }

    // 재화를 쓸 수 있으면 빼고 true, 잔액이 모자라면 false를 돌려준다.
    public bool TrySpend(Currency currency)
    {
        // 쓸 금액이 0이면 잔액을 건드리지 않고 성공으로 본다.
        if (currency.IsZero)
        {
            return true;
        }

        // 잔액이 모자라면 아무것도 바꾸지 않는다.
        Currency current = Get(currency.Type);
        if (current < currency)
        {
            return false;
        }

        // 잔액에서 뺀 뒤 저장하고, 바뀐 잔액을 알린다.
        Currency balance = current - currency;
        _currencies[(int)currency.Type] = balance;
        _repository.Save(balance);
        OnCurrencyChanged?.Invoke(balance);
        return true;
    }
}

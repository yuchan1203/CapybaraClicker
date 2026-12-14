// 재화를 저장하고 불러오는 저장소의 규약.
public interface ICurrencyRepository
{
    // 저장된 재화를 불러온다. 저장된 값이 없거나 Currency로 만들 수 없으면 그 종류의 0을 돌려준다.
    Currency Load(CurrencyType type);

    // 재화 하나를 저장한다.
    void Save(Currency currency);
}

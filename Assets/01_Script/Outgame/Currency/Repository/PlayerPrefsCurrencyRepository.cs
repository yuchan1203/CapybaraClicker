using System.Globalization;
using UnityEngine;

// PlayerPrefs에 재화를 저장하고 불러오는 저장소.
public class PlayerPrefsCurrencyRepository : ICurrencyRepository
{
    // 골드를 저장하는 키.
    private const string GoldKey = "Gold";

    // 젬을 저장하는 키.
    private const string GemKey = "Gem";

    public Currency Load(CurrencyType type)
    {
        // 저장된 글자를 읽는다. 저장된 적이 없으면 0으로 본다.
        string saved = PlayerPrefs.GetString(GetKey(type), "0");

        // 글자를 숫자로 읽지 못하면 그 종류의 0으로 돌려준다.
        if (!double.TryParse(saved, NumberStyles.Float, CultureInfo.InvariantCulture, out double count))
        {
            return new Currency(type, 0d);
        }

        // 음수나 NaN, 무한대처럼 Currency로 만들 수 없는 값도 0으로 돌려준다.
        if (double.IsNaN(count) || double.IsInfinity(count) || count < 0d)
        {
            return new Currency(type, 0d);
        }

        return new Currency(type, count);
    }

    public void Save(Currency currency)
    {
        // 금액을 왕복해도 값이 그대로인 글자로 바꿔 저장한다.
        string saved = currency.Count.ToString("R", CultureInfo.InvariantCulture);
        PlayerPrefs.SetString(GetKey(currency.Type), saved);
        PlayerPrefs.Save();
    }

    // 재화 종류에 맞는 저장 키를 돌려준다.
    private static string GetKey(CurrencyType type)
    {
        return type == CurrencyType.Gem ? GemKey : GoldKey;
    }
}

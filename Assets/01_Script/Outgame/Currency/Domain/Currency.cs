using System;

// 재화의 종류.
public enum CurrencyType
{
    // 골드
    Gold,
    // 젬
    Gem
}

// 재화의 종류와 금액을 한 값으로 묶는 불변 값 객체.
public readonly struct Currency : IEquatable<Currency>, IComparable<Currency>
{
    // 재화의 종류.
    public CurrencyType Type { get; }

    // 재화의 금액. 항상 0 이상의 유한한 값이다.
    public double Count { get; }

    // 금액이 0인지 여부.
    public bool IsZero => Count == 0d;

    public Currency(CurrencyType type, double count)
    {
        // 정의되지 않은 종류는 만들 수 없다.
        if (!Enum.IsDefined(typeof(CurrencyType), type))
        {
            throw new ArgumentOutOfRangeException(nameof(type), type, "정의되지 않은 재화 종류입니다.");
        }

        // NaN과 무한대는 금액으로 쓸 수 없다.
        if (double.IsNaN(count) || double.IsInfinity(count))
        {
            throw new ArgumentOutOfRangeException(nameof(count), count, "금액은 유한한 숫자여야 합니다.");
        }

        // 음수 금액은 만들 수 없다.
        if (count < 0d)
        {
            throw new ArgumentOutOfRangeException(nameof(count), count, "금액은 0 이상이어야 합니다.");
        }

        // 검사를 통과한 값만 채운다.
        Type = type;
        Count = count;
    }

    // 같은 종류의 재화를 더한다.
    public Currency Add(Currency other)
    {
        // 같은 종류인지 먼저 확인한다.
        EnsureSameType(other);

        return new Currency(Type, Count + other.Count);
    }

    // 같은 종류의 재화를 뺀다. 결과가 음수면 0에서 멈춘다.
    public Currency Subtract(Currency other)
    {
        // 같은 종류인지 먼저 확인한다.
        EnsureSameType(other);

        // 0 아래로 내려가지 않게 자른다.
        double result = Count - other.Count;
        return new Currency(Type, result < 0d ? 0d : result);
    }

    // 숫자 배율을 곱한다.
    public Currency Multiply(double multiplier)
    {
        // NaN과 무한대는 배율로 쓸 수 없다.
        if (double.IsNaN(multiplier) || double.IsInfinity(multiplier))
        {
            throw new ArgumentOutOfRangeException(nameof(multiplier), multiplier, "배율은 유한한 숫자여야 합니다.");
        }

        // 음수 배율은 금액을 음수로 만들므로 막는다.
        if (multiplier < 0d)
        {
            throw new ArgumentOutOfRangeException(nameof(multiplier), multiplier, "배율은 0 이상이어야 합니다.");
        }

        return new Currency(Type, Count * multiplier);
    }

    // 같은 종류끼리 크기를 비교한다. 작으면 음수, 같으면 0, 크면 양수다.
    public int CompareTo(Currency other)
    {
        // 같은 종류인지 먼저 확인한다.
        EnsureSameType(other);

        return Count.CompareTo(other.Count);
    }

    // 종류와 금액이 모두 같으면 같은 값으로 본다.
    public bool Equals(Currency other)
    {
        return Type == other.Type && Count.Equals(other.Count);
    }

    public override bool Equals(object obj)
    {
        return obj is Currency other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Type, Count);
    }

    // 화면에 적는 글자는 이 형식 하나로 정한다.
    public string ToFormattedString()
    {
        return Count.ToFormattedString();
    }

    // 종류가 다르면 계산할 수 없으므로 예외를 던진다.
    private void EnsureSameType(Currency other)
    {
        if (Type != other.Type)
        {
            throw new InvalidOperationException($"서로 다른 재화({Type}, {other.Type})는 함께 계산할 수 없습니다.");
        }
    }

    public static Currency operator +(Currency left, Currency right)
    {
        return left.Add(right);
    }

    public static Currency operator -(Currency left, Currency right)
    {
        return left.Subtract(right);
    }

    public static Currency operator *(Currency currency, double multiplier)
    {
        return currency.Multiply(multiplier);
    }

    public static Currency operator *(double multiplier, Currency currency)
    {
        return currency.Multiply(multiplier);
    }

    public static bool operator ==(Currency left, Currency right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(Currency left, Currency right)
    {
        return !left.Equals(right);
    }

    public static bool operator <(Currency left, Currency right)
    {
        return left.CompareTo(right) < 0;
    }

    public static bool operator >(Currency left, Currency right)
    {
        return left.CompareTo(right) > 0;
    }

    public static bool operator <=(Currency left, Currency right)
    {
        return left.CompareTo(right) <= 0;
    }

    public static bool operator >=(Currency left, Currency right)
    {
        return left.CompareTo(right) >= 0;
    }
}

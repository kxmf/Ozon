using System.Diagnostics.CodeAnalysis;

namespace Ozon.Domain.Common;

public interface IStronglyTypedId<TSelf> : IEquatable<TSelf>
    where TSelf : IStronglyTypedId<TSelf>;

public interface IStronglyTypedId<TValue, TSelf> : IStronglyTypedId<TSelf>
    where TValue : notnull
    where TSelf : IStronglyTypedId<TValue, TSelf>
{
    TValue Value { get; }

    static abstract TSelf Create(TValue value);

    static abstract bool TryCreate(TValue value, [NotNullWhen(true)] out TSelf? result);
}
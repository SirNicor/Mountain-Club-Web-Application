namespace Domain.Common;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public sealed class CompositeKeyAttribute : Attribute
{
    public string[] PropertyNames { get; }

    public CompositeKeyAttribute(params string[] propertyNames)
    {
        if (propertyNames is null || propertyNames.Length < 2)
            throw new ArgumentException("CompositeKey requires at least two property names.", nameof(propertyNames));

        PropertyNames = propertyNames;
    }
}
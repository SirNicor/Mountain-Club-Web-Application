namespace Domain.Common;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = true)]
public sealed class UniqueAttribute : Attribute
{
    public string[] PropertyNames { get; }

    public UniqueAttribute(params string[] propertyNames)
    {
        if (propertyNames is null || propertyNames.Length == 0)
            throw new ArgumentException("UniqueAttribute requires at least one property name.", nameof(propertyNames));

        PropertyNames = propertyNames;
    }
}
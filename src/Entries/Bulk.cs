namespace BloonBook.Entries;

/// <summary>An entry that "Set all" can give one number.</summary>
public interface IBulkNumber
{
    void SetAll(long value);
}

/// <summary>An entry that "Set all" can turn on or off.</summary>
public interface IBulkToggle
{
    void SetAll(bool value);
}

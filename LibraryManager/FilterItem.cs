namespace LibraryManager;

public class FilterItem<T> where T : class
{
    public string Display { get; set; } = string.Empty;
    public T? Value { get; set; }
}

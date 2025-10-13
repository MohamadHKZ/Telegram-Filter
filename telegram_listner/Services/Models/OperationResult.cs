using System.Text.Json;

public class OperationResult<T>
{
    public bool Success { get; set; }

    public string? ErrorMessage { get; set; }

    public T? Data { get; set; }
    public static implicit operator string(OperationResult<T> result)
    {
        return JsonSerializer.Serialize(result);
    }
    //Optional: explicit ToJson for clarity
    public string ToJson() => JsonSerializer.Serialize(this);
}

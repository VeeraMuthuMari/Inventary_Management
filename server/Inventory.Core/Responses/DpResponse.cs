namespace Inventory.Core.Responses;

public sealed class DpResponse
{
    public bool Success { get; private set; }
    public IReadOnlyCollection<string> Errors => _errors;

    private readonly List<string> _errors = [];

    public void AddError(string error)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(error);
        _errors.Add(error);
        Success = false;
    }

    public void AddSuccess()
    {
        Success = true;
    }

    public void Clear()
    {
        _errors.Clear();
        Success = false;
    }
}

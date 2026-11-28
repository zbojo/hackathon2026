namespace Hackathon.Application.Cases;

/// <summary>Collects validation messages per field, in the shape ProblemDetails expects.</summary>
public sealed class ValidationErrors
{
    private readonly Dictionary<string, List<string>> _errors = [];

    public bool IsEmpty => _errors.Count == 0;

    public void Add(string field, string message)
    {
        if (!_errors.TryGetValue(field, out var messages))
        {
            messages = [];
            _errors[field] = messages;
        }
        messages.Add(message);
    }

    public void AddIf(bool condition, string field, string message)
    {
        if (condition)
        {
            Add(field, message);
        }
    }

    public void RequireText(string field, string? value, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            Add(field, "This field is required.");
        }
        else if (value.Length > maxLength)
        {
            Add(field, $"Use at most {maxLength} characters.");
        }
    }

    public void RequireCount(string field, int count, int minimum)
    {
        AddIf(count < minimum, field, $"Add at least {minimum}.");
        AddIf(count > CreateCaseValidator.MaxItemsPerList, field, $"Add at most {CreateCaseValidator.MaxItemsPerList}.");
    }

    public IReadOnlyDictionary<string, string[]> ToDictionary() =>
        _errors.ToDictionary(e => e.Key, e => e.Value.ToArray());
}

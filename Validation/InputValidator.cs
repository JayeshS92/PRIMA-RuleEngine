using PRIMA_RuleEngine.Contracts;
using PRIMA_RuleEngine.DTO;

namespace PRIMA_RuleEngine.Validation;

public class InputValidator : IInputValidator
{
    public List<string> Validate(Dictionary<string, string> inputs, UseCaseContext context)
    {
        var errors = new List<string>();
        var normalizedInputs = new Dictionary<string, string>(inputs, StringComparer.OrdinalIgnoreCase);

        foreach (var key in normalizedInputs.Keys)
        {
            if (!context.InputFields.ContainsKey(key))
                errors.Add($"Invalid field: {key}");
        }

        foreach (var entry in normalizedInputs)
        {
            if (!context.InputFields.ContainsKey(entry.Key))
                continue;

            var field = context.InputFields[entry.Key];

            if (!IsValidDataType(entry.Value, field.DataType))
                errors.Add($"{entry.Key} must be {field.DataType}");
        }

        return errors;
    }

    private static bool IsValidDataType(string value, string dataType)
    {
        switch (dataType?.ToUpper())
        {
            case "INT": return int.TryParse(value, out _);
            case "DECIMAL": return decimal.TryParse(value, out _);
            case "DATE": return DateTime.TryParse(value, out _);
            case "BOOL": return bool.TryParse(value, out _);
            default: return true;
        }
    }
}

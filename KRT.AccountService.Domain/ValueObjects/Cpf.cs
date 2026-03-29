using System.Text.RegularExpressions;

namespace KRT.AccountService.Domain.ValueObjects;

public sealed class Cpf
{
    public string Value { get; }

    public Cpf(string value)
    {
        if (!IsValid(value))
            throw new ArgumentException("Invalid CPF.");
        Value = value;
    }

    public static bool IsValid(string cpf)
    {
        if (string.IsNullOrWhiteSpace(cpf)) return false;
        cpf = Regex.Replace(cpf, "[^0-9]", "");
        if (cpf.Length != 11) return false;
        if (new string(cpf[0], 11) == cpf) return false;
        int[] mult1 = { 10, 9, 8, 7, 6, 5, 4, 3, 2 };
        int[] mult2 = { 11, 10, 9, 8, 7, 6, 5, 4, 3, 2 };
        string tempCpf = cpf.Substring(0, 9);
        int sum = 0;
        for (int i = 0; i < 9; i++)
            sum += int.Parse(tempCpf[i].ToString()) * mult1[i];
        int remainder = sum % 11;
        int digit = remainder < 2 ? 0 : 11 - remainder;
        tempCpf += digit;
        sum = 0;
        for (int i = 0; i < 10; i++)
            sum += int.Parse(tempCpf[i].ToString()) * mult2[i];
        remainder = sum % 11;
        digit = remainder < 2 ? 0 : 11 - remainder;
        tempCpf += digit;
        return cpf.EndsWith(tempCpf.Substring(9, 2));
    }

    public override string ToString() => Value;
    public override bool Equals(object? obj) => obj is Cpf other && Value == other.Value;
    public override int GetHashCode() => Value.GetHashCode();
}

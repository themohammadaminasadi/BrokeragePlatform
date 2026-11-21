using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace BrokeragePlatform.Domain.ValueObjects
{
    public sealed partial record Email
    {
        public string Value { get; }

        private Email(string value)
        {
            Value = value;  
        }

        public static Email Create(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("ایمیل الزامی است.");

            var trimmed = value.Trim().ToLowerInvariant();

            if (!EmailRegex().IsMatch(trimmed))
                throw new FormatException("فرمت ایمیل نامعتبر است.");

            return new Email(trimmed);

        }

        public override string ToString() => Value;

        public static implicit operator string(Email email) => email.Value;

        [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase)]
        private static partial Regex EmailRegex();

    }
}

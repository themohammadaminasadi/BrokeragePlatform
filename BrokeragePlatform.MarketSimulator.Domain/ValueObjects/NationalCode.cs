using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Domain.ValueObjects
{
    public sealed  record NationalCode
    {
        public string Value { get; set; }

        private NationalCode(string value)
        {
            Value = value;  
        }

        public static NationalCode Create(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("کد ملی نمی‌تواند خالی باشد.");

            var Cleaned = value.Trim().Replace("-", "");

            if (!IsValidIranianNationalCode(Cleaned))
                throw new ArgumentException("کد ملی وارد شده نامعتبر است.");

            return new NationalCode(Cleaned);
        }

        private static bool IsValidIranianNationalCode(string nationalCode)
        {
            // باید دقیقاً ۱۰ رقم باشد
            if (nationalCode.Length != 10 || !nationalCode.All(char.IsDigit))
                return false;

            // کدهای معروفی که رقم‌های تکراری دارند معتبر نیستند (مثل 0000000000 یا 1111111111)
            var allSameDigits = new[]
            {
            "0000000000", "1111111111", "2222222222", "3333333333", "4444444444",
            "5555555555", "6666666666", "7777777777", "8888888888", "9999999999"
        };
            if (allSameDigits.Contains(nationalCode))
                return false;

            // محاسبه رقم کنترل (Check Digit)
            var check = (int)char.GetNumericValue(nationalCode[9]);
            var sum = 0;

            for (int i = 0; i < 9; i++)
            {
                sum += (int)char.GetNumericValue(nationalCode[i]) * (10 - i);
            }

            var remainder = sum % 11;

            return (remainder < 2 && check == remainder) ||
                   (remainder >= 2 && check == (11 - remainder));
        }

        public override string ToString() => Value;

        public static implicit operator string(NationalCode nationalCode) => nationalCode.Value;
    }
}

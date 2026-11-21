using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace BrokeragePlatform.Domain.ValueObjects
{
    public sealed record NationalIdentifier
    {
        public string Value { get;}

        private NationalIdentifier(string value)
        {
            Value = value;  
        }


        /// <summary>
        /// الگوریتم رسمی اعتبارسنجی شناسه ملی اشخاص حقوقی در ایران
        /// </summary>
        private static bool IsValidIranianLegalIdentifier(string id)
        {
            // رقم دهم (اندیس ۹) به عنوان رقم دهگان کلیدی شناخته می‌شود و باید با ۲ جمع شود
            int tenthDigitPlusTwo = (id[9] - '0') + 2;

            // ضرایب رسمی ضرب ارقام (از رقم اول تا دهم)
            int[] coefficients = [29, 27, 23, 19, 17, 29, 27, 23, 19, 17];

            int sum = 0;
            for (int i = 0; i < 10; i++)
            {
                sum += ((id[i] - '0') + tenthDigitPlusTwo) * coefficients[i];
            }

            int remainder = sum % 11;
            int controlDigit = id[10] - '0'; // رقم یازدهم: رقم کنترل

            // طبق استاندارد ثبت شرکت‌ها: اگر باقیمانده ۱۰ شود، رقم کنترل صفر است
            int calculatedControlDigit = remainder == 10 ? 0 : remainder;

            return controlDigit == calculatedControlDigit;
        }

        public static NationalIdentifier Create(string identifier)
        {
            if (string.IsNullOrWhiteSpace(identifier))
                throw new ArgumentException("شناسه ملی شرکت نمی‌تواند خالی باشد.", nameof(identifier));

            identifier = identifier.Trim();

            // شناسه ملی باید دقیقاً ۱۱ رقم عددی باشد
            if (!Regex.IsMatch(identifier, @"^\d{11}$"))
                throw new ArgumentException("شناسه ملی اشخاص حقوقی باید دقیقاً ۱۱ رقم عددی باشد.", nameof(identifier));

            if (!IsValidIranianLegalIdentifier(identifier))
                throw new ArgumentException("فرمت یا رقم کنترلی شناسه ملی شرکت معتبر نیست.", nameof(identifier));

            return new NationalIdentifier(identifier);
        }

        public override string ToString() => Value; 

        public static implicit operator string(NationalIdentifier nationalIdentifier) => nationalIdentifier.Value;
    }
}

using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace CloudNotify.Domain.ValueObjects
{
    public sealed record PhoneNumber
    {
        private static readonly Regex E164Regex =
            new(@"^\+[1-9]\d{7,14}$",
                RegexOptions.Compiled);

        public string Value { get; }

        private PhoneNumber(string value)
        {
            Value = value;
        }

        public static PhoneNumber Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException(
                    "Phone number cannot be empty.");

            value = value.Trim();

            if (!E164Regex.IsMatch(value))
                throw new ArgumentException(
                    "Phone number must use valid E.164 format.");

            return new PhoneNumber(value);
        }
    }
}

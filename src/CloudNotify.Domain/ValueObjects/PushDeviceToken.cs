using System;
using System.Collections.Generic;
using System.Text;

namespace CloudNotify.Domain.ValueObjects
{
    public sealed record PushDeviceToken
    {
        public string Value { get; }

        private PushDeviceToken(string value)
        {
            Value = value;
        }

        public static PushDeviceToken Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException(
                    "Push device token cannot be empty.");

            value = value.Trim();

            if (value.Length > 4096)
                throw new ArgumentException(
                    "Push device token is too long.");

            if (value.Any(char.IsWhiteSpace))
                throw new ArgumentException(
                    "Push device token cannot contain whitespace.");

            return new PushDeviceToken(value);
        }
    }
}

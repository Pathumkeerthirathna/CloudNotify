using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text;

namespace CloudNotify.Domain.ValueObjects
{
    public sealed record EmailAddress
    {
        public string Value { get; }

        private EmailAddress(string value)
        {
            Value = value;
        }

        public static EmailAddress Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException(
                    "Email address cannot be empty.");

            value = value.Trim();

            try
            {
                var address = new MailAddress(value);

                if (!string.Equals(
                        address.Address,
                        value,
                        StringComparison.OrdinalIgnoreCase))
                {
                    throw new ArgumentException(
                        "Invalid email address.");
                }
            }
            catch (FormatException)
            {
                throw new ArgumentException(
                    "Invalid email address.");
            }

            return new EmailAddress(value);
        }
    }
}

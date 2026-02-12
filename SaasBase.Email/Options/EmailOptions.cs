using System;
using System.Collections.Generic;
using System.Text;

namespace SaasBase.Email.Options
{
    public class EmailOptions
    {
        public string Host { get; set; } = default!;
        public int Port { get; set; }
        public string User { get; set; } = default!;
        public string Password { get; set; } = default!;
        public string From { get; set; } = default!;
    }
}

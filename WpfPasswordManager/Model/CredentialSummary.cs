using System;
using System.Collections.Generic;
using System.Text;

namespace WpfPasswordManager.Model
{
    // To be used in the list of credentials, without decrypting the password.
    public class CredentialSummary
    {
        public long CredentialId { get; set; }

        public string Title { get; set; } = "";

        public string Username { get; set; } = "";

        public string WebsiteUrl { get; set; } = "";
    }
}

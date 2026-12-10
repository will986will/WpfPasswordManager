using System;
using System.Collections.Generic;
using System.Text;

namespace WpfPasswordManager.Model
{
    public class VaultMetadata
    {
        public int Id { get; set; }
        public int SchemaVersion { get; set; }
        public string KdfAlgorithm { get; set; } = "";
        public byte[] KdfSalt { get; set; } = [];
        public int KdfIterations { get; set; }
        public byte[] VerificationNonce { get; set; } = [];
        public byte[] VerificationCiphertext { get; set; } = [];
        public byte[] VerificationTag { get; set; } = [];
    }
}
using System;
using System.Collections.Generic;
using System.Text;

namespace WpfPasswordManager.Model
{
    public sealed class EncryptedData
    {
        public byte[] Ciphertext { get; init; } = [];
        public byte[] Nonce { get; init; } = [];
        public byte[] Tag { get; init; } = [];
    }
}

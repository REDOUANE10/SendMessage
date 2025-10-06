    using System.Text;
    using MonApiCore.Model;
    namespace MonApiCore.Security
    {
        public class SFPGCipher
        {
            // Chiffrement/Déchiffrement SFPG (XOR)
            public static string Encrypt(string input, string key)
            {
                var inputBytes = Encoding.UTF8.GetBytes(input);
                var keyBytes = Encoding.UTF8.GetBytes(key);
                var outputBytes = new byte[inputBytes.Length];
                for (int i = 0; i < inputBytes.Length; i++)
                {
                    // On applique la clé en boucle si elle est plus courte que le texte
                    outputBytes[i] = (byte)(inputBytes[i] ^ keyBytes[i % keyBytes.Length]);
                }
                // Conversion en base64 pour stockage/transmission
                return Convert.ToBase64String(outputBytes);
            }

            public static string Decrypt(string encryptedBase64, string key)
            {
                var inputBytes = Convert.FromBase64String(encryptedBase64);
                var keyBytes = Encoding.UTF8.GetBytes(key);
                var outputBytes = new byte[inputBytes.Length];
                for (int i = 0; i < inputBytes.Length; i++)
                {
                    outputBytes[i] = (byte)(inputBytes[i] ^ keyBytes[i % keyBytes.Length]);
                }
                return Encoding.UTF8.GetString(outputBytes);
            }

        }
    }
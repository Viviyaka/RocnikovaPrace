namespace AEAD
{


    using System;
    using System.Security.Cryptography;
    using System.Text;

    class Program
    {
        static void Main()
        {
            Console.WriteLine("\n========== AEAD SIFROVANI ==========");

            Console.Write("Napis svoji zpravu: ");
            string message = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(message))
            {
                Console.WriteLine("Zprava nemuze byt prazdna!");
                return;
            }

            Console.Write("Napis doplnujici udaje (AAD): ");
            string additionalData = Console.ReadLine();


            byte[] key = RandomNumberGenerator.GetBytes(32);
            byte[] nonce = RandomNumberGenerator.GetBytes(12);


            byte[] plaintext = Encoding.UTF8.GetBytes(message);
            byte[] aad = Encoding.UTF8.GetBytes(additionalData);

            byte[] ciphertext = new byte[plaintext.Length];
            byte[] tag = new byte[16];


            Console.WriteLine("Sifrovani zpravy...");

            using (AesGcm aes = new AesGcm(key, 16))
            {
                aes.Encrypt(nonce, plaintext, ciphertext, tag, aad);
            }

            Console.WriteLine("\n========== VYSLEDKY SIFROVANI ==========");

            Console.WriteLine("Sifrovana zprava: " +
                Convert.ToBase64String(ciphertext));

            Console.WriteLine("Nonce: " +
                Convert.ToBase64String(nonce));

            Console.WriteLine("Authentication Tag: " +
                Convert.ToBase64String(tag));

            Console.WriteLine("\n========= DESIFROVANI ==========");

            byte[] decrypted = new byte[plaintext.Length];

            try
            {
                using (AesGcm aes = new AesGcm(key, 16))
                {
                    aes.Decrypt(nonce, ciphertext, tag, decrypted, aad);
                }

                Console.WriteLine("Authentifikace proběhla úspěšně!");
                Console.WriteLine("Desifrovana zprava: " +
                    Encoding.UTF8.GetString(decrypted));
            }
            catch (CryptographicException)
            {
                Console.WriteLine("Authentifikace selhala!");
            }

        }
    }

}

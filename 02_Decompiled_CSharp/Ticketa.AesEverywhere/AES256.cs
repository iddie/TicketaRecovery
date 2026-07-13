using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Ticketa.AesEverywhere;

public class AES256
{
	public const int BlockSize = 16;

	public const int KeyLen = 32;

	public const int IvLen = 16;

	private byte[] key;

	private byte[] iv;

	public string Encrypt(string text, string passphrase)
	{
		return Encrypt(Encoding.UTF8.GetBytes(text), passphrase);
	}

	public string Encrypt(byte[] data, string passphrase)
	{
		using RNGCryptoServiceProvider rNGCryptoServiceProvider = new RNGCryptoServiceProvider();
		byte[] array = new byte[8];
		rNGCryptoServiceProvider.GetBytes(array);
		DeriveKeyAndIv(passphrase, array);
		byte[] b;
		using (RijndaelManaged rijndaelManaged = new RijndaelManaged())
		{
			rijndaelManaged.BlockSize = 128;
			rijndaelManaged.Mode = CipherMode.CBC;
			rijndaelManaged.Padding = PaddingMode.PKCS7;
			rijndaelManaged.Key = key;
			rijndaelManaged.IV = iv;
			ICryptoTransform transform = rijndaelManaged.CreateEncryptor(rijndaelManaged.Key, rijndaelManaged.IV);
			using MemoryStream memoryStream = new MemoryStream();
			using CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write);
			cryptoStream.Write(data, 0, data.Length);
			cryptoStream.FlushFinalBlock();
			b = memoryStream.ToArray();
		}
		return Convert.ToBase64String(Concat(Concat("Salted__", array), b));
	}

	public string Decrypt(string encrypted, string passphrase)
	{
		return Encoding.UTF8.GetString(DecryptToBytes(encrypted, passphrase));
	}

	public byte[] DecryptToBytes(string encrypted, string passphrase)
	{
		byte[] array = Convert.FromBase64String(encrypted);
		if (array == null || array.Length <= 0)
		{
			return new byte[0];
		}
		byte[] array2 = new byte[8];
		Array.Copy(array, 0, array2, 0, 8);
		if (Operators.CompareString(Encoding.UTF8.GetString(array2), "Salted__", TextCompare: false) != 0)
		{
			return new byte[0];
		}
		byte[] array3 = new byte[8];
		Array.Copy(array, 8, array3, 0, 8);
		checked
		{
			byte[] array4 = new byte[array.Length - 16 - 1 + 1];
			Array.Copy(array, 16, array4, 0, array.Length - 16);
			DeriveKeyAndIv(passphrase, array3);
			byte[] result;
			using (RijndaelManaged rijndaelManaged = new RijndaelManaged())
			{
				rijndaelManaged.BlockSize = 128;
				rijndaelManaged.Mode = CipherMode.CBC;
				rijndaelManaged.Padding = PaddingMode.PKCS7;
				rijndaelManaged.Key = key;
				rijndaelManaged.IV = iv;
				ICryptoTransform transform = rijndaelManaged.CreateDecryptor(rijndaelManaged.Key, rijndaelManaged.IV);
				using MemoryStream memoryStream = new MemoryStream();
				using CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write);
				cryptoStream.Write(array4, 0, array4.Length);
				cryptoStream.FlushFinalBlock();
				result = memoryStream.ToArray();
			}
			return result;
		}
	}

	protected void DeriveKeyAndIv(string passphrase, byte[] salt)
	{
		MD5 mD = MD5.Create();
		key = new byte[32];
		iv = new byte[16];
		byte[] array = new byte[0];
		byte[] array2 = new byte[0];
		byte[] bytes = Encoding.UTF8.GetBytes(passphrase);
		int num = 0;
		do
		{
			array = Concat(Concat(array, bytes), salt);
			array = mD.ComputeHash(array);
			array2 = Concat(array2, array);
			num = checked(num + 1);
		}
		while (num <= 32);
		Array.Copy(array2, 0, key, 0, 32);
		Array.Copy(array2, 32, iv, 0, 16);
	}

	private static byte[] Concat(byte[] a, byte[] b)
	{
		checked
		{
			byte[] array = new byte[a.Length + b.Length - 1 + 1];
			int num = a.Length - 1;
			for (int i = 0; i <= num; i++)
			{
				array[i] = a[i];
			}
			int num2 = b.Length - 1;
			for (int j = 0; j <= num2; j++)
			{
				array[a.Length + j] = b[j];
			}
			return array;
		}
	}

	private static byte[] Concat(string a, byte[] b)
	{
		return Concat(Encoding.UTF8.GetBytes(a), b);
	}
}

using System;
using System.Text;
using BCrypt.Net;

namespace Terraria.Utilities
{
	// Token: 0x020001B4 RID: 436
	public static class Secrets
	{
		// Token: 0x06001AC7 RID: 6855 RVA: 0x004F9974 File Offset: 0x004F7B74
		public static string ToSecret(string plainInput)
		{
			byte[] array = Encoding.UTF8.GetBytes(plainInput);
			array = new BCrypt().CryptRaw(array, Secrets._salt, 4);
			for (int i = 0; i < 1000; i++)
			{
				int num = i % array.Length;
				int num2 = (int)array[num] % array.Length;
				Utils.Swap<byte>(ref array[num], ref array[num2]);
			}
			array = new BCrypt().CryptRaw(array, Secrets._salt, 4);
			return Convert.ToBase64String(array);
		}

		// Token: 0x04001681 RID: 5761
		private static readonly byte[] _salt = Convert.FromBase64String("fT2JQQzNMJl2NRoMbo9RjA==");
	}
}

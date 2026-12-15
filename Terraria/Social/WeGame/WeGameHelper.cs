using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Json;
using System.Text;

namespace Terraria.Social.WeGame
{
	// Token: 0x0200031F RID: 799
	public class WeGameHelper
	{
		// Token: 0x06002688 RID: 9864
		[DllImport("kernel32.dll", CharSet = CharSet.Auto)]
		private static extern void OutputDebugString(string message);

		// Token: 0x06002689 RID: 9865 RVA: 0x0055712D File Offset: 0x0055532D
		public static void WriteDebugString(string format, params object[] args)
		{
			"[WeGame] - " + format;
		}

		// Token: 0x0600268A RID: 9866 RVA: 0x0055713C File Offset: 0x0055533C
		public static string Serialize<T>(T data)
		{
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(T));
			string result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				dataContractJsonSerializer.WriteObject(memoryStream, data);
				memoryStream.Position = 0L;
				using (StreamReader streamReader = new StreamReader(memoryStream, Encoding.UTF8))
				{
					result = streamReader.ReadToEnd();
				}
			}
			return result;
		}

		// Token: 0x0600268B RID: 9867 RVA: 0x005571BC File Offset: 0x005553BC
		public static void UnSerialize<T>(string str, out T data)
		{
			using (MemoryStream memoryStream = new MemoryStream(Encoding.Unicode.GetBytes(str)))
			{
				DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(T));
				data = (T)((object)dataContractJsonSerializer.ReadObject(memoryStream));
			}
		}
	}
}

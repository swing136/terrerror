using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Terraria.Social.WeGame
{
	// Token: 0x020002D4 RID: 724
	public class IPCMessage
	{
		// Token: 0x06002311 RID: 8977 RVA: 0x00530546 File Offset: 0x0052E746
		public void Build<T>(IPCMessageType cmd, T t)
		{
			this._jsonData = WeGameHelper.Serialize<T>(t);
			this._cmd = cmd;
		}

		// Token: 0x06002312 RID: 8978 RVA: 0x0053055C File Offset: 0x0052E75C
		public void BuildFrom(byte[] data)
		{
			byte[] value = data.Take(4).ToArray<byte>();
			byte[] bytes = data.Skip(4).ToArray<byte>();
			this._cmd = (IPCMessageType)BitConverter.ToInt32(value, 0);
			this._jsonData = Encoding.UTF8.GetString(bytes);
		}

		// Token: 0x06002313 RID: 8979 RVA: 0x005305A1 File Offset: 0x0052E7A1
		public void Parse<T>(out T value)
		{
			WeGameHelper.UnSerialize<T>(this._jsonData, out value);
		}

		// Token: 0x06002314 RID: 8980 RVA: 0x005305B0 File Offset: 0x0052E7B0
		public byte[] GetBytes()
		{
			List<byte> list = new List<byte>();
			byte[] bytes = BitConverter.GetBytes((int)this._cmd);
			list.AddRange(bytes);
			list.AddRange(Encoding.UTF8.GetBytes(this._jsonData));
			return list.ToArray();
		}

		// Token: 0x06002315 RID: 8981 RVA: 0x005305F0 File Offset: 0x0052E7F0
		public IPCMessageType GetCmd()
		{
			return this._cmd;
		}

		// Token: 0x04001CE6 RID: 7398
		private IPCMessageType _cmd;

		// Token: 0x04001CE7 RID: 7399
		private string _jsonData;
	}
}

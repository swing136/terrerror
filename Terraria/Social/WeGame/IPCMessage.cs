using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Terraria.Social.WeGame
{
	// Token: 0x02000327 RID: 807
	public class IPCMessage
	{
		// Token: 0x060026C5 RID: 9925 RVA: 0x00557C0A File Offset: 0x00555E0A
		public void Build<T>(IPCMessageType cmd, T t)
		{
			this._jsonData = WeGameHelper.Serialize<T>(t);
			this._cmd = cmd;
		}

		// Token: 0x060026C6 RID: 9926 RVA: 0x00557C20 File Offset: 0x00555E20
		public void BuildFrom(byte[] data)
		{
			byte[] value = data.Take(4).ToArray<byte>();
			byte[] bytes = data.Skip(4).ToArray<byte>();
			this._cmd = (IPCMessageType)BitConverter.ToInt32(value, 0);
			this._jsonData = Encoding.UTF8.GetString(bytes);
		}

		// Token: 0x060026C7 RID: 9927 RVA: 0x00557C65 File Offset: 0x00555E65
		public void Parse<T>(out T value)
		{
			WeGameHelper.UnSerialize<T>(this._jsonData, out value);
		}

		// Token: 0x060026C8 RID: 9928 RVA: 0x00557C74 File Offset: 0x00555E74
		public byte[] GetBytes()
		{
			List<byte> list = new List<byte>();
			byte[] bytes = BitConverter.GetBytes((int)this._cmd);
			list.AddRange(bytes);
			list.AddRange(Encoding.UTF8.GetBytes(this._jsonData));
			return list.ToArray();
		}

		// Token: 0x060026C9 RID: 9929 RVA: 0x00557CB4 File Offset: 0x00555EB4
		public IPCMessageType GetCmd()
		{
			return this._cmd;
		}

		// Token: 0x04001F59 RID: 8025
		private IPCMessageType _cmd;

		// Token: 0x04001F5A RID: 8026
		private string _jsonData;
	}
}

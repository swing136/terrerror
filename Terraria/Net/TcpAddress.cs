using System;
using System.Net;

namespace Terraria.Net
{
	// Token: 0x0200037C RID: 892
	public class TcpAddress : RemoteAddress
	{
		// Token: 0x0600289A RID: 10394 RVA: 0x0055C978 File Offset: 0x0055AB78
		public TcpAddress(IPAddress address, int port)
		{
			this.Type = AddressType.Tcp;
			this.Address = address;
			this.Port = port;
		}

		// Token: 0x0600289B RID: 10395 RVA: 0x0055C995 File Offset: 0x0055AB95
		public override string GetIdentifier()
		{
			return this.Address.ToString();
		}

		// Token: 0x0600289C RID: 10396 RVA: 0x0055C9A2 File Offset: 0x0055ABA2
		public override bool IsLocalHost()
		{
			return this.Address.Equals(IPAddress.Loopback);
		}

		// Token: 0x0600289D RID: 10397 RVA: 0x0055C9B4 File Offset: 0x0055ABB4
		public override string ToString()
		{
			return new IPEndPoint(this.Address, this.Port).ToString();
		}

		// Token: 0x0600289E RID: 10398 RVA: 0x0055C9CC File Offset: 0x0055ABCC
		public override string GetFriendlyName()
		{
			return this.ToString();
		}

		// Token: 0x0400203F RID: 8255
		public IPAddress Address;

		// Token: 0x04002040 RID: 8256
		public int Port;
	}
}

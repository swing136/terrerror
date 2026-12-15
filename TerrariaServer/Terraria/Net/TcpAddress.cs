using System;
using System.Net;

namespace Terraria.Net
{
	// Token: 0x02000364 RID: 868
	public class TcpAddress : RemoteAddress
	{
		// Token: 0x060026D0 RID: 9936 RVA: 0x00540FF5 File Offset: 0x0053F1F5
		public TcpAddress(IPAddress address, int port)
		{
			this.Type = AddressType.Tcp;
			this.Address = address;
			this.Port = port;
		}

		// Token: 0x060026D1 RID: 9937 RVA: 0x00541012 File Offset: 0x0053F212
		public override string GetIdentifier()
		{
			return this.Address.ToString();
		}

		// Token: 0x060026D2 RID: 9938 RVA: 0x0054101F File Offset: 0x0053F21F
		public override bool IsLocalHost()
		{
			return this.Address.Equals(IPAddress.Loopback);
		}

		// Token: 0x060026D3 RID: 9939 RVA: 0x00541031 File Offset: 0x0053F231
		public override string ToString()
		{
			return new IPEndPoint(this.Address, this.Port).ToString();
		}

		// Token: 0x060026D4 RID: 9940 RVA: 0x00541049 File Offset: 0x0053F249
		public override string GetFriendlyName()
		{
			return this.ToString();
		}

		// Token: 0x04001EFF RID: 7935
		public IPAddress Address;

		// Token: 0x04001F00 RID: 7936
		public int Port;
	}
}

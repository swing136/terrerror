using System;
using System.Net;
using System.Xml;

namespace Open.Nat
{
	// Token: 0x02000020 RID: 32
	internal class GetExternalIPAddressResponseMessage : ResponseMessageBase
	{
		// Token: 0x060000A5 RID: 165 RVA: 0x0000418C File Offset: 0x0000238C
		public GetExternalIPAddressResponseMessage(XmlDocument response, string serviceType) : base(response, serviceType, "GetExternalIPAddressResponseMessage")
		{
			IPAddress externalIPAddress;
			if (IPAddress.TryParse(base.GetNode().GetXmlElementText("NewExternalIPAddress"), out externalIPAddress))
			{
				this.ExternalIPAddress = externalIPAddress;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x000041C6 File Offset: 0x000023C6
		// (set) Token: 0x060000A7 RID: 167 RVA: 0x000041CE File Offset: 0x000023CE
		public IPAddress ExternalIPAddress { get; private set; }
	}
}

using System;
using System.Xml;

namespace Open.Nat
{
	// Token: 0x02000021 RID: 33
	internal class GetPortMappingEntryResponseMessage : ResponseMessageBase
	{
		// Token: 0x060000A8 RID: 168 RVA: 0x000041D8 File Offset: 0x000023D8
		internal GetPortMappingEntryResponseMessage(XmlDocument response, string serviceType, bool genericMapping) : base(response, serviceType, genericMapping ? "GetGenericPortMappingEntryResponseMessage" : "GetSpecificPortMappingEntryResponseMessage")
		{
			XmlNode node = base.GetNode();
			this.RemoteHost = (genericMapping ? node.GetXmlElementText("NewRemoteHost") : string.Empty);
			this.ExternalPort = (genericMapping ? Convert.ToInt32(node.GetXmlElementText("NewExternalPort")) : 65535);
			if (genericMapping)
			{
				this.Protocol = (node.GetXmlElementText("NewProtocol").Equals("TCP", StringComparison.InvariantCultureIgnoreCase) ? Protocol.Tcp : Protocol.Udp);
			}
			else
			{
				this.Protocol = Protocol.Udp;
			}
			this.InternalPort = Convert.ToInt32(node.GetXmlElementText("NewInternalPort"));
			this.InternalClient = node.GetXmlElementText("NewInternalClient");
			this.Enabled = (node.GetXmlElementText("NewEnabled") == "1");
			this.PortMappingDescription = node.GetXmlElementText("NewPortMappingDescription");
			this.LeaseDuration = Convert.ToInt32(node.GetXmlElementText("NewLeaseDuration"));
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x000042D5 File Offset: 0x000024D5
		// (set) Token: 0x060000AA RID: 170 RVA: 0x000042DD File Offset: 0x000024DD
		public string RemoteHost { get; private set; }

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000AB RID: 171 RVA: 0x000042E6 File Offset: 0x000024E6
		// (set) Token: 0x060000AC RID: 172 RVA: 0x000042EE File Offset: 0x000024EE
		public int ExternalPort { get; private set; }

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000AD RID: 173 RVA: 0x000042F7 File Offset: 0x000024F7
		// (set) Token: 0x060000AE RID: 174 RVA: 0x000042FF File Offset: 0x000024FF
		public Protocol Protocol { get; private set; }

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000AF RID: 175 RVA: 0x00004308 File Offset: 0x00002508
		// (set) Token: 0x060000B0 RID: 176 RVA: 0x00004310 File Offset: 0x00002510
		public int InternalPort { get; private set; }

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x00004319 File Offset: 0x00002519
		// (set) Token: 0x060000B2 RID: 178 RVA: 0x00004321 File Offset: 0x00002521
		public string InternalClient { get; private set; }

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x0000432A File Offset: 0x0000252A
		// (set) Token: 0x060000B4 RID: 180 RVA: 0x00004332 File Offset: 0x00002532
		public bool Enabled { get; private set; }

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x0000433B File Offset: 0x0000253B
		// (set) Token: 0x060000B6 RID: 182 RVA: 0x00004343 File Offset: 0x00002543
		public string PortMappingDescription { get; private set; }

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x0000434C File Offset: 0x0000254C
		// (set) Token: 0x060000B8 RID: 184 RVA: 0x00004354 File Offset: 0x00002554
		public int LeaseDuration { get; private set; }
	}
}

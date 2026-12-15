using System;
using System.Collections.Generic;
using System.Net;

namespace Open.Nat
{
	// Token: 0x0200001B RID: 27
	internal class CreatePortMappingRequestMessage : RequestMessageBase
	{
		// Token: 0x0600009B RID: 155 RVA: 0x00003F5F File Offset: 0x0000215F
		public CreatePortMappingRequestMessage(Mapping mapping)
		{
			this._mapping = mapping;
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00003F70 File Offset: 0x00002170
		public override IDictionary<string, object> ToXml()
		{
			string value = this._mapping.PublicIP.Equals(IPAddress.None) ? string.Empty : this._mapping.PublicIP.ToString();
			return new Dictionary<string, object>
			{
				{
					"NewRemoteHost",
					value
				},
				{
					"NewExternalPort",
					this._mapping.PublicPort
				},
				{
					"NewProtocol",
					(this._mapping.Protocol == Protocol.Tcp) ? "TCP" : "UDP"
				},
				{
					"NewInternalPort",
					this._mapping.PrivatePort
				},
				{
					"NewInternalClient",
					this._mapping.PrivateIP
				},
				{
					"NewEnabled",
					1
				},
				{
					"NewPortMappingDescription",
					this._mapping.Description
				},
				{
					"NewLeaseDuration",
					this._mapping.Lifetime
				}
			};
		}

		// Token: 0x0400004A RID: 74
		private readonly Mapping _mapping;
	}
}

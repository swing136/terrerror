using System;
using System.Collections.Generic;

namespace Open.Nat
{
	// Token: 0x0200001C RID: 28
	internal class DeletePortMappingRequestMessage : RequestMessageBase
	{
		// Token: 0x0600009D RID: 157 RVA: 0x0000406F File Offset: 0x0000226F
		public DeletePortMappingRequestMessage(Mapping mapping)
		{
			this._mapping = mapping;
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00004080 File Offset: 0x00002280
		public override IDictionary<string, object> ToXml()
		{
			return new Dictionary<string, object>
			{
				{
					"NewRemoteHost",
					string.Empty
				},
				{
					"NewExternalPort",
					this._mapping.PublicPort
				},
				{
					"NewProtocol",
					(this._mapping.Protocol == Protocol.Tcp) ? "TCP" : "UDP"
				}
			};
		}

		// Token: 0x0400004B RID: 75
		private readonly Mapping _mapping;
	}
}

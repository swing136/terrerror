using System;
using System.Collections.Generic;

namespace Open.Nat
{
	// Token: 0x0200001F RID: 31
	internal class GetSpecificPortMappingEntryRequestMessage : RequestMessageBase
	{
		// Token: 0x060000A3 RID: 163 RVA: 0x0000411C File Offset: 0x0000231C
		public GetSpecificPortMappingEntryRequestMessage(Protocol protocol, int externalPort)
		{
			this._protocol = protocol;
			this._externalPort = externalPort;
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00004134 File Offset: 0x00002334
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
					this._externalPort
				},
				{
					"NewProtocol",
					(this._protocol == Protocol.Tcp) ? "TCP" : "UDP"
				}
			};
		}

		// Token: 0x0400004D RID: 77
		private readonly int _externalPort;

		// Token: 0x0400004E RID: 78
		private readonly Protocol _protocol;
	}
}

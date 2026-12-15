using System;
using System.Collections.Generic;

namespace Open.Nat
{
	// Token: 0x0200001E RID: 30
	internal class GetGenericPortMappingEntry : RequestMessageBase
	{
		// Token: 0x060000A1 RID: 161 RVA: 0x000040F0 File Offset: 0x000022F0
		public GetGenericPortMappingEntry(int index)
		{
			this._index = index;
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x000040FF File Offset: 0x000022FF
		public override IDictionary<string, object> ToXml()
		{
			return new Dictionary<string, object>
			{
				{
					"NewPortMappingIndex",
					this._index
				}
			};
		}

		// Token: 0x0400004C RID: 76
		private readonly int _index;
	}
}

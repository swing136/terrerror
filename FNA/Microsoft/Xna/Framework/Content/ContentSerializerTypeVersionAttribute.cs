using System;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x02000143 RID: 323
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
	public sealed class ContentSerializerTypeVersionAttribute : Attribute
	{
		// Token: 0x1700036E RID: 878
		// (get) Token: 0x060017B1 RID: 6065 RVA: 0x0003B81A File Offset: 0x00039A1A
		// (set) Token: 0x060017B2 RID: 6066 RVA: 0x0003B822 File Offset: 0x00039A22
		public int TypeVersion { get; private set; }

		// Token: 0x060017B3 RID: 6067 RVA: 0x0003B82B File Offset: 0x00039A2B
		public ContentSerializerTypeVersionAttribute(int typeVersion)
		{
			this.TypeVersion = typeVersion;
		}
	}
}

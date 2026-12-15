using System;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x02000142 RID: 322
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
	public sealed class ContentSerializerRuntimeTypeAttribute : Attribute
	{
		// Token: 0x1700036D RID: 877
		// (get) Token: 0x060017AE RID: 6062 RVA: 0x0003B7FA File Offset: 0x000399FA
		// (set) Token: 0x060017AF RID: 6063 RVA: 0x0003B802 File Offset: 0x00039A02
		public string RuntimeType { get; private set; }

		// Token: 0x060017B0 RID: 6064 RVA: 0x0003B80B File Offset: 0x00039A0B
		public ContentSerializerRuntimeTypeAttribute(string runtimeType)
		{
			this.RuntimeType = runtimeType;
		}
	}
}

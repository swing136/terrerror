using System;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x02000140 RID: 320
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class ContentSerializerCollectionItemNameAttribute : Attribute
	{
		// Token: 0x1700036C RID: 876
		// (get) Token: 0x060017AA RID: 6058 RVA: 0x0003B7D2 File Offset: 0x000399D2
		// (set) Token: 0x060017AB RID: 6059 RVA: 0x0003B7DA File Offset: 0x000399DA
		public string CollectionItemName { get; private set; }

		// Token: 0x060017AC RID: 6060 RVA: 0x0003B7E3 File Offset: 0x000399E3
		public ContentSerializerCollectionItemNameAttribute(string collectionItemName)
		{
			this.CollectionItemName = collectionItemName;
		}
	}
}

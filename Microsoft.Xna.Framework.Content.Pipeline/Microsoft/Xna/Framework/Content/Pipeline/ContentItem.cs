using System;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x0200007C RID: 124
	public class ContentItem
	{
		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000216 RID: 534 RVA: 0x0000F02C File Offset: 0x0000E42C
		// (set) Token: 0x06000217 RID: 535 RVA: 0x0000F040 File Offset: 0x0000E440
		[ContentSerializer(Optional = true)]
		public string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000218 RID: 536 RVA: 0x0000F054 File Offset: 0x0000E454
		// (set) Token: 0x06000219 RID: 537 RVA: 0x0000F068 File Offset: 0x0000E468
		[ContentSerializer(Optional = true)]
		public ContentIdentity Identity
		{
			get
			{
				return this.identity;
			}
			set
			{
				this.identity = value;
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x0600021A RID: 538 RVA: 0x0000F07C File Offset: 0x0000E47C
		[ContentSerializer(Optional = true)]
		public OpaqueDataDictionary OpaqueData
		{
			get
			{
				return this.opaqueData;
			}
		}

		// Token: 0x0400015B RID: 347
		private string name;

		// Token: 0x0400015C RID: 348
		private ContentIdentity identity;

		// Token: 0x0400015D RID: 349
		private OpaqueDataDictionary opaqueData = new OpaqueDataDictionary();
	}
}

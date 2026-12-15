using System;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x0200013F RID: 319
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
	public sealed class ContentSerializerAttribute : Attribute
	{
		// Token: 0x17000365 RID: 869
		// (get) Token: 0x0600179B RID: 6043 RVA: 0x0003B6DF File Offset: 0x000398DF
		// (set) Token: 0x0600179C RID: 6044 RVA: 0x0003B6E7 File Offset: 0x000398E7
		public bool AllowNull { get; set; }

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x0600179D RID: 6045 RVA: 0x0003B6F0 File Offset: 0x000398F0
		// (set) Token: 0x0600179E RID: 6046 RVA: 0x0003B70B File Offset: 0x0003990B
		public string CollectionItemName
		{
			get
			{
				if (string.IsNullOrEmpty(this.collectionItemName))
				{
					return "Item";
				}
				return this.collectionItemName;
			}
			set
			{
				this.collectionItemName = value;
			}
		}

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x0600179F RID: 6047 RVA: 0x0003B714 File Offset: 0x00039914
		// (set) Token: 0x060017A0 RID: 6048 RVA: 0x0003B71C File Offset: 0x0003991C
		public string ElementName { get; set; }

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x060017A1 RID: 6049 RVA: 0x0003B725 File Offset: 0x00039925
		// (set) Token: 0x060017A2 RID: 6050 RVA: 0x0003B72D File Offset: 0x0003992D
		public bool FlattenContent { get; set; }

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x060017A3 RID: 6051 RVA: 0x0003B736 File Offset: 0x00039936
		public bool HasCollectionItemName
		{
			get
			{
				return !string.IsNullOrEmpty(this.collectionItemName);
			}
		}

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x060017A4 RID: 6052 RVA: 0x0003B746 File Offset: 0x00039946
		// (set) Token: 0x060017A5 RID: 6053 RVA: 0x0003B74E File Offset: 0x0003994E
		public bool Optional { get; set; }

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x060017A6 RID: 6054 RVA: 0x0003B757 File Offset: 0x00039957
		// (set) Token: 0x060017A7 RID: 6055 RVA: 0x0003B75F File Offset: 0x0003995F
		public bool SharedResource { get; set; }

		// Token: 0x060017A8 RID: 6056 RVA: 0x0003B768 File Offset: 0x00039968
		public ContentSerializerAttribute()
		{
			this.AllowNull = true;
		}

		// Token: 0x060017A9 RID: 6057 RVA: 0x0003B778 File Offset: 0x00039978
		public ContentSerializerAttribute Clone()
		{
			return new ContentSerializerAttribute
			{
				AllowNull = this.AllowNull,
				collectionItemName = this.collectionItemName,
				ElementName = this.ElementName,
				FlattenContent = this.FlattenContent,
				Optional = this.Optional,
				SharedResource = this.SharedResource
			};
		}

		// Token: 0x04000AC8 RID: 2760
		private string collectionItemName;
	}
}

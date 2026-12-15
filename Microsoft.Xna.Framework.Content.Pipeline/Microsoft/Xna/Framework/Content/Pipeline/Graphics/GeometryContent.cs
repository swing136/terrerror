using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Graphics
{
	// Token: 0x020000BD RID: 189
	public class GeometryContent : ContentItem
	{
		// Token: 0x06000400 RID: 1024 RVA: 0x00016BF8 File Offset: 0x00015FF8
		public GeometryContent()
		{
			this.indices = new IndexCollection();
			this.vertices = new VertexContent(this);
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000401 RID: 1025 RVA: 0x00016C24 File Offset: 0x00016024
		// (set) Token: 0x06000402 RID: 1026 RVA: 0x00016C38 File Offset: 0x00016038
		[ContentSerializerIgnore]
		public MeshContent Parent
		{
			get
			{
				return this.parent;
			}
			internal set
			{
				this.parent = value;
			}
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000403 RID: 1027 RVA: 0x00016C4C File Offset: 0x0001604C
		// (set) Token: 0x06000404 RID: 1028 RVA: 0x00016C60 File Offset: 0x00016060
		[ContentSerializer(Optional = true, SharedResource = true)]
		public MaterialContent Material
		{
			get
			{
				return this.material;
			}
			set
			{
				this.material = value;
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000405 RID: 1029 RVA: 0x00016C74 File Offset: 0x00016074
		public IndexCollection Indices
		{
			get
			{
				return this.indices;
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000406 RID: 1030 RVA: 0x00016C88 File Offset: 0x00016088
		public VertexContent Vertices
		{
			get
			{
				return this.vertices;
			}
		}

		// Token: 0x0400025D RID: 605
		private MeshContent parent;

		// Token: 0x0400025E RID: 606
		private MaterialContent material;

		// Token: 0x0400025F RID: 607
		private IndexCollection indices;

		// Token: 0x04000260 RID: 608
		private VertexContent vertices;
	}
}

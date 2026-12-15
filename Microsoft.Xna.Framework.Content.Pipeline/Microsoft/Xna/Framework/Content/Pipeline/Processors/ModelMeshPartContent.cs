using System;
using Microsoft.Xna.Framework.Content.Pipeline.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Processors
{
	// Token: 0x02000113 RID: 275
	public sealed class ModelMeshPartContent
	{
		// Token: 0x060006AF RID: 1711 RVA: 0x000230B4 File Offset: 0x000224B4
		internal ModelMeshPartContent(VertexBufferContent vertexBuffer, IndexCollection indices, int vertexOffset, int numVertices, int startIndex, int primitiveCount)
		{
			this.vertexBuffer = vertexBuffer;
			this.indexBuffer = indices;
			this.vertexOffset = vertexOffset;
			this.numVertices = numVertices;
			this.startIndex = startIndex;
			this.primitiveCount = primitiveCount;
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x000230F4 File Offset: 0x000224F4
		private ModelMeshPartContent()
		{
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x060006B1 RID: 1713 RVA: 0x00023108 File Offset: 0x00022508
		public int VertexOffset
		{
			get
			{
				return this.vertexOffset;
			}
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x060006B2 RID: 1714 RVA: 0x0002311C File Offset: 0x0002251C
		public int NumVertices
		{
			get
			{
				return this.numVertices;
			}
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x060006B3 RID: 1715 RVA: 0x00023130 File Offset: 0x00022530
		public int StartIndex
		{
			get
			{
				return this.startIndex;
			}
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x060006B4 RID: 1716 RVA: 0x00023144 File Offset: 0x00022544
		public int PrimitiveCount
		{
			get
			{
				return this.primitiveCount;
			}
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x060006B5 RID: 1717 RVA: 0x00023158 File Offset: 0x00022558
		// (set) Token: 0x060006B6 RID: 1718 RVA: 0x0002316C File Offset: 0x0002256C
		[ContentSerializer(SharedResource = true)]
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

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x060006B7 RID: 1719 RVA: 0x00023180 File Offset: 0x00022580
		[ContentSerializerIgnore]
		public VertexBufferContent VertexBuffer
		{
			get
			{
				return this.vertexBuffer;
			}
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x060006B8 RID: 1720 RVA: 0x00023194 File Offset: 0x00022594
		[ContentSerializerIgnore]
		public IndexCollection IndexBuffer
		{
			get
			{
				return this.indexBuffer;
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x060006B9 RID: 1721 RVA: 0x000231A8 File Offset: 0x000225A8
		// (set) Token: 0x060006BA RID: 1722 RVA: 0x000231BC File Offset: 0x000225BC
		[ContentSerializer(SharedResource = true)]
		public object Tag
		{
			get
			{
				return this.tag;
			}
			set
			{
				this.tag = value;
			}
		}

		// Token: 0x0400033E RID: 830
		[ContentSerializer(ElementName = "VertexOffset")]
		private int vertexOffset;

		// Token: 0x0400033F RID: 831
		[ContentSerializer(ElementName = "NumVertices")]
		private int numVertices;

		// Token: 0x04000340 RID: 832
		[ContentSerializer(ElementName = "StartIndex")]
		private int startIndex;

		// Token: 0x04000341 RID: 833
		[ContentSerializer(ElementName = "PrimitiveCount")]
		private int primitiveCount;

		// Token: 0x04000342 RID: 834
		private MaterialContent material;

		// Token: 0x04000343 RID: 835
		[ContentSerializer(ElementName = "VertexBuffer", SharedResource = true)]
		private VertexBufferContent vertexBuffer;

		// Token: 0x04000344 RID: 836
		[ContentSerializer(ElementName = "IndexBuffer", SharedResource = true)]
		private IndexCollection indexBuffer;

		// Token: 0x04000345 RID: 837
		private object tag;
	}
}

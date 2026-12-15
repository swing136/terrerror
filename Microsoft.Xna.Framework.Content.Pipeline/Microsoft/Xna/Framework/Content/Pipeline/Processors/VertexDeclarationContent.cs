using System;
using System.Collections.ObjectModel;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Processors
{
	// Token: 0x02000119 RID: 281
	public class VertexDeclarationContent : ContentItem
	{
		// Token: 0x17000277 RID: 631
		// (get) Token: 0x060006E8 RID: 1768 RVA: 0x0002391C File Offset: 0x00022D1C
		[ContentSerializer(CollectionItemName = "VertexElement")]
		public Collection<VertexElement> VertexElements
		{
			get
			{
				return this.vertexElements;
			}
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x060006E9 RID: 1769 RVA: 0x00023930 File Offset: 0x00022D30
		// (set) Token: 0x060006EA RID: 1770 RVA: 0x00023944 File Offset: 0x00022D44
		public int? VertexStride
		{
			get
			{
				return this.vertexStride;
			}
			set
			{
				if (value <= 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.vertexStride = value;
			}
		}

		// Token: 0x04000358 RID: 856
		private Collection<VertexElement> vertexElements = new Collection<VertexElement>();

		// Token: 0x04000359 RID: 857
		private int? vertexStride;
	}
}

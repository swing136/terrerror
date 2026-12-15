using System;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x020000D9 RID: 217
	public struct VertexElement
	{
		// Token: 0x17000339 RID: 825
		// (get) Token: 0x0600157A RID: 5498 RVA: 0x0003513E File Offset: 0x0003333E
		// (set) Token: 0x0600157B RID: 5499 RVA: 0x00035146 File Offset: 0x00033346
		public int Offset
		{
			get
			{
				return this.offset;
			}
			set
			{
				this.offset = value;
			}
		}

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x0600157C RID: 5500 RVA: 0x0003514F File Offset: 0x0003334F
		// (set) Token: 0x0600157D RID: 5501 RVA: 0x00035157 File Offset: 0x00033357
		public VertexElementFormat VertexElementFormat
		{
			get
			{
				return this.vertexElementFormat;
			}
			set
			{
				this.vertexElementFormat = value;
			}
		}

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x0600157E RID: 5502 RVA: 0x00035160 File Offset: 0x00033360
		// (set) Token: 0x0600157F RID: 5503 RVA: 0x00035168 File Offset: 0x00033368
		public VertexElementUsage VertexElementUsage
		{
			get
			{
				return this.vertexElementUsage;
			}
			set
			{
				this.vertexElementUsage = value;
			}
		}

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06001580 RID: 5504 RVA: 0x00035171 File Offset: 0x00033371
		// (set) Token: 0x06001581 RID: 5505 RVA: 0x00035179 File Offset: 0x00033379
		public int UsageIndex
		{
			get
			{
				return this.usageIndex;
			}
			set
			{
				this.usageIndex = value;
			}
		}

		// Token: 0x06001582 RID: 5506 RVA: 0x00035182 File Offset: 0x00033382
		public VertexElement(int offset, VertexElementFormat elementFormat, VertexElementUsage elementUsage, int usageIndex)
		{
			this = default(VertexElement);
			this.Offset = offset;
			this.UsageIndex = usageIndex;
			this.VertexElementFormat = elementFormat;
			this.VertexElementUsage = elementUsage;
		}

		// Token: 0x06001583 RID: 5507 RVA: 0x000351A8 File Offset: 0x000333A8
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06001584 RID: 5508 RVA: 0x000351AC File Offset: 0x000333AC
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"{{Offset:",
				this.Offset.ToString(),
				" Format:",
				this.VertexElementFormat.ToString(),
				" Usage:",
				this.VertexElementUsage.ToString(),
				" UsageIndex: ",
				this.UsageIndex.ToString(),
				"}}"
			});
		}

		// Token: 0x06001585 RID: 5509 RVA: 0x0003523D File Offset: 0x0003343D
		public override bool Equals(object obj)
		{
			return obj != null && !(obj.GetType() != base.GetType()) && this == (VertexElement)obj;
		}

		// Token: 0x06001586 RID: 5510 RVA: 0x00035274 File Offset: 0x00033474
		public static bool operator ==(VertexElement left, VertexElement right)
		{
			return left.Offset == right.Offset && left.UsageIndex == right.UsageIndex && left.VertexElementUsage == right.VertexElementUsage && left.VertexElementFormat == right.VertexElementFormat;
		}

		// Token: 0x06001587 RID: 5511 RVA: 0x000352C3 File Offset: 0x000334C3
		public static bool operator !=(VertexElement left, VertexElement right)
		{
			return !(left == right);
		}

		// Token: 0x04000A5D RID: 2653
		private int offset;

		// Token: 0x04000A5E RID: 2654
		private VertexElementFormat vertexElementFormat;

		// Token: 0x04000A5F RID: 2655
		private VertexElementUsage vertexElementUsage;

		// Token: 0x04000A60 RID: 2656
		private int usageIndex;
	}
}

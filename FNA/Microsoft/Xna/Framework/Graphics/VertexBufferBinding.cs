using System;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x020000D6 RID: 214
	public struct VertexBufferBinding
	{
		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06001567 RID: 5479 RVA: 0x00034EC5 File Offset: 0x000330C5
		public int InstanceFrequency
		{
			get
			{
				return this.instanceFrequency;
			}
		}

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x06001568 RID: 5480 RVA: 0x00034ECD File Offset: 0x000330CD
		public VertexBuffer VertexBuffer
		{
			get
			{
				return this.vertexBuffer;
			}
		}

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x06001569 RID: 5481 RVA: 0x00034ED5 File Offset: 0x000330D5
		public int VertexOffset
		{
			get
			{
				return this.vertexOffset;
			}
		}

		// Token: 0x0600156A RID: 5482 RVA: 0x00034EDD File Offset: 0x000330DD
		public VertexBufferBinding(VertexBuffer vertexBuffer)
		{
			this.vertexBuffer = vertexBuffer;
			this.vertexOffset = 0;
			this.instanceFrequency = 0;
		}

		// Token: 0x0600156B RID: 5483 RVA: 0x00034EF4 File Offset: 0x000330F4
		public VertexBufferBinding(VertexBuffer vertexBuffer, int vertexOffset)
		{
			this.vertexBuffer = vertexBuffer;
			this.vertexOffset = vertexOffset;
			this.instanceFrequency = 0;
		}

		// Token: 0x0600156C RID: 5484 RVA: 0x00034F0B File Offset: 0x0003310B
		public VertexBufferBinding(VertexBuffer vertexBuffer, int vertexOffset, int instanceFrequency)
		{
			this.vertexBuffer = vertexBuffer;
			this.vertexOffset = vertexOffset;
			this.instanceFrequency = instanceFrequency;
		}

		// Token: 0x0600156D RID: 5485 RVA: 0x00034F22 File Offset: 0x00033122
		public static implicit operator VertexBufferBinding(VertexBuffer buffer)
		{
			return new VertexBufferBinding(buffer);
		}

		// Token: 0x04000A54 RID: 2644
		private VertexBuffer vertexBuffer;

		// Token: 0x04000A55 RID: 2645
		private int vertexOffset;

		// Token: 0x04000A56 RID: 2646
		private int instanceFrequency;

		// Token: 0x04000A57 RID: 2647
		internal static readonly VertexBufferBinding None = new VertexBufferBinding(null);
	}
}

using System;
using System.Runtime.InteropServices;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x020000DD RID: 221
	[Serializable]
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct VertexPositionColorTexture : IVertexType
	{
		// Token: 0x1700033E RID: 830
		// (get) Token: 0x06001590 RID: 5520 RVA: 0x000353DF File Offset: 0x000335DF
		VertexDeclaration IVertexType.VertexDeclaration
		{
			get
			{
				return VertexPositionColorTexture.VertexDeclaration;
			}
		}

		// Token: 0x06001592 RID: 5522 RVA: 0x00035437 File Offset: 0x00033637
		public VertexPositionColorTexture(Vector3 position, Color color, Vector2 textureCoordinate)
		{
			this.Position = position;
			this.Color = color;
			this.TextureCoordinate = textureCoordinate;
		}

		// Token: 0x06001593 RID: 5523 RVA: 0x0003544E File Offset: 0x0003364E
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06001594 RID: 5524 RVA: 0x00035454 File Offset: 0x00033654
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"{{Position:",
				this.Position.ToString(),
				" Color:",
				this.Color.ToString(),
				" TextureCoordinate:",
				this.TextureCoordinate.ToString(),
				"}}"
			});
		}

		// Token: 0x06001595 RID: 5525 RVA: 0x000354C8 File Offset: 0x000336C8
		public static bool operator ==(VertexPositionColorTexture left, VertexPositionColorTexture right)
		{
			return left.Position == right.Position && left.Color == right.Color && left.TextureCoordinate == right.TextureCoordinate;
		}

		// Token: 0x06001596 RID: 5526 RVA: 0x00035503 File Offset: 0x00033703
		public static bool operator !=(VertexPositionColorTexture left, VertexPositionColorTexture right)
		{
			return !(left == right);
		}

		// Token: 0x06001597 RID: 5527 RVA: 0x0003550F File Offset: 0x0003370F
		public override bool Equals(object obj)
		{
			return obj != null && !(obj.GetType() != base.GetType()) && this == (VertexPositionColorTexture)obj;
		}

		// Token: 0x04000A7F RID: 2687
		public Vector3 Position;

		// Token: 0x04000A80 RID: 2688
		public Color Color;

		// Token: 0x04000A81 RID: 2689
		public Vector2 TextureCoordinate;

		// Token: 0x04000A82 RID: 2690
		public static readonly VertexDeclaration VertexDeclaration = new VertexDeclaration(new VertexElement[]
		{
			new VertexElement(0, VertexElementFormat.Vector3, VertexElementUsage.Position, 0),
			new VertexElement(12, VertexElementFormat.Color, VertexElementUsage.Color, 0),
			new VertexElement(16, VertexElementFormat.Vector2, VertexElementUsage.TextureCoordinate, 0)
		});
	}
}

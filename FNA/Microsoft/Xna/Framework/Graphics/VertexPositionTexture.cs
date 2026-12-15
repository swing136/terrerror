using System;
using System.Runtime.InteropServices;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x020000DF RID: 223
	[Serializable]
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct VertexPositionTexture : IVertexType
	{
		// Token: 0x17000340 RID: 832
		// (get) Token: 0x060015A0 RID: 5536 RVA: 0x000356AE File Offset: 0x000338AE
		VertexDeclaration IVertexType.VertexDeclaration
		{
			get
			{
				return VertexPositionTexture.VertexDeclaration;
			}
		}

		// Token: 0x060015A2 RID: 5538 RVA: 0x000356E8 File Offset: 0x000338E8
		public VertexPositionTexture(Vector3 position, Vector2 textureCoordinate)
		{
			this.Position = position;
			this.TextureCoordinate = textureCoordinate;
		}

		// Token: 0x060015A3 RID: 5539 RVA: 0x000356F8 File Offset: 0x000338F8
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x060015A4 RID: 5540 RVA: 0x000356FC File Offset: 0x000338FC
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"{{Position:",
				this.Position.ToString(),
				" TextureCoordinate:",
				this.TextureCoordinate.ToString(),
				"}}"
			});
		}

		// Token: 0x060015A5 RID: 5541 RVA: 0x00035754 File Offset: 0x00033954
		public static bool operator ==(VertexPositionTexture left, VertexPositionTexture right)
		{
			return left.Position == right.Position && left.TextureCoordinate == right.TextureCoordinate;
		}

		// Token: 0x060015A6 RID: 5542 RVA: 0x0003577C File Offset: 0x0003397C
		public static bool operator !=(VertexPositionTexture left, VertexPositionTexture right)
		{
			return !(left == right);
		}

		// Token: 0x060015A7 RID: 5543 RVA: 0x00035788 File Offset: 0x00033988
		public override bool Equals(object obj)
		{
			return obj != null && !(obj.GetType() != base.GetType()) && this == (VertexPositionTexture)obj;
		}

		// Token: 0x04000A87 RID: 2695
		public Vector3 Position;

		// Token: 0x04000A88 RID: 2696
		public Vector2 TextureCoordinate;

		// Token: 0x04000A89 RID: 2697
		public static readonly VertexDeclaration VertexDeclaration = new VertexDeclaration(new VertexElement[]
		{
			new VertexElement(0, VertexElementFormat.Vector3, VertexElementUsage.Position, 0),
			new VertexElement(12, VertexElementFormat.Vector2, VertexElementUsage.TextureCoordinate, 0)
		});
	}
}

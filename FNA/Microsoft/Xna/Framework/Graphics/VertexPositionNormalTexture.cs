using System;
using System.Runtime.InteropServices;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x020000DE RID: 222
	[Serializable]
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct VertexPositionNormalTexture : IVertexType
	{
		// Token: 0x1700033F RID: 831
		// (get) Token: 0x06001598 RID: 5528 RVA: 0x00035546 File Offset: 0x00033746
		VertexDeclaration IVertexType.VertexDeclaration
		{
			get
			{
				return VertexPositionNormalTexture.VertexDeclaration;
			}
		}

		// Token: 0x0600159A RID: 5530 RVA: 0x0003559F File Offset: 0x0003379F
		public VertexPositionNormalTexture(Vector3 position, Vector3 normal, Vector2 textureCoordinate)
		{
			this.Position = position;
			this.Normal = normal;
			this.TextureCoordinate = textureCoordinate;
		}

		// Token: 0x0600159B RID: 5531 RVA: 0x000355B6 File Offset: 0x000337B6
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x0600159C RID: 5532 RVA: 0x000355BC File Offset: 0x000337BC
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"{{Position:",
				this.Position.ToString(),
				" Normal:",
				this.Normal.ToString(),
				" TextureCoordinate:",
				this.TextureCoordinate.ToString(),
				"}}"
			});
		}

		// Token: 0x0600159D RID: 5533 RVA: 0x00035630 File Offset: 0x00033830
		public static bool operator ==(VertexPositionNormalTexture left, VertexPositionNormalTexture right)
		{
			return left.Position == right.Position && left.Normal == right.Normal && left.TextureCoordinate == right.TextureCoordinate;
		}

		// Token: 0x0600159E RID: 5534 RVA: 0x0003566B File Offset: 0x0003386B
		public static bool operator !=(VertexPositionNormalTexture left, VertexPositionNormalTexture right)
		{
			return !(left == right);
		}

		// Token: 0x0600159F RID: 5535 RVA: 0x00035677 File Offset: 0x00033877
		public override bool Equals(object obj)
		{
			return obj != null && !(obj.GetType() != base.GetType()) && this == (VertexPositionNormalTexture)obj;
		}

		// Token: 0x04000A83 RID: 2691
		public Vector3 Position;

		// Token: 0x04000A84 RID: 2692
		public Vector3 Normal;

		// Token: 0x04000A85 RID: 2693
		public Vector2 TextureCoordinate;

		// Token: 0x04000A86 RID: 2694
		public static readonly VertexDeclaration VertexDeclaration = new VertexDeclaration(new VertexElement[]
		{
			new VertexElement(0, VertexElementFormat.Vector3, VertexElementUsage.Position, 0),
			new VertexElement(12, VertexElementFormat.Vector3, VertexElementUsage.Normal, 0),
			new VertexElement(24, VertexElementFormat.Vector2, VertexElementUsage.TextureCoordinate, 0)
		});
	}
}

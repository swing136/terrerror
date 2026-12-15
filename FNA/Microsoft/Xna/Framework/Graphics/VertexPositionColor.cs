using System;
using System.Runtime.InteropServices;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x020000DC RID: 220
	[Serializable]
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct VertexPositionColor : IVertexType
	{
		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06001588 RID: 5512 RVA: 0x000352CF File Offset: 0x000334CF
		VertexDeclaration IVertexType.VertexDeclaration
		{
			get
			{
				return VertexPositionColor.VertexDeclaration;
			}
		}

		// Token: 0x0600158A RID: 5514 RVA: 0x00035309 File Offset: 0x00033509
		public VertexPositionColor(Vector3 position, Color color)
		{
			this.Position = position;
			this.Color = color;
		}

		// Token: 0x0600158B RID: 5515 RVA: 0x00035319 File Offset: 0x00033519
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x0600158C RID: 5516 RVA: 0x0003531C File Offset: 0x0003351C
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"{{Position:",
				this.Position.ToString(),
				" Color:",
				this.Color.ToString(),
				"}}"
			});
		}

		// Token: 0x0600158D RID: 5517 RVA: 0x00035374 File Offset: 0x00033574
		public static bool operator ==(VertexPositionColor left, VertexPositionColor right)
		{
			return left.Color == right.Color && left.Position == right.Position;
		}

		// Token: 0x0600158E RID: 5518 RVA: 0x0003539C File Offset: 0x0003359C
		public static bool operator !=(VertexPositionColor left, VertexPositionColor right)
		{
			return !(left == right);
		}

		// Token: 0x0600158F RID: 5519 RVA: 0x000353A8 File Offset: 0x000335A8
		public override bool Equals(object obj)
		{
			return obj != null && !(obj.GetType() != base.GetType()) && this == (VertexPositionColor)obj;
		}

		// Token: 0x04000A7C RID: 2684
		public Vector3 Position;

		// Token: 0x04000A7D RID: 2685
		public Color Color;

		// Token: 0x04000A7E RID: 2686
		public static readonly VertexDeclaration VertexDeclaration = new VertexDeclaration(new VertexElement[]
		{
			new VertexElement(0, VertexElementFormat.Vector3, VertexElementUsage.Position, 0),
			new VertexElement(12, VertexElementFormat.Color, VertexElementUsage.Color, 0)
		});
	}
}

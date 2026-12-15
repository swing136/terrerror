using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.Graphics
{
	// Token: 0x02000450 RID: 1104
	public class Camera
	{
		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06002A3A RID: 10810 RVA: 0x00528A8A File Offset: 0x00526C8A
		public Vector2 UnscaledPosition
		{
			get
			{
				return Main.screenPosition;
			}
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06002A3B RID: 10811 RVA: 0x0058A59F File Offset: 0x0058879F
		public Vector2 UnscaledSize
		{
			get
			{
				return new Vector2((float)Main.screenWidth, (float)Main.screenHeight);
			}
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06002A3C RID: 10812 RVA: 0x0058A5B2 File Offset: 0x005887B2
		public Vector2 ScaledPosition
		{
			get
			{
				return this.UnscaledPosition + this.GameViewMatrix.Translation;
			}
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06002A3D RID: 10813 RVA: 0x0058A5CA File Offset: 0x005887CA
		public Vector2 ScaledSize
		{
			get
			{
				return this.UnscaledSize - this.GameViewMatrix.Translation * 2f;
			}
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06002A3E RID: 10814 RVA: 0x0058A5EC File Offset: 0x005887EC
		public float BiggerScaledAxis
		{
			get
			{
				Vector2 scaledSize = this.ScaledSize;
				if (scaledSize.X <= scaledSize.Y)
				{
					return scaledSize.Y;
				}
				return scaledSize.X;
			}
		}

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06002A3F RID: 10815 RVA: 0x0058A61C File Offset: 0x0058881C
		public float SmallerScaledAxis
		{
			get
			{
				Vector2 scaledSize = this.ScaledSize;
				if (scaledSize.X >= scaledSize.Y)
				{
					return scaledSize.Y;
				}
				return scaledSize.X;
			}
		}

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x06002A40 RID: 10816 RVA: 0x0058A64B File Offset: 0x0058884B
		public RasterizerState Rasterizer
		{
			get
			{
				return Main.Rasterizer;
			}
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06002A41 RID: 10817 RVA: 0x0058A652 File Offset: 0x00588852
		public SamplerState Sampler
		{
			get
			{
				return Main.DefaultSamplerState;
			}
		}

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x06002A42 RID: 10818 RVA: 0x0058A659 File Offset: 0x00588859
		public SpriteViewMatrix GameViewMatrix
		{
			get
			{
				return Main.GameViewMatrix;
			}
		}

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x06002A43 RID: 10819 RVA: 0x0058A660 File Offset: 0x00588860
		public SpriteBatch SpriteBatch
		{
			get
			{
				return Main.spriteBatch;
			}
		}

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x06002A44 RID: 10820 RVA: 0x0058A667 File Offset: 0x00588867
		public Vector2 Center
		{
			get
			{
				return this.UnscaledPosition + this.UnscaledSize * 0.5f;
			}
		}
	}
}

using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.Graphics
{
	// Token: 0x02000463 RID: 1123
	public class Camera
	{
		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x06002BB4 RID: 11188 RVA: 0x0054D4FE File Offset: 0x0054B6FE
		public Vector2 UnscaledPosition
		{
			get
			{
				return Main.screenPosition;
			}
		}

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x06002BB5 RID: 11189 RVA: 0x0059708C File Offset: 0x0059528C
		public Vector2 UnscaledSize
		{
			get
			{
				return new Vector2((float)Main.screenWidth, (float)Main.screenHeight);
			}
		}

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x06002BB6 RID: 11190 RVA: 0x0059709F File Offset: 0x0059529F
		public Vector2 ScaledPosition
		{
			get
			{
				return this.UnscaledPosition + this.GameViewMatrix.Translation;
			}
		}

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x06002BB7 RID: 11191 RVA: 0x005970B7 File Offset: 0x005952B7
		public Vector2 ScaledSize
		{
			get
			{
				return this.UnscaledSize - this.GameViewMatrix.Translation * 2f;
			}
		}

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x06002BB8 RID: 11192 RVA: 0x005970DC File Offset: 0x005952DC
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

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x06002BB9 RID: 11193 RVA: 0x0059710C File Offset: 0x0059530C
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

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x06002BBA RID: 11194 RVA: 0x0059713B File Offset: 0x0059533B
		public RasterizerState Rasterizer
		{
			get
			{
				return Main.Rasterizer;
			}
		}

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x06002BBB RID: 11195 RVA: 0x00597142 File Offset: 0x00595342
		public SamplerState Sampler
		{
			get
			{
				return Main.DefaultSamplerState;
			}
		}

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x06002BBC RID: 11196 RVA: 0x00597149 File Offset: 0x00595349
		public SpriteViewMatrix GameViewMatrix
		{
			get
			{
				return Main.GameViewMatrix;
			}
		}

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x06002BBD RID: 11197 RVA: 0x00597150 File Offset: 0x00595350
		public SpriteBatch SpriteBatch
		{
			get
			{
				return Main.spriteBatch;
			}
		}

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x06002BBE RID: 11198 RVA: 0x00597157 File Offset: 0x00595357
		public Vector2 Center
		{
			get
			{
				return this.UnscaledPosition + this.UnscaledSize * 0.5f;
			}
		}
	}
}

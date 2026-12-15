using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.Graphics.Effects;
using Terraria.Utilities;

namespace Terraria.GameContent.Skies
{
	// Token: 0x02000A37 RID: 2615
	public class PartySky : CustomSky
	{
		// Token: 0x06004D9B RID: 19867 RVA: 0x006C5310 File Offset: 0x006C3510
		public override void OnLoad()
		{
			this._textures = new Asset<Texture2D>[3];
			for (int i = 0; i < this._textures.Length; i++)
			{
				this._textures[i] = TextureAssets.Extra[69 + i];
			}
			this.GenerateBalloons(false);
		}

		// Token: 0x06004D9C RID: 19868 RVA: 0x006C5358 File Offset: 0x006C3558
		private void GenerateBalloons(bool onlyMissing)
		{
			if (!onlyMissing)
			{
				this._balloons = new PartySky.Balloon[Main.maxTilesY / 4];
			}
			for (int i = 0; i < this._balloons.Length; i++)
			{
				if (!onlyMissing || !this._balloons[i].Active)
				{
					int num = (int)((double)Main.screenPosition.Y * 0.7 - (double)Main.screenHeight);
					int minValue = (int)((double)num - Main.worldSurface * 16.0);
					this._balloons[i].Position = new Vector2((float)(this._random.Next(0, Main.maxTilesX) * 16), (float)this._random.Next(minValue, num));
					this.ResetBalloon(i);
					this._balloons[i].Active = true;
				}
			}
			this._balloonsDrawing = this._balloons.Length;
		}

		// Token: 0x06004D9D RID: 19869 RVA: 0x006C5440 File Offset: 0x006C3640
		public void ResetBalloon(int i)
		{
			this._balloons[i].Depth = (float)i / (float)this._balloons.Length * 1.75f + 1.6f;
			this._balloons[i].Speed = -1.5f - 2.5f * (float)this._random.NextDouble();
			this._balloons[i].Texture = this._textures[this._random.Next(2)].Value;
			this._balloons[i].Variant = this._random.Next(3);
			if (this._random.Next(30) == 0)
			{
				this._balloons[i].Texture = this._textures[2].Value;
			}
		}

		// Token: 0x06004D9E RID: 19870 RVA: 0x006C5514 File Offset: 0x006C3714
		public override void Update(GameTime gameTime)
		{
			if (!PartySky.MultipleSkyWorkaroundFix && Main.dayRate == 0)
			{
				return;
			}
			PartySky.MultipleSkyWorkaroundFix = false;
			if (FocusHelper.PauseSkies)
			{
				return;
			}
			for (int i = 0; i < this._balloons.Length; i++)
			{
				if (this._balloons[i].Active)
				{
					PartySky.Balloon[] balloons = this._balloons;
					int num = i;
					int frame = balloons[num].Frame;
					balloons[num].Frame = frame + 1;
					PartySky.Balloon[] balloons2 = this._balloons;
					int num2 = i;
					balloons2[num2].Position.Y = balloons2[num2].Position.Y + this._balloons[i].Speed;
					PartySky.Balloon[] balloons3 = this._balloons;
					int num3 = i;
					balloons3[num3].Position.X = balloons3[num3].Position.X + Main.windSpeedCurrent * (3f - this._balloons[i].Speed);
					if (this._balloons[i].Position.Y < 300f)
					{
						if (!this._leaving)
						{
							this.ResetBalloon(i);
							this._balloons[i].Position = new Vector2((float)(this._random.Next(0, Main.maxTilesX) * 16), (float)Main.worldSurface * 16f + 1600f);
							if (this._random.Next(30) == 0)
							{
								this._balloons[i].Texture = this._textures[2].Value;
							}
						}
						else
						{
							this._balloons[i].Active = false;
							this._balloonsDrawing--;
						}
					}
				}
			}
			if (this._balloonsDrawing == 0)
			{
				this._active = false;
			}
			this._active = true;
		}

		// Token: 0x06004D9F RID: 19871 RVA: 0x006C56BC File Offset: 0x006C38BC
		public override void Draw(SpriteBatch spriteBatch, float minDepth, float maxDepth)
		{
			if (Main.gameMenu && this._active)
			{
				this._active = false;
				this._leaving = false;
				for (int i = 0; i < this._balloons.Length; i++)
				{
					this._balloons[i].Active = false;
				}
			}
			if ((double)Main.screenPosition.Y > Main.worldSurface * 16.0 || Main.gameMenu)
			{
				return;
			}
			if (this.Opacity <= 0f)
			{
				return;
			}
			int num = -1;
			int num2 = 0;
			for (int j = 0; j < this._balloons.Length; j++)
			{
				float depth = this._balloons[j].Depth;
				if (num == -1 && depth < maxDepth)
				{
					num = j;
				}
				if (depth <= minDepth)
				{
					break;
				}
				num2 = j;
			}
			if (num == -1)
			{
				return;
			}
			Vector2 value = Main.screenPosition + new Vector2((float)(Main.screenWidth >> 1), (float)(Main.screenHeight >> 1));
			Rectangle rectangle = new Rectangle(-1000, -1000, Main.screenWidth + 1000, Main.screenHeight + 1000);
			for (int k = num; k < num2; k++)
			{
				if (this._balloons[k].Active)
				{
					Color value2 = new Color(Main.ColorOfTheSkies.ToVector4() * 0.9f + new Vector4(0.1f)) * 0.8f;
					float num3 = 1f;
					if (this._balloons[k].Depth > 3f)
					{
						num3 = 0.6f;
					}
					else if ((double)this._balloons[k].Depth > 2.5)
					{
						num3 = 0.7f;
					}
					else if (this._balloons[k].Depth > 2f)
					{
						num3 = 0.8f;
					}
					else if ((double)this._balloons[k].Depth > 1.5)
					{
						num3 = 0.9f;
					}
					num3 *= 0.9f;
					value2 = new Color((int)((float)value2.R * num3), (int)((float)value2.G * num3), (int)((float)value2.B * num3), (int)((float)value2.A * num3));
					Vector2 vector = new Vector2(1f / this._balloons[k].Depth, 0.9f / this._balloons[k].Depth);
					Vector2 vector2 = this._balloons[k].Position;
					vector2 = (vector2 - value) * vector + value - Main.screenPosition;
					vector2.X = (vector2.X + 500f) % 4000f;
					if (vector2.X < 0f)
					{
						vector2.X += 4000f;
					}
					vector2.X -= 500f;
					if (rectangle.Contains((int)vector2.X, (int)vector2.Y))
					{
						spriteBatch.Draw(this._balloons[k].Texture, vector2, new Rectangle?(this._balloons[k].GetSourceRectangle()), value2 * this.Opacity, 0f, Vector2.Zero, vector.X * 2f, SpriteEffects.None, 0f);
					}
				}
			}
		}

		// Token: 0x06004DA0 RID: 19872 RVA: 0x006C5A32 File Offset: 0x006C3C32
		public override void Activate(Vector2 position, params object[] args)
		{
			if (this._active)
			{
				this._leaving = false;
				this.GenerateBalloons(true);
				return;
			}
			this.GenerateBalloons(false);
			this._active = true;
			this._leaving = false;
		}

		// Token: 0x06004DA1 RID: 19873 RVA: 0x006C5A60 File Offset: 0x006C3C60
		public override void Deactivate(params object[] args)
		{
			this._leaving = true;
		}

		// Token: 0x06004DA2 RID: 19874 RVA: 0x006C5A69 File Offset: 0x006C3C69
		public override bool IsActive()
		{
			return this._active;
		}

		// Token: 0x06004DA3 RID: 19875 RVA: 0x006C5A71 File Offset: 0x006C3C71
		public override void Reset()
		{
			this._active = false;
		}

		// Token: 0x0400750B RID: 29963
		public static bool MultipleSkyWorkaroundFix;

		// Token: 0x0400750C RID: 29964
		private bool _active;

		// Token: 0x0400750D RID: 29965
		private bool _leaving;

		// Token: 0x0400750E RID: 29966
		private Asset<Texture2D>[] _textures;

		// Token: 0x0400750F RID: 29967
		private PartySky.Balloon[] _balloons;

		// Token: 0x04007510 RID: 29968
		private UnifiedRandom _random = new UnifiedRandom();

		// Token: 0x04007511 RID: 29969
		private int _balloonsDrawing;

		// Token: 0x02000A38 RID: 2616
		private struct Balloon
		{
			// Token: 0x170005A7 RID: 1447
			// (get) Token: 0x06004DA5 RID: 19877 RVA: 0x006C5A8D File Offset: 0x006C3C8D
			// (set) Token: 0x06004DA6 RID: 19878 RVA: 0x006C5A95 File Offset: 0x006C3C95
			public Texture2D Texture
			{
				get
				{
					return this._texture;
				}
				set
				{
					this._texture = value;
					this.FrameWidth = value.Width / 3;
					this.FrameHeight = value.Height / 3;
				}
			}

			// Token: 0x170005A8 RID: 1448
			// (get) Token: 0x06004DA7 RID: 19879 RVA: 0x006C5ABA File Offset: 0x006C3CBA
			// (set) Token: 0x06004DA8 RID: 19880 RVA: 0x006C5AC2 File Offset: 0x006C3CC2
			public int Frame
			{
				get
				{
					return this._frameCounter;
				}
				set
				{
					this._frameCounter = value % 42;
				}
			}

			// Token: 0x06004DA9 RID: 19881 RVA: 0x006C5ACE File Offset: 0x006C3CCE
			public Rectangle GetSourceRectangle()
			{
				return new Rectangle(this.FrameWidth * this.Variant, this._frameCounter / 14 * this.FrameHeight, this.FrameWidth, this.FrameHeight);
			}

			// Token: 0x04007512 RID: 29970
			private const int MAX_FRAMES_X = 3;

			// Token: 0x04007513 RID: 29971
			private const int MAX_FRAMES_Y = 3;

			// Token: 0x04007514 RID: 29972
			private const int FRAME_RATE = 14;

			// Token: 0x04007515 RID: 29973
			public int Variant;

			// Token: 0x04007516 RID: 29974
			private Texture2D _texture;

			// Token: 0x04007517 RID: 29975
			public Vector2 Position;

			// Token: 0x04007518 RID: 29976
			public float Depth;

			// Token: 0x04007519 RID: 29977
			public int FrameHeight;

			// Token: 0x0400751A RID: 29978
			public int FrameWidth;

			// Token: 0x0400751B RID: 29979
			public float Speed;

			// Token: 0x0400751C RID: 29980
			public bool Active;

			// Token: 0x0400751D RID: 29981
			private int _frameCounter;
		}
	}
}

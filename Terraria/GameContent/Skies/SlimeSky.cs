using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.Graphics.Effects;
using Terraria.Utilities;

namespace Terraria.GameContent.Skies
{
	// Token: 0x0200090A RID: 2314
	public class SlimeSky : CustomSky
	{
		// Token: 0x060047C2 RID: 18370 RVA: 0x00685FEC File Offset: 0x006841EC
		public override void OnLoad()
		{
			this._textures = new Asset<Texture2D>[4];
			for (int i = 0; i < 4; i++)
			{
				this._textures[i] = Main.Assets.Request<Texture2D>("Images/Misc/Sky_Slime_" + (i + 1), 1);
			}
			this.GenerateSlimes();
		}

		// Token: 0x060047C3 RID: 18371 RVA: 0x0068603C File Offset: 0x0068423C
		private void GenerateSlimes()
		{
			this._slimes = new SlimeSky.Slime[Main.maxTilesY / 6];
			for (int i = 0; i < this._slimes.Length; i++)
			{
				int num = (int)((double)Main.screenPosition.Y * 0.7 - (double)Main.screenHeight);
				int minValue = (int)((double)num - Main.worldSurface * 16.0);
				this._slimes[i].Position = new Vector2((float)(this._random.Next(0, Main.maxTilesX) * 16), (float)this._random.Next(minValue, num));
				this._slimes[i].Speed = 5f + 3f * (float)this._random.NextDouble();
				this._slimes[i].Depth = (float)i / (float)this._slimes.Length * 1.75f + 1.6f;
				this._slimes[i].Texture = this._textures[this._random.Next(2)].Value;
				if (this._random.Next(60) == 0)
				{
					this._slimes[i].Texture = this._textures[3].Value;
					this._slimes[i].Speed = 6f + 3f * (float)this._random.NextDouble();
					SlimeSky.Slime[] slimes = this._slimes;
					int num2 = i;
					slimes[num2].Depth = slimes[num2].Depth + 0.5f;
				}
				else if (this._random.Next(30) == 0)
				{
					this._slimes[i].Texture = this._textures[2].Value;
					this._slimes[i].Speed = 6f + 2f * (float)this._random.NextDouble();
				}
				this._slimes[i].Active = true;
			}
			this._slimesRemaining = this._slimes.Length;
		}

		// Token: 0x060047C4 RID: 18372 RVA: 0x00686244 File Offset: 0x00684444
		public override void Update(GameTime gameTime)
		{
			if (FocusHelper.PauseSkies)
			{
				return;
			}
			for (int i = 0; i < this._slimes.Length; i++)
			{
				if (this._slimes[i].Active)
				{
					SlimeSky.Slime[] slimes = this._slimes;
					int num = i;
					int frame = slimes[num].Frame;
					slimes[num].Frame = frame + 1;
					SlimeSky.Slime[] slimes2 = this._slimes;
					int num2 = i;
					slimes2[num2].Position.Y = slimes2[num2].Position.Y + this._slimes[i].Speed;
					if ((double)this._slimes[i].Position.Y > Main.worldSurface * 16.0)
					{
						if (!this._isLeaving)
						{
							this._slimes[i].Depth = (float)i / (float)this._slimes.Length * 1.75f + 1.6f;
							this._slimes[i].Position = new Vector2((float)(this._random.Next(0, Main.maxTilesX) * 16), -100f);
							this._slimes[i].Texture = this._textures[this._random.Next(2)].Value;
							this._slimes[i].Speed = 5f + 3f * (float)this._random.NextDouble();
							if (this._random.Next(60) == 0)
							{
								this._slimes[i].Texture = this._textures[3].Value;
								this._slimes[i].Speed = 6f + 3f * (float)this._random.NextDouble();
								SlimeSky.Slime[] slimes3 = this._slimes;
								int num3 = i;
								slimes3[num3].Depth = slimes3[num3].Depth + 0.5f;
							}
							else if (this._random.Next(30) == 0)
							{
								this._slimes[i].Texture = this._textures[2].Value;
								this._slimes[i].Speed = 6f + 2f * (float)this._random.NextDouble();
							}
						}
						else
						{
							this._slimes[i].Active = false;
							this._slimesRemaining--;
						}
					}
				}
			}
			if (this._slimesRemaining == 0)
			{
				this._isActive = false;
			}
		}

		// Token: 0x060047C5 RID: 18373 RVA: 0x006864A8 File Offset: 0x006846A8
		public override void Draw(SpriteBatch spriteBatch, float minDepth, float maxDepth)
		{
			if (Main.screenPosition.Y > 10000f || Main.gameMenu)
			{
				return;
			}
			int num = -1;
			int num2 = 0;
			for (int i = 0; i < this._slimes.Length; i++)
			{
				float depth = this._slimes[i].Depth;
				if (num == -1 && depth < maxDepth)
				{
					num = i;
				}
				if (depth <= minDepth)
				{
					break;
				}
				num2 = i;
			}
			if (num == -1)
			{
				return;
			}
			Vector2 value = Main.screenPosition + new Vector2((float)(Main.screenWidth >> 1), (float)(Main.screenHeight >> 1));
			Rectangle rectangle = new Rectangle(-1000, -1000, Main.screenWidth + 1000, Main.screenHeight + 1000);
			for (int j = num; j < num2; j++)
			{
				if (this._slimes[j].Active)
				{
					Color color = new Color(Main.ColorOfTheSkies.ToVector4() * 0.9f + new Vector4(0.1f)) * 0.8f;
					float num3 = 1f;
					if (this._slimes[j].Depth > 3f)
					{
						num3 = 0.6f;
					}
					else if ((double)this._slimes[j].Depth > 2.5)
					{
						num3 = 0.7f;
					}
					else if (this._slimes[j].Depth > 2f)
					{
						num3 = 0.8f;
					}
					else if ((double)this._slimes[j].Depth > 1.5)
					{
						num3 = 0.9f;
					}
					num3 *= 0.8f;
					color = new Color((int)((float)color.R * num3), (int)((float)color.G * num3), (int)((float)color.B * num3), (int)((float)color.A * num3));
					Vector2 vector = new Vector2(1f / this._slimes[j].Depth, 0.9f / this._slimes[j].Depth);
					Vector2 vector2 = this._slimes[j].Position;
					vector2 = (vector2 - value) * vector + value - Main.screenPosition;
					vector2.X = (vector2.X + 500f) % 4000f;
					if (vector2.X < 0f)
					{
						vector2.X += 4000f;
					}
					vector2.X -= 500f;
					if (rectangle.Contains((int)vector2.X, (int)vector2.Y))
					{
						spriteBatch.Draw(this._slimes[j].Texture, vector2, new Rectangle?(this._slimes[j].GetSourceRectangle()), color, 0f, Vector2.Zero, vector.X * 2f, SpriteEffects.None, 0f);
					}
				}
			}
		}

		// Token: 0x060047C6 RID: 18374 RVA: 0x006867B3 File Offset: 0x006849B3
		public override void Activate(Vector2 position, params object[] args)
		{
			this.GenerateSlimes();
			this._isActive = true;
			this._isLeaving = false;
		}

		// Token: 0x060047C7 RID: 18375 RVA: 0x006867C9 File Offset: 0x006849C9
		public override void Deactivate(params object[] args)
		{
			this._isLeaving = true;
		}

		// Token: 0x060047C8 RID: 18376 RVA: 0x006867D2 File Offset: 0x006849D2
		public override void Reset()
		{
			this._isActive = false;
		}

		// Token: 0x060047C9 RID: 18377 RVA: 0x006867DB File Offset: 0x006849DB
		public override bool IsActive()
		{
			return this._isActive;
		}

		// Token: 0x04007169 RID: 29033
		private Asset<Texture2D>[] _textures;

		// Token: 0x0400716A RID: 29034
		private SlimeSky.Slime[] _slimes;

		// Token: 0x0400716B RID: 29035
		private UnifiedRandom _random = new UnifiedRandom();

		// Token: 0x0400716C RID: 29036
		private int _slimesRemaining;

		// Token: 0x0400716D RID: 29037
		private bool _isActive;

		// Token: 0x0400716E RID: 29038
		private bool _isLeaving;

		// Token: 0x0200090B RID: 2315
		private struct Slime
		{
			// Token: 0x17000531 RID: 1329
			// (get) Token: 0x060047CB RID: 18379 RVA: 0x006867F6 File Offset: 0x006849F6
			// (set) Token: 0x060047CC RID: 18380 RVA: 0x006867FE File Offset: 0x006849FE
			public Texture2D Texture
			{
				get
				{
					return this._texture;
				}
				set
				{
					this._texture = value;
					this.FrameWidth = value.Width;
					this.FrameHeight = value.Height / 4;
				}
			}

			// Token: 0x17000532 RID: 1330
			// (get) Token: 0x060047CD RID: 18381 RVA: 0x00686821 File Offset: 0x00684A21
			// (set) Token: 0x060047CE RID: 18382 RVA: 0x00686829 File Offset: 0x00684A29
			public int Frame
			{
				get
				{
					return this._frame;
				}
				set
				{
					this._frame = value % 24;
				}
			}

			// Token: 0x060047CF RID: 18383 RVA: 0x00686835 File Offset: 0x00684A35
			public Rectangle GetSourceRectangle()
			{
				return new Rectangle(0, this._frame / 6 * this.FrameHeight, this.FrameWidth, this.FrameHeight);
			}

			// Token: 0x0400716F RID: 29039
			private const int MAX_FRAMES = 4;

			// Token: 0x04007170 RID: 29040
			private const int FRAME_RATE = 6;

			// Token: 0x04007171 RID: 29041
			private Texture2D _texture;

			// Token: 0x04007172 RID: 29042
			public Vector2 Position;

			// Token: 0x04007173 RID: 29043
			public float Depth;

			// Token: 0x04007174 RID: 29044
			public int FrameHeight;

			// Token: 0x04007175 RID: 29045
			public int FrameWidth;

			// Token: 0x04007176 RID: 29046
			public float Speed;

			// Token: 0x04007177 RID: 29047
			public bool Active;

			// Token: 0x04007178 RID: 29048
			private int _frame;
		}
	}
}

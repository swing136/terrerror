using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.Graphics.Effects;
using Terraria.Utilities;

namespace Terraria.GameContent.Skies
{
	// Token: 0x02000A43 RID: 2627
	public class SlimeSky : CustomSky
	{
		// Token: 0x06004DE7 RID: 19943 RVA: 0x006C6E44 File Offset: 0x006C5044
		public override void OnLoad()
		{
			this._textures = new Asset<Texture2D>[4];
			for (int i = 0; i < 4; i++)
			{
				this._textures[i] = Main.Assets.Request<Texture2D>("Images/Misc/Sky_Slime_" + (i + 1), 1);
			}
			this.GenerateSlimes();
		}

		// Token: 0x06004DE8 RID: 19944 RVA: 0x006C6E94 File Offset: 0x006C5094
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

		// Token: 0x06004DE9 RID: 19945 RVA: 0x006C709C File Offset: 0x006C529C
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

		// Token: 0x06004DEA RID: 19946 RVA: 0x006C7300 File Offset: 0x006C5500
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

		// Token: 0x06004DEB RID: 19947 RVA: 0x006C760B File Offset: 0x006C580B
		public override void Activate(Vector2 position, params object[] args)
		{
			this.GenerateSlimes();
			this._isActive = true;
			this._isLeaving = false;
		}

		// Token: 0x06004DEC RID: 19948 RVA: 0x006C7621 File Offset: 0x006C5821
		public override void Deactivate(params object[] args)
		{
			this._isLeaving = true;
		}

		// Token: 0x06004DED RID: 19949 RVA: 0x006C762A File Offset: 0x006C582A
		public override void Reset()
		{
			this._isActive = false;
		}

		// Token: 0x06004DEE RID: 19950 RVA: 0x006C7633 File Offset: 0x006C5833
		public override bool IsActive()
		{
			return this._isActive;
		}

		// Token: 0x0400754C RID: 30028
		private Asset<Texture2D>[] _textures;

		// Token: 0x0400754D RID: 30029
		private SlimeSky.Slime[] _slimes;

		// Token: 0x0400754E RID: 30030
		private UnifiedRandom _random = new UnifiedRandom();

		// Token: 0x0400754F RID: 30031
		private int _slimesRemaining;

		// Token: 0x04007550 RID: 30032
		private bool _isActive;

		// Token: 0x04007551 RID: 30033
		private bool _isLeaving;

		// Token: 0x02000A44 RID: 2628
		private struct Slime
		{
			// Token: 0x170005AC RID: 1452
			// (get) Token: 0x06004DF0 RID: 19952 RVA: 0x006C764E File Offset: 0x006C584E
			// (set) Token: 0x06004DF1 RID: 19953 RVA: 0x006C7656 File Offset: 0x006C5856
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

			// Token: 0x170005AD RID: 1453
			// (get) Token: 0x06004DF2 RID: 19954 RVA: 0x006C7679 File Offset: 0x006C5879
			// (set) Token: 0x06004DF3 RID: 19955 RVA: 0x006C7681 File Offset: 0x006C5881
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

			// Token: 0x06004DF4 RID: 19956 RVA: 0x006C768D File Offset: 0x006C588D
			public Rectangle GetSourceRectangle()
			{
				return new Rectangle(0, this._frame / 6 * this.FrameHeight, this.FrameWidth, this.FrameHeight);
			}

			// Token: 0x04007552 RID: 30034
			private const int MAX_FRAMES = 4;

			// Token: 0x04007553 RID: 30035
			private const int FRAME_RATE = 6;

			// Token: 0x04007554 RID: 30036
			private Texture2D _texture;

			// Token: 0x04007555 RID: 30037
			public Vector2 Position;

			// Token: 0x04007556 RID: 30038
			public float Depth;

			// Token: 0x04007557 RID: 30039
			public int FrameHeight;

			// Token: 0x04007558 RID: 30040
			public int FrameWidth;

			// Token: 0x04007559 RID: 30041
			public float Speed;

			// Token: 0x0400755A RID: 30042
			public bool Active;

			// Token: 0x0400755B RID: 30043
			private int _frame;
		}
	}
}

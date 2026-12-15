using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Graphics.Effects;
using Terraria.Utilities;

namespace Terraria.GameContent.Skies
{
	// Token: 0x0200090E RID: 2318
	public class MartianSky : CustomSky
	{
		// Token: 0x060047DB RID: 18395 RVA: 0x00686F94 File Offset: 0x00685194
		public override void Update(GameTime gameTime)
		{
			if (FocusHelper.PauseSkies)
			{
				return;
			}
			int num = this._activeUfos;
			for (int i = 0; i < this._ufos.Length; i++)
			{
				MartianSky.Ufo ufo = this._ufos[i];
				if (ufo.IsActive)
				{
					int frame = ufo.Frame;
					ufo.Frame = frame + 1;
					if (!ufo.Update())
					{
						if (!this._leaving)
						{
							ufo.AssignNewBehavior();
						}
						else
						{
							ufo.IsActive = false;
							num--;
						}
					}
				}
				this._ufos[i] = ufo;
			}
			if (!this._leaving && num != this._maxUfos)
			{
				this._ufos[num].IsActive = true;
				this._ufos[num++].AssignNewBehavior();
			}
			this._active = (!this._leaving || num != 0);
			this._activeUfos = num;
		}

		// Token: 0x060047DC RID: 18396 RVA: 0x00687070 File Offset: 0x00685270
		public override void Draw(SpriteBatch spriteBatch, float minDepth, float maxDepth)
		{
			if (Main.screenPosition.Y > 10000f)
			{
				return;
			}
			int num = -1;
			int num2 = 0;
			for (int i = 0; i < this._ufos.Length; i++)
			{
				float depth = this._ufos[i].Depth;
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
			Color value = new Color(Main.ColorOfTheSkies.ToVector4() * 0.9f + new Vector4(0.1f));
			Vector2 value2 = Main.screenPosition + new Vector2((float)(Main.screenWidth >> 1), (float)(Main.screenHeight >> 1));
			Rectangle rectangle = new Rectangle(-1000, -1000, Main.screenWidth + 1000, Main.screenHeight + 1000);
			for (int j = num; j < num2; j++)
			{
				Vector2 vector = new Vector2(1f / this._ufos[j].Depth, 0.9f / this._ufos[j].Depth);
				Vector2 vector2 = this._ufos[j].Position;
				vector2 = (vector2 - value2) * vector + value2 - Main.screenPosition;
				if (this._ufos[j].IsActive && rectangle.Contains((int)vector2.X, (int)vector2.Y))
				{
					spriteBatch.Draw(this._ufos[j].Texture, vector2, new Rectangle?(this._ufos[j].GetSourceRectangle()), value * this._ufos[j].Opacity, this._ufos[j].Rotation, Vector2.Zero, vector.X * 5f * this._ufos[j].Scale, SpriteEffects.None, 0f);
					if (this._ufos[j].GlowTexture != null)
					{
						spriteBatch.Draw(this._ufos[j].GlowTexture, vector2, new Rectangle?(this._ufos[j].GetSourceRectangle()), Color.White * this._ufos[j].Opacity, this._ufos[j].Rotation, Vector2.Zero, vector.X * 5f * this._ufos[j].Scale, SpriteEffects.None, 0f);
					}
				}
			}
		}

		// Token: 0x060047DD RID: 18397 RVA: 0x00687324 File Offset: 0x00685524
		private void GenerateUfos()
		{
			float num = (float)Main.maxTilesX / 4200f;
			this._maxUfos = (int)(256f * num);
			this._ufos = new MartianSky.Ufo[this._maxUfos];
			int num2 = this._maxUfos >> 4;
			for (int i = 0; i < num2; i++)
			{
				float num3 = (float)i / (float)num2;
				this._ufos[i] = new MartianSky.Ufo(TextureAssets.Extra[5].Value, (float)Main.rand.NextDouble() * 4f + 6.6f);
				this._ufos[i].GlowTexture = TextureAssets.GlowMask[90].Value;
			}
			for (int j = num2; j < this._ufos.Length; j++)
			{
				float num4 = (float)(j - num2) / (float)(this._ufos.Length - num2);
				this._ufos[j] = new MartianSky.Ufo(TextureAssets.Extra[6].Value, (float)Main.rand.NextDouble() * 5f + 1.6f);
				this._ufos[j].Scale = 0.5f;
				this._ufos[j].GlowTexture = TextureAssets.GlowMask[91].Value;
			}
		}

		// Token: 0x060047DE RID: 18398 RVA: 0x0068745C File Offset: 0x0068565C
		public override void Activate(Vector2 position, params object[] args)
		{
			this._activeUfos = 0;
			this.GenerateUfos();
			Array.Sort<MartianSky.Ufo>(this._ufos, (MartianSky.Ufo ufo1, MartianSky.Ufo ufo2) => ufo2.Depth.CompareTo(ufo1.Depth));
			this._active = true;
			this._leaving = false;
		}

		// Token: 0x060047DF RID: 18399 RVA: 0x006874AE File Offset: 0x006856AE
		public override void Deactivate(params object[] args)
		{
			this._leaving = true;
		}

		// Token: 0x060047E0 RID: 18400 RVA: 0x006874B7 File Offset: 0x006856B7
		public override bool IsActive()
		{
			return this._active;
		}

		// Token: 0x060047E1 RID: 18401 RVA: 0x006874BF File Offset: 0x006856BF
		public override void Reset()
		{
			this._active = false;
		}

		// Token: 0x04007186 RID: 29062
		private MartianSky.Ufo[] _ufos;

		// Token: 0x04007187 RID: 29063
		private UnifiedRandom _random = new UnifiedRandom();

		// Token: 0x04007188 RID: 29064
		private int _maxUfos;

		// Token: 0x04007189 RID: 29065
		private bool _active;

		// Token: 0x0400718A RID: 29066
		private bool _leaving;

		// Token: 0x0400718B RID: 29067
		private int _activeUfos;

		// Token: 0x0200090F RID: 2319
		private abstract class IUfoController
		{
			// Token: 0x060047E3 RID: 18403
			public abstract void InitializeUfo(ref MartianSky.Ufo ufo);

			// Token: 0x060047E4 RID: 18404
			public abstract bool Update(ref MartianSky.Ufo ufo);
		}

		// Token: 0x02000910 RID: 2320
		private class ZipBehavior : MartianSky.IUfoController
		{
			// Token: 0x060047E6 RID: 18406 RVA: 0x006874DC File Offset: 0x006856DC
			public override void InitializeUfo(ref MartianSky.Ufo ufo)
			{
				ufo.Position.X = (float)(MartianSky.Ufo.Random.NextDouble() * (double)(Main.maxTilesX << 4));
				ufo.Position.Y = (float)(MartianSky.Ufo.Random.NextDouble() * 5000.0);
				ufo.Opacity = 0f;
				float num = (float)MartianSky.Ufo.Random.NextDouble() * 5f + 10f;
				double num2 = MartianSky.Ufo.Random.NextDouble() * 0.6000000238418579 - 0.30000001192092896;
				ufo.Rotation = (float)num2;
				if (MartianSky.Ufo.Random.Next(2) == 0)
				{
					num2 += 3.1415927410125732;
				}
				this._speed = new Vector2((float)Math.Cos(num2) * num, (float)Math.Sin(num2) * num);
				this._ticks = 0;
				this._maxTicks = MartianSky.Ufo.Random.Next(400, 500);
			}

			// Token: 0x060047E7 RID: 18407 RVA: 0x006875CC File Offset: 0x006857CC
			public override bool Update(ref MartianSky.Ufo ufo)
			{
				if (this._ticks < 10)
				{
					ufo.Opacity += 0.1f;
				}
				else if (this._ticks > this._maxTicks - 10)
				{
					ufo.Opacity -= 0.1f;
				}
				ufo.Position += this._speed;
				if (this._ticks == this._maxTicks)
				{
					return false;
				}
				this._ticks++;
				return true;
			}

			// Token: 0x0400718C RID: 29068
			private Vector2 _speed;

			// Token: 0x0400718D RID: 29069
			private int _ticks;

			// Token: 0x0400718E RID: 29070
			private int _maxTicks;
		}

		// Token: 0x02000911 RID: 2321
		private class HoverBehavior : MartianSky.IUfoController
		{
			// Token: 0x060047E9 RID: 18409 RVA: 0x00687658 File Offset: 0x00685858
			public override void InitializeUfo(ref MartianSky.Ufo ufo)
			{
				ufo.Position.X = (float)(MartianSky.Ufo.Random.NextDouble() * (double)(Main.maxTilesX << 4));
				ufo.Position.Y = (float)(MartianSky.Ufo.Random.NextDouble() * 5000.0);
				ufo.Opacity = 0f;
				ufo.Rotation = 0f;
				this._ticks = 0;
				this._maxTicks = MartianSky.Ufo.Random.Next(120, 240);
			}

			// Token: 0x060047EA RID: 18410 RVA: 0x006876D8 File Offset: 0x006858D8
			public override bool Update(ref MartianSky.Ufo ufo)
			{
				if (this._ticks < 10)
				{
					ufo.Opacity += 0.1f;
				}
				else if (this._ticks > this._maxTicks - 10)
				{
					ufo.Opacity -= 0.1f;
				}
				if (this._ticks == this._maxTicks)
				{
					return false;
				}
				this._ticks++;
				return true;
			}

			// Token: 0x0400718F RID: 29071
			private int _ticks;

			// Token: 0x04007190 RID: 29072
			private int _maxTicks;
		}

		// Token: 0x02000912 RID: 2322
		private struct Ufo
		{
			// Token: 0x17000533 RID: 1331
			// (get) Token: 0x060047EC RID: 18412 RVA: 0x0068773F File Offset: 0x0068593F
			// (set) Token: 0x060047ED RID: 18413 RVA: 0x00687747 File Offset: 0x00685947
			public int Frame
			{
				get
				{
					return this._frame;
				}
				set
				{
					this._frame = value % 12;
				}
			}

			// Token: 0x17000534 RID: 1332
			// (get) Token: 0x060047EE RID: 18414 RVA: 0x00687753 File Offset: 0x00685953
			// (set) Token: 0x060047EF RID: 18415 RVA: 0x0068775B File Offset: 0x0068595B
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
					this.FrameHeight = value.Height / 3;
				}
			}

			// Token: 0x17000535 RID: 1333
			// (get) Token: 0x060047F0 RID: 18416 RVA: 0x0068777E File Offset: 0x0068597E
			// (set) Token: 0x060047F1 RID: 18417 RVA: 0x00687786 File Offset: 0x00685986
			public MartianSky.IUfoController Controller
			{
				get
				{
					return this._controller;
				}
				set
				{
					this._controller = value;
					value.InitializeUfo(ref this);
				}
			}

			// Token: 0x060047F2 RID: 18418 RVA: 0x00687798 File Offset: 0x00685998
			public Ufo(Texture2D texture, float depth = 1f)
			{
				this._frame = 0;
				this.Position = Vector2.Zero;
				this._texture = texture;
				this.Depth = depth;
				this.Scale = 1f;
				this.FrameWidth = texture.Width;
				this.FrameHeight = texture.Height / 3;
				this.GlowTexture = null;
				this.Opacity = 0f;
				this.Rotation = 0f;
				this.IsActive = false;
				this._controller = null;
			}

			// Token: 0x060047F3 RID: 18419 RVA: 0x00687815 File Offset: 0x00685A15
			public Rectangle GetSourceRectangle()
			{
				return new Rectangle(0, this._frame / 4 * this.FrameHeight, this.FrameWidth, this.FrameHeight);
			}

			// Token: 0x060047F4 RID: 18420 RVA: 0x00687838 File Offset: 0x00685A38
			public bool Update()
			{
				return this.Controller.Update(ref this);
			}

			// Token: 0x060047F5 RID: 18421 RVA: 0x00687848 File Offset: 0x00685A48
			public void AssignNewBehavior()
			{
				int num = MartianSky.Ufo.Random.Next(2);
				if (num == 0)
				{
					this.Controller = new MartianSky.ZipBehavior();
					return;
				}
				if (num != 1)
				{
					return;
				}
				this.Controller = new MartianSky.HoverBehavior();
			}

			// Token: 0x04007191 RID: 29073
			private const int MAX_FRAMES = 3;

			// Token: 0x04007192 RID: 29074
			private const int FRAME_RATE = 4;

			// Token: 0x04007193 RID: 29075
			public static UnifiedRandom Random = new UnifiedRandom();

			// Token: 0x04007194 RID: 29076
			private int _frame;

			// Token: 0x04007195 RID: 29077
			private Texture2D _texture;

			// Token: 0x04007196 RID: 29078
			private MartianSky.IUfoController _controller;

			// Token: 0x04007197 RID: 29079
			public Texture2D GlowTexture;

			// Token: 0x04007198 RID: 29080
			public Vector2 Position;

			// Token: 0x04007199 RID: 29081
			public int FrameHeight;

			// Token: 0x0400719A RID: 29082
			public int FrameWidth;

			// Token: 0x0400719B RID: 29083
			public float Depth;

			// Token: 0x0400719C RID: 29084
			public float Scale;

			// Token: 0x0400719D RID: 29085
			public float Opacity;

			// Token: 0x0400719E RID: 29086
			public bool IsActive;

			// Token: 0x0400719F RID: 29087
			public float Rotation;
		}
	}
}

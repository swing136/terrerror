using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Graphics.Effects;
using Terraria.Utilities;

namespace Terraria.GameContent.Skies
{
	// Token: 0x02000A3A RID: 2618
	public class MartianSky : CustomSky
	{
		// Token: 0x06004DB2 RID: 19890 RVA: 0x006C5C7C File Offset: 0x006C3E7C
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

		// Token: 0x06004DB3 RID: 19891 RVA: 0x006C5D58 File Offset: 0x006C3F58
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

		// Token: 0x06004DB4 RID: 19892 RVA: 0x006C600C File Offset: 0x006C420C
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

		// Token: 0x06004DB5 RID: 19893 RVA: 0x006C6144 File Offset: 0x006C4344
		public override void Activate(Vector2 position, params object[] args)
		{
			this._activeUfos = 0;
			this.GenerateUfos();
			Array.Sort<MartianSky.Ufo>(this._ufos, (MartianSky.Ufo ufo1, MartianSky.Ufo ufo2) => ufo2.Depth.CompareTo(ufo1.Depth));
			this._active = true;
			this._leaving = false;
		}

		// Token: 0x06004DB6 RID: 19894 RVA: 0x006C6196 File Offset: 0x006C4396
		public override void Deactivate(params object[] args)
		{
			this._leaving = true;
		}

		// Token: 0x06004DB7 RID: 19895 RVA: 0x006C619F File Offset: 0x006C439F
		public override bool IsActive()
		{
			return this._active;
		}

		// Token: 0x06004DB8 RID: 19896 RVA: 0x006C61A7 File Offset: 0x006C43A7
		public override void Reset()
		{
			this._active = false;
		}

		// Token: 0x04007522 RID: 29986
		private MartianSky.Ufo[] _ufos;

		// Token: 0x04007523 RID: 29987
		private UnifiedRandom _random = new UnifiedRandom();

		// Token: 0x04007524 RID: 29988
		private int _maxUfos;

		// Token: 0x04007525 RID: 29989
		private bool _active;

		// Token: 0x04007526 RID: 29990
		private bool _leaving;

		// Token: 0x04007527 RID: 29991
		private int _activeUfos;

		// Token: 0x02000A3B RID: 2619
		private abstract class IUfoController
		{
			// Token: 0x06004DBA RID: 19898
			public abstract void InitializeUfo(ref MartianSky.Ufo ufo);

			// Token: 0x06004DBB RID: 19899
			public abstract bool Update(ref MartianSky.Ufo ufo);
		}

		// Token: 0x02000A3C RID: 2620
		private class ZipBehavior : MartianSky.IUfoController
		{
			// Token: 0x06004DBD RID: 19901 RVA: 0x006C61C4 File Offset: 0x006C43C4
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

			// Token: 0x06004DBE RID: 19902 RVA: 0x006C62B4 File Offset: 0x006C44B4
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

			// Token: 0x04007528 RID: 29992
			private Vector2 _speed;

			// Token: 0x04007529 RID: 29993
			private int _ticks;

			// Token: 0x0400752A RID: 29994
			private int _maxTicks;
		}

		// Token: 0x02000A3D RID: 2621
		private class HoverBehavior : MartianSky.IUfoController
		{
			// Token: 0x06004DC0 RID: 19904 RVA: 0x006C6340 File Offset: 0x006C4540
			public override void InitializeUfo(ref MartianSky.Ufo ufo)
			{
				ufo.Position.X = (float)(MartianSky.Ufo.Random.NextDouble() * (double)(Main.maxTilesX << 4));
				ufo.Position.Y = (float)(MartianSky.Ufo.Random.NextDouble() * 5000.0);
				ufo.Opacity = 0f;
				ufo.Rotation = 0f;
				this._ticks = 0;
				this._maxTicks = MartianSky.Ufo.Random.Next(120, 240);
			}

			// Token: 0x06004DC1 RID: 19905 RVA: 0x006C63C0 File Offset: 0x006C45C0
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

			// Token: 0x0400752B RID: 29995
			private int _ticks;

			// Token: 0x0400752C RID: 29996
			private int _maxTicks;
		}

		// Token: 0x02000A3E RID: 2622
		private struct Ufo
		{
			// Token: 0x170005A9 RID: 1449
			// (get) Token: 0x06004DC3 RID: 19907 RVA: 0x006C6427 File Offset: 0x006C4627
			// (set) Token: 0x06004DC4 RID: 19908 RVA: 0x006C642F File Offset: 0x006C462F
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

			// Token: 0x170005AA RID: 1450
			// (get) Token: 0x06004DC5 RID: 19909 RVA: 0x006C643B File Offset: 0x006C463B
			// (set) Token: 0x06004DC6 RID: 19910 RVA: 0x006C6443 File Offset: 0x006C4643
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

			// Token: 0x170005AB RID: 1451
			// (get) Token: 0x06004DC7 RID: 19911 RVA: 0x006C6466 File Offset: 0x006C4666
			// (set) Token: 0x06004DC8 RID: 19912 RVA: 0x006C646E File Offset: 0x006C466E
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

			// Token: 0x06004DC9 RID: 19913 RVA: 0x006C6480 File Offset: 0x006C4680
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

			// Token: 0x06004DCA RID: 19914 RVA: 0x006C64FD File Offset: 0x006C46FD
			public Rectangle GetSourceRectangle()
			{
				return new Rectangle(0, this._frame / 4 * this.FrameHeight, this.FrameWidth, this.FrameHeight);
			}

			// Token: 0x06004DCB RID: 19915 RVA: 0x006C6520 File Offset: 0x006C4720
			public bool Update()
			{
				return this.Controller.Update(ref this);
			}

			// Token: 0x06004DCC RID: 19916 RVA: 0x006C6530 File Offset: 0x006C4730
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

			// Token: 0x0400752D RID: 29997
			private const int MAX_FRAMES = 3;

			// Token: 0x0400752E RID: 29998
			private const int FRAME_RATE = 4;

			// Token: 0x0400752F RID: 29999
			public static UnifiedRandom Random = new UnifiedRandom();

			// Token: 0x04007530 RID: 30000
			private int _frame;

			// Token: 0x04007531 RID: 30001
			private Texture2D _texture;

			// Token: 0x04007532 RID: 30002
			private MartianSky.IUfoController _controller;

			// Token: 0x04007533 RID: 30003
			public Texture2D GlowTexture;

			// Token: 0x04007534 RID: 30004
			public Vector2 Position;

			// Token: 0x04007535 RID: 30005
			public int FrameHeight;

			// Token: 0x04007536 RID: 30006
			public int FrameWidth;

			// Token: 0x04007537 RID: 30007
			public float Depth;

			// Token: 0x04007538 RID: 30008
			public float Scale;

			// Token: 0x04007539 RID: 30009
			public float Opacity;

			// Token: 0x0400753A RID: 30010
			public bool IsActive;

			// Token: 0x0400753B RID: 30011
			public float Rotation;
		}
	}
}

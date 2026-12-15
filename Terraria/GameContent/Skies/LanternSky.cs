using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.GameContent.Events;
using Terraria.Graphics.Effects;
using Terraria.Utilities;

namespace Terraria.GameContent.Skies
{
	// Token: 0x020008FF RID: 2303
	public class LanternSky : CustomSky
	{
		// Token: 0x06004774 RID: 18292 RVA: 0x00683B71 File Offset: 0x00681D71
		public override void OnLoad()
		{
			this._texture = TextureAssets.Extra[134];
			this.GenerateLanterns(false);
		}

		// Token: 0x06004775 RID: 18293 RVA: 0x00683B8C File Offset: 0x00681D8C
		private void GenerateLanterns(bool onlyMissing)
		{
			if (!onlyMissing)
			{
				this._lanterns = new LanternSky.Lantern[Main.maxTilesY / 4];
			}
			for (int i = 0; i < this._lanterns.Length; i++)
			{
				if (!onlyMissing || !this._lanterns[i].Active)
				{
					int num = (int)((double)Main.screenPosition.Y * 0.7 - (double)Main.screenHeight);
					int minValue = (int)((double)num - Main.worldSurface * 16.0);
					this._lanterns[i].Position = new Vector2((float)(this._random.Next(0, Main.maxTilesX) * 16), (float)this._random.Next(minValue, num));
					this.ResetLantern(i);
					this._lanterns[i].Active = true;
				}
			}
			this._lanternsDrawing = this._lanterns.Length;
		}

		// Token: 0x06004776 RID: 18294 RVA: 0x00683C74 File Offset: 0x00681E74
		public void ResetLantern(int i)
		{
			this._lanterns[i].Depth = (1f - (float)i / (float)this._lanterns.Length) * 4.4f + 1.6f;
			this._lanterns[i].Speed = -1.5f - 2.5f * (float)this._random.NextDouble();
			this._lanterns[i].Texture = this._texture.Value;
			this._lanterns[i].Variant = this._random.Next(3);
			this._lanterns[i].TimeUntilFloat = (int)((float)(2000 + this._random.Next(1200)) * 2f);
			this._lanterns[i].TimeUntilFloatMax = this._lanterns[i].TimeUntilFloat;
		}

		// Token: 0x06004777 RID: 18295 RVA: 0x00683D64 File Offset: 0x00681F64
		public override void Update(GameTime gameTime)
		{
			if (FocusHelper.PauseSkies)
			{
				return;
			}
			this._opacity = Utils.Clamp<float>(this._opacity + (float)LanternNight.LanternsUp.ToDirectionInt() * 0.01f, 0f, 1f);
			for (int i = 0; i < this._lanterns.Length; i++)
			{
				if (this._lanterns[i].Active)
				{
					float num = Main.windSpeedCurrent;
					if (num == 0f)
					{
						num = 0.1f;
					}
					float num2 = (float)Math.Sin((double)(this._lanterns[i].Position.X / 120f)) * 0.5f;
					LanternSky.Lantern[] lanterns = this._lanterns;
					int num3 = i;
					lanterns[num3].Position.Y = lanterns[num3].Position.Y + num2 * 0.5f;
					LanternSky.Lantern[] lanterns2 = this._lanterns;
					int num4 = i;
					lanterns2[num4].Position.Y = lanterns2[num4].Position.Y + this._lanterns[i].FloatAdjustedSpeed * 0.5f;
					LanternSky.Lantern[] lanterns3 = this._lanterns;
					int num5 = i;
					lanterns3[num5].Position.X = lanterns3[num5].Position.X + (0.1f + num) * (3f - this._lanterns[i].Speed) * 0.5f * ((float)i / (float)this._lanterns.Length + 1.5f) / 2.5f;
					this._lanterns[i].Rotation = num2 * (float)((num < 0f) ? -1 : 1) * 0.5f;
					this._lanterns[i].TimeUntilFloat = Math.Max(0, this._lanterns[i].TimeUntilFloat - 1);
					if (this._lanterns[i].Position.Y < 300f)
					{
						if (!this._leaving)
						{
							this.ResetLantern(i);
							this._lanterns[i].Position = new Vector2((float)(this._random.Next(0, Main.maxTilesX) * 16), (float)Main.worldSurface * 16f + 1600f);
						}
						else
						{
							this._lanterns[i].Active = false;
							this._lanternsDrawing--;
						}
					}
				}
			}
			this._active = true;
		}

		// Token: 0x06004778 RID: 18296 RVA: 0x00683FA0 File Offset: 0x006821A0
		public override void Draw(SpriteBatch spriteBatch, float minDepth, float maxDepth)
		{
			if (Main.gameMenu && this._active)
			{
				this._active = false;
				this._leaving = false;
				for (int i = 0; i < this._lanterns.Length; i++)
				{
					this._lanterns[i].Active = false;
				}
			}
			if ((double)Main.screenPosition.Y > Main.worldSurface * 16.0 || Main.gameMenu)
			{
				return;
			}
			if (this._opacity <= 0f)
			{
				return;
			}
			int num = -1;
			int num2 = 0;
			for (int j = 0; j < this._lanterns.Length; j++)
			{
				float depth = this._lanterns[j].Depth;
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
				if (this._lanterns[k].Active)
				{
					Color opacity = new Color(250, 120, 60, 120);
					float num3 = 1f;
					if (this._lanterns[k].Depth > 5f)
					{
						num3 = 0.3f;
					}
					else if ((double)this._lanterns[k].Depth > 4.5)
					{
						num3 = 0.4f;
					}
					else if (this._lanterns[k].Depth > 4f)
					{
						num3 = 0.5f;
					}
					else if ((double)this._lanterns[k].Depth > 3.5)
					{
						num3 = 0.6f;
					}
					else if (this._lanterns[k].Depth > 3f)
					{
						num3 = 0.7f;
					}
					else if ((double)this._lanterns[k].Depth > 2.5)
					{
						num3 = 0.8f;
					}
					else if (this._lanterns[k].Depth > 2f)
					{
						num3 = 0.9f;
					}
					opacity = new Color((int)((float)opacity.R * num3), (int)((float)opacity.G * num3), (int)((float)opacity.B * num3), (int)((float)opacity.A * num3));
					Vector2 vector = new Vector2(1f / this._lanterns[k].Depth, 0.9f / this._lanterns[k].Depth);
					vector *= 1.2f;
					Vector2 vector2 = this._lanterns[k].Position;
					vector2 = (vector2 - value) * vector + value - Main.screenPosition;
					vector2.X = (vector2.X + 500f) % 4000f;
					if (vector2.X < 0f)
					{
						vector2.X += 4000f;
					}
					vector2.X -= 500f;
					if (rectangle.Contains((int)vector2.X, (int)vector2.Y))
					{
						this.DrawLantern(spriteBatch, this._lanterns[k], opacity, vector, vector2, num3);
					}
				}
			}
		}

		// Token: 0x06004779 RID: 18297 RVA: 0x00684330 File Offset: 0x00682530
		private void DrawLantern(SpriteBatch spriteBatch, LanternSky.Lantern lantern, Color opacity, Vector2 depthScale, Vector2 position, float alpha)
		{
			float y = (Main.GlobalTimeWrappedHourly % 6f / 6f * 6.2831855f).ToRotationVector2().Y;
			float scale = y * 0.2f + 0.8f;
			Color color = new Color(255, 255, 255, 0) * this._opacity * alpha * scale * 0.4f;
			for (float num = 0f; num < 1f; num += 0.33333334f)
			{
				Vector2 value = new Vector2(0f, 2f).RotatedBy((double)(6.2831855f * num + lantern.Rotation), default(Vector2)) * y;
				spriteBatch.Draw(lantern.Texture, position + value, new Rectangle?(lantern.GetSourceRectangle()), color, lantern.Rotation, lantern.GetSourceRectangle().Size() / 2f, depthScale.X * 2f, SpriteEffects.None, 0f);
			}
			spriteBatch.Draw(lantern.Texture, position, new Rectangle?(lantern.GetSourceRectangle()), opacity * this._opacity, lantern.Rotation, lantern.GetSourceRectangle().Size() / 2f, depthScale.X * 2f, SpriteEffects.None, 0f);
		}

		// Token: 0x0600477A RID: 18298 RVA: 0x006844A0 File Offset: 0x006826A0
		public override void Activate(Vector2 position, params object[] args)
		{
			if (this._active)
			{
				this._leaving = false;
				this.GenerateLanterns(true);
				return;
			}
			this.GenerateLanterns(false);
			this._active = true;
			this._leaving = false;
		}

		// Token: 0x0600477B RID: 18299 RVA: 0x006844CE File Offset: 0x006826CE
		public override void Deactivate(params object[] args)
		{
			this._leaving = true;
		}

		// Token: 0x0600477C RID: 18300 RVA: 0x006844D7 File Offset: 0x006826D7
		public override bool IsActive()
		{
			return this._active;
		}

		// Token: 0x0600477D RID: 18301 RVA: 0x006844DF File Offset: 0x006826DF
		public override void Reset()
		{
			this._active = false;
		}

		// Token: 0x0400711D RID: 28957
		private bool _active;

		// Token: 0x0400711E RID: 28958
		private bool _leaving;

		// Token: 0x0400711F RID: 28959
		private float _opacity;

		// Token: 0x04007120 RID: 28960
		private Asset<Texture2D> _texture;

		// Token: 0x04007121 RID: 28961
		private LanternSky.Lantern[] _lanterns;

		// Token: 0x04007122 RID: 28962
		private UnifiedRandom _random = new UnifiedRandom();

		// Token: 0x04007123 RID: 28963
		private int _lanternsDrawing;

		// Token: 0x04007124 RID: 28964
		private const float slowDown = 0.5f;

		// Token: 0x02000900 RID: 2304
		private struct Lantern
		{
			// Token: 0x1700052D RID: 1325
			// (get) Token: 0x0600477F RID: 18303 RVA: 0x006844FB File Offset: 0x006826FB
			// (set) Token: 0x06004780 RID: 18304 RVA: 0x00684503 File Offset: 0x00682703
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
					this.FrameHeight = value.Height;
				}
			}

			// Token: 0x1700052E RID: 1326
			// (get) Token: 0x06004781 RID: 18305 RVA: 0x00684526 File Offset: 0x00682726
			public float FloatAdjustedSpeed
			{
				get
				{
					return this.Speed * ((float)this.TimeUntilFloat / (float)this.TimeUntilFloatMax);
				}
			}

			// Token: 0x06004782 RID: 18306 RVA: 0x0068453E File Offset: 0x0068273E
			public Rectangle GetSourceRectangle()
			{
				return new Rectangle(this.FrameWidth * this.Variant, 0, this.FrameWidth, this.FrameHeight);
			}

			// Token: 0x04007125 RID: 28965
			private const int MAX_FRAMES_X = 3;

			// Token: 0x04007126 RID: 28966
			public int Variant;

			// Token: 0x04007127 RID: 28967
			public int TimeUntilFloat;

			// Token: 0x04007128 RID: 28968
			public int TimeUntilFloatMax;

			// Token: 0x04007129 RID: 28969
			private Texture2D _texture;

			// Token: 0x0400712A RID: 28970
			public Vector2 Position;

			// Token: 0x0400712B RID: 28971
			public float Depth;

			// Token: 0x0400712C RID: 28972
			public float Rotation;

			// Token: 0x0400712D RID: 28973
			public int FrameHeight;

			// Token: 0x0400712E RID: 28974
			public int FrameWidth;

			// Token: 0x0400712F RID: 28975
			public float Speed;

			// Token: 0x04007130 RID: 28976
			public bool Active;
		}
	}
}

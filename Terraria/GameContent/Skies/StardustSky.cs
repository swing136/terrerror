using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.Graphics.Effects;
using Terraria.Utilities;

namespace Terraria.GameContent.Skies
{
	// Token: 0x0200090C RID: 2316
	public class StardustSky : CustomSky
	{
		// Token: 0x060047D0 RID: 18384 RVA: 0x00686858 File Offset: 0x00684A58
		public override void OnLoad()
		{
			this._planetTexture = Main.Assets.Request<Texture2D>("Images/Misc/StarDustSky/Planet", 1);
			this._bgTexture = Main.Assets.Request<Texture2D>("Images/Misc/StarDustSky/Background", 1);
			this._starTextures = new Asset<Texture2D>[2];
			for (int i = 0; i < this._starTextures.Length; i++)
			{
				this._starTextures[i] = Main.Assets.Request<Texture2D>("Images/Misc/StarDustSky/Star " + i, 1);
			}
		}

		// Token: 0x060047D1 RID: 18385 RVA: 0x006868D4 File Offset: 0x00684AD4
		public override void Update(GameTime gameTime)
		{
			if (this._isActive)
			{
				this._fadeOpacity = Math.Min(1f, 0.01f + this._fadeOpacity);
				return;
			}
			this._fadeOpacity = Math.Max(0f, this._fadeOpacity - 0.01f);
		}

		// Token: 0x060047D2 RID: 18386 RVA: 0x00686922 File Offset: 0x00684B22
		public override Color OnTileColor(Color inColor)
		{
			return new Color(Vector4.Lerp(inColor.ToVector4(), Vector4.One, this._fadeOpacity * 0.5f));
		}

		// Token: 0x060047D3 RID: 18387 RVA: 0x00686948 File Offset: 0x00684B48
		public override void Draw(SpriteBatch spriteBatch, float minDepth, float maxDepth)
		{
			if (maxDepth >= 3.4028235E+38f && minDepth < 3.4028235E+38f)
			{
				spriteBatch.Draw(TextureAssets.BlackTile.Value, new Rectangle(0, 0, Main.screenWidth, Main.screenHeight), Color.Black * this._fadeOpacity);
				spriteBatch.Draw(this._bgTexture.Value, new Rectangle(0, Math.Max(0, (int)((Main.worldSurface * 16.0 - (double)Main.screenPosition.Y - 2400.0) * 0.10000000149011612)), Main.screenWidth, Main.screenHeight), Color.White * Math.Min(1f, (Main.screenPosition.Y - 800f) / 1000f * this._fadeOpacity));
				Vector2 value = new Vector2((float)(Main.screenWidth >> 1), (float)(Main.screenHeight >> 1));
				Vector2 value2 = 0.01f * (new Vector2((float)Main.maxTilesX * 8f, (float)Main.worldSurface / 2f) - Main.screenPosition);
				spriteBatch.Draw(this._planetTexture.Value, value + new Vector2(-200f, -200f) + value2, null, Color.White * 0.9f * this._fadeOpacity, 0f, new Vector2((float)(this._planetTexture.Width() >> 1), (float)(this._planetTexture.Height() >> 1)), 1f, SpriteEffects.None, 0f);
			}
			int num = -1;
			int num2 = 0;
			for (int i = 0; i < this._stars.Length; i++)
			{
				float depth = this._stars[i].Depth;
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
			float scale = Math.Min(1f, (Main.screenPosition.Y - 1000f) / 1000f);
			Vector2 value3 = Main.screenPosition + new Vector2((float)(Main.screenWidth >> 1), (float)(Main.screenHeight >> 1));
			Rectangle rectangle = new Rectangle(-1000, -1000, Main.screenWidth + 1000, Main.screenHeight + 1000);
			for (int j = num; j < num2; j++)
			{
				Vector2 vector = new Vector2(1f / this._stars[j].Depth, 1.1f / this._stars[j].Depth);
				Vector2 vector2 = (this._stars[j].Position - value3) * vector + value3 - Main.screenPosition;
				if (rectangle.Contains((int)vector2.X, (int)vector2.Y))
				{
					float num3 = (float)Math.Sin((double)(this._stars[j].AlphaFrequency * Main.GlobalTimeWrappedHourly + this._stars[j].SinOffset)) * this._stars[j].AlphaAmplitude + this._stars[j].AlphaAmplitude;
					float num4 = (float)Math.Sin((double)(this._stars[j].AlphaFrequency * Main.GlobalTimeWrappedHourly * 5f + this._stars[j].SinOffset)) * 0.1f - 0.1f;
					num3 = MathHelper.Clamp(num3, 0f, 1f);
					Texture2D value4 = this._starTextures[this._stars[j].TextureIndex].Value;
					spriteBatch.Draw(value4, vector2, null, Color.White * scale * num3 * 0.8f * (1f - num4) * this._fadeOpacity, 0f, new Vector2((float)(value4.Width >> 1), (float)(value4.Height >> 1)), (vector.X * 0.5f + 0.5f) * (num3 * 0.3f + 0.7f), SpriteEffects.None, 0f);
				}
			}
		}

		// Token: 0x060047D4 RID: 18388 RVA: 0x00686D9C File Offset: 0x00684F9C
		public override float GetCloudAlpha()
		{
			return (1f - this._fadeOpacity) * 0.3f + 0.7f;
		}

		// Token: 0x060047D5 RID: 18389 RVA: 0x00686DB8 File Offset: 0x00684FB8
		public override void Activate(Vector2 position, params object[] args)
		{
			this._fadeOpacity = 0.002f;
			this._isActive = true;
			int num = 200;
			int num2 = 10;
			this._stars = new StardustSky.Star[num * num2];
			int num3 = 0;
			for (int i = 0; i < num; i++)
			{
				float num4 = (float)i / (float)num;
				for (int j = 0; j < num2; j++)
				{
					float num5 = (float)j / (float)num2;
					this._stars[num3].Position.X = num4 * (float)Main.maxTilesX * 16f;
					this._stars[num3].Position.Y = num5 * ((float)Main.worldSurface * 16f + 2000f) - 1000f;
					this._stars[num3].Depth = this._random.NextFloat() * 8f + 1.5f;
					this._stars[num3].TextureIndex = this._random.Next(this._starTextures.Length);
					this._stars[num3].SinOffset = this._random.NextFloat() * 6.28f;
					this._stars[num3].AlphaAmplitude = this._random.NextFloat() * 5f;
					this._stars[num3].AlphaFrequency = this._random.NextFloat() + 1f;
					num3++;
				}
			}
			Array.Sort<StardustSky.Star>(this._stars, new Comparison<StardustSky.Star>(this.SortMethod));
		}

		// Token: 0x060047D6 RID: 18390 RVA: 0x00686F4A File Offset: 0x0068514A
		private int SortMethod(StardustSky.Star meteor1, StardustSky.Star meteor2)
		{
			return meteor2.Depth.CompareTo(meteor1.Depth);
		}

		// Token: 0x060047D7 RID: 18391 RVA: 0x00686F5E File Offset: 0x0068515E
		public override void Deactivate(params object[] args)
		{
			this._isActive = false;
		}

		// Token: 0x060047D8 RID: 18392 RVA: 0x00686F5E File Offset: 0x0068515E
		public override void Reset()
		{
			this._isActive = false;
		}

		// Token: 0x060047D9 RID: 18393 RVA: 0x00686F67 File Offset: 0x00685167
		public override bool IsActive()
		{
			return this._isActive || this._fadeOpacity > 0.001f;
		}

		// Token: 0x04007179 RID: 29049
		private UnifiedRandom _random = new UnifiedRandom();

		// Token: 0x0400717A RID: 29050
		private Asset<Texture2D> _planetTexture;

		// Token: 0x0400717B RID: 29051
		private Asset<Texture2D> _bgTexture;

		// Token: 0x0400717C RID: 29052
		private Asset<Texture2D>[] _starTextures;

		// Token: 0x0400717D RID: 29053
		private bool _isActive;

		// Token: 0x0400717E RID: 29054
		private StardustSky.Star[] _stars;

		// Token: 0x0400717F RID: 29055
		private float _fadeOpacity;

		// Token: 0x0200090D RID: 2317
		private struct Star
		{
			// Token: 0x04007180 RID: 29056
			public Vector2 Position;

			// Token: 0x04007181 RID: 29057
			public float Depth;

			// Token: 0x04007182 RID: 29058
			public int TextureIndex;

			// Token: 0x04007183 RID: 29059
			public float SinOffset;

			// Token: 0x04007184 RID: 29060
			public float AlphaFrequency;

			// Token: 0x04007185 RID: 29061
			public float AlphaAmplitude;
		}
	}
}

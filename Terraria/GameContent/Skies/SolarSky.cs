using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.Graphics.Effects;
using Terraria.Utilities;

namespace Terraria.GameContent.Skies
{
	// Token: 0x02000908 RID: 2312
	public class SolarSky : CustomSky
	{
		// Token: 0x060047B7 RID: 18359 RVA: 0x00685874 File Offset: 0x00683A74
		public override void OnLoad()
		{
			this._planetTexture = Main.Assets.Request<Texture2D>("Images/Misc/SolarSky/Planet", 1);
			this._bgTexture = Main.Assets.Request<Texture2D>("Images/Misc/SolarSky/Background", 1);
			this._meteorTexture = Main.Assets.Request<Texture2D>("Images/Misc/SolarSky/Meteor", 1);
		}

		// Token: 0x060047B8 RID: 18360 RVA: 0x006858C4 File Offset: 0x00683AC4
		public override void Update(GameTime gameTime)
		{
			if (this._isActive)
			{
				this._fadeOpacity = Math.Min(1f, 0.01f + this._fadeOpacity);
			}
			else
			{
				this._fadeOpacity = Math.Max(0f, this._fadeOpacity - 0.01f);
			}
			float num = 1200f;
			for (int i = 0; i < this._meteors.Length; i++)
			{
				SolarSky.Meteor[] meteors = this._meteors;
				int num2 = i;
				meteors[num2].Position.X = meteors[num2].Position.X - num * (float)gameTime.ElapsedGameTime.TotalSeconds;
				SolarSky.Meteor[] meteors2 = this._meteors;
				int num3 = i;
				meteors2[num3].Position.Y = meteors2[num3].Position.Y + num * (float)gameTime.ElapsedGameTime.TotalSeconds;
				if ((double)this._meteors[i].Position.Y > Main.worldSurface * 16.0)
				{
					this._meteors[i].Position.X = this._meteors[i].StartX;
					this._meteors[i].Position.Y = -10000f;
				}
			}
		}

		// Token: 0x060047B9 RID: 18361 RVA: 0x006859F2 File Offset: 0x00683BF2
		public override Color OnTileColor(Color inColor)
		{
			return new Color(Vector4.Lerp(inColor.ToVector4(), Vector4.One, this._fadeOpacity * 0.5f));
		}

		// Token: 0x060047BA RID: 18362 RVA: 0x00685A18 File Offset: 0x00683C18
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
			for (int i = 0; i < this._meteors.Length; i++)
			{
				float depth = this._meteors[i].Depth;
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
				Vector2 vector = new Vector2(1f / this._meteors[j].Depth, 0.9f / this._meteors[j].Depth);
				Vector2 vector2 = (this._meteors[j].Position - value3) * vector + value3 - Main.screenPosition;
				int num3 = this._meteors[j].FrameCounter / 3;
				this._meteors[j].FrameCounter = (this._meteors[j].FrameCounter + 1) % 12;
				if (rectangle.Contains((int)vector2.X, (int)vector2.Y))
				{
					spriteBatch.Draw(this._meteorTexture.Value, vector2, new Rectangle?(new Rectangle(0, num3 * (this._meteorTexture.Height() / 4), this._meteorTexture.Width(), this._meteorTexture.Height() / 4)), Color.White * scale * this._fadeOpacity, 0f, Vector2.Zero, vector.X * 5f * this._meteors[j].Scale, SpriteEffects.None, 0f);
				}
			}
		}

		// Token: 0x060047BB RID: 18363 RVA: 0x00685DD6 File Offset: 0x00683FD6
		public override float GetCloudAlpha()
		{
			return (1f - this._fadeOpacity) * 0.3f + 0.7f;
		}

		// Token: 0x060047BC RID: 18364 RVA: 0x00685DF0 File Offset: 0x00683FF0
		public override void Activate(Vector2 position, params object[] args)
		{
			this._fadeOpacity = 0.002f;
			this._isActive = true;
			this._meteors = new SolarSky.Meteor[150];
			for (int i = 0; i < this._meteors.Length; i++)
			{
				float num = (float)i / (float)this._meteors.Length;
				this._meteors[i].Position.X = num * ((float)Main.maxTilesX * 16f) + this._random.NextFloat() * 40f - 20f;
				this._meteors[i].Position.Y = this._random.NextFloat() * -((float)Main.worldSurface * 16f + 10000f) - 10000f;
				if (this._random.Next(3) != 0)
				{
					this._meteors[i].Depth = this._random.NextFloat() * 3f + 1.8f;
				}
				else
				{
					this._meteors[i].Depth = this._random.NextFloat() * 5f + 4.8f;
				}
				this._meteors[i].FrameCounter = this._random.Next(12);
				this._meteors[i].Scale = this._random.NextFloat() * 0.5f + 1f;
				this._meteors[i].StartX = this._meteors[i].Position.X;
			}
			Array.Sort<SolarSky.Meteor>(this._meteors, new Comparison<SolarSky.Meteor>(this.SortMethod));
		}

		// Token: 0x060047BD RID: 18365 RVA: 0x00685FA0 File Offset: 0x006841A0
		private int SortMethod(SolarSky.Meteor meteor1, SolarSky.Meteor meteor2)
		{
			return meteor2.Depth.CompareTo(meteor1.Depth);
		}

		// Token: 0x060047BE RID: 18366 RVA: 0x00685FB4 File Offset: 0x006841B4
		public override void Deactivate(params object[] args)
		{
			this._isActive = false;
		}

		// Token: 0x060047BF RID: 18367 RVA: 0x00685FB4 File Offset: 0x006841B4
		public override void Reset()
		{
			this._isActive = false;
		}

		// Token: 0x060047C0 RID: 18368 RVA: 0x00685FBD File Offset: 0x006841BD
		public override bool IsActive()
		{
			return this._isActive || this._fadeOpacity > 0.001f;
		}

		// Token: 0x0400715D RID: 29021
		private UnifiedRandom _random = new UnifiedRandom();

		// Token: 0x0400715E RID: 29022
		private Asset<Texture2D> _planetTexture;

		// Token: 0x0400715F RID: 29023
		private Asset<Texture2D> _bgTexture;

		// Token: 0x04007160 RID: 29024
		private Asset<Texture2D> _meteorTexture;

		// Token: 0x04007161 RID: 29025
		private bool _isActive;

		// Token: 0x04007162 RID: 29026
		private SolarSky.Meteor[] _meteors;

		// Token: 0x04007163 RID: 29027
		private float _fadeOpacity;

		// Token: 0x02000909 RID: 2313
		private struct Meteor
		{
			// Token: 0x04007164 RID: 29028
			public Vector2 Position;

			// Token: 0x04007165 RID: 29029
			public float Depth;

			// Token: 0x04007166 RID: 29030
			public int FrameCounter;

			// Token: 0x04007167 RID: 29031
			public float Scale;

			// Token: 0x04007168 RID: 29032
			public float StartX;
		}
	}
}

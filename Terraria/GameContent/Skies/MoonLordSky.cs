using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Graphics.Effects;
using Terraria.Utilities;

namespace Terraria.GameContent.Skies
{
	// Token: 0x02000905 RID: 2309
	public class MoonLordSky : CustomSky
	{
		// Token: 0x060047A2 RID: 18338 RVA: 0x00685031 File Offset: 0x00683231
		public MoonLordSky(bool forPlayer)
		{
			this._forPlayer = forPlayer;
		}

		// Token: 0x060047A3 RID: 18339 RVA: 0x0000B7AA File Offset: 0x000099AA
		public override void OnLoad()
		{
		}

		// Token: 0x060047A4 RID: 18340 RVA: 0x0068504C File Offset: 0x0068324C
		public override void Update(GameTime gameTime)
		{
			if (this._forPlayer)
			{
				if (this._isActive)
				{
					this._fadeOpacity = Math.Min(1f, 0.01f + this._fadeOpacity);
					return;
				}
				this._fadeOpacity = Math.Max(0f, this._fadeOpacity - 0.01f);
			}
		}

		// Token: 0x060047A5 RID: 18341 RVA: 0x006850A4 File Offset: 0x006832A4
		private float GetIntensity()
		{
			if (this._forPlayer)
			{
				return this._fadeOpacity;
			}
			float? moonLordSkyIntensity = Main.SceneMetrics.MoonLordSkyIntensity;
			if (moonLordSkyIntensity != null)
			{
				return moonLordSkyIntensity.Value;
			}
			return 0f;
		}

		// Token: 0x060047A6 RID: 18342 RVA: 0x006850E4 File Offset: 0x006832E4
		public override Color OnTileColor(Color inColor)
		{
			float intensity = this.GetIntensity();
			return new Color(Vector4.Lerp(new Vector4(0.5f, 0.8f, 1f, 1f), inColor.ToVector4(), 1f - intensity));
		}

		// Token: 0x060047A7 RID: 18343 RVA: 0x0068512C File Offset: 0x0068332C
		public override void Draw(SpriteBatch spriteBatch, float minDepth, float maxDepth)
		{
			if (maxDepth >= 0f && minDepth < 0f)
			{
				float intensity = this.GetIntensity();
				spriteBatch.Draw(TextureAssets.BlackTile.Value, new Rectangle(0, 0, Main.screenWidth, Main.screenHeight), Color.Black * intensity);
			}
		}

		// Token: 0x060047A8 RID: 18344 RVA: 0x0068517C File Offset: 0x0068337C
		public override float GetCloudAlpha()
		{
			return 1f - this._fadeOpacity;
		}

		// Token: 0x060047A9 RID: 18345 RVA: 0x0068518A File Offset: 0x0068338A
		public override void Activate(Vector2 position, params object[] args)
		{
			this._isActive = true;
			if (this._forPlayer)
			{
				this._fadeOpacity = 0.002f;
				return;
			}
			this._fadeOpacity = 1f;
		}

		// Token: 0x060047AA RID: 18346 RVA: 0x006851B2 File Offset: 0x006833B2
		public override void Deactivate(params object[] args)
		{
			this._isActive = false;
			if (!this._forPlayer)
			{
				this._fadeOpacity = 0f;
			}
		}

		// Token: 0x060047AB RID: 18347 RVA: 0x006851CE File Offset: 0x006833CE
		public override void Reset()
		{
			this._isActive = false;
			this._fadeOpacity = 0f;
		}

		// Token: 0x060047AC RID: 18348 RVA: 0x006851E2 File Offset: 0x006833E2
		public override bool IsActive()
		{
			return this._isActive || this._fadeOpacity > 0.001f;
		}

		// Token: 0x0400714C RID: 29004
		private UnifiedRandom _random = new UnifiedRandom();

		// Token: 0x0400714D RID: 29005
		private bool _isActive;

		// Token: 0x0400714E RID: 29006
		private bool _forPlayer;

		// Token: 0x0400714F RID: 29007
		private float _fadeOpacity;
	}
}

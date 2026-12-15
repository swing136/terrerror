using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Graphics.Effects;
using Terraria.Utilities;

namespace Terraria.GameContent.Skies
{
	// Token: 0x02000A40 RID: 2624
	public class MoonLordSky : CustomSky
	{
		// Token: 0x06004DD1 RID: 19921 RVA: 0x006C6594 File Offset: 0x006C4794
		public MoonLordSky(bool forPlayer)
		{
			this._forPlayer = forPlayer;
		}

		// Token: 0x06004DD2 RID: 19922 RVA: 0x0001997E File Offset: 0x00017B7E
		public override void OnLoad()
		{
		}

		// Token: 0x06004DD3 RID: 19923 RVA: 0x006C65B0 File Offset: 0x006C47B0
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

		// Token: 0x06004DD4 RID: 19924 RVA: 0x006C6608 File Offset: 0x006C4808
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

		// Token: 0x06004DD5 RID: 19925 RVA: 0x006C6648 File Offset: 0x006C4848
		public override Color OnTileColor(Color inColor)
		{
			float intensity = this.GetIntensity();
			return new Color(Vector4.Lerp(new Vector4(0.5f, 0.8f, 1f, 1f), inColor.ToVector4(), 1f - intensity));
		}

		// Token: 0x06004DD6 RID: 19926 RVA: 0x006C6690 File Offset: 0x006C4890
		public override void Draw(SpriteBatch spriteBatch, float minDepth, float maxDepth)
		{
			if (maxDepth >= 0f && minDepth < 0f)
			{
				float intensity = this.GetIntensity();
				spriteBatch.Draw(TextureAssets.BlackTile.Value, new Rectangle(0, 0, Main.screenWidth, Main.screenHeight), Color.Black * intensity);
			}
		}

		// Token: 0x06004DD7 RID: 19927 RVA: 0x006C66E0 File Offset: 0x006C48E0
		public override float GetCloudAlpha()
		{
			return 1f - this._fadeOpacity;
		}

		// Token: 0x06004DD8 RID: 19928 RVA: 0x006C66EE File Offset: 0x006C48EE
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

		// Token: 0x06004DD9 RID: 19929 RVA: 0x006C6716 File Offset: 0x006C4916
		public override void Deactivate(params object[] args)
		{
			this._isActive = false;
			if (!this._forPlayer)
			{
				this._fadeOpacity = 0f;
			}
		}

		// Token: 0x06004DDA RID: 19930 RVA: 0x006C6732 File Offset: 0x006C4932
		public override void Reset()
		{
			this._isActive = false;
			this._fadeOpacity = 0f;
		}

		// Token: 0x06004DDB RID: 19931 RVA: 0x006C6746 File Offset: 0x006C4946
		public override bool IsActive()
		{
			return this._isActive || this._fadeOpacity > 0.001f;
		}

		// Token: 0x0400753E RID: 30014
		private UnifiedRandom _random = new UnifiedRandom();

		// Token: 0x0400753F RID: 30015
		private bool _isActive;

		// Token: 0x04007540 RID: 30016
		private bool _forPlayer;

		// Token: 0x04007541 RID: 30017
		private float _fadeOpacity;
	}
}

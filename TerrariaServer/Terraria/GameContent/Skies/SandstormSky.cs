using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent.Events;
using Terraria.Graphics.Effects;
using Terraria.Utilities;

namespace Terraria.GameContent.Skies
{
	// Token: 0x02000A39 RID: 2617
	public class SandstormSky : CustomSky
	{
		// Token: 0x06004DAA RID: 19882 RVA: 0x0001997E File Offset: 0x00017B7E
		public override void OnLoad()
		{
		}

		// Token: 0x06004DAB RID: 19883 RVA: 0x006C5B00 File Offset: 0x006C3D00
		public override void Update(GameTime gameTime)
		{
			if (FocusHelper.PauseSkies)
			{
				return;
			}
			if (this._isLeaving)
			{
				this._opacity -= (float)gameTime.ElapsedGameTime.TotalSeconds;
				if (this._opacity < 0f)
				{
					this._isActive = false;
					this._opacity = 0f;
					return;
				}
			}
			else
			{
				this._opacity += (float)gameTime.ElapsedGameTime.TotalSeconds;
				if (this._opacity > 1f)
				{
					this._opacity = 1f;
				}
			}
		}

		// Token: 0x06004DAC RID: 19884 RVA: 0x006C5B90 File Offset: 0x006C3D90
		public override void Draw(SpriteBatch spriteBatch, float minDepth, float maxDepth)
		{
			if (minDepth < 1f || maxDepth == 3.4028235E+38f)
			{
				float scale = Math.Min(1f, Sandstorm.Severity * 1.5f);
				Color color = new Color(new Vector4(0.85f, 0.66f, 0.33f, 1f) * 0.8f * Main.ColorOfTheSkies.ToVector4()) * this._opacity * scale;
				spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(0, 0, Main.screenWidth, Main.screenHeight), color);
			}
		}

		// Token: 0x06004DAD RID: 19885 RVA: 0x006C5C31 File Offset: 0x006C3E31
		public override void Activate(Vector2 position, params object[] args)
		{
			this._isActive = true;
			this._isLeaving = false;
		}

		// Token: 0x06004DAE RID: 19886 RVA: 0x006C5C41 File Offset: 0x006C3E41
		public override void Deactivate(params object[] args)
		{
			this._isLeaving = true;
		}

		// Token: 0x06004DAF RID: 19887 RVA: 0x006C5C4A File Offset: 0x006C3E4A
		public override void Reset()
		{
			this._opacity = 0f;
			this._isActive = false;
		}

		// Token: 0x06004DB0 RID: 19888 RVA: 0x006C5C5E File Offset: 0x006C3E5E
		public override bool IsActive()
		{
			return this._isActive;
		}

		// Token: 0x0400751E RID: 29982
		private UnifiedRandom _random = new UnifiedRandom();

		// Token: 0x0400751F RID: 29983
		private bool _isActive;

		// Token: 0x04007520 RID: 29984
		private bool _isLeaving;

		// Token: 0x04007521 RID: 29985
		private float _opacity;
	}
}

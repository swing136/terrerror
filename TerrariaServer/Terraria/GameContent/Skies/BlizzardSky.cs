using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Graphics.Effects;
using Terraria.Utilities;

namespace Terraria.GameContent.Skies
{
	// Token: 0x02000A36 RID: 2614
	public class BlizzardSky : CustomSky
	{
		// Token: 0x06004D93 RID: 19859 RVA: 0x0001997E File Offset: 0x00017B7E
		public override void OnLoad()
		{
		}

		// Token: 0x06004D94 RID: 19860 RVA: 0x006C51A8 File Offset: 0x006C33A8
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

		// Token: 0x06004D95 RID: 19861 RVA: 0x006C5238 File Offset: 0x006C3438
		public override void Draw(SpriteBatch spriteBatch, float minDepth, float maxDepth)
		{
			if (minDepth < 1f || maxDepth == 3.4028235E+38f)
			{
				float scale = Math.Min(1f, Main.cloudAlpha * 2f);
				Color color = new Color(new Vector4(1f) * Main.ColorOfTheSkies.ToVector4()) * this._opacity * 0.7f * scale;
				spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(0, 0, Main.screenWidth, Main.screenHeight), color);
			}
		}

		// Token: 0x06004D96 RID: 19862 RVA: 0x006C52C7 File Offset: 0x006C34C7
		public override void Activate(Vector2 position, params object[] args)
		{
			this._isActive = true;
			this._isLeaving = false;
		}

		// Token: 0x06004D97 RID: 19863 RVA: 0x006C52D7 File Offset: 0x006C34D7
		public override void Deactivate(params object[] args)
		{
			this._isLeaving = true;
		}

		// Token: 0x06004D98 RID: 19864 RVA: 0x006C52E0 File Offset: 0x006C34E0
		public override void Reset()
		{
			this._opacity = 0f;
			this._isActive = false;
		}

		// Token: 0x06004D99 RID: 19865 RVA: 0x006C52F4 File Offset: 0x006C34F4
		public override bool IsActive()
		{
			return this._isActive;
		}

		// Token: 0x04007507 RID: 29959
		private UnifiedRandom _random = new UnifiedRandom();

		// Token: 0x04007508 RID: 29960
		private bool _isActive;

		// Token: 0x04007509 RID: 29961
		private bool _isLeaving;

		// Token: 0x0400750A RID: 29962
		private float _opacity;
	}
}

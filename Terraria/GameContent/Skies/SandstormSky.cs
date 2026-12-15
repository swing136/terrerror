using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent.Events;
using Terraria.Graphics.Effects;
using Terraria.Utilities;

namespace Terraria.GameContent.Skies
{
	// Token: 0x02000904 RID: 2308
	public class SandstormSky : CustomSky
	{
		// Token: 0x0600479A RID: 18330 RVA: 0x0000B7AA File Offset: 0x000099AA
		public override void OnLoad()
		{
		}

		// Token: 0x0600479B RID: 18331 RVA: 0x00684EB8 File Offset: 0x006830B8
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

		// Token: 0x0600479C RID: 18332 RVA: 0x00684F48 File Offset: 0x00683148
		public override void Draw(SpriteBatch spriteBatch, float minDepth, float maxDepth)
		{
			if (minDepth < 1f || maxDepth == 3.4028235E+38f)
			{
				float scale = Math.Min(1f, Sandstorm.Severity * 1.5f);
				Color color = new Color(new Vector4(0.85f, 0.66f, 0.33f, 1f) * 0.8f * Main.ColorOfTheSkies.ToVector4()) * this._opacity * scale;
				spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(0, 0, Main.screenWidth, Main.screenHeight), color);
			}
		}

		// Token: 0x0600479D RID: 18333 RVA: 0x00684FE9 File Offset: 0x006831E9
		public override void Activate(Vector2 position, params object[] args)
		{
			this._isActive = true;
			this._isLeaving = false;
		}

		// Token: 0x0600479E RID: 18334 RVA: 0x00684FF9 File Offset: 0x006831F9
		public override void Deactivate(params object[] args)
		{
			this._isLeaving = true;
		}

		// Token: 0x0600479F RID: 18335 RVA: 0x00685002 File Offset: 0x00683202
		public override void Reset()
		{
			this._opacity = 0f;
			this._isActive = false;
		}

		// Token: 0x060047A0 RID: 18336 RVA: 0x00685016 File Offset: 0x00683216
		public override bool IsActive()
		{
			return this._isActive;
		}

		// Token: 0x04007148 RID: 29000
		private UnifiedRandom _random = new UnifiedRandom();

		// Token: 0x04007149 RID: 29001
		private bool _isActive;

		// Token: 0x0400714A RID: 29002
		private bool _isLeaving;

		// Token: 0x0400714B RID: 29003
		private float _opacity;
	}
}

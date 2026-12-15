using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Graphics.Effects;
using Terraria.Utilities;

namespace Terraria.GameContent.Skies
{
	// Token: 0x02000901 RID: 2305
	public class BlizzardSky : CustomSky
	{
		// Token: 0x06004783 RID: 18307 RVA: 0x0000B7AA File Offset: 0x000099AA
		public override void OnLoad()
		{
		}

		// Token: 0x06004784 RID: 18308 RVA: 0x00684560 File Offset: 0x00682760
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

		// Token: 0x06004785 RID: 18309 RVA: 0x006845F0 File Offset: 0x006827F0
		public override void Draw(SpriteBatch spriteBatch, float minDepth, float maxDepth)
		{
			if (minDepth < 1f || maxDepth == 3.4028235E+38f)
			{
				float scale = Math.Min(1f, Main.cloudAlpha * 2f);
				Color color = new Color(new Vector4(1f) * Main.ColorOfTheSkies.ToVector4()) * this._opacity * 0.7f * scale;
				spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(0, 0, Main.screenWidth, Main.screenHeight), color);
			}
		}

		// Token: 0x06004786 RID: 18310 RVA: 0x0068467F File Offset: 0x0068287F
		public override void Activate(Vector2 position, params object[] args)
		{
			this._isActive = true;
			this._isLeaving = false;
		}

		// Token: 0x06004787 RID: 18311 RVA: 0x0068468F File Offset: 0x0068288F
		public override void Deactivate(params object[] args)
		{
			this._isLeaving = true;
		}

		// Token: 0x06004788 RID: 18312 RVA: 0x00684698 File Offset: 0x00682898
		public override void Reset()
		{
			this._opacity = 0f;
			this._isActive = false;
		}

		// Token: 0x06004789 RID: 18313 RVA: 0x006846AC File Offset: 0x006828AC
		public override bool IsActive()
		{
			return this._isActive;
		}

		// Token: 0x04007131 RID: 28977
		private UnifiedRandom _random = new UnifiedRandom();

		// Token: 0x04007132 RID: 28978
		private bool _isActive;

		// Token: 0x04007133 RID: 28979
		private bool _isLeaving;

		// Token: 0x04007134 RID: 28980
		private float _opacity;
	}
}

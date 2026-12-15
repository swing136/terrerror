using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.GameContent.Bestiary;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000669 RID: 1641
	public class UIBestiaryEntryIcon : UIElement
	{
		// Token: 0x060039F4 RID: 14836 RVA: 0x0060FCFC File Offset: 0x0060DEFC
		public UIBestiaryEntryIcon(BestiaryEntry entry, bool isPortrait)
		{
			this._entry = entry;
			this.IgnoresMouseInteraction = true;
			this.OverrideSamplerState = Main.DefaultSamplerState;
			this.UseImmediateMode = true;
			this.Width.Set(0f, 1f);
			this.Height.Set(0f, 1f);
			this._notUnlockedTexture = Main.Assets.Request<Texture2D>("Images/UI/Bestiary/Icon_Locked", 1);
			this._isPortrait = isPortrait;
			this._collectionInfo = this._entry.UIInfoProvider.GetEntryUICollectionInfo();
		}

		// Token: 0x060039F5 RID: 14837 RVA: 0x0060FD8C File Offset: 0x0060DF8C
		public override void Update(GameTime gameTime)
		{
			this._collectionInfo = this._entry.UIInfoProvider.GetEntryUICollectionInfo();
			CalculatedStyle dimensions = base.GetDimensions();
			bool isHovered = base.IsMouseHovering || this.ForceHover;
			this._entry.Icon.Update(this._collectionInfo, dimensions.ToRectangle(), new EntryIconDrawSettings
			{
				iconbox = dimensions.ToRectangle(),
				IsPortrait = this._isPortrait,
				IsHovered = isHovered
			});
			base.Update(gameTime);
		}

		// Token: 0x060039F6 RID: 14838 RVA: 0x0060FE18 File Offset: 0x0060E018
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			CalculatedStyle dimensions = base.GetDimensions();
			bool unlockState = this._entry.Icon.GetUnlockState(this._collectionInfo);
			bool isHovered = base.IsMouseHovering || this.ForceHover;
			if (unlockState)
			{
				this._entry.Icon.Draw(this._collectionInfo, spriteBatch, new EntryIconDrawSettings
				{
					iconbox = dimensions.ToRectangle(),
					IsPortrait = this._isPortrait,
					IsHovered = isHovered
				});
				return;
			}
			Texture2D value = this._notUnlockedTexture.Value;
			spriteBatch.Draw(value, dimensions.Center(), null, Color.White * 0.15f, 0f, value.Size() / 2f, 1f, SpriteEffects.None, 0f);
		}

		// Token: 0x060039F7 RID: 14839 RVA: 0x0060FEED File Offset: 0x0060E0ED
		public string GetHoverText()
		{
			return this._entry.Icon.GetHoverText(this._collectionInfo);
		}

		// Token: 0x040068F3 RID: 26867
		private BestiaryEntry _entry;

		// Token: 0x040068F4 RID: 26868
		private Asset<Texture2D> _notUnlockedTexture;

		// Token: 0x040068F5 RID: 26869
		private bool _isPortrait;

		// Token: 0x040068F6 RID: 26870
		public bool ForceHover;

		// Token: 0x040068F7 RID: 26871
		private BestiaryUICollectionInfo _collectionInfo;
	}
}

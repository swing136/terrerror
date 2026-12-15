using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.GameContent.Bestiary;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000858 RID: 2136
	public class UIBestiaryEntryIcon : UIElement
	{
		// Token: 0x0600429B RID: 17051 RVA: 0x00640BD8 File Offset: 0x0063EDD8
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

		// Token: 0x0600429C RID: 17052 RVA: 0x00640C68 File Offset: 0x0063EE68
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

		// Token: 0x0600429D RID: 17053 RVA: 0x00640CF4 File Offset: 0x0063EEF4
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

		// Token: 0x0600429E RID: 17054 RVA: 0x00640DC9 File Offset: 0x0063EFC9
		public string GetHoverText()
		{
			return this._entry.Icon.GetHoverText(this._collectionInfo);
		}

		// Token: 0x04006DB8 RID: 28088
		private BestiaryEntry _entry;

		// Token: 0x04006DB9 RID: 28089
		private Asset<Texture2D> _notUnlockedTexture;

		// Token: 0x04006DBA RID: 28090
		private bool _isPortrait;

		// Token: 0x04006DBB RID: 28091
		public bool ForceHover;

		// Token: 0x04006DBC RID: 28092
		private BestiaryUICollectionInfo _collectionInfo;
	}
}

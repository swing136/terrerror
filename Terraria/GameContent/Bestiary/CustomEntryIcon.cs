using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.Localization;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x02000738 RID: 1848
	public class CustomEntryIcon : IEntryIcon
	{
		// Token: 0x06003A2B RID: 14891 RVA: 0x005FBEF6 File Offset: 0x005FA0F6
		public CustomEntryIcon(string nameLanguageKey, string texturePath, Func<bool> unlockCondition)
		{
			this._text = Language.GetText(nameLanguageKey);
			this._textureAsset = Main.Assets.Request<Texture2D>(texturePath, 1);
			this._unlockCondition = unlockCondition;
			this.UpdateUnlockState(false);
		}

		// Token: 0x06003A2C RID: 14892 RVA: 0x005FBF2A File Offset: 0x005FA12A
		public IEntryIcon CreateClone()
		{
			return new CustomEntryIcon(this._text.Key, this._textureAsset.Name, this._unlockCondition);
		}

		// Token: 0x06003A2D RID: 14893 RVA: 0x005FBF4D File Offset: 0x005FA14D
		public void Update(BestiaryUICollectionInfo providedInfo, Rectangle hitbox, EntryIconDrawSettings settings)
		{
			this.UpdateUnlockState(this.GetUnlockState(providedInfo));
		}

		// Token: 0x06003A2E RID: 14894 RVA: 0x005FBF5C File Offset: 0x005FA15C
		public void Draw(BestiaryUICollectionInfo providedInfo, SpriteBatch spriteBatch, EntryIconDrawSettings settings)
		{
			Rectangle iconbox = settings.iconbox;
			spriteBatch.Draw(this._textureAsset.Value, iconbox.Center.ToVector2() + Vector2.One, new Rectangle?(this._sourceRectangle), Color.White, 0f, this._sourceRectangle.Size() / 2f, 1f, SpriteEffects.None, 0f);
		}

		// Token: 0x06003A2F RID: 14895 RVA: 0x005FBFCC File Offset: 0x005FA1CC
		public string GetHoverText(BestiaryUICollectionInfo providedInfo)
		{
			if (this.GetUnlockState(providedInfo))
			{
				return this._text.Value;
			}
			return "???";
		}

		// Token: 0x06003A30 RID: 14896 RVA: 0x005FBFE8 File Offset: 0x005FA1E8
		private void UpdateUnlockState(bool state)
		{
			this._sourceRectangle = this._textureAsset.Frame(2, 1, state.ToInt(), 0, 0, 0);
			this._sourceRectangle.Inflate(-2, -2);
		}

		// Token: 0x06003A31 RID: 14897 RVA: 0x005FBEEB File Offset: 0x005FA0EB
		public bool GetUnlockState(BestiaryUICollectionInfo providedInfo)
		{
			return providedInfo.UnlockState > BestiaryEntryUnlockState.NotKnownAtAll_0;
		}

		// Token: 0x040066FA RID: 26362
		private LocalizedText _text;

		// Token: 0x040066FB RID: 26363
		private Asset<Texture2D> _textureAsset;

		// Token: 0x040066FC RID: 26364
		private Rectangle _sourceRectangle;

		// Token: 0x040066FD RID: 26365
		private Func<bool> _unlockCondition;
	}
}

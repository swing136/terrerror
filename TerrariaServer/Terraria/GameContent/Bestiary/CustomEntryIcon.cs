using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.Localization;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x020009B9 RID: 2489
	public class CustomEntryIcon : IEntryIcon
	{
		// Token: 0x06004BA5 RID: 19365 RVA: 0x006BBF86 File Offset: 0x006BA186
		public CustomEntryIcon(string nameLanguageKey, string texturePath, Func<bool> unlockCondition)
		{
			this._text = Language.GetText(nameLanguageKey);
			this._textureAsset = Main.Assets.Request<Texture2D>(texturePath, 1);
			this._unlockCondition = unlockCondition;
			this.UpdateUnlockState(false);
		}

		// Token: 0x06004BA6 RID: 19366 RVA: 0x006BBFBA File Offset: 0x006BA1BA
		public IEntryIcon CreateClone()
		{
			return new CustomEntryIcon(this._text.Key, this._textureAsset.Name, this._unlockCondition);
		}

		// Token: 0x06004BA7 RID: 19367 RVA: 0x006BBFDD File Offset: 0x006BA1DD
		public void Update(BestiaryUICollectionInfo providedInfo, Rectangle hitbox, EntryIconDrawSettings settings)
		{
			this.UpdateUnlockState(this.GetUnlockState(providedInfo));
		}

		// Token: 0x06004BA8 RID: 19368 RVA: 0x006BBFEC File Offset: 0x006BA1EC
		public void Draw(BestiaryUICollectionInfo providedInfo, SpriteBatch spriteBatch, EntryIconDrawSettings settings)
		{
			Rectangle iconbox = settings.iconbox;
			spriteBatch.Draw(this._textureAsset.Value, iconbox.Center.ToVector2() + Vector2.One, new Rectangle?(this._sourceRectangle), Color.White, 0f, this._sourceRectangle.Size() / 2f, 1f, SpriteEffects.None, 0f);
		}

		// Token: 0x06004BA9 RID: 19369 RVA: 0x006BC05C File Offset: 0x006BA25C
		public string GetHoverText(BestiaryUICollectionInfo providedInfo)
		{
			if (this.GetUnlockState(providedInfo))
			{
				return this._text.Value;
			}
			return "???";
		}

		// Token: 0x06004BAA RID: 19370 RVA: 0x006BC078 File Offset: 0x006BA278
		private void UpdateUnlockState(bool state)
		{
			this._sourceRectangle = this._textureAsset.Frame(2, 1, state.ToInt(), 0, 0, 0);
			this._sourceRectangle.Inflate(-2, -2);
		}

		// Token: 0x06004BAB RID: 19371 RVA: 0x006BBF7B File Offset: 0x006BA17B
		public bool GetUnlockState(BestiaryUICollectionInfo providedInfo)
		{
			return providedInfo.UnlockState > BestiaryEntryUnlockState.NotKnownAtAll_0;
		}

		// Token: 0x040073FC RID: 29692
		private LocalizedText _text;

		// Token: 0x040073FD RID: 29693
		private Asset<Texture2D> _textureAsset;

		// Token: 0x040073FE RID: 29694
		private Rectangle _sourceRectangle;

		// Token: 0x040073FF RID: 29695
		private Func<bool> _unlockCondition;
	}
}

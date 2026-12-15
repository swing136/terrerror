using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x02000735 RID: 1845
	public interface IEntryIcon
	{
		// Token: 0x06003A1D RID: 14877
		void Update(BestiaryUICollectionInfo providedInfo, Rectangle hitbox, EntryIconDrawSettings settings);

		// Token: 0x06003A1E RID: 14878
		void Draw(BestiaryUICollectionInfo providedInfo, SpriteBatch spriteBatch, EntryIconDrawSettings settings);

		// Token: 0x06003A1F RID: 14879
		bool GetUnlockState(BestiaryUICollectionInfo providedInfo);

		// Token: 0x06003A20 RID: 14880
		string GetHoverText(BestiaryUICollectionInfo providedInfo);

		// Token: 0x06003A21 RID: 14881
		IEntryIcon CreateClone();
	}
}

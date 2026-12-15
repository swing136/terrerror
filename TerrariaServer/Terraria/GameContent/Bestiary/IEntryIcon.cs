using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x020009B6 RID: 2486
	public interface IEntryIcon
	{
		// Token: 0x06004B97 RID: 19351
		void Update(BestiaryUICollectionInfo providedInfo, Rectangle hitbox, EntryIconDrawSettings settings);

		// Token: 0x06004B98 RID: 19352
		void Draw(BestiaryUICollectionInfo providedInfo, SpriteBatch spriteBatch, EntryIconDrawSettings settings);

		// Token: 0x06004B99 RID: 19353
		bool GetUnlockState(BestiaryUICollectionInfo providedInfo);

		// Token: 0x06004B9A RID: 19354
		string GetHoverText(BestiaryUICollectionInfo providedInfo);

		// Token: 0x06004B9B RID: 19355
		IEntryIcon CreateClone();
	}
}

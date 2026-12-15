using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x020009C0 RID: 2496
	public interface IBestiaryBackgroundImagePathAndColorProvider
	{
		// Token: 0x06004BAF RID: 19375
		Asset<Texture2D> GetBackgroundImage();

		// Token: 0x06004BB0 RID: 19376
		Color? GetBackgroundColor();
	}
}

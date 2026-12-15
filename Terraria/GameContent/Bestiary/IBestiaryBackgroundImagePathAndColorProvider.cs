using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x0200073F RID: 1855
	public interface IBestiaryBackgroundImagePathAndColorProvider
	{
		// Token: 0x06003A35 RID: 14901
		Asset<Texture2D> GetBackgroundImage();

		// Token: 0x06003A36 RID: 14902
		Color? GetBackgroundColor();
	}
}

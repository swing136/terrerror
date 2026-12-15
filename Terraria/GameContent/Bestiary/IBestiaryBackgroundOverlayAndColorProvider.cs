using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x02000741 RID: 1857
	public interface IBestiaryBackgroundOverlayAndColorProvider
	{
		// Token: 0x06003A38 RID: 14904
		Asset<Texture2D> GetBackgroundOverlayImage();

		// Token: 0x06003A39 RID: 14905
		Color? GetBackgroundOverlayColor();

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x06003A3A RID: 14906
		float DisplayPriority { get; }
	}
}

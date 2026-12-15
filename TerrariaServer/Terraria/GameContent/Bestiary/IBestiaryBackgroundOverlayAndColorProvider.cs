using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x020009C2 RID: 2498
	public interface IBestiaryBackgroundOverlayAndColorProvider
	{
		// Token: 0x06004BB2 RID: 19378
		Asset<Texture2D> GetBackgroundOverlayImage();

		// Token: 0x06004BB3 RID: 19379
		Color? GetBackgroundOverlayColor();

		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x06004BB4 RID: 19380
		float DisplayPriority { get; }
	}
}

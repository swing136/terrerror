using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.UI;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x0200074F RID: 1871
	public class MoonLordPortraitBackgroundProviderBestiaryInfoElement : IBestiaryInfoElement, IBestiaryBackgroundImagePathAndColorProvider
	{
		// Token: 0x06003A73 RID: 14963 RVA: 0x005FC81D File Offset: 0x005FAA1D
		public Asset<Texture2D> GetBackgroundImage()
		{
			return Main.Assets.Request<Texture2D>("Images/MapBG1", 1);
		}

		// Token: 0x06003A74 RID: 14964 RVA: 0x005FC82F File Offset: 0x005FAA2F
		public Color? GetBackgroundColor()
		{
			return new Color?(Color.Black);
		}

		// Token: 0x06003A75 RID: 14965 RVA: 0x0007EC93 File Offset: 0x0007CE93
		public UIElement ProvideUIElement(BestiaryUICollectionInfo info)
		{
			return null;
		}
	}
}

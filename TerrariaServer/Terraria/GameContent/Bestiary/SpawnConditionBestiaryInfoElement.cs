using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x020009D1 RID: 2513
	public class SpawnConditionBestiaryInfoElement : FilterProviderInfoElement, IBestiaryBackgroundImagePathAndColorProvider, IBestiaryPrioritizedElement
	{
		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x06004BF0 RID: 19440 RVA: 0x006BC8CB File Offset: 0x006BAACB
		// (set) Token: 0x06004BF1 RID: 19441 RVA: 0x006BC8D3 File Offset: 0x006BAAD3
		public float OrderPriority { get; set; }

		// Token: 0x06004BF2 RID: 19442 RVA: 0x006BC8DC File Offset: 0x006BAADC
		public SpawnConditionBestiaryInfoElement(string nameLanguageKey, int filterIconFrame, string backgroundImagePath = null, Color? backgroundColor = null) : base(nameLanguageKey, filterIconFrame)
		{
			this._backgroundImagePath = backgroundImagePath;
			this._backgroundColor = backgroundColor;
		}

		// Token: 0x06004BF3 RID: 19443 RVA: 0x006BC8F5 File Offset: 0x006BAAF5
		public Asset<Texture2D> GetBackgroundImage()
		{
			if (this._backgroundImagePath == null)
			{
				return null;
			}
			return Main.Assets.Request<Texture2D>(this._backgroundImagePath, 1);
		}

		// Token: 0x06004BF4 RID: 19444 RVA: 0x006BC912 File Offset: 0x006BAB12
		public Color? GetBackgroundColor()
		{
			return this._backgroundColor;
		}

		// Token: 0x0400741D RID: 29725
		private string _backgroundImagePath;

		// Token: 0x0400741E RID: 29726
		private Color? _backgroundColor;
	}
}

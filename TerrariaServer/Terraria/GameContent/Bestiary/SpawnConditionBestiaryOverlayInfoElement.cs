using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x020009D2 RID: 2514
	public class SpawnConditionBestiaryOverlayInfoElement : FilterProviderInfoElement, IBestiaryBackgroundOverlayAndColorProvider, IBestiaryPrioritizedElement
	{
		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x06004BF5 RID: 19445 RVA: 0x006BC91A File Offset: 0x006BAB1A
		// (set) Token: 0x06004BF6 RID: 19446 RVA: 0x006BC922 File Offset: 0x006BAB22
		public float DisplayPriority { get; set; }

		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x06004BF7 RID: 19447 RVA: 0x006BC92B File Offset: 0x006BAB2B
		// (set) Token: 0x06004BF8 RID: 19448 RVA: 0x006BC933 File Offset: 0x006BAB33
		public float OrderPriority { get; set; }

		// Token: 0x06004BF9 RID: 19449 RVA: 0x006BC93C File Offset: 0x006BAB3C
		public SpawnConditionBestiaryOverlayInfoElement(string nameLanguageKey, int filterIconFrame, string overlayImagePath = null, Color? overlayColor = null) : base(nameLanguageKey, filterIconFrame)
		{
			this._overlayImagePath = overlayImagePath;
			this._overlayColor = overlayColor;
		}

		// Token: 0x06004BFA RID: 19450 RVA: 0x006BC955 File Offset: 0x006BAB55
		public Asset<Texture2D> GetBackgroundOverlayImage()
		{
			if (this._overlayImagePath == null)
			{
				return null;
			}
			return Main.Assets.Request<Texture2D>(this._overlayImagePath, 1);
		}

		// Token: 0x06004BFB RID: 19451 RVA: 0x006BC972 File Offset: 0x006BAB72
		public Color? GetBackgroundOverlayColor()
		{
			return this._overlayColor;
		}

		// Token: 0x04007420 RID: 29728
		private string _overlayImagePath;

		// Token: 0x04007421 RID: 29729
		private Color? _overlayColor;
	}
}

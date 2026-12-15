using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x02000751 RID: 1873
	public class SpawnConditionBestiaryOverlayInfoElement : FilterProviderInfoElement, IBestiaryBackgroundOverlayAndColorProvider, IBestiaryPrioritizedElement
	{
		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x06003A7B RID: 14971 RVA: 0x005FC88A File Offset: 0x005FAA8A
		// (set) Token: 0x06003A7C RID: 14972 RVA: 0x005FC892 File Offset: 0x005FAA92
		public float DisplayPriority { get; set; }

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x06003A7D RID: 14973 RVA: 0x005FC89B File Offset: 0x005FAA9B
		// (set) Token: 0x06003A7E RID: 14974 RVA: 0x005FC8A3 File Offset: 0x005FAAA3
		public float OrderPriority { get; set; }

		// Token: 0x06003A7F RID: 14975 RVA: 0x005FC8AC File Offset: 0x005FAAAC
		public SpawnConditionBestiaryOverlayInfoElement(string nameLanguageKey, int filterIconFrame, string overlayImagePath = null, Color? overlayColor = null) : base(nameLanguageKey, filterIconFrame)
		{
			this._overlayImagePath = overlayImagePath;
			this._overlayColor = overlayColor;
		}

		// Token: 0x06003A80 RID: 14976 RVA: 0x005FC8C5 File Offset: 0x005FAAC5
		public Asset<Texture2D> GetBackgroundOverlayImage()
		{
			if (this._overlayImagePath == null)
			{
				return null;
			}
			return Main.Assets.Request<Texture2D>(this._overlayImagePath, 1);
		}

		// Token: 0x06003A81 RID: 14977 RVA: 0x005FC8E2 File Offset: 0x005FAAE2
		public Color? GetBackgroundOverlayColor()
		{
			return this._overlayColor;
		}

		// Token: 0x0400671E RID: 26398
		private string _overlayImagePath;

		// Token: 0x0400671F RID: 26399
		private Color? _overlayColor;
	}
}

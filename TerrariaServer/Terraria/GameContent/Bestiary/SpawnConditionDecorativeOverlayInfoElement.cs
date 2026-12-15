using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.UI;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x020009D3 RID: 2515
	public class SpawnConditionDecorativeOverlayInfoElement : IBestiaryInfoElement, IBestiaryBackgroundOverlayAndColorProvider
	{
		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x06004BFC RID: 19452 RVA: 0x006BC97A File Offset: 0x006BAB7A
		// (set) Token: 0x06004BFD RID: 19453 RVA: 0x006BC982 File Offset: 0x006BAB82
		public float DisplayPriority { get; set; }

		// Token: 0x06004BFE RID: 19454 RVA: 0x006BC98B File Offset: 0x006BAB8B
		public SpawnConditionDecorativeOverlayInfoElement(string overlayImagePath = null, Color? overlayColor = null)
		{
			this._overlayImagePath = overlayImagePath;
			this._overlayColor = overlayColor;
		}

		// Token: 0x06004BFF RID: 19455 RVA: 0x006BC9A1 File Offset: 0x006BABA1
		public Asset<Texture2D> GetBackgroundOverlayImage()
		{
			if (this._overlayImagePath == null)
			{
				return null;
			}
			return Main.Assets.Request<Texture2D>(this._overlayImagePath, 1);
		}

		// Token: 0x06004C00 RID: 19456 RVA: 0x006BC9BE File Offset: 0x006BABBE
		public Color? GetBackgroundOverlayColor()
		{
			return this._overlayColor;
		}

		// Token: 0x06004C01 RID: 19457 RVA: 0x00323B1B File Offset: 0x00321D1B
		public UIElement ProvideUIElement(BestiaryUICollectionInfo info)
		{
			return null;
		}

		// Token: 0x04007424 RID: 29732
		private string _overlayImagePath;

		// Token: 0x04007425 RID: 29733
		private Color? _overlayColor;
	}
}

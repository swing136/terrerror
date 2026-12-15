using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.UI;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x02000752 RID: 1874
	public class SpawnConditionDecorativeOverlayInfoElement : IBestiaryInfoElement, IBestiaryBackgroundOverlayAndColorProvider
	{
		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x06003A82 RID: 14978 RVA: 0x005FC8EA File Offset: 0x005FAAEA
		// (set) Token: 0x06003A83 RID: 14979 RVA: 0x005FC8F2 File Offset: 0x005FAAF2
		public float DisplayPriority { get; set; }

		// Token: 0x06003A84 RID: 14980 RVA: 0x005FC8FB File Offset: 0x005FAAFB
		public SpawnConditionDecorativeOverlayInfoElement(string overlayImagePath = null, Color? overlayColor = null)
		{
			this._overlayImagePath = overlayImagePath;
			this._overlayColor = overlayColor;
		}

		// Token: 0x06003A85 RID: 14981 RVA: 0x005FC911 File Offset: 0x005FAB11
		public Asset<Texture2D> GetBackgroundOverlayImage()
		{
			if (this._overlayImagePath == null)
			{
				return null;
			}
			return Main.Assets.Request<Texture2D>(this._overlayImagePath, 1);
		}

		// Token: 0x06003A86 RID: 14982 RVA: 0x005FC92E File Offset: 0x005FAB2E
		public Color? GetBackgroundOverlayColor()
		{
			return this._overlayColor;
		}

		// Token: 0x06003A87 RID: 14983 RVA: 0x0007EC93 File Offset: 0x0007CE93
		public UIElement ProvideUIElement(BestiaryUICollectionInfo info)
		{
			return null;
		}

		// Token: 0x04006722 RID: 26402
		private string _overlayImagePath;

		// Token: 0x04006723 RID: 26403
		private Color? _overlayColor;
	}
}

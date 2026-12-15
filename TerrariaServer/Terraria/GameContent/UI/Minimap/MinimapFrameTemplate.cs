using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;

namespace Terraria.GameContent.UI.Minimap
{
	// Token: 0x02000657 RID: 1623
	public class MinimapFrameTemplate
	{
		// Token: 0x0600398F RID: 14735 RVA: 0x0060D485 File Offset: 0x0060B685
		public MinimapFrameTemplate(string name, Vector2 frameOffset, Vector2 resetPosition, Vector2 zoomInPosition, Vector2 zoomOutPosition)
		{
			this.name = name;
			this.frameOffset = frameOffset;
			this.resetPosition = resetPosition;
			this.zoomInPosition = zoomInPosition;
			this.zoomOutPosition = zoomOutPosition;
		}

		// Token: 0x06003990 RID: 14736 RVA: 0x0060D4B4 File Offset: 0x0060B6B4
		public MinimapFrame CreateInstance(AssetRequestMode mode)
		{
			MinimapFrame minimapFrame = new MinimapFrame(MinimapFrameTemplate.LoadAsset<Texture2D>("Images\\UI\\Minimap\\" + this.name + "\\MinimapFrame", mode), this.frameOffset);
			minimapFrame.NameKey = this.name;
			minimapFrame.ConfigKey = this.name;
			minimapFrame.SetResetButton(MinimapFrameTemplate.LoadAsset<Texture2D>("Images\\UI\\Minimap\\" + this.name + "\\MinimapButton_Reset", mode), this.resetPosition);
			minimapFrame.SetZoomOutButton(MinimapFrameTemplate.LoadAsset<Texture2D>("Images\\UI\\Minimap\\" + this.name + "\\MinimapButton_ZoomOut", mode), this.zoomOutPosition);
			minimapFrame.SetZoomInButton(MinimapFrameTemplate.LoadAsset<Texture2D>("Images\\UI\\Minimap\\" + this.name + "\\MinimapButton_ZoomIn", mode), this.zoomInPosition);
			return minimapFrame;
		}

		// Token: 0x06003991 RID: 14737 RVA: 0x00551BC3 File Offset: 0x0054FDC3
		private static Asset<T> LoadAsset<T>(string assetName, AssetRequestMode mode) where T : class
		{
			return Main.Assets.Request<T>(assetName, mode);
		}

		// Token: 0x0400689A RID: 26778
		private string name;

		// Token: 0x0400689B RID: 26779
		private Vector2 frameOffset;

		// Token: 0x0400689C RID: 26780
		private Vector2 resetPosition;

		// Token: 0x0400689D RID: 26781
		private Vector2 zoomInPosition;

		// Token: 0x0400689E RID: 26782
		private Vector2 zoomOutPosition;
	}
}

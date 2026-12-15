using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.IO;
using Terraria.Localization;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000880 RID: 2176
	public class UIResourcePack : UIPanel
	{
		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x0600438F RID: 17295 RVA: 0x00647A40 File Offset: 0x00645C40
		// (set) Token: 0x06004390 RID: 17296 RVA: 0x00647A48 File Offset: 0x00645C48
		public int Order { get; set; }

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x06004391 RID: 17297 RVA: 0x00647A51 File Offset: 0x00645C51
		// (set) Token: 0x06004392 RID: 17298 RVA: 0x00647A59 File Offset: 0x00645C59
		public UIElement ContentPanel { get; private set; }

		// Token: 0x06004393 RID: 17299 RVA: 0x00647A64 File Offset: 0x00645C64
		public UIResourcePack(ResourcePack pack, int order)
		{
			this.ResourcePack = pack;
			this.Order = order;
			this.BackgroundColor = UIResourcePack.DefaultBackgroundColor;
			this.BorderColor = UIResourcePack.DefaultBorderColor;
			this.Height = StyleDimension.FromPixels(102f);
			this.MinHeight = this.Height;
			this.MaxHeight = this.Height;
			this.MinWidth = StyleDimension.FromPixels(102f);
			this.Width = StyleDimension.FromPercent(1f);
			base.SetPadding(5f);
			this._iconBorderTexture = Main.Assets.Request<Texture2D>("Images/UI/Achievement_Borders", 1);
			this.OverflowHidden = true;
			this.BuildChildren();
		}

		// Token: 0x06004394 RID: 17300 RVA: 0x00647B14 File Offset: 0x00645D14
		private void BuildChildren()
		{
			StyleDimension styleDimension = StyleDimension.FromPixels(77f);
			StyleDimension styleDimension2 = StyleDimension.FromPixels(4f);
			UIText uitext = new UIText(this.ResourcePack.Name, 1f, false)
			{
				Left = styleDimension,
				Top = styleDimension2
			};
			base.Append(uitext);
			styleDimension2.Pixels += uitext.GetOuterDimensions().Height + 6f;
			UIText uitext2 = new UIText(Language.GetTextValue("UI.Author", this.ResourcePack.Author), 0.7f, false)
			{
				Left = styleDimension,
				Top = styleDimension2
			};
			base.Append(uitext2);
			styleDimension2.Pixels += uitext2.GetOuterDimensions().Height + 10f;
			Asset<Texture2D> asset = Main.Assets.Request<Texture2D>("Images/UI/Divider", 1);
			UIImage uiimage = new UIImage(asset)
			{
				Left = StyleDimension.FromPixels(72f),
				Top = styleDimension2,
				Height = StyleDimension.FromPixels((float)asset.Height()),
				Width = StyleDimension.FromPixelsAndPercent(-80f, 1f),
				ScaleToFit = true
			};
			this.Recalculate();
			base.Append(uiimage);
			styleDimension2.Pixels += uiimage.GetOuterDimensions().Height + 5f;
			UIElement uielement = new UIElement
			{
				Left = styleDimension,
				Top = styleDimension2,
				Height = StyleDimension.FromPixels(92f - styleDimension2.Pixels),
				Width = StyleDimension.FromPixelsAndPercent(-styleDimension.Pixels, 1f)
			};
			base.Append(uielement);
			this.ContentPanel = uielement;
		}

		// Token: 0x06004395 RID: 17301 RVA: 0x00647CB0 File Offset: 0x00645EB0
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			base.DrawSelf(spriteBatch);
			this.DrawIcon(spriteBatch);
			if (this.ResourcePack.Branding == ResourcePack.BrandingType.SteamWorkshop)
			{
				Asset<Texture2D> asset = TextureAssets.Extra[243];
				spriteBatch.Draw(asset.Value, new Vector2(base.GetDimensions().X + base.GetDimensions().Width - (float)asset.Width() - 3f, base.GetDimensions().Y + 2f), new Rectangle?(asset.Frame(1, 1, 0, 0, 0, 0)), Color.White);
			}
		}

		// Token: 0x06004396 RID: 17302 RVA: 0x00647D44 File Offset: 0x00645F44
		private void DrawIcon(SpriteBatch spriteBatch)
		{
			CalculatedStyle innerDimensions = base.GetInnerDimensions();
			spriteBatch.Draw(this.ResourcePack.Icon, new Rectangle((int)innerDimensions.X + 4, (int)innerDimensions.Y + 4 + 10, 64, 64), Color.White);
			spriteBatch.Draw(this._iconBorderTexture.Value, new Rectangle((int)innerDimensions.X, (int)innerDimensions.Y + 10, 72, 72), Color.White);
		}

		// Token: 0x06004397 RID: 17303 RVA: 0x00647DBC File Offset: 0x00645FBC
		public override int CompareTo(object obj)
		{
			return this.Order.CompareTo(((UIResourcePack)obj).Order);
		}

		// Token: 0x06004398 RID: 17304 RVA: 0x00647DE2 File Offset: 0x00645FE2
		public override void MouseOver(UIMouseEvent evt)
		{
			base.MouseOver(evt);
			this.BackgroundColor = UIResourcePack.HoverBackgroundColor;
			this.BorderColor = UIResourcePack.HoverBorderColor;
		}

		// Token: 0x06004399 RID: 17305 RVA: 0x00647E01 File Offset: 0x00646001
		public override void MouseOut(UIMouseEvent evt)
		{
			base.MouseOut(evt);
			this.BackgroundColor = UIResourcePack.DefaultBackgroundColor;
			this.BorderColor = UIResourcePack.DefaultBorderColor;
		}

		// Token: 0x04006EAC RID: 28332
		private const int PANEL_PADDING = 5;

		// Token: 0x04006EAD RID: 28333
		private const int ICON_SIZE = 64;

		// Token: 0x04006EAE RID: 28334
		private const int ICON_BORDER_PADDING = 4;

		// Token: 0x04006EAF RID: 28335
		private const int HEIGHT_FLUFF = 10;

		// Token: 0x04006EB0 RID: 28336
		private const float HEIGHT = 102f;

		// Token: 0x04006EB1 RID: 28337
		private const float MIN_WIDTH = 102f;

		// Token: 0x04006EB2 RID: 28338
		private static readonly Color DefaultBackgroundColor = new Color(26, 40, 89) * 0.8f;

		// Token: 0x04006EB3 RID: 28339
		private static readonly Color DefaultBorderColor = new Color(13, 20, 44) * 0.8f;

		// Token: 0x04006EB4 RID: 28340
		private static readonly Color HoverBackgroundColor = new Color(46, 60, 119);

		// Token: 0x04006EB5 RID: 28341
		private static readonly Color HoverBorderColor = new Color(20, 30, 56);

		// Token: 0x04006EB6 RID: 28342
		public readonly ResourcePack ResourcePack;

		// Token: 0x04006EB8 RID: 28344
		private readonly Asset<Texture2D> _iconBorderTexture;
	}
}

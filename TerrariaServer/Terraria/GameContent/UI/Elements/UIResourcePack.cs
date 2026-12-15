using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.IO;
using Terraria.Localization;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000684 RID: 1668
	public class UIResourcePack : UIPanel
	{
		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x06003A9B RID: 15003 RVA: 0x00613CB2 File Offset: 0x00611EB2
		// (set) Token: 0x06003A9C RID: 15004 RVA: 0x00613CBA File Offset: 0x00611EBA
		public int Order { get; set; }

		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x06003A9D RID: 15005 RVA: 0x00613CC3 File Offset: 0x00611EC3
		// (set) Token: 0x06003A9E RID: 15006 RVA: 0x00613CCB File Offset: 0x00611ECB
		public UIElement ContentPanel { get; private set; }

		// Token: 0x06003A9F RID: 15007 RVA: 0x00613CD4 File Offset: 0x00611ED4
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

		// Token: 0x06003AA0 RID: 15008 RVA: 0x00613D84 File Offset: 0x00611F84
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

		// Token: 0x06003AA1 RID: 15009 RVA: 0x00613F20 File Offset: 0x00612120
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

		// Token: 0x06003AA2 RID: 15010 RVA: 0x00613FB4 File Offset: 0x006121B4
		private void DrawIcon(SpriteBatch spriteBatch)
		{
			CalculatedStyle innerDimensions = base.GetInnerDimensions();
			spriteBatch.Draw(this.ResourcePack.Icon, new Rectangle((int)innerDimensions.X + 4, (int)innerDimensions.Y + 4 + 10, 64, 64), Color.White);
			spriteBatch.Draw(this._iconBorderTexture.Value, new Rectangle((int)innerDimensions.X, (int)innerDimensions.Y + 10, 72, 72), Color.White);
		}

		// Token: 0x06003AA3 RID: 15011 RVA: 0x0061402C File Offset: 0x0061222C
		public override int CompareTo(object obj)
		{
			return this.Order.CompareTo(((UIResourcePack)obj).Order);
		}

		// Token: 0x06003AA4 RID: 15012 RVA: 0x00614052 File Offset: 0x00612252
		public override void MouseOver(UIMouseEvent evt)
		{
			base.MouseOver(evt);
			this.BackgroundColor = UIResourcePack.HoverBackgroundColor;
			this.BorderColor = UIResourcePack.HoverBorderColor;
		}

		// Token: 0x06003AA5 RID: 15013 RVA: 0x00614071 File Offset: 0x00612271
		public override void MouseOut(UIMouseEvent evt)
		{
			base.MouseOut(evt);
			this.BackgroundColor = UIResourcePack.DefaultBackgroundColor;
			this.BorderColor = UIResourcePack.DefaultBorderColor;
		}

		// Token: 0x04006979 RID: 27001
		private const int PANEL_PADDING = 5;

		// Token: 0x0400697A RID: 27002
		private const int ICON_SIZE = 64;

		// Token: 0x0400697B RID: 27003
		private const int ICON_BORDER_PADDING = 4;

		// Token: 0x0400697C RID: 27004
		private const int HEIGHT_FLUFF = 10;

		// Token: 0x0400697D RID: 27005
		private const float HEIGHT = 102f;

		// Token: 0x0400697E RID: 27006
		private const float MIN_WIDTH = 102f;

		// Token: 0x0400697F RID: 27007
		private static readonly Color DefaultBackgroundColor = new Color(26, 40, 89) * 0.8f;

		// Token: 0x04006980 RID: 27008
		private static readonly Color DefaultBorderColor = new Color(13, 20, 44) * 0.8f;

		// Token: 0x04006981 RID: 27009
		private static readonly Color HoverBackgroundColor = new Color(46, 60, 119);

		// Token: 0x04006982 RID: 27010
		private static readonly Color HoverBorderColor = new Color(20, 30, 56);

		// Token: 0x04006983 RID: 27011
		public readonly ResourcePack ResourcePack;

		// Token: 0x04006985 RID: 27013
		private readonly Asset<Texture2D> _iconBorderTexture;
	}
}

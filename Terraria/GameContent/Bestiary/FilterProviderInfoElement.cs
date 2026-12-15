using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.GameContent.UI.Elements;
using Terraria.Localization;
using Terraria.UI;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x0200074B RID: 1867
	public class FilterProviderInfoElement : IFilterInfoProvider, IProvideSearchFilterString, IBestiaryInfoElement
	{
		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x06003A5C RID: 14940 RVA: 0x005FC531 File Offset: 0x005FA731
		// (set) Token: 0x06003A5D RID: 14941 RVA: 0x005FC539 File Offset: 0x005FA739
		public int DisplayTextPriority { get; set; }

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x06003A5E RID: 14942 RVA: 0x005FC542 File Offset: 0x005FA742
		// (set) Token: 0x06003A5F RID: 14943 RVA: 0x005FC54A File Offset: 0x005FA74A
		public bool HideInPortraitInfo { get; set; }

		// Token: 0x06003A60 RID: 14944 RVA: 0x005FC553 File Offset: 0x005FA753
		public FilterProviderInfoElement(string nameLanguageKey, int filterIconFrame)
		{
			this._key = nameLanguageKey;
			this._filterIconFrame.X = filterIconFrame % 16;
			this._filterIconFrame.Y = filterIconFrame / 16;
		}

		// Token: 0x06003A61 RID: 14945 RVA: 0x005FC580 File Offset: 0x005FA780
		public UIElement GetFilterImage()
		{
			Asset<Texture2D> asset = Main.Assets.Request<Texture2D>("Images/UI/Bestiary/Icon_Tags_Shadow", 1);
			return new UIImageFramed(asset, asset.Frame(16, 5, this._filterIconFrame.X, this._filterIconFrame.Y, 0, 0))
			{
				HAlign = 0.5f,
				VAlign = 0.5f
			};
		}

		// Token: 0x06003A62 RID: 14946 RVA: 0x005FC5D9 File Offset: 0x005FA7D9
		public string GetSearchString(ref BestiaryUICollectionInfo info)
		{
			if (info.UnlockState == BestiaryEntryUnlockState.NotKnownAtAll_0)
			{
				return null;
			}
			return Language.GetText(this._key).Value;
		}

		// Token: 0x06003A63 RID: 14947 RVA: 0x005FC5F5 File Offset: 0x005FA7F5
		public string GetDisplayNameKey()
		{
			return this._key;
		}

		// Token: 0x06003A64 RID: 14948 RVA: 0x005FC600 File Offset: 0x005FA800
		public UIElement ProvideUIElement(BestiaryUICollectionInfo info)
		{
			if (this.HideInPortraitInfo)
			{
				return null;
			}
			if (info.UnlockState == BestiaryEntryUnlockState.NotKnownAtAll_0)
			{
				return null;
			}
			UIElement uielement = new UIPanel(Main.Assets.Request<Texture2D>("Images/UI/Bestiary/Stat_Panel", 1), null, 12, 7)
			{
				Width = new StyleDimension(-14f, 1f),
				Height = new StyleDimension(34f, 0f),
				BackgroundColor = new Color(43, 56, 101),
				BorderColor = Color.Transparent,
				Left = new StyleDimension(5f, 0f)
			};
			uielement.SetPadding(0f);
			uielement.PaddingRight = 5f;
			UIElement filterImage = this.GetFilterImage();
			filterImage.HAlign = 0f;
			filterImage.Left = new StyleDimension(5f, 0f);
			UIText element = new UIText(Language.GetText(this.GetDisplayNameKey()), 0.8f, false)
			{
				HAlign = 0f,
				PaddingLeft = 38f,
				Width = StyleDimension.FromPercent(1f),
				TextOriginX = 0f,
				TextOriginY = 0f,
				VAlign = 0.5f,
				DynamicallyScaleDownToWidth = true
			};
			if (filterImage != null)
			{
				uielement.Append(filterImage);
			}
			uielement.Append(element);
			this.AddOnHover(uielement);
			return uielement;
		}

		// Token: 0x06003A65 RID: 14949 RVA: 0x005FC751 File Offset: 0x005FA951
		private void AddOnHover(UIElement button)
		{
			button.OnUpdate += delegate(UIElement e)
			{
				this.ShowButtonName(e);
			};
		}

		// Token: 0x06003A66 RID: 14950 RVA: 0x005FC768 File Offset: 0x005FA968
		private void ShowButtonName(UIElement element)
		{
			if (!element.IsMouseHovering)
			{
				return;
			}
			string textValue = Language.GetTextValue(this.GetDisplayNameKey());
			Main.instance.MouseText(textValue, 0, 0, -1, -1, -1, -1, 0);
		}

		// Token: 0x04006712 RID: 26386
		private const int framesPerRow = 16;

		// Token: 0x04006713 RID: 26387
		private const int framesPerColumn = 5;

		// Token: 0x04006714 RID: 26388
		private Point _filterIconFrame;

		// Token: 0x04006715 RID: 26389
		private string _key;
	}
}

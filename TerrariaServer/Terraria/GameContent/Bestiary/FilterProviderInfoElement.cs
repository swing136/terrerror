using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.GameContent.UI.Elements;
using Terraria.Localization;
using Terraria.UI;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x020009CC RID: 2508
	public class FilterProviderInfoElement : IFilterInfoProvider, IProvideSearchFilterString, IBestiaryInfoElement
	{
		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x06004BD6 RID: 19414 RVA: 0x006BC5C1 File Offset: 0x006BA7C1
		// (set) Token: 0x06004BD7 RID: 19415 RVA: 0x006BC5C9 File Offset: 0x006BA7C9
		public int DisplayTextPriority { get; set; }

		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x06004BD8 RID: 19416 RVA: 0x006BC5D2 File Offset: 0x006BA7D2
		// (set) Token: 0x06004BD9 RID: 19417 RVA: 0x006BC5DA File Offset: 0x006BA7DA
		public bool HideInPortraitInfo { get; set; }

		// Token: 0x06004BDA RID: 19418 RVA: 0x006BC5E3 File Offset: 0x006BA7E3
		public FilterProviderInfoElement(string nameLanguageKey, int filterIconFrame)
		{
			this._key = nameLanguageKey;
			this._filterIconFrame.X = filterIconFrame % 16;
			this._filterIconFrame.Y = filterIconFrame / 16;
		}

		// Token: 0x06004BDB RID: 19419 RVA: 0x006BC610 File Offset: 0x006BA810
		public UIElement GetFilterImage()
		{
			Asset<Texture2D> asset = Main.Assets.Request<Texture2D>("Images/UI/Bestiary/Icon_Tags_Shadow", 1);
			return new UIImageFramed(asset, asset.Frame(16, 5, this._filterIconFrame.X, this._filterIconFrame.Y, 0, 0))
			{
				HAlign = 0.5f,
				VAlign = 0.5f
			};
		}

		// Token: 0x06004BDC RID: 19420 RVA: 0x006BC669 File Offset: 0x006BA869
		public string GetSearchString(ref BestiaryUICollectionInfo info)
		{
			if (info.UnlockState == BestiaryEntryUnlockState.NotKnownAtAll_0)
			{
				return null;
			}
			return Language.GetText(this._key).Value;
		}

		// Token: 0x06004BDD RID: 19421 RVA: 0x006BC685 File Offset: 0x006BA885
		public string GetDisplayNameKey()
		{
			return this._key;
		}

		// Token: 0x06004BDE RID: 19422 RVA: 0x006BC690 File Offset: 0x006BA890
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

		// Token: 0x06004BDF RID: 19423 RVA: 0x006BC7E1 File Offset: 0x006BA9E1
		private void AddOnHover(UIElement button)
		{
			button.OnUpdate += delegate(UIElement e)
			{
				this.ShowButtonName(e);
			};
		}

		// Token: 0x06004BE0 RID: 19424 RVA: 0x006BC7F8 File Offset: 0x006BA9F8
		private void ShowButtonName(UIElement element)
		{
			if (!element.IsMouseHovering)
			{
				return;
			}
			string textValue = Language.GetTextValue(this.GetDisplayNameKey());
			Main.instance.MouseText(textValue, 0, 0, -1, -1, -1, -1, 0);
		}

		// Token: 0x04007414 RID: 29716
		private const int framesPerRow = 16;

		// Token: 0x04007415 RID: 29717
		private const int framesPerColumn = 5;

		// Token: 0x04007416 RID: 29718
		private Point _filterIconFrame;

		// Token: 0x04007417 RID: 29719
		private string _key;
	}
}

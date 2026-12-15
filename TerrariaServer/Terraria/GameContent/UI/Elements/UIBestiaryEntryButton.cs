using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x0200065D RID: 1629
	public class UIBestiaryEntryButton : UIElement
	{
		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x060039B5 RID: 14773 RVA: 0x0060E221 File Offset: 0x0060C421
		// (set) Token: 0x060039B6 RID: 14774 RVA: 0x0060E229 File Offset: 0x0060C429
		public BestiaryEntry Entry { get; private set; }

		// Token: 0x060039B7 RID: 14775 RVA: 0x0060E234 File Offset: 0x0060C434
		public UIBestiaryEntryButton(BestiaryEntry entry, bool isAPrettyPortrait)
		{
			this.Entry = entry;
			this.Height.Set(72f, 0f);
			this.Width.Set(72f, 0f);
			base.SetPadding(0f);
			UIElement uielement = new UIElement
			{
				Width = new StyleDimension(-4f, 1f),
				Height = new StyleDimension(-4f, 1f),
				IgnoresMouseInteraction = true,
				OverflowHidden = true,
				HAlign = 0.5f,
				VAlign = 0.5f
			};
			uielement.SetPadding(0f);
			uielement.Append(new UIImage(Main.Assets.Request<Texture2D>("Images/UI/Bestiary/Slot_Back", 1))
			{
				VAlign = 0.5f,
				HAlign = 0.5f
			});
			if (isAPrettyPortrait)
			{
				Asset<Texture2D> asset = this.TryGettingBackgroundImageProvider(entry);
				if (asset != null)
				{
					uielement.Append(new UIImage(asset)
					{
						HAlign = 0.5f,
						VAlign = 0.5f
					});
				}
			}
			UIBestiaryEntryIcon uibestiaryEntryIcon = new UIBestiaryEntryIcon(entry, isAPrettyPortrait);
			uielement.Append(uibestiaryEntryIcon);
			base.Append(uielement);
			this._icon = uibestiaryEntryIcon;
			int? num = this.TryGettingDisplayIndex(entry);
			if (num != null)
			{
				UIText element = new UIText(num.Value.ToString(), 0.9f, false)
				{
					Top = new StyleDimension(10f, 0f),
					Left = new StyleDimension(10f, 0f),
					IgnoresMouseInteraction = true
				};
				base.Append(element);
			}
			this._bordersGlow = new UIImage(Main.Assets.Request<Texture2D>("Images/UI/Bestiary/Slot_Selection", 1))
			{
				VAlign = 0.5f,
				HAlign = 0.5f,
				IgnoresMouseInteraction = true
			};
			this._bordersOverlay = new UIImage(Main.Assets.Request<Texture2D>("Images/UI/Bestiary/Slot_Overlay", 1))
			{
				VAlign = 0.5f,
				HAlign = 0.5f,
				IgnoresMouseInteraction = true,
				Color = Color.White * 0.6f
			};
			base.Append(this._bordersOverlay);
			UIImage uiimage = new UIImage(Main.Assets.Request<Texture2D>("Images/UI/Bestiary/Slot_Front", 1));
			uiimage.VAlign = 0.5f;
			uiimage.HAlign = 0.5f;
			uiimage.IgnoresMouseInteraction = true;
			base.Append(uiimage);
			this._borders = uiimage;
			if (isAPrettyPortrait)
			{
				base.RemoveChild(this._bordersOverlay);
			}
			if (!isAPrettyPortrait)
			{
				base.OnMouseOver += this.MouseOver;
				base.OnMouseOut += this.MouseOut;
			}
		}

		// Token: 0x060039B8 RID: 14776 RVA: 0x0060E4EC File Offset: 0x0060C6EC
		private Asset<Texture2D> TryGettingBackgroundImageProvider(BestiaryEntry entry)
		{
			IEnumerable<IBestiaryBackgroundImagePathAndColorProvider> enumerable = from x in entry.Info
			where x is IBestiaryBackgroundImagePathAndColorProvider
			select x as IBestiaryBackgroundImagePathAndColorProvider;
			IEnumerable<IPreferenceProviderElement> preferences = entry.Info.OfType<IPreferenceProviderElement>();
			foreach (IBestiaryBackgroundImagePathAndColorProvider bestiaryBackgroundImagePathAndColorProvider in from provider in enumerable
			where preferences.Any((IPreferenceProviderElement preference) => preference.Matches(provider))
			select provider)
			{
				Asset<Texture2D> backgroundImage = bestiaryBackgroundImagePathAndColorProvider.GetBackgroundImage();
				if (backgroundImage != null)
				{
					return backgroundImage;
				}
			}
			foreach (IBestiaryBackgroundImagePathAndColorProvider bestiaryBackgroundImagePathAndColorProvider2 in enumerable)
			{
				Asset<Texture2D> backgroundImage = bestiaryBackgroundImagePathAndColorProvider2.GetBackgroundImage();
				if (backgroundImage != null)
				{
					return backgroundImage;
				}
			}
			return null;
		}

		// Token: 0x060039B9 RID: 14777 RVA: 0x0060E5F4 File Offset: 0x0060C7F4
		private int? TryGettingDisplayIndex(BestiaryEntry entry)
		{
			int? result = null;
			IBestiaryInfoElement bestiaryInfoElement = entry.Info.FirstOrDefault((IBestiaryInfoElement x) => x is IBestiaryEntryDisplayIndex);
			if (bestiaryInfoElement != null)
			{
				result = new int?((bestiaryInfoElement as IBestiaryEntryDisplayIndex).BestiaryDisplayIndex);
			}
			return result;
		}

		// Token: 0x060039BA RID: 14778 RVA: 0x0060E64C File Offset: 0x0060C84C
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			if (base.IsMouseHovering)
			{
				Main.instance.MouseText(this._icon.GetHoverText(), 0, 0, -1, -1, -1, -1, 0);
			}
		}

		// Token: 0x060039BB RID: 14779 RVA: 0x0060E680 File Offset: 0x0060C880
		private void MouseOver(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			base.RemoveChild(this._borders);
			base.RemoveChild(this._bordersGlow);
			base.RemoveChild(this._bordersOverlay);
			base.Append(this._borders);
			base.Append(this._bordersGlow);
			this._icon.ForceHover = true;
		}

		// Token: 0x060039BC RID: 14780 RVA: 0x0060E6EC File Offset: 0x0060C8EC
		private void MouseOut(UIMouseEvent evt, UIElement listeningElement)
		{
			base.RemoveChild(this._borders);
			base.RemoveChild(this._bordersGlow);
			base.RemoveChild(this._bordersOverlay);
			base.Append(this._bordersOverlay);
			base.Append(this._borders);
			this._icon.ForceHover = false;
		}

		// Token: 0x040068C7 RID: 26823
		private UIImage _bordersGlow;

		// Token: 0x040068C8 RID: 26824
		private UIImage _bordersOverlay;

		// Token: 0x040068C9 RID: 26825
		private UIImage _borders;

		// Token: 0x040068CA RID: 26826
		private UIBestiaryEntryIcon _icon;
	}
}

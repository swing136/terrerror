using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x0200066E RID: 1646
	public class UIBestiaryInfoItemLine : UIPanel, IManuallyOrderedUIElement
	{
		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x06003A06 RID: 14854 RVA: 0x006103EE File Offset: 0x0060E5EE
		// (set) Token: 0x06003A07 RID: 14855 RVA: 0x006103F6 File Offset: 0x0060E5F6
		public int OrderInUIList { get; set; }

		// Token: 0x06003A08 RID: 14856 RVA: 0x00610400 File Offset: 0x0060E600
		public UIBestiaryInfoItemLine(DropRateInfo info, BestiaryUICollectionInfo uiinfo, float textScale = 1f)
		{
			this._infoDisplayItem = new Item();
			this._infoDisplayItem.SetDefaults(info.itemId, null);
			this.SetBestiaryNotesOnItemCache(info);
			base.SetPadding(0f);
			this.PaddingLeft = 10f;
			this.PaddingRight = 10f;
			this.Width.Set(-14f, 1f);
			this.Height.Set(32f, 0f);
			this.Left.Set(5f, 0f);
			base.OnMouseOver += this.MouseOver;
			base.OnMouseOut += this.MouseOut;
			this.BorderColor = new Color(89, 116, 213, 255);
			string text;
			string text2;
			this.GetDropInfo(info, uiinfo, out text, out text2);
			if (uiinfo.UnlockState < BestiaryEntryUnlockState.CanShowDropsWithoutDropRates_3)
			{
				this._hideMouseOver = true;
				Asset<Texture2D> texture = Main.Assets.Request<Texture2D>("Images/UI/Bestiary/Icon_Locked", 1);
				UIElement uielement = new UIElement
				{
					Height = new StyleDimension(0f, 1f),
					Width = new StyleDimension(0f, 1f),
					HAlign = 0.5f,
					VAlign = 0.5f
				};
				uielement.SetPadding(0f);
				UIImage element = new UIImage(texture)
				{
					ImageScale = 0.55f,
					HAlign = 0.5f,
					VAlign = 0.5f
				};
				uielement.Append(element);
				base.Append(uielement);
				return;
			}
			UIItemIcon element2 = new UIItemIcon(this._infoDisplayItem, uiinfo.UnlockState < BestiaryEntryUnlockState.CanShowDropsWithoutDropRates_3)
			{
				IgnoresMouseInteraction = true,
				HAlign = 0f,
				Left = new StyleDimension(4f, 0f)
			};
			base.Append(element2);
			if (!string.IsNullOrEmpty(text))
			{
				text2 = text + " " + text2;
			}
			UITextPanel<string> element3 = new UITextPanel<string>(text2, textScale, false)
			{
				IgnoresMouseInteraction = true,
				DrawPanel = false,
				HAlign = 1f,
				Top = new StyleDimension(-4f, 0f)
			};
			base.Append(element3);
		}

		// Token: 0x06003A09 RID: 14857 RVA: 0x00610624 File Offset: 0x0060E824
		protected void GetDropInfo(DropRateInfo dropRateInfo, BestiaryUICollectionInfo uiinfo, out string stackRange, out string droprate)
		{
			if (dropRateInfo.stackMin != dropRateInfo.stackMax)
			{
				stackRange = string.Format(" ({0}-{1})", dropRateInfo.stackMin, dropRateInfo.stackMax);
			}
			else if (dropRateInfo.stackMin == 1)
			{
				stackRange = "";
			}
			else
			{
				stackRange = " (" + dropRateInfo.stackMin + ")";
			}
			string originalFormat = "P";
			if ((double)dropRateInfo.dropRate < 0.001)
			{
				originalFormat = "P4";
			}
			if (dropRateInfo.dropRate != 1f)
			{
				droprate = Utils.PrettifyPercentDisplay(dropRateInfo.dropRate, originalFormat);
			}
			else
			{
				droprate = "100%";
			}
			if (uiinfo.UnlockState != BestiaryEntryUnlockState.CanShowDropsWithDropRates_4)
			{
				droprate = "???";
				stackRange = "";
			}
		}

		// Token: 0x06003A0A RID: 14858 RVA: 0x006106ED File Offset: 0x0060E8ED
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			base.DrawSelf(spriteBatch);
			if (base.IsMouseHovering && !this._hideMouseOver)
			{
				this.DrawMouseOver();
			}
		}

		// Token: 0x06003A0B RID: 14859 RVA: 0x0061070C File Offset: 0x0060E90C
		private void DrawMouseOver()
		{
			Main.HoverItem = this._infoDisplayItem;
			Main.instance.MouseText("", 0, 0, -1, -1, -1, -1, 0);
			Main.mouseText = true;
		}

		// Token: 0x06003A0C RID: 14860 RVA: 0x00610740 File Offset: 0x0060E940
		public override int CompareTo(object obj)
		{
			IManuallyOrderedUIElement manuallyOrderedUIElement = obj as IManuallyOrderedUIElement;
			if (manuallyOrderedUIElement != null)
			{
				return this.OrderInUIList.CompareTo(manuallyOrderedUIElement.OrderInUIList);
			}
			return base.CompareTo(obj);
		}

		// Token: 0x06003A0D RID: 14861 RVA: 0x00610774 File Offset: 0x0060E974
		private void SetBestiaryNotesOnItemCache(DropRateInfo info)
		{
			List<string> list = new List<string>();
			if (info.conditions == null)
			{
				return;
			}
			foreach (IProvideItemConditionDescription provideItemConditionDescription in info.conditions)
			{
				if (provideItemConditionDescription != null)
				{
					string conditionDescription = provideItemConditionDescription.GetConditionDescription();
					if (!string.IsNullOrWhiteSpace(conditionDescription))
					{
						list.Add(conditionDescription);
					}
				}
			}
			this._infoDisplayItem.BestiaryNotes = string.Join("\n", list);
		}

		// Token: 0x06003A0E RID: 14862 RVA: 0x00610800 File Offset: 0x0060EA00
		private void MouseOver(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			this.BorderColor = Colors.FancyUIFatButtonMouseOver;
		}

		// Token: 0x06003A0F RID: 14863 RVA: 0x00610822 File Offset: 0x0060EA22
		private void MouseOut(UIMouseEvent evt, UIElement listeningElement)
		{
			this.BorderColor = new Color(89, 116, 213, 255);
		}

		// Token: 0x04006907 RID: 26887
		private Item _infoDisplayItem;

		// Token: 0x04006908 RID: 26888
		private bool _hideMouseOver;
	}
}

using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.Chat;
using Terraria.Localization;
using Terraria.Testing;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000838 RID: 2104
	public class UIDebugLoadoutItem : UIPanel
	{
		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x060041D3 RID: 16851 RVA: 0x0063BDAC File Offset: 0x00639FAC
		// (set) Token: 0x060041D4 RID: 16852 RVA: 0x0063BDB4 File Offset: 0x00639FB4
		public ScenarioTestLoadout Loadout { get; set; }

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x060041D5 RID: 16853 RVA: 0x0063BDBD File Offset: 0x00639FBD
		// (set) Token: 0x060041D6 RID: 16854 RVA: 0x0063BDC5 File Offset: 0x00639FC5
		public string Name { get; set; }

		// Token: 0x060041D7 RID: 16855 RVA: 0x0063BDCE File Offset: 0x00639FCE
		public override int CompareTo(object obj)
		{
			return this.Name.CompareTo(((UIDebugLoadoutItem)obj).Name);
		}

		// Token: 0x060041D8 RID: 16856 RVA: 0x0063BDE8 File Offset: 0x00639FE8
		public UIDebugLoadoutItem(ScenarioTestLoadout loadout, string friendlyName)
		{
			this.Loadout = loadout;
			this.Name = friendlyName;
			this.Height.Set(70f, 0f);
			this.Width.Set(0f, 1f);
			base.SetPadding(6f);
			this.BackgroundColor = new Color(76, 90, 149) * 0.2f;
			this.BorderColor = new Color(50, 60, 86) * 0.2f;
			this._dividerTexture = Main.Assets.Request<Texture2D>("Images/UI/Divider", 1);
			this._innerPanelTexture = Main.Assets.Request<Texture2D>("Images/UI/InnerPanelBackground", 1);
			this._hoverInfoLabel = new UIText("", 1f, false);
			this._hoverInfoLabel.VAlign = 1f;
			this._hoverInfoLabel.Left.Set(80f, 0f);
			this._hoverInfoLabel.Top.Set(-3f, 0f);
			base.Append(this._hoverInfoLabel);
			Item[] array = new Item[Main.LocalPlayer.inventory.Length];
			Item[] array2 = new Item[Main.LocalPlayer.armor.Length];
			loadout.Apply(array, loadout.Items_Inventory);
			loadout.Apply(array, loadout.Items_Ammo);
			loadout.Apply(array2, loadout.Items_Armor);
			List<UIElement> list = new List<UIElement>();
			for (int i = 0; i < 5; i++)
			{
				Item item = array[i];
				if (item != null)
				{
					UIItemIcon item2 = new UIItemIcon(item, false);
					list.Add(item2);
				}
			}
			List<UIElement> list2 = new List<UIElement>();
			for (int j = 54; j < 58; j++)
			{
				Item item3 = array[j];
				if (item3 != null)
				{
					UIItemIcon item4 = new UIItemIcon(item3, false);
					list2.Add(item4);
				}
			}
			List<UIElement> list3 = new List<UIElement>();
			for (int k = 0; k < 3; k++)
			{
				Item item5 = array2[k];
				if (item5 != null)
				{
					UIItemIcon item6 = new UIItemIcon(item5, false);
					list3.Add(item6);
				}
			}
			List<UIElement> list4 = new List<UIElement>();
			for (int l = 3; l < 10; l++)
			{
				Item item7 = array2[l];
				if (item7 != null)
				{
					UIItemIcon item8 = new UIItemIcon(item7, false);
					list4.Add(item8);
				}
			}
			this.PositionItems(list, 0.1f, 0.3f, 0.75f);
			this.PositionItems(list2, 0.35f, 0.45f, 0.75f);
			this.PositionItems(list3, 0.65f, 0.75f, 0.25f);
			this.PositionItems(list4, 0.6f, 0.9f, 0.75f);
		}

		// Token: 0x060041D9 RID: 16857 RVA: 0x0063C080 File Offset: 0x0063A280
		private void PositionItems(List<UIElement> items, float horizontalStart, float horizontalEnd, float vertical)
		{
			UIElement uielement = new UIElement();
			base.Append(uielement);
			uielement.Left = StyleDimension.FromPercent(horizontalStart);
			uielement.Width = StyleDimension.FromPercent(horizontalEnd - horizontalStart);
			uielement.Top = StyleDimension.FromPercent(vertical);
			uielement.SetPadding(0f);
			for (int i = 0; i < items.Count; i++)
			{
				UIElement uielement2 = items[i];
				uielement2.HAlign = 0.5f;
				if (items.Count > 1)
				{
					uielement2.HAlign = (float)i / (float)((items.Count == 1) ? 1 : (items.Count - 1));
				}
				uielement.Append(uielement2);
			}
		}

		// Token: 0x060041DA RID: 16858 RVA: 0x0063C120 File Offset: 0x0063A320
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			base.DrawSelf(spriteBatch);
			CalculatedStyle innerDimensions = base.GetInnerDimensions();
			Vector2 vector = innerDimensions.Position() - innerDimensions.Position();
			float num = 6f;
			float num2 = vector.X + num;
			FontAssets.MouseText.Value.MeasureString(this.Name);
			Color white = Color.White;
			Color gold = Color.Gold;
			Utils.DrawBorderString(spriteBatch, this.Name, innerDimensions.Position() + new Vector2(num2 + 6f, vector.Y - 2f), white, 1.1f, 0f, 0f, -1);
		}

		// Token: 0x060041DB RID: 16859 RVA: 0x0063C1C4 File Offset: 0x0063A3C4
		public override void MouseOver(UIMouseEvent evt)
		{
			base.MouseOver(evt);
			this.BackgroundColor = new Color(76, 90, 149);
			this.BorderColor = new Color(50, 60, 86);
			ItemTooltip preparedTooltip = this._preparedTooltip;
			string item = FontAssets.ItemStack.Value.CreateWrappedText("test".Replace("\n", " "), 480f, Language.ActiveCulture.CultureInfo);
			List<string> list = new List<string>
			{
				item
			};
			this._preparedTooltip = ItemTooltip.FromHardcodedText(list.ToArray());
		}

		// Token: 0x060041DC RID: 16860 RVA: 0x0063C258 File Offset: 0x0063A458
		public override void MouseOut(UIMouseEvent evt)
		{
			base.MouseOut(evt);
			this.BackgroundColor = new Color(76, 90, 149) * 0.2f;
			this.BorderColor = new Color(50, 60, 86) * 0.2f;
		}

		// Token: 0x060041DD RID: 16861 RVA: 0x0063C2A5 File Offset: 0x0063A4A5
		public override void LeftClick(UIMouseEvent evt)
		{
			IngameFancyUI.Close(false);
			this.Loadout.Apply(Main.LocalPlayer);
			Main.NewText("Loadout " + this.Name + " set!", ChatColors.Command);
		}

		// Token: 0x04006D31 RID: 27953
		private readonly Asset<Texture2D> _dividerTexture;

		// Token: 0x04006D32 RID: 27954
		private readonly Asset<Texture2D> _innerPanelTexture;

		// Token: 0x04006D33 RID: 27955
		private readonly UIText _hoverInfoLabel;

		// Token: 0x04006D34 RID: 27956
		private ItemTooltip _preparedTooltip;
	}
}

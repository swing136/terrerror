using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.Enums;
using Terraria.Localization;
using Terraria.Testing.ChatCommands;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000875 RID: 2165
	public class UIDebugCommandItem : UIPanel
	{
		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x06004364 RID: 17252 RVA: 0x00645BB9 File Offset: 0x00643DB9
		// (set) Token: 0x06004365 RID: 17253 RVA: 0x00645BC1 File Offset: 0x00643DC1
		public int Order { get; set; }

		// Token: 0x06004366 RID: 17254 RVA: 0x00645BCC File Offset: 0x00643DCC
		public UIDebugCommandItem(IDebugCommand command, int order)
		{
			this.Command = command;
			this.Order = order;
			this.Height.Set(30f, 0f);
			this.Width.Set(0f, 1f);
			base.SetPadding(6f);
			this.BorderColor = Color.Transparent;
			this.BackgroundColor = Color.Transparent;
			this._dividerTexture = Main.Assets.Request<Texture2D>("Images/UI/Divider", 1);
			this._innerPanelTexture = Main.Assets.Request<Texture2D>("Images/UI/InnerPanelBackground", 1);
			this._hoverInfoLabel = new UIText("", 1f, false);
			this._hoverInfoLabel.VAlign = 1f;
			this._hoverInfoLabel.Left.Set(80f, 0f);
			this._hoverInfoLabel.Top.Set(-3f, 0f);
			base.Append(this._hoverInfoLabel);
		}

		// Token: 0x06004367 RID: 17255 RVA: 0x00645CCC File Offset: 0x00643ECC
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			string name = this.Command.Name;
			string text = this.Command.Description ?? "";
			string helpText = this.Command.HelpText;
			"Authority:  " + this.Command.Requirements;
			base.DrawSelf(spriteBatch);
			if (base.IsMouseHovering)
			{
				Item item = Main.DisplayAndGetFakeItem(ItemRarityColor.StrongRed10);
				item.SetNameOverride(name);
				item.ToolTip = this._preparedTooltip;
			}
			CalculatedStyle innerDimensions = base.GetInnerDimensions();
			Vector2 vector = innerDimensions.Position() - innerDimensions.Position();
			float num = 6f;
			float num2 = vector.X + num;
			float num3 = 21f;
			FontAssets.MouseText.Value.MeasureString(name);
			Color color = Color.White;
			Color color2 = Color.Gold;
			if (!this.CanCurrentlyBeUsed())
			{
				color = Color.DarkGray;
				color2 = Color.DarkGray;
			}
			Utils.DrawBorderString(spriteBatch, name, innerDimensions.Position() + new Vector2(num2 + 6f, vector.Y - 2f), color, 1.1f, 0f, 0f, -1);
			Utils.DrawBorderString(spriteBatch, text, innerDimensions.Position() + new Vector2(num2 + 6f + 180f + 16f, vector.Y + 2f + num3), color2, 0.8f, 0f, 1f, -1);
		}

		// Token: 0x06004368 RID: 17256 RVA: 0x00645E3D File Offset: 0x0064403D
		private bool CanCurrentlyBeUsed()
		{
			return (this.Command.Requirements & ~CommandRequirement.SinglePlayer) != (CommandRequirement)0 || Main.netMode == 0;
		}

		// Token: 0x06004369 RID: 17257 RVA: 0x00645E5C File Offset: 0x0064405C
		public override int CompareTo(object obj)
		{
			return this.Order.CompareTo(((UIDebugCommandItem)obj).Order);
		}

		// Token: 0x0600436A RID: 17258 RVA: 0x00645E84 File Offset: 0x00644084
		public override void MouseOver(UIMouseEvent evt)
		{
			base.MouseOver(evt);
			this.BackgroundColor = new Color(76, 90, 149);
			this.BorderColor = new Color(50, 60, 86);
			ItemTooltip preparedTooltip = this._preparedTooltip;
			string item = FontAssets.ItemStack.Value.CreateWrappedText((this.Command.Description ?? "").Replace("\n", " "), 480f, Language.ActiveCulture.CultureInfo);
			List<string> list = new List<string>
			{
				item
			};
			list.Add(" ");
			list.Add("Authority:  " + this.Command.Requirements);
			this._preparedTooltip = ItemTooltip.FromHardcodedText(list.ToArray());
		}

		// Token: 0x0600436B RID: 17259 RVA: 0x00645F50 File Offset: 0x00644150
		public override void MouseOut(UIMouseEvent evt)
		{
			base.MouseOut(evt);
			this.BackgroundColor = (this.BorderColor = Color.Transparent);
		}

		// Token: 0x0600436C RID: 17260 RVA: 0x00645F78 File Offset: 0x00644178
		public override void LeftClick(UIMouseEvent evt)
		{
			IngameFancyUI.Close(false);
			Main.drawingPlayerChat = true;
			Main.chatText = "/" + this.Command.Name.ToLower() + " ";
			Main.NewText("Chat has been set to \"" + Main.chatText + "\"", byte.MaxValue, byte.MaxValue, 0);
		}

		// Token: 0x0600436D RID: 17261 RVA: 0x00645FDC File Offset: 0x006441DC
		private void DrawPanel(SpriteBatch spriteBatch, Vector2 position, float width)
		{
			spriteBatch.Draw(this._innerPanelTexture.Value, position, new Rectangle?(new Rectangle(0, 0, 8, this._innerPanelTexture.Height())), Color.White);
			spriteBatch.Draw(this._innerPanelTexture.Value, new Vector2(position.X + 8f, position.Y), new Rectangle?(new Rectangle(8, 0, 8, this._innerPanelTexture.Height())), Color.White, 0f, Vector2.Zero, new Vector2((width - 16f) / 8f, 1f), SpriteEffects.None, 0f);
			spriteBatch.Draw(this._innerPanelTexture.Value, new Vector2(position.X + width - 8f, position.Y), new Rectangle?(new Rectangle(16, 0, 8, this._innerPanelTexture.Height())), Color.White);
		}

		// Token: 0x04006E83 RID: 28291
		public readonly IDebugCommand Command;

		// Token: 0x04006E85 RID: 28293
		private readonly Asset<Texture2D> _dividerTexture;

		// Token: 0x04006E86 RID: 28294
		private readonly Asset<Texture2D> _innerPanelTexture;

		// Token: 0x04006E87 RID: 28295
		private readonly UIText _hoverInfoLabel;

		// Token: 0x04006E88 RID: 28296
		private ItemTooltip _preparedTooltip;
	}
}

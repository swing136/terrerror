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
	// Token: 0x02000698 RID: 1688
	public class UIDebugCommandItem : UIPanel
	{
		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x06003B35 RID: 15157 RVA: 0x00617925 File Offset: 0x00615B25
		// (set) Token: 0x06003B36 RID: 15158 RVA: 0x0061792D File Offset: 0x00615B2D
		public int Order { get; set; }

		// Token: 0x06003B37 RID: 15159 RVA: 0x00617938 File Offset: 0x00615B38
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

		// Token: 0x06003B38 RID: 15160 RVA: 0x00617A38 File Offset: 0x00615C38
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

		// Token: 0x06003B39 RID: 15161 RVA: 0x00617BA9 File Offset: 0x00615DA9
		private bool CanCurrentlyBeUsed()
		{
			return (this.Command.Requirements & ~CommandRequirement.SinglePlayer) != (CommandRequirement)0 || Main.netMode == 0;
		}

		// Token: 0x06003B3A RID: 15162 RVA: 0x00617BC8 File Offset: 0x00615DC8
		public override int CompareTo(object obj)
		{
			return this.Order.CompareTo(((UIDebugCommandItem)obj).Order);
		}

		// Token: 0x06003B3B RID: 15163 RVA: 0x00617BF0 File Offset: 0x00615DF0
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

		// Token: 0x06003B3C RID: 15164 RVA: 0x00617CBC File Offset: 0x00615EBC
		public override void MouseOut(UIMouseEvent evt)
		{
			base.MouseOut(evt);
			this.BackgroundColor = (this.BorderColor = Color.Transparent);
		}

		// Token: 0x06003B3D RID: 15165 RVA: 0x00617CE4 File Offset: 0x00615EE4
		public override void LeftClick(UIMouseEvent evt)
		{
			IngameFancyUI.Close(false);
			Main.drawingPlayerChat = true;
			Main.chatText = "/" + this.Command.Name.ToLower() + " ";
			Main.NewText("Chat has been set to \"" + Main.chatText + "\"", byte.MaxValue, byte.MaxValue, 0);
		}

		// Token: 0x06003B3E RID: 15166 RVA: 0x00617D48 File Offset: 0x00615F48
		private void DrawPanel(SpriteBatch spriteBatch, Vector2 position, float width)
		{
			spriteBatch.Draw(this._innerPanelTexture.Value, position, new Rectangle?(new Rectangle(0, 0, 8, this._innerPanelTexture.Height())), Color.White);
			spriteBatch.Draw(this._innerPanelTexture.Value, new Vector2(position.X + 8f, position.Y), new Rectangle?(new Rectangle(8, 0, 8, this._innerPanelTexture.Height())), Color.White, 0f, Vector2.Zero, new Vector2((width - 16f) / 8f, 1f), SpriteEffects.None, 0f);
			spriteBatch.Draw(this._innerPanelTexture.Value, new Vector2(position.X + width - 8f, position.Y), new Rectangle?(new Rectangle(16, 0, 8, this._innerPanelTexture.Height())), Color.White);
		}

		// Token: 0x04006A07 RID: 27143
		public readonly IDebugCommand Command;

		// Token: 0x04006A09 RID: 27145
		private readonly Asset<Texture2D> _dividerTexture;

		// Token: 0x04006A0A RID: 27146
		private readonly Asset<Texture2D> _innerPanelTexture;

		// Token: 0x04006A0B RID: 27147
		private readonly UIText _hoverInfoLabel;

		// Token: 0x04006A0C RID: 27148
		private ItemTooltip _preparedTooltip;
	}
}

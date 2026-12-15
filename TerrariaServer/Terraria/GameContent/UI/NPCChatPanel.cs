using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Graphics;
using ReLogic.Localization.IME;
using ReLogic.OS;
using Terraria.Audio;
using Terraria.GameContent.UI.States;
using Terraria.GameInput;
using Terraria.Localization;
using Terraria.UI;
using Terraria.UI.Chat;
using Terraria.UI.Gamepad;

namespace Terraria.GameContent.UI
{
	// Token: 0x020005C0 RID: 1472
	public class NPCChatPanel
	{
		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x0600339C RID: 13212 RVA: 0x005B772B File Offset: 0x005B592B
		private Player LocalPlayer
		{
			get
			{
				return Main.LocalPlayer;
			}
		}

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x0600339D RID: 13213 RVA: 0x005D659F File Offset: 0x005D479F
		private byte mouseTextColor
		{
			get
			{
				return Main.mouseTextColor;
			}
		}

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x0600339E RID: 13214 RVA: 0x005D65A6 File Offset: 0x005D47A6
		public bool allowRichText
		{
			get
			{
				return this.LocalPlayer.talkNPC != -1;
			}
		}

		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x0600339F RID: 13215 RVA: 0x005D65B9 File Offset: 0x005D47B9
		public bool InVirtualKeyboard
		{
			get
			{
				return Main.InGameUI.CurrentState is UIVirtualKeyboard && PlayerInput.UsingGamepad;
			}
		}

		// Token: 0x060033A0 RID: 13216 RVA: 0x005D65D4 File Offset: 0x005D47D4
		public void Draw()
		{
			if (!this.CanHoldConversation())
			{
				this.Close();
				return;
			}
			this.PrepareText();
			this.PrepareInteractions();
			this.PrepareVirtualKeyboard();
			Color color = new Color(200, 200, 200, 200);
			int num = (int)((this.mouseTextColor * 2 + byte.MaxValue) / 3);
			Color color2 = new Color(num, num, num, num);
			Point point = new Point(500, 500);
			Rectangle rectangle = new Rectangle(Main.screenWidth / 2 - point.X / 2, 100, point.X, 30);
			rectangle.Height += 30 * this._textDisplayCache.AmountOfLines;
			rectangle.Height += 30 * this._neededInteractionLines + Math.Max(0, 2 * (this._neededInteractionLines - 1));
			if (true)
			{
				Main.spriteBatch.Draw(TextureAssets.ChatBack.Value, rectangle.TopLeft(), new Rectangle?(new Rectangle(0, 0, TextureAssets.ChatBack.Width(), rectangle.Height - 30)), color, 0f, default(Vector2), 1f, SpriteEffects.None, 0f);
				Main.spriteBatch.Draw(TextureAssets.ChatBack.Value, new Vector2(rectangle.TopLeft().X, (float)(rectangle.Y + rectangle.Height - 30)), new Rectangle?(new Rectangle(0, TextureAssets.ChatBack.Height() - 30, TextureAssets.ChatBack.Width(), 30)), color, 0f, default(Vector2), 1f, SpriteEffects.None, 0f);
			}
			else
			{
				Utils.DrawInvBG(Main.spriteBatch, rectangle, default(Color));
			}
			this.DrawText(color2, rectangle);
			Main.DrawNPCPortrait(color, rectangle.TopLeft());
			Main.DrawNPCChatBottomRightItem(rectangle.BottomRight());
			if (!PlayerInput.IgnoreMouseInterface && rectangle.Contains(new Point(Main.mouseX, Main.mouseY)))
			{
				this.LocalPlayer.mouseInterface = true;
			}
			this.DrawButtons(rectangle, color2);
		}

		// Token: 0x060033A1 RID: 13217 RVA: 0x005D67EC File Offset: 0x005D49EC
		private void DrawButtons(Rectangle panelArea, Color chatColor)
		{
			UILinkPointNavigator.Shortcuts.NPCCHAT_ButtonsNew = true;
			UILinkPointNavigator.Shortcuts.NPCCHAT_ButtonsCount = this._interactions.Count;
			DynamicSpriteFont value = FontAssets.MouseText.Value;
			Vector2 vector = panelArea.BottomLeft() + new Vector2(30f, (float)(-22 * this._neededInteractionLines + Math.Max(0, 2 * (this._neededInteractionLines - 1)) - 4));
			int num = -1;
			int num2 = -1;
			float num3 = 0.9f;
			Rectangle rectangle = new Rectangle((int)vector.X, (int)vector.Y, 100, 22);
			foreach (NPCInteraction npcinteraction in this._interactions)
			{
				num++;
				byte mouseTextColor = this.mouseTextColor;
				chatColor = new Color((int)mouseTextColor, (int)((double)mouseTextColor / 1.1), (int)(mouseTextColor / 2), (int)mouseTextColor);
				if (num % 4 == 0)
				{
					rectangle.X = (int)vector.X;
					rectangle.Y = num / 4 * 22 + (int)vector.Y;
				}
				string text = npcinteraction.GetText();
				int num4 = 0;
				bool flag = npcinteraction.TryAddCoins(ref chatColor, out num4);
				float num5 = 1f;
				Vector2 vector2 = ChatManager.GetStringSize(value, text, new Vector2(num3), -1f);
				if (vector2.X > 260f)
				{
					num5 *= 260f / vector2.X;
				}
				rectangle.Width = (int)(vector2.X * num5);
				bool flag2 = rectangle.Contains(new Point(Main.mouseX, Main.mouseY));
				Vector2 value2 = new Vector2(flag2 ? 1.2f : num3);
				Vector2 origin = new Vector2(0f, vector2.Y * 0.5f);
				Color baseColor = flag2 ? Color.Brown : Color.Black;
				Vector2 vector3 = new Vector2((float)rectangle.Left, (float)rectangle.Center.Y);
				if (flag2)
				{
					vector3.X -= (float)((int)((1.2f - num3) * (float)rectangle.Width * 0.5f));
					vector2 *= 1.2f / num3;
				}
				if (flag2)
				{
					num2 = num;
				}
				ChatManager.DrawColorCodedStringShadow(Main.spriteBatch, value, text, vector3, baseColor, 0f, origin, value2 * num5, -1f, 2f);
				ChatManager.DrawColorCodedString(Main.spriteBatch, value, text, vector3, chatColor, 0f, origin, value2 * num5, -1f, false);
				UILinkPointNavigator.SetPosition(2500 + num, rectangle.Center.ToVector2());
				rectangle.X += rectangle.Width + 30;
				if (npcinteraction.ShowExclamation)
				{
					Utils.DrawNotificationIcon(Main.spriteBatch, vector3 + new Vector2(vector2.X * num5, 0f) + new Vector2(8f, 0f), 0f, false, 1f);
				}
				if (flag)
				{
					ItemSlot.DrawMoney(Main.spriteBatch, "", (float)(rectangle.X - 45), (float)(rectangle.Y - 44), Utils.CoinsSplit((long)num4), true, false);
					rectangle.X += 106;
				}
				if (!PlayerInput.IgnoreMouseInterface && flag2)
				{
					this.LocalPlayer.mouseInterface = true;
					this.LocalPlayer.releaseUseItem = false;
					num2 = num;
					if (Main.mouseLeft && Main.mouseLeftRelease)
					{
						Main.mouseLeftRelease = false;
						npcinteraction.Interact();
					}
				}
			}
			if (this._lastHovered != num2 && (!PlayerInput.UsingGamepad || num2 != -1))
			{
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}
			this._lastHovered = num2;
		}

		// Token: 0x060033A2 RID: 13218 RVA: 0x005D6BAC File Offset: 0x005D4DAC
		private void PrepareInteractions()
		{
			this._interactions.Clear();
			foreach (NPCInteraction npcinteraction in NPCInteractions.All)
			{
				if (npcinteraction.Condition())
				{
					this._interactions.Add(npcinteraction);
				}
			}
			int count = this._interactions.Count;
			this._neededInteractionLines = (int)Math.Ceiling((double)((float)count / 4f));
		}

		// Token: 0x060033A3 RID: 13219 RVA: 0x005D6C38 File Offset: 0x005D4E38
		private void PrepareVirtualKeyboard()
		{
			int num = 120 + this._textDisplayCache.AmountOfLines * 30 + 30;
			num -= 235;
			UIVirtualKeyboard.ShouldHideText = !PlayerInput.SettingsForUI.ShowGamepadHints;
			if (!PlayerInput.UsingGamepad)
			{
				num = 9999;
			}
			UIVirtualKeyboard.OffsetDown = num;
		}

		// Token: 0x060033A4 RID: 13220 RVA: 0x005D6C84 File Offset: 0x005D4E84
		private void PrepareText()
		{
			string npcChatText = Main.npcChatText;
			this.OverrideChatTextWithShenanigans(ref npcChatText);
			this._textDisplayCache.PrepareCache(npcChatText);
		}

		// Token: 0x060033A5 RID: 13221 RVA: 0x005D6CAC File Offset: 0x005D4EAC
		private void OverrideChatTextWithShenanigans(ref string chatTextToShow)
		{
			object obj = this.LocalPlayer.talkNPC != -1 && Main.CanDryadPlayStardewAnimation(this.LocalPlayer, Main.npc[this.LocalPlayer.talkNPC]);
			int num = 24;
			if (this.LocalPlayer.talkNPC != -1 && Main.npc[this.LocalPlayer.talkNPC].ai[0] == (float)num && NPC.RerollDryadText == 2)
			{
				NPC.RerollDryadText = 1;
			}
			object obj2 = obj;
			if (obj2 != null && NPC.RerollDryadText == 1 && Main.npc[this.LocalPlayer.talkNPC].ai[0] != (float)num && this.LocalPlayer.talkNPC != -1 && Main.npc[this.LocalPlayer.talkNPC].active && Main.npc[this.LocalPlayer.talkNPC].type == 20)
			{
				NPC.RerollDryadText = 0;
				chatTextToShow = (Main.npcChatText = Main.npc[this.LocalPlayer.talkNPC].GetChat());
				NPC.PreventJojaColaDialog = true;
			}
			if (obj2 != null && !NPC.PreventJojaColaDialog)
			{
				chatTextToShow = Language.GetTextValue("StardewTalk.PlayerHasColaAndIsHoldingIt");
			}
		}

		// Token: 0x060033A6 RID: 13222 RVA: 0x005D6DD0 File Offset: 0x005D4FD0
		private void DrawText(Color textColor, Rectangle textArea)
		{
			Vector2 vector = textArea.TopLeft() + new Vector2(20f, 20f);
			DynamicSpriteFont value = FontAssets.MouseText.Value;
			string[] textLines = this._textDisplayCache.TextLines;
			int amountOfLines = this._textDisplayCache.AmountOfLines;
			for (int i = 0; i < amountOfLines; i++)
			{
				string text = textLines[i];
				if (text != null)
				{
					if (this.allowRichText)
					{
						ChatManager.DrawColorCodedStringWithShadow(Main.spriteBatch, value, text, vector + new Vector2(0f, (float)(i * 30)), textColor, 0f, Vector2.Zero, Vector2.One, -1f, 2f);
					}
					else
					{
						Utils.DrawBorderStringFourWay(Main.spriteBatch, value, text, vector.X, vector.Y + (float)(i * 30), textColor, Color.Black, Vector2.Zero, 1f);
					}
				}
			}
			if (!Main.editSign || textLines[amountOfLines - 1] == null)
			{
				return;
			}
			Vector2 vector2 = vector + new Vector2(0f, (float)((amountOfLines - 1) * 30));
			vector2.X += value.MeasureString(textLines[amountOfLines - 1]).X;
			string compositionString = Platform.Get<IImeService>().CompositionString;
			if (compositionString != null && compositionString.Length > 0)
			{
				float x = value.MeasureString(compositionString).X;
				if (x + vector2.X - vector.X > 460f)
				{
					vector2 = vector + new Vector2(0f, (float)(amountOfLines * 30));
				}
				ChatManager.DrawColorCodedStringWithShadow(Main.spriteBatch, value, compositionString, vector2, Main.imeCompositionStringColor, 0f, Vector2.Zero, Vector2.One, -1f, 2f);
				Main.instance.SetIMEPanelAnchor(vector2 + new Vector2(0f, 54f), 0f);
				vector2.X += x;
			}
			int num = this.textBlinkerCount + 1;
			this.textBlinkerCount = num;
			if (num >= 20)
			{
				this.textBlinkerState = ((this.textBlinkerState == 0) ? 1 : 0);
				this.textBlinkerCount = 0;
			}
			if (this.textBlinkerState == 1)
			{
				ChatManager.DrawColorCodedStringWithShadow(Main.spriteBatch, value, "|", vector2, textColor, 0f, Vector2.Zero, Vector2.One, -1f, 2f);
			}
		}

		// Token: 0x060033A7 RID: 13223 RVA: 0x005D701E File Offset: 0x005D521E
		public void Close()
		{
			this._lastHovered = -1;
			this.ClearNPCChatText();
		}

		// Token: 0x060033A8 RID: 13224 RVA: 0x005D702D File Offset: 0x005D522D
		private void ClearNPCChatText()
		{
			Main.npcChatText = "";
		}

		// Token: 0x060033A9 RID: 13225 RVA: 0x005D7039 File Offset: 0x005D5239
		public bool CanHoldConversation()
		{
			return this.LocalPlayer.talkNPC >= 0 || this.LocalPlayer.sign != -1;
		}

		// Token: 0x04006377 RID: 25463
		private int textBlinkerCount;

		// Token: 0x04006378 RID: 25464
		private int textBlinkerState;

		// Token: 0x04006379 RID: 25465
		private List<NPCInteraction> _interactions = new List<NPCInteraction>();

		// Token: 0x0400637A RID: 25466
		private TextDisplayCache _textDisplayCache = new TextDisplayCache();

		// Token: 0x0400637B RID: 25467
		private int _neededInteractionLines;

		// Token: 0x0400637C RID: 25468
		public const int AllowedInteractionsPerLine = 4;

		// Token: 0x0400637D RID: 25469
		private int _lastHovered = -1;
	}
}

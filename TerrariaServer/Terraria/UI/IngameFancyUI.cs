using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Achievements;
using Terraria.Audio;
using Terraria.GameContent.UI.States;
using Terraria.GameInput;
using Terraria.Localization;
using Terraria.UI.Gamepad;

namespace Terraria.UI
{
	// Token: 0x020001D2 RID: 466
	public class IngameFancyUI
	{
		// Token: 0x06001BCA RID: 7114 RVA: 0x00508D6E File Offset: 0x00506F6E
		public static void CoverNextFrame()
		{
			IngameFancyUI.CoverForOneUIFrame = true;
		}

		// Token: 0x06001BCB RID: 7115 RVA: 0x00508D76 File Offset: 0x00506F76
		public static bool CanCover()
		{
			if (IngameFancyUI.CoverForOneUIFrame)
			{
				IngameFancyUI.CoverForOneUIFrame = false;
				return true;
			}
			return Main.inFancyUI;
		}

		// Token: 0x06001BCC RID: 7116 RVA: 0x00508D91 File Offset: 0x00506F91
		public static void OpenAchievements()
		{
			if (Main.gameMenu)
			{
				Main.MenuUI.SetState(Main.AchievementsMenu);
				return;
			}
			IngameFancyUI.OpenUIState(Main.AchievementsMenu);
		}

		// Token: 0x06001BCD RID: 7117 RVA: 0x00508DB4 File Offset: 0x00506FB4
		public static void OpenAchievementsAndGoto(Achievement achievement)
		{
			IngameFancyUI.OpenAchievements();
			Main.AchievementsMenu.GotoAchievement(achievement);
		}

		// Token: 0x06001BCE RID: 7118 RVA: 0x00508DC6 File Offset: 0x00506FC6
		private static void ClearChat()
		{
			Main.ClosePlayerChat();
			Main.chatText = "";
		}

		// Token: 0x06001BCF RID: 7119 RVA: 0x00508DD7 File Offset: 0x00506FD7
		public static void OpenKeybinds()
		{
			IngameFancyUI.OpenUIState(Main.ManageControlsMenu);
		}

		// Token: 0x06001BD0 RID: 7120 RVA: 0x00508DE3 File Offset: 0x00506FE3
		public static void OpenUIState(UIState uiState)
		{
			IngameFancyUI.OpenUIState(uiState, true);
		}

		// Token: 0x06001BD1 RID: 7121 RVA: 0x00508DEC File Offset: 0x00506FEC
		public static void OpenUIState(UIState uiState, bool closeIngameWindows = true)
		{
			IngameFancyUI.CoverNextFrame();
			IngameFancyUI.ClearChat();
			if (!Main.inFancyUI && closeIngameWindows)
			{
				IngameUIWindows.CloseAll(true);
			}
			Main.inFancyUI = true;
			Main.InGameUI.SetState(uiState);
		}

		// Token: 0x06001BD2 RID: 7122 RVA: 0x00508E1B File Offset: 0x0050701B
		public static bool CanShowVirtualKeyboard(int context)
		{
			return UIVirtualKeyboard.CanDisplay(context);
		}

		// Token: 0x06001BD3 RID: 7123 RVA: 0x00508E24 File Offset: 0x00507024
		public static void OpenVirtualKeyboard(int keyboardContext)
		{
			IngameFancyUI.CoverNextFrame();
			IngameFancyUI.ClearChat();
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			string labelText = "";
			if (keyboardContext != 1)
			{
				if (keyboardContext == 2)
				{
					labelText = Language.GetTextValue("UI.EnterNewName");
					Player player = Main.player[Main.myPlayer];
					Main.npcChatText = Main.chest[player.chest].name;
					Tile tile = Main.tile[player.chestX, player.chestY];
					if (tile.type == 21)
					{
						Main.defaultChestName = Lang.chestType[(int)(tile.frameX / 36)].Value;
					}
					else if (tile.type == 467 && tile.frameX / 36 == 4)
					{
						Main.defaultChestName = Lang.GetItemNameValue(3988);
					}
					else if (tile.type == 467)
					{
						Main.defaultChestName = Lang.chestType2[(int)(tile.frameX / 36)].Value;
					}
					else if (tile.type == 88)
					{
						Main.defaultChestName = Lang.dresserType[(int)(tile.frameX / 54)].Value;
					}
					if (Main.npcChatText == "")
					{
						Main.npcChatText = Main.defaultChestName;
					}
					Main.editChest = true;
				}
			}
			else
			{
				Main.editSign = true;
				labelText = Language.GetTextValue("UI.EnterMessage");
			}
			Main.clrInput();
			if (!IngameFancyUI.CanShowVirtualKeyboard(keyboardContext))
			{
				return;
			}
			Main.inFancyUI = true;
			if (keyboardContext != 1)
			{
				if (keyboardContext == 2)
				{
					Main.InGameUI.SetState(new UIVirtualKeyboard(labelText, Main.npcChatText, delegate(string s)
					{
						ChestUI.RenameChestSubmit(Main.player[Main.myPlayer]);
						IngameFancyUI.Close(true);
					}, delegate()
					{
						ChestUI.RenameChestCancel();
						IngameFancyUI.Close(true);
					}, keyboardContext, false, 20));
				}
			}
			else
			{
				Main.InGameUI.SetState(new UIVirtualKeyboard(labelText, Main.npcChatText, delegate(string s)
				{
					Main.SubmitSignText();
					IngameFancyUI.Close(true);
				}, delegate()
				{
					Main.InputTextSignCancel();
					IngameFancyUI.Close(true);
				}, keyboardContext, false, 1200));
			}
			UILinkPointNavigator.GoToDefaultPage(1);
		}

		// Token: 0x06001BD4 RID: 7124 RVA: 0x00509054 File Offset: 0x00507254
		public static void Close(bool quiet = false)
		{
			Main.inFancyUI = false;
			if (!quiet)
			{
				SoundEngine.PlaySound(11, -1, -1, 1, 1f, 0f);
			}
			bool flag = false;
			if (!Main.gameMenu)
			{
				if (Main.InGameUI.CurrentState is UIVirtualKeyboard)
				{
					flag = (UIVirtualKeyboard.KeyboardContext == 2);
				}
				else if (!(Main.InGameUI.CurrentState is UIEmotesMenu))
				{
					flag = true;
				}
			}
			if (flag)
			{
				Main.playerInventory = true;
			}
			Main.LocalPlayer.releaseInventory = false;
			Main.InGameUI.SetState(null);
			UILinkPointNavigator.Shortcuts.FANCYUI_SPECIAL_INSTRUCTIONS = 0;
		}

		// Token: 0x06001BD5 RID: 7125 RVA: 0x005090DC File Offset: 0x005072DC
		public static bool Draw(SpriteBatch spriteBatch, GameTime gameTime)
		{
			bool result = false;
			if (Main.InGameUI.CurrentState is UIVirtualKeyboard && UIVirtualKeyboard.KeyboardContext > 0)
			{
				if (!Main.inFancyUI)
				{
					Main.InGameUI.SetState(null);
				}
				if (Main.screenWidth >= 1705 || !PlayerInput.UsingGamepad)
				{
					result = true;
				}
			}
			if (!Main.gameMenu)
			{
				Main.mouseText = false;
				if (Main.InGameUI != null && Main.InGameUI.IsElementUnderMouse())
				{
					Main.player[Main.myPlayer].mouseInterface = true;
				}
				Main.instance.GUIBarsDraw();
				if (Main.InGameUI.CurrentState is UIInviteMenu)
				{
					Main.instance.DrawInterface_16_MapOrMinimap();
				}
				if (Main.InGameUI.CurrentState is UIVirtualKeyboard && UIVirtualKeyboard.KeyboardContext > 0)
				{
					Main.instance.GUIChatDraw();
				}
				if (!Main.inFancyUI)
				{
					Main.InGameUI.SetState(null);
				}
				Main.instance.DrawMouseOver();
				Main.spriteBatch.End();
				Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.SamplerStateForCursor, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.UIScaleMatrix);
				Main.DrawCursor(Main.DrawThickCursor(false), false);
			}
			return result;
		}

		// Token: 0x06001BD6 RID: 7126 RVA: 0x005091FF File Offset: 0x005073FF
		public static void MouseOver()
		{
			if (!Main.inFancyUI)
			{
				return;
			}
			if (Main.InGameUI.IsElementUnderMouse())
			{
				Main.mouseText = true;
			}
		}

		// Token: 0x04001727 RID: 5927
		private static bool CoverForOneUIFrame;
	}
}

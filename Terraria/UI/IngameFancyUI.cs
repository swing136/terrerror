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
	// Token: 0x02000280 RID: 640
	public class IngameFancyUI
	{
		// Token: 0x06002136 RID: 8502 RVA: 0x0053A342 File Offset: 0x00538542
		public static void CoverNextFrame()
		{
			IngameFancyUI.CoverForOneUIFrame = true;
		}

		// Token: 0x06002137 RID: 8503 RVA: 0x0053A34A File Offset: 0x0053854A
		public static bool CanCover()
		{
			if (IngameFancyUI.CoverForOneUIFrame)
			{
				IngameFancyUI.CoverForOneUIFrame = false;
				return true;
			}
			return Main.inFancyUI;
		}

		// Token: 0x06002138 RID: 8504 RVA: 0x0053A365 File Offset: 0x00538565
		public static void OpenAchievements()
		{
			if (Main.gameMenu)
			{
				Main.MenuUI.SetState(Main.AchievementsMenu);
				return;
			}
			IngameFancyUI.OpenUIState(Main.AchievementsMenu);
		}

		// Token: 0x06002139 RID: 8505 RVA: 0x0053A388 File Offset: 0x00538588
		public static void OpenAchievementsAndGoto(Achievement achievement)
		{
			IngameFancyUI.OpenAchievements();
			Main.AchievementsMenu.GotoAchievement(achievement);
		}

		// Token: 0x0600213A RID: 8506 RVA: 0x0053A39A File Offset: 0x0053859A
		private static void ClearChat()
		{
			Main.ClosePlayerChat();
			Main.chatText = "";
		}

		// Token: 0x0600213B RID: 8507 RVA: 0x0053A3AB File Offset: 0x005385AB
		public static void OpenKeybinds()
		{
			IngameFancyUI.OpenUIState(Main.ManageControlsMenu);
		}

		// Token: 0x0600213C RID: 8508 RVA: 0x0053A3B7 File Offset: 0x005385B7
		public static void OpenUIState(UIState uiState)
		{
			IngameFancyUI.OpenUIState(uiState, true);
		}

		// Token: 0x0600213D RID: 8509 RVA: 0x0053A3C0 File Offset: 0x005385C0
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

		// Token: 0x0600213E RID: 8510 RVA: 0x0053A3EF File Offset: 0x005385EF
		public static bool CanShowVirtualKeyboard(int context)
		{
			return UIVirtualKeyboard.CanDisplay(context);
		}

		// Token: 0x0600213F RID: 8511 RVA: 0x0053A3F8 File Offset: 0x005385F8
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

		// Token: 0x06002140 RID: 8512 RVA: 0x0053A628 File Offset: 0x00538828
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

		// Token: 0x06002141 RID: 8513 RVA: 0x0053A6B0 File Offset: 0x005388B0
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

		// Token: 0x06002142 RID: 8514 RVA: 0x0053A7D3 File Offset: 0x005389D3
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

		// Token: 0x04001A93 RID: 6803
		private static bool CoverForOneUIFrame;
	}
}

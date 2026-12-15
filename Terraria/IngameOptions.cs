using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.UI.BigProgressBar;
using Terraria.GameContent.UI.States;
using Terraria.GameInput;
using Terraria.Localization;
using Terraria.UI;
using Terraria.UI.Gamepad;

namespace Terraria
{
	// Token: 0x0200003E RID: 62
	public static class IngameOptions
	{
		// Token: 0x06000217 RID: 535 RVA: 0x0001817C File Offset: 0x0001637C
		public static void Open()
		{
			Main.ClosePlayerChat();
			Main.chatText = "";
			Main.playerInventory = false;
			Main.editChest = false;
			Main.npcChatText = "";
			SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
			Main.ingameOptionsWindow = true;
			IngameOptions.category = 0;
			for (int i = 0; i < IngameOptions.leftScale.Length; i++)
			{
				IngameOptions.leftScale[i] = 0f;
			}
			for (int j = 0; j < IngameOptions.rightScale.Length; j++)
			{
				IngameOptions.rightScale[j] = 0f;
			}
			IngameOptions.leftHover = -1;
			IngameOptions.rightHover = -1;
			IngameOptions.oldLeftHover = -1;
			IngameOptions.oldRightHover = -1;
			IngameOptions.rightLock = -1;
			IngameOptions.inBar = false;
			IngameOptions.notBar = false;
			IngameOptions.noSound = false;
		}

		// Token: 0x06000218 RID: 536 RVA: 0x0001823B File Offset: 0x0001643B
		public static void Close()
		{
			IngameOptions.Close(false);
		}

		// Token: 0x06000219 RID: 537 RVA: 0x00018243 File Offset: 0x00016443
		public static void Close(bool quiet = false)
		{
			if (Main.setKey != -1)
			{
				return;
			}
			Main.ingameOptionsWindow = false;
			if (!quiet)
			{
				SoundEngine.PlaySound(11, -1, -1, 1, 1f, 0f);
			}
			Main.playerInventory = true;
			Main.SaveSettings();
		}

		// Token: 0x0600021A RID: 538 RVA: 0x00018278 File Offset: 0x00016478
		public static void Draw(Main mainInstance, SpriteBatch sb)
		{
			IngameOptions._canConsumeHover = true;
			for (int i = 0; i < IngameOptions.skipRightSlot.Length; i++)
			{
				IngameOptions.skipRightSlot[i] = false;
			}
			bool flag = GameCulture.FromCultureName(GameCulture.CultureName.Russian).IsActive || GameCulture.FromCultureName(GameCulture.CultureName.Portuguese).IsActive || GameCulture.FromCultureName(GameCulture.CultureName.Polish).IsActive || GameCulture.FromCultureName(GameCulture.CultureName.French).IsActive;
			bool isActive = GameCulture.FromCultureName(GameCulture.CultureName.Polish).IsActive;
			bool isActive2 = GameCulture.FromCultureName(GameCulture.CultureName.German).IsActive;
			bool flag2 = GameCulture.FromCultureName(GameCulture.CultureName.Italian).IsActive || GameCulture.FromCultureName(GameCulture.CultureName.Spanish).IsActive;
			bool flag3 = false;
			int num = 70;
			float scale = 0.75f;
			float num2 = 60f;
			float maxWidth = 300f;
			if (flag)
			{
				flag3 = true;
			}
			if (isActive)
			{
				maxWidth = 200f;
			}
			new Vector2((float)Main.mouseX, (float)Main.mouseY);
			bool flag4 = Main.mouseLeft && Main.mouseLeftRelease;
			Vector2 value = new Vector2((float)Main.screenWidth, (float)Main.screenHeight);
			Vector2 vector = new Vector2(670f, 480f);
			Vector2 vector2 = value / 2f - vector / 2f;
			int num3 = 20;
			IngameOptions._GUIHover = new Rectangle((int)(vector2.X - (float)num3), (int)(vector2.Y - (float)num3), (int)(vector.X + (float)(num3 * 2)), (int)(vector.Y + (float)(num3 * 2)));
			Utils.DrawInvBG(sb, vector2.X - (float)num3, vector2.Y - (float)num3, vector.X + (float)(num3 * 2), vector.Y + (float)(num3 * 2), new Color(33, 15, 91, 255) * 0.685f);
			if (new Rectangle((int)vector2.X - num3, (int)vector2.Y - num3, (int)vector.X + num3 * 2, (int)vector.Y + num3 * 2).Contains(new Point(Main.mouseX, Main.mouseY)))
			{
				Main.player[Main.myPlayer].mouseInterface = true;
			}
			Utils.DrawBorderString(sb, Language.GetTextValue("GameUI.SettingsMenu"), vector2 + vector * new Vector2(0.5f, 0f), Color.White, 1f, 0.5f, 0f, -1);
			if (flag)
			{
				Utils.DrawInvBG(sb, vector2.X + (float)(num3 / 2), vector2.Y + (float)(num3 * 5 / 2), vector.X / 3f - (float)num3, vector.Y - (float)(num3 * 3), default(Color));
				Utils.DrawInvBG(sb, vector2.X + vector.X / 3f + (float)num3, vector2.Y + (float)(num3 * 5 / 2), vector.X * 2f / 3f - (float)(num3 * 3 / 2), vector.Y - (float)(num3 * 3), default(Color));
			}
			else
			{
				Utils.DrawInvBG(sb, vector2.X + (float)(num3 / 2), vector2.Y + (float)(num3 * 5 / 2), vector.X / 2f - (float)num3, vector.Y - (float)(num3 * 3), default(Color));
				Utils.DrawInvBG(sb, vector2.X + vector.X / 2f + (float)num3, vector2.Y + (float)(num3 * 5 / 2), vector.X / 2f - (float)(num3 * 3 / 2), vector.Y - (float)(num3 * 3), default(Color));
			}
			float num4 = 0.7f;
			float num5 = 0.8f;
			float num6 = 0.01f;
			if (flag)
			{
				num4 = 0.4f;
				num5 = 0.44f;
			}
			if (isActive2)
			{
				num4 = 0.55f;
				num5 = 0.6f;
			}
			if (IngameOptions.oldLeftHover != IngameOptions.leftHover && IngameOptions.leftHover != -1)
			{
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}
			if (IngameOptions.oldRightHover != IngameOptions.rightHover && IngameOptions.rightHover != -1)
			{
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}
			if (flag4 && IngameOptions.rightHover != -1 && !IngameOptions.noSound)
			{
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}
			IngameOptions.oldLeftHover = IngameOptions.leftHover;
			IngameOptions.oldRightHover = IngameOptions.rightHover;
			IngameOptions.noSound = false;
			bool flag5 = Main.netMode != 0;
			int num7 = flag5 ? 1 : 0;
			int num8 = 5 + num7 + 2;
			Vector2 vector3 = new Vector2(vector2.X + vector.X / 4f, vector2.Y + (float)(num3 * 5 / 2));
			Vector2 vector4 = new Vector2(0f, vector.Y - (float)(num3 * 5)) / (float)(num8 + 1);
			if (flag)
			{
				vector3.X -= 55f;
			}
			UILinkPointNavigator.Shortcuts.INGAMEOPTIONS_BUTTONS_LEFT = num8 + 1;
			for (int j = 0; j <= num8; j++)
			{
				bool flag6 = false;
				int num9;
				if (IngameOptions._leftSideCategoryMapping.TryGetValue(j, out num9))
				{
					flag6 = (IngameOptions.category == num9);
				}
				if (IngameOptions.leftHover == j || flag6)
				{
					IngameOptions.leftScale[j] += num6;
				}
				else
				{
					IngameOptions.leftScale[j] -= num6;
				}
				if (IngameOptions.leftScale[j] < num4)
				{
					IngameOptions.leftScale[j] = num4;
				}
				if (IngameOptions.leftScale[j] > num5)
				{
					IngameOptions.leftScale[j] = num5;
				}
			}
			IngameOptions.leftHover = -1;
			int num10 = IngameOptions.category;
			int num11 = 0;
			if (IngameOptions.DrawLeftSide(sb, Lang.menu[114].Value, num11, vector3, vector4, IngameOptions.leftScale, 0.7f, 0.8f, 0.01f))
			{
				IngameOptions.leftHover = num11;
				if (flag4)
				{
					IngameOptions.category = 0;
					SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
				}
			}
			num11++;
			if (IngameOptions.DrawLeftSide(sb, Lang.menu[210].Value, num11, vector3, vector4, IngameOptions.leftScale, 0.7f, 0.8f, 0.01f))
			{
				IngameOptions.leftHover = num11;
				if (flag4)
				{
					IngameOptions.category = 1;
					SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
				}
			}
			num11++;
			if (IngameOptions.DrawLeftSide(sb, Lang.menu[63].Value, num11, vector3, vector4, IngameOptions.leftScale, 0.7f, 0.8f, 0.01f))
			{
				IngameOptions.leftHover = num11;
				if (flag4)
				{
					IngameOptions.category = 2;
					SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
				}
			}
			num11++;
			if (IngameOptions.DrawLeftSide(sb, Lang.menu[218].Value, num11, vector3, vector4, IngameOptions.leftScale, 0.7f, 0.8f, 0.01f))
			{
				IngameOptions.leftHover = num11;
				if (flag4)
				{
					IngameOptions.category = 3;
					SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
				}
			}
			num11++;
			if (IngameOptions.DrawLeftSide(sb, Lang.menu[66].Value, num11, vector3, vector4, IngameOptions.leftScale, 0.7f, 0.8f, 0.01f))
			{
				IngameOptions.leftHover = num11;
				if (flag4)
				{
					IngameOptions.Close();
					IngameFancyUI.OpenKeybinds();
				}
			}
			num11++;
			if (flag5 && IngameOptions.DrawLeftSide(sb, Lang.menu[147].Value, num11, vector3, vector4, IngameOptions.leftScale, 0.7f, 0.8f, 0.01f))
			{
				IngameOptions.leftHover = num11;
				if (flag4)
				{
					IngameOptions.Close();
					IngameFancyUI.OpenUIState(new UIInviteMenu());
				}
			}
			if (flag5)
			{
				num11++;
			}
			if (IngameOptions.DrawLeftSide(sb, Lang.menu[131].Value, num11, vector3, vector4, IngameOptions.leftScale, 0.7f, 0.8f, 0.01f))
			{
				IngameOptions.leftHover = num11;
				if (flag4)
				{
					IngameOptions.Close();
					IngameFancyUI.OpenAchievements();
				}
			}
			num11++;
			if (IngameOptions.DrawLeftSide(sb, Lang.menu[118].Value, num11, vector3, vector4, IngameOptions.leftScale, 0.7f, 0.8f, 0.01f))
			{
				IngameOptions.leftHover = num11;
				if (flag4)
				{
					IngameOptions.Close();
				}
			}
			num11++;
			if (IngameOptions.DrawLeftSide(sb, Lang.inter[35].Value, num11, vector3, vector4, IngameOptions.leftScale, 0.7f, 0.8f, 0.01f))
			{
				IngameOptions.leftHover = num11;
				if (flag4)
				{
					IngameOptions.Close();
					Main.menuMode = 10;
					Main.gameMenu = true;
					WorldGen.SaveAndQuit(null);
				}
			}
			num11++;
			if (num10 != IngameOptions.category)
			{
				for (int k = 0; k < IngameOptions.rightScale.Length; k++)
				{
					IngameOptions.rightScale[k] = 0f;
				}
			}
			int num12 = 0;
			int num13 = 0;
			switch (IngameOptions.category)
			{
			case 0:
				num13 = 17;
				num4 = 1f;
				num5 = 1.001f;
				num6 = 0.001f;
				break;
			case 1:
				num13 = 14;
				num4 = 1f;
				num5 = 1.001f;
				num6 = 0.001f;
				break;
			case 2:
				num13 = 14;
				num4 = 1f;
				num5 = 1.001f;
				num6 = 0.001f;
				break;
			case 3:
				num13 = 15;
				num4 = 1f;
				num5 = 1.001f;
				num6 = 0.001f;
				break;
			}
			if (flag)
			{
				num4 -= 0.1f;
				num5 -= 0.1f;
			}
			if (isActive2 && IngameOptions.category == 3)
			{
				num4 -= 0.15f;
				num5 -= 0.15f;
			}
			if (flag2 && (IngameOptions.category == 0 || IngameOptions.category == 3))
			{
				num4 -= 0.2f;
				num5 -= 0.2f;
			}
			UILinkPointNavigator.Shortcuts.INGAMEOPTIONS_BUTTONS_RIGHT = num13;
			Vector2 vector5 = new Vector2(vector2.X + vector.X * 3f / 4f, vector2.Y + (float)(num3 * 5 / 2));
			Vector2 vector6 = new Vector2(0f, vector.Y - (float)(num3 * 3)) / (float)(num13 + 1);
			if (IngameOptions.category == 2)
			{
				vector6.Y -= 2f;
			}
			new Vector2(8f, 0f);
			if (flag)
			{
				vector5.X = vector2.X + vector.X * 2f / 3f;
			}
			for (int l = 0; l < IngameOptions.rightScale.Length; l++)
			{
				if (IngameOptions.rightLock == l || (IngameOptions.rightHover == l && IngameOptions.rightLock == -1))
				{
					IngameOptions.rightScale[l] += num6;
				}
				else
				{
					IngameOptions.rightScale[l] -= num6;
				}
				if (IngameOptions.rightScale[l] < num4)
				{
					IngameOptions.rightScale[l] = num4;
				}
				if (IngameOptions.rightScale[l] > num5)
				{
					IngameOptions.rightScale[l] = num5;
				}
			}
			IngameOptions.inBar = false;
			IngameOptions.rightHover = -1;
			if (!Main.mouseLeft)
			{
				IngameOptions.rightLock = -1;
			}
			if (IngameOptions.rightLock == -1)
			{
				IngameOptions.notBar = false;
			}
			if (IngameOptions.category == 0)
			{
				int num14 = 0;
				IngameOptions.DrawRightSide(sb, Lang.menu[65].Value, num14, vector5, vector6, IngameOptions.rightScale[num14], 1f, default(Color));
				IngameOptions.skipRightSlot[num14] = true;
				num14++;
				vector5.X -= (float)num;
				if (IngameOptions.DrawRightSide(sb, string.Concat(new object[]
				{
					Lang.menu[99].Value,
					" ",
					Math.Round((double)(Main.musicVolume * 100f)),
					"%"
				}), num14, vector5, vector6, IngameOptions.rightScale[num14], (IngameOptions.rightScale[num14] - num4) / (num5 - num4), default(Color)))
				{
					if (IngameOptions.rightLock == -1)
					{
						IngameOptions.notBar = true;
					}
					IngameOptions.noSound = true;
					IngameOptions.rightHover = num14;
				}
				IngameOptions.valuePosition.X = vector2.X + vector.X - (float)(num3 / 2) - 20f;
				IngameOptions.valuePosition.Y = IngameOptions.valuePosition.Y - 3f;
				float musicVolume = IngameOptions.DrawValueBar(sb, scale, Main.musicVolume, 0, null);
				if ((IngameOptions.inBar || IngameOptions.rightLock == num14) && !IngameOptions.notBar)
				{
					IngameOptions.rightHover = num14;
					if (Main.mouseLeft && IngameOptions.rightLock == num14)
					{
						Main.musicVolume = musicVolume;
					}
				}
				if ((float)Main.mouseX > vector2.X + vector.X * 2f / 3f + (float)num3 && (float)Main.mouseX < IngameOptions.valuePosition.X + 3.75f && (float)Main.mouseY > IngameOptions.valuePosition.Y - 10f && (float)Main.mouseY <= IngameOptions.valuePosition.Y + 10f)
				{
					if (IngameOptions.rightLock == -1)
					{
						IngameOptions.notBar = true;
					}
					IngameOptions.rightHover = num14;
				}
				if (IngameOptions.rightHover == num14)
				{
					UILinkPointNavigator.Shortcuts.OPTIONS_BUTTON_SPECIALFEATURE = 2;
				}
				num14++;
				if (IngameOptions.DrawRightSide(sb, string.Concat(new object[]
				{
					Lang.menu[98].Value,
					" ",
					Math.Round((double)(Main.soundVolume * 100f)),
					"%"
				}), num14, vector5, vector6, IngameOptions.rightScale[num14], (IngameOptions.rightScale[num14] - num4) / (num5 - num4), default(Color)))
				{
					if (IngameOptions.rightLock == -1)
					{
						IngameOptions.notBar = true;
					}
					IngameOptions.rightHover = num14;
				}
				IngameOptions.valuePosition.X = vector2.X + vector.X - (float)(num3 / 2) - 20f;
				IngameOptions.valuePosition.Y = IngameOptions.valuePosition.Y - 3f;
				float soundVolume = IngameOptions.DrawValueBar(sb, scale, Main.soundVolume, 0, null);
				if ((IngameOptions.inBar || IngameOptions.rightLock == num14) && !IngameOptions.notBar)
				{
					IngameOptions.rightHover = num14;
					if (Main.mouseLeft && IngameOptions.rightLock == num14)
					{
						Main.soundVolume = soundVolume;
						IngameOptions.noSound = true;
					}
				}
				if ((float)Main.mouseX > vector2.X + vector.X * 2f / 3f + (float)num3 && (float)Main.mouseX < IngameOptions.valuePosition.X + 3.75f && (float)Main.mouseY > IngameOptions.valuePosition.Y - 10f && (float)Main.mouseY <= IngameOptions.valuePosition.Y + 10f)
				{
					if (IngameOptions.rightLock == -1)
					{
						IngameOptions.notBar = true;
					}
					IngameOptions.rightHover = num14;
				}
				if (IngameOptions.rightHover == num14)
				{
					UILinkPointNavigator.Shortcuts.OPTIONS_BUTTON_SPECIALFEATURE = 3;
				}
				num14++;
				if (IngameOptions.DrawRightSide(sb, string.Concat(new object[]
				{
					Lang.menu[119].Value,
					" ",
					Math.Round((double)(Main.ambientVolume * 100f)),
					"%"
				}), num14, vector5, vector6, IngameOptions.rightScale[num14], (IngameOptions.rightScale[num14] - num4) / (num5 - num4), default(Color)))
				{
					if (IngameOptions.rightLock == -1)
					{
						IngameOptions.notBar = true;
					}
					IngameOptions.rightHover = num14;
				}
				IngameOptions.valuePosition.X = vector2.X + vector.X - (float)(num3 / 2) - 20f;
				IngameOptions.valuePosition.Y = IngameOptions.valuePosition.Y - 3f;
				float ambientVolume = IngameOptions.DrawValueBar(sb, scale, Main.ambientVolume, 0, null);
				if ((IngameOptions.inBar || IngameOptions.rightLock == num14) && !IngameOptions.notBar)
				{
					IngameOptions.rightHover = num14;
					if (Main.mouseLeft && IngameOptions.rightLock == num14)
					{
						Main.ambientVolume = ambientVolume;
						IngameOptions.noSound = true;
					}
				}
				if ((float)Main.mouseX > vector2.X + vector.X * 2f / 3f + (float)num3 && (float)Main.mouseX < IngameOptions.valuePosition.X + 3.75f && (float)Main.mouseY > IngameOptions.valuePosition.Y - 10f && (float)Main.mouseY <= IngameOptions.valuePosition.Y + 10f)
				{
					if (IngameOptions.rightLock == -1)
					{
						IngameOptions.notBar = true;
					}
					IngameOptions.rightHover = num14;
				}
				if (IngameOptions.rightHover == num14)
				{
					UILinkPointNavigator.Shortcuts.OPTIONS_BUTTON_SPECIALFEATURE = 4;
				}
				num14++;
				vector5.X += (float)num;
				IngameOptions.DrawRightSide(sb, "", num14, vector5, vector6, IngameOptions.rightScale[num14], 1f, default(Color));
				IngameOptions.skipRightSlot[num14] = true;
				num14++;
				IngameOptions.DrawRightSide(sb, Language.GetTextValue("GameUI.ZoomCategory"), num14, vector5, vector6, IngameOptions.rightScale[num14], 1f, default(Color));
				IngameOptions.skipRightSlot[num14] = true;
				num14++;
				vector5.X -= (float)num;
				string text = Language.GetTextValue("GameUI.GameZoom", Math.Round((double)(Main.GameZoomTarget * 100f)), Math.Round((double)(Main.GameViewMatrix.Zoom.X * 100f)));
				if (flag3)
				{
					text = FontAssets.ItemStack.Value.CreateWrappedText(text, maxWidth, Language.ActiveCulture.CultureInfo);
				}
				if (IngameOptions.DrawRightSide(sb, text, num14, vector5, vector6, IngameOptions.rightScale[num14] * 0.85f, (IngameOptions.rightScale[num14] - num4) / (num5 - num4), default(Color)))
				{
					if (IngameOptions.rightLock == -1)
					{
						IngameOptions.notBar = true;
					}
					IngameOptions.rightHover = num14;
				}
				IngameOptions.valuePosition.X = vector2.X + vector.X - (float)(num3 / 2) - 20f;
				IngameOptions.valuePosition.Y = IngameOptions.valuePosition.Y - 3f;
				float num15 = IngameOptions.DrawValueBar(sb, scale, Main.GameZoomTarget - 1f, 0, null);
				if ((IngameOptions.inBar || IngameOptions.rightLock == num14) && !IngameOptions.notBar)
				{
					IngameOptions.rightHover = num14;
					if (Main.mouseLeft && IngameOptions.rightLock == num14)
					{
						Main.GameZoomTarget = num15 + 1f;
					}
				}
				if ((float)Main.mouseX > vector2.X + vector.X * 2f / 3f + (float)num3 && (float)Main.mouseX < IngameOptions.valuePosition.X + 3.75f && (float)Main.mouseY > IngameOptions.valuePosition.Y - 10f && (float)Main.mouseY <= IngameOptions.valuePosition.Y + 10f)
				{
					if (IngameOptions.rightLock == -1)
					{
						IngameOptions.notBar = true;
					}
					IngameOptions.rightHover = num14;
				}
				if (IngameOptions.rightHover == num14)
				{
					UILinkPointNavigator.Shortcuts.OPTIONS_BUTTON_SPECIALFEATURE = 10;
				}
				num14++;
				bool flag7 = false;
				if (Main.temporaryGUIScaleSlider == -1f)
				{
					Main.temporaryGUIScaleSlider = Main.UIScaleWanted;
				}
				string text2 = Language.GetTextValue("GameUI.UIScale", Math.Round((double)(Main.temporaryGUIScaleSlider * 100f)), Math.Round((double)(Main.UIScale * 100f)));
				if (flag3)
				{
					text2 = FontAssets.ItemStack.Value.CreateWrappedText(text2, maxWidth, Language.ActiveCulture.CultureInfo);
				}
				if (IngameOptions.DrawRightSide(sb, text2, num14, vector5, vector6, IngameOptions.rightScale[num14] * 0.75f, (IngameOptions.rightScale[num14] - num4) / (num5 - num4), default(Color)))
				{
					if (IngameOptions.rightLock == -1)
					{
						IngameOptions.notBar = true;
					}
					IngameOptions.rightHover = num14;
				}
				IngameOptions.valuePosition.X = vector2.X + vector.X - (float)(num3 / 2) - 20f;
				IngameOptions.valuePosition.Y = IngameOptions.valuePosition.Y - 3f;
				float num16 = IngameOptions.DrawValueBar(sb, scale, MathHelper.Clamp((Main.temporaryGUIScaleSlider - 0.5f) / 1.5f, 0f, 1f), 0, null);
				if ((IngameOptions.inBar || IngameOptions.rightLock == num14) && !IngameOptions.notBar)
				{
					IngameOptions.rightHover = num14;
					if (Main.mouseLeft && IngameOptions.rightLock == num14)
					{
						Main.temporaryGUIScaleSlider = num16 * 1.5f + 0.5f;
						Main.temporaryGUIScaleSlider = (float)((int)(Main.temporaryGUIScaleSlider * 100f)) / 100f;
						Main.temporaryGUIScaleSliderUpdate = true;
						flag7 = true;
					}
				}
				if (!flag7 && Main.temporaryGUIScaleSliderUpdate && Main.temporaryGUIScaleSlider != -1f)
				{
					Main.UIScale = Main.temporaryGUIScaleSlider;
					Main.temporaryGUIScaleSliderUpdate = false;
				}
				if ((float)Main.mouseX > vector2.X + vector.X * 2f / 3f + (float)num3 && (float)Main.mouseX < IngameOptions.valuePosition.X + 3.75f && (float)Main.mouseY > IngameOptions.valuePosition.Y - 10f && (float)Main.mouseY <= IngameOptions.valuePosition.Y + 10f)
				{
					if (IngameOptions.rightLock == -1)
					{
						IngameOptions.notBar = true;
					}
					IngameOptions.rightHover = num14;
				}
				if (IngameOptions.rightHover == num14)
				{
					UILinkPointNavigator.Shortcuts.OPTIONS_BUTTON_SPECIALFEATURE = 11;
				}
				num14++;
				vector5.X += (float)num;
				IngameOptions.DrawRightSide(sb, "", num14, vector5, vector6, IngameOptions.rightScale[num14], 1f, default(Color));
				IngameOptions.skipRightSlot[num14] = true;
				num14++;
				IngameOptions.DrawRightSide(sb, Language.GetTextValue("GameUI.Gameplay"), num14, vector5, vector6, IngameOptions.rightScale[num14], 1f, default(Color));
				IngameOptions.skipRightSlot[num14] = true;
				num14++;
				if (IngameOptions.DrawRightSide(sb, Main.autoSave ? Lang.menu[67].Value : Lang.menu[68].Value, num14, vector5, vector6, IngameOptions.rightScale[num14], (IngameOptions.rightScale[num14] - num4) / (num5 - num4), default(Color)))
				{
					IngameOptions.rightHover = num14;
					if (flag4)
					{
						Main.autoSave = !Main.autoSave;
					}
				}
				num14++;
				if (IngameOptions.DrawRightSide(sb, Main.autoPause ? Lang.menu[69].Value : Lang.menu[70].Value, num14, vector5, vector6, IngameOptions.rightScale[num14], (IngameOptions.rightScale[num14] - num4) / (num5 - num4), default(Color)))
				{
					IngameOptions.rightHover = num14;
					if (flag4)
					{
						Main.autoPause = !Main.autoPause;
					}
				}
				num14++;
				string textValue = Language.GetTextValue(Main.SettingPlayWhenUnfocused ? "UI.PlayWhenUnfocusedOn" : "UI.PlayWhenUnfocusedOff");
				if (IngameOptions.DrawRightSide(sb, textValue, num14, vector5, vector6, IngameOptions.rightScale[num14], (IngameOptions.rightScale[num14] - num4) / (num5 - num4), default(Color)))
				{
					IngameOptions.rightHover = num14;
					if (flag4)
					{
						Main.SettingPlayWhenUnfocused = !Main.SettingPlayWhenUnfocused;
					}
				}
				num14++;
				if (IngameOptions.DrawRightSide(sb, Main.ReversedUpDownArmorSetBonuses ? Lang.menu[220].Value : Lang.menu[221].Value, num14, vector5, vector6, IngameOptions.rightScale[num14], (IngameOptions.rightScale[num14] - num4) / (num5 - num4), default(Color)))
				{
					IngameOptions.rightHover = num14;
					if (flag4)
					{
						Main.ReversedUpDownArmorSetBonuses = !Main.ReversedUpDownArmorSetBonuses;
					}
				}
				num14++;
				string textValue2;
				switch (DoorOpeningHelper.PreferenceSettings)
				{
				default:
					textValue2 = Language.GetTextValue("UI.SmartDoorsDisabled");
					break;
				case DoorOpeningHelper.DoorAutoOpeningPreference.EnabledForGamepadOnly:
					textValue2 = Language.GetTextValue("UI.SmartDoorsGamepad");
					break;
				case DoorOpeningHelper.DoorAutoOpeningPreference.EnabledForEverything:
					textValue2 = Language.GetTextValue("UI.SmartDoorsEnabled");
					break;
				}
				if (IngameOptions.DrawRightSide(sb, textValue2, num14, vector5, vector6, IngameOptions.rightScale[num14], (IngameOptions.rightScale[num14] - num4) / (num5 - num4), default(Color)))
				{
					IngameOptions.rightHover = num14;
					if (flag4)
					{
						DoorOpeningHelper.CyclePreferences();
					}
				}
				num14++;
				ButtonControlMode hoverControl = Player.Settings.HoverControl;
				string textValue3;
				if (hoverControl != ButtonControlMode.Hold)
				{
					textValue3 = Language.GetTextValue("UI.HoverControlSettingIsClick");
				}
				else
				{
					textValue3 = Language.GetTextValue("UI.HoverControlSettingIsHold");
				}
				if (IngameOptions.DrawRightSide(sb, textValue3, num14, vector5, vector6, IngameOptions.rightScale[num14], (IngameOptions.rightScale[num14] - num4) / (num5 - num4), default(Color)))
				{
					IngameOptions.rightHover = num14;
					if (flag4)
					{
						Player.Settings.CycleHoverControl();
					}
				}
				num14++;
				if (IngameOptions.DrawRightSide(sb, Language.GetTextValue(Main.SettingsEnabled_AutoReuseAllItems ? "UI.AutoReuseAllOn" : "UI.AutoReuseAllOff"), num14, vector5, vector6, IngameOptions.rightScale[num14], (IngameOptions.rightScale[num14] - num4) / (num5 - num4), default(Color)))
				{
					IngameOptions.rightHover = num14;
					if (flag4)
					{
						Main.SettingsEnabled_AutoReuseAllItems = !Main.SettingsEnabled_AutoReuseAllItems;
					}
				}
				num14++;
				IngameOptions.DrawRightSide(sb, "", num14, vector5, vector6, IngameOptions.rightScale[num14], 1f, default(Color));
				IngameOptions.skipRightSlot[num14] = true;
				num14++;
			}
			if (IngameOptions.category == 1)
			{
				int num17 = 0;
				if (IngameOptions.DrawRightSide(sb, Main.showItemText ? Lang.menu[71].Value : Lang.menu[72].Value, num17, vector5, vector6, IngameOptions.rightScale[num17], (IngameOptions.rightScale[num17] - num4) / (num5 - num4), default(Color)))
				{
					IngameOptions.rightHover = num17;
					if (flag4)
					{
						Main.showItemText = !Main.showItemText;
					}
				}
				num17++;
				if (IngameOptions.DrawRightSide(sb, Lang.menu[123].Value + " " + Lang.menu[124 + Main.invasionProgressMode], num17, vector5, vector6, IngameOptions.rightScale[num17], (IngameOptions.rightScale[num17] - num4) / (num5 - num4), default(Color)))
				{
					IngameOptions.rightHover = num17;
					if (flag4)
					{
						Main.invasionProgressMode++;
						if (Main.invasionProgressMode >= 3)
						{
							Main.invasionProgressMode = 0;
						}
					}
				}
				num17++;
				if (IngameOptions.DrawRightSide(sb, Main.placementPreview ? Lang.menu[128].Value : Lang.menu[129].Value, num17, vector5, vector6, IngameOptions.rightScale[num17], (IngameOptions.rightScale[num17] - num4) / (num5 - num4), default(Color)))
				{
					IngameOptions.rightHover = num17;
					if (flag4)
					{
						Main.placementPreview = !Main.placementPreview;
					}
				}
				num17++;
				if (IngameOptions.DrawRightSide(sb, ItemSlot.Options.HighlightNewItems ? Lang.inter[117].Value : Lang.inter[116].Value, num17, vector5, vector6, IngameOptions.rightScale[num17], (IngameOptions.rightScale[num17] - num4) / (num5 - num4), default(Color)))
				{
					IngameOptions.rightHover = num17;
					if (flag4)
					{
						ItemSlot.Options.HighlightNewItems = !ItemSlot.Options.HighlightNewItems;
					}
				}
				num17++;
				if (IngameOptions.DrawRightSide(sb, Main.MouseShowBuildingGrid ? Lang.menu[229].Value : Lang.menu[230].Value, num17, vector5, vector6, IngameOptions.rightScale[num17], (IngameOptions.rightScale[num17] - num4) / (num5 - num4), default(Color)))
				{
					IngameOptions.rightHover = num17;
					if (flag4)
					{
						Main.MouseShowBuildingGrid = !Main.MouseShowBuildingGrid;
					}
				}
				num17++;
				if (IngameOptions.DrawRightSide(sb, Main.GamepadDisableInstructionsDisplay ? Lang.menu[241].Value : Lang.menu[242].Value, num17, vector5, vector6, IngameOptions.rightScale[num17], (IngameOptions.rightScale[num17] - num4) / (num5 - num4), default(Color)))
				{
					IngameOptions.rightHover = num17;
					if (flag4)
					{
						Main.GamepadDisableInstructionsDisplay = !Main.GamepadDisableInstructionsDisplay;
					}
				}
				num17++;
				string textValue4 = Language.GetTextValue("UI.MinimapFrame_" + Main.MinimapFrameManagerInstance.ActiveSelectionKeyName);
				if (IngameOptions.DrawRightSide(sb, Language.GetTextValue("UI.SelectMapBorder", textValue4), num17, vector5, vector6, IngameOptions.rightScale[num17], (IngameOptions.rightScale[num17] - num4) / (num5 - num4), default(Color)))
				{
					IngameOptions.rightHover = num17;
					if (flag4)
					{
						Main.MinimapFrameManagerInstance.CycleSelection();
					}
				}
				num17++;
				vector5.X -= (float)num;
				string text3 = Language.GetTextValue("GameUI.MapScale", Math.Round((double)(Main.MapScale * 100f)));
				if (flag3)
				{
					text3 = FontAssets.ItemStack.Value.CreateWrappedText(text3, maxWidth, Language.ActiveCulture.CultureInfo);
				}
				if (IngameOptions.DrawRightSide(sb, text3, num17, vector5, vector6, IngameOptions.rightScale[num17] * 0.85f, (IngameOptions.rightScale[num17] - num4) / (num5 - num4), default(Color)))
				{
					if (IngameOptions.rightLock == -1)
					{
						IngameOptions.notBar = true;
					}
					IngameOptions.rightHover = num17;
				}
				IngameOptions.valuePosition.X = vector2.X + vector.X - (float)(num3 / 2) - 20f;
				IngameOptions.valuePosition.Y = IngameOptions.valuePosition.Y - 3f;
				float num18 = IngameOptions.DrawValueBar(sb, scale, (Main.MapScale - 0.5f) / 0.5f, 0, null);
				if ((IngameOptions.inBar || IngameOptions.rightLock == num17) && !IngameOptions.notBar)
				{
					IngameOptions.rightHover = num17;
					if (Main.mouseLeft && IngameOptions.rightLock == num17)
					{
						Main.MapScale = num18 * 0.5f + 0.5f;
					}
				}
				if ((float)Main.mouseX > vector2.X + vector.X * 2f / 3f + (float)num3 && (float)Main.mouseX < IngameOptions.valuePosition.X + 3.75f && (float)Main.mouseY > IngameOptions.valuePosition.Y - 10f && (float)Main.mouseY <= IngameOptions.valuePosition.Y + 10f)
				{
					if (IngameOptions.rightLock == -1)
					{
						IngameOptions.notBar = true;
					}
					IngameOptions.rightHover = num17;
				}
				if (IngameOptions.rightHover == num17)
				{
					UILinkPointNavigator.Shortcuts.OPTIONS_BUTTON_SPECIALFEATURE = 12;
				}
				num17++;
				vector5.X += (float)num;
				string activeSetKeyName = Main.ResourceSetsManager.ActiveSetKeyName;
				string textValue5 = Language.GetTextValue("UI.HealthManaStyle_" + activeSetKeyName);
				if (IngameOptions.DrawRightSide(sb, Language.GetTextValue("UI.SelectHealthStyle", textValue5), num17, vector5, vector6, IngameOptions.rightScale[num17], (IngameOptions.rightScale[num17] - num4) / (num5 - num4), default(Color)))
				{
					IngameOptions.rightHover = num17;
					if (flag4)
					{
						Main.ResourceSetsManager.CycleResourceSet();
					}
				}
				num17++;
				string textValue6;
				switch (Main.DialoguePortraitPreference)
				{
				default:
					textValue6 = Language.GetTextValue("UI.PortraitsDetailed");
					break;
				case Main.DialoguePortraitDrawOption.CloseUp:
					textValue6 = Language.GetTextValue("UI.PortraitsCloseUp");
					break;
				case Main.DialoguePortraitDrawOption.FullBodyRetro:
					textValue6 = Language.GetTextValue("UI.PortraitsFullBody");
					break;
				case Main.DialoguePortraitDrawOption.Disabled:
					textValue6 = Language.GetTextValue("UI.PortraitsDisabled");
					break;
				}
				if (IngameOptions.DrawRightSide(sb, textValue6, num17, vector5, vector6, IngameOptions.rightScale[num17], (IngameOptions.rightScale[num17] - num4) / (num5 - num4), default(Color)))
				{
					IngameOptions.rightHover = num17;
					if (flag4)
					{
						Main.CycleNPCPortraitMode();
					}
				}
				num17++;
				string textValue7 = Language.GetTextValue(BigProgressBarSystem.ShowText ? "UI.ShowBossLifeTextOn" : "UI.ShowBossLifeTextOff");
				if (IngameOptions.DrawRightSide(sb, textValue7, num17, vector5, vector6, IngameOptions.rightScale[num17], (IngameOptions.rightScale[num17] - num4) / (num5 - num4), default(Color)))
				{
					IngameOptions.rightHover = num17;
					if (flag4)
					{
						BigProgressBarSystem.ToggleShowText();
					}
				}
				num17++;
				if (IngameOptions.DrawRightSide(sb, Main.SettingsEnabled_OpaqueBoxBehindTooltips ? Language.GetTextValue("GameUI.HoverTextBoxesOn") : Language.GetTextValue("GameUI.HoverTextBoxesOff"), num17, vector5, vector6, IngameOptions.rightScale[num17], (IngameOptions.rightScale[num17] - num4) / (num5 - num4), default(Color)))
				{
					IngameOptions.rightHover = num17;
					if (flag4)
					{
						Main.SettingsEnabled_OpaqueBoxBehindTooltips = !Main.SettingsEnabled_OpaqueBoxBehindTooltips;
					}
				}
				num17++;
				string txt = ItemSlot.Options.DisableQuickTrash ? Lang.menu[253].Value : (ItemSlot.Options.DisableLeftShiftTrashCan ? Lang.menu[224].Value : Lang.menu[223].Value);
				if (IngameOptions.DrawRightSide(sb, txt, num17, vector5, vector6, IngameOptions.rightScale[num17], (IngameOptions.rightScale[num17] - num4) / (num5 - num4), default(Color)))
				{
					IngameOptions.rightHover = num17;
					if (flag4)
					{
						if (ItemSlot.Options.DisableQuickTrash)
						{
							ItemSlot.Options.DisableQuickTrash = false;
							ItemSlot.Options.DisableLeftShiftTrashCan = true;
						}
						else if (ItemSlot.Options.DisableLeftShiftTrashCan)
						{
							ItemSlot.Options.DisableLeftShiftTrashCan = false;
						}
						else
						{
							ItemSlot.Options.DisableQuickTrash = true;
							ItemSlot.Options.DisableLeftShiftTrashCan = false;
						}
					}
				}
				num17++;
				string textValue8 = Language.GetTextValue(Main.FlashyEffectsInterface ? "UI.FlashyEffectsInterfaceOn" : "UI.FlashyEffectsInterfaceOff");
				if (IngameOptions.DrawRightSide(sb, textValue8, num17, vector5, vector6, IngameOptions.rightScale[num17], (IngameOptions.rightScale[num17] - num4) / (num5 - num4), default(Color)))
				{
					IngameOptions.rightHover = num17;
					if (flag4)
					{
						Main.FlashyEffectsInterface = !Main.FlashyEffectsInterface;
					}
				}
				num17++;
			}
			if (IngameOptions.category == 2)
			{
				int num19 = 0;
				if (IngameOptions.DrawRightSide(sb, Main.graphics.IsFullScreen ? Lang.menu[49].Value : Lang.menu[50].Value, num19, vector5, vector6, IngameOptions.rightScale[num19], (IngameOptions.rightScale[num19] - num4) / (num5 - num4), default(Color)))
				{
					IngameOptions.rightHover = num19;
					if (flag4)
					{
						Main.ToggleFullScreen();
					}
				}
				num19++;
				if (IngameOptions.DrawRightSide(sb, string.Concat(new object[]
				{
					Lang.menu[51].Value,
					": ",
					Main.PendingResolutionWidth,
					"x",
					Main.PendingResolutionHeight
				}), num19, vector5, vector6, IngameOptions.rightScale[num19], (IngameOptions.rightScale[num19] - num4) / (num5 - num4), default(Color)))
				{
					IngameOptions.rightHover = num19;
					if (flag4)
					{
						int num20 = 0;
						for (int m = 0; m < Main.numDisplayModes; m++)
						{
							if (Main.displayWidth[m] == Main.PendingResolutionWidth && Main.displayHeight[m] == Main.PendingResolutionHeight)
							{
								num20 = m;
								break;
							}
						}
						num20++;
						if (num20 >= Main.numDisplayModes)
						{
							num20 = 0;
						}
						Main.PendingResolutionWidth = Main.displayWidth[num20];
						Main.PendingResolutionHeight = Main.displayHeight[num20];
						Main.SetResolution(Main.PendingResolutionWidth, Main.PendingResolutionHeight);
					}
				}
				num19++;
				vector5.X -= (float)num;
				if (IngameOptions.DrawRightSide(sb, string.Concat(new object[]
				{
					Lang.menu[52].Value,
					": ",
					Main.bgScroll,
					"%"
				}), num19, vector5, vector6, IngameOptions.rightScale[num19], (IngameOptions.rightScale[num19] - num4) / (num5 - num4), default(Color)))
				{
					if (IngameOptions.rightLock == -1)
					{
						IngameOptions.notBar = true;
					}
					IngameOptions.noSound = true;
					IngameOptions.rightHover = num19;
				}
				IngameOptions.valuePosition.X = vector2.X + vector.X - (float)(num3 / 2) - 20f;
				IngameOptions.valuePosition.Y = IngameOptions.valuePosition.Y - 3f;
				float num21 = IngameOptions.DrawValueBar(sb, scale, (float)Main.bgScroll / 100f, 0, null);
				if ((IngameOptions.inBar || IngameOptions.rightLock == num19) && !IngameOptions.notBar)
				{
					IngameOptions.rightHover = num19;
					if (Main.mouseLeft && IngameOptions.rightLock == num19)
					{
						Main.bgScroll = (int)(num21 * 100f);
						Main.caveParallax = 1f - (float)Main.bgScroll / 500f;
					}
				}
				if ((float)Main.mouseX > vector2.X + vector.X * 2f / 3f + (float)num3 && (float)Main.mouseX < IngameOptions.valuePosition.X + 3.75f && (float)Main.mouseY > IngameOptions.valuePosition.Y - 10f && (float)Main.mouseY <= IngameOptions.valuePosition.Y + 10f)
				{
					if (IngameOptions.rightLock == -1)
					{
						IngameOptions.notBar = true;
					}
					IngameOptions.rightHover = num19;
				}
				if (IngameOptions.rightHover == num19)
				{
					UILinkPointNavigator.Shortcuts.OPTIONS_BUTTON_SPECIALFEATURE = 1;
				}
				num19++;
				vector5.X += (float)num;
				if (IngameOptions.DrawRightSide(sb, Lang.menu[(int)(247 + Main.FrameSkipMode)].Value, num19, vector5, vector6, IngameOptions.rightScale[num19], (IngameOptions.rightScale[num19] - num4) / (num5 - num4), default(Color)))
				{
					IngameOptions.rightHover = num19;
					if (flag4)
					{
						Main.CycleFrameSkipMode();
					}
				}
				num19++;
				if (IngameOptions.DrawRightSide(sb, Language.GetTextValue("UI.LightMode_" + Lighting.Mode), num19, vector5, vector6, IngameOptions.rightScale[num19], (IngameOptions.rightScale[num19] - num4) / (num5 - num4), default(Color)))
				{
					IngameOptions.rightHover = num19;
					if (flag4)
					{
						Lighting.NextLightMode();
					}
				}
				num19++;
				if (IngameOptions.DrawRightSide(sb, Lang.menu[59 + Main.qaStyle].Value, num19, vector5, vector6, IngameOptions.rightScale[num19], (IngameOptions.rightScale[num19] - num4) / (num5 - num4), default(Color)))
				{
					IngameOptions.rightHover = num19;
					if (flag4)
					{
						Main.qaStyle++;
						if (Main.qaStyle > 3)
						{
							Main.qaStyle = 0;
						}
					}
				}
				num19++;
				if (IngameOptions.DrawRightSide(sb, Main.BackgroundEnabled ? Lang.menu[100].Value : Lang.menu[101].Value, num19, vector5, vector6, IngameOptions.rightScale[num19], (IngameOptions.rightScale[num19] - num4) / (num5 - num4), default(Color)))
				{
					IngameOptions.rightHover = num19;
					if (flag4)
					{
						Main.BackgroundEnabled = !Main.BackgroundEnabled;
					}
				}
				num19++;
				if (IngameOptions.DrawRightSide(sb, ChildSafety.Disabled ? Lang.menu[132].Value : Lang.menu[133].Value, num19, vector5, vector6, IngameOptions.rightScale[num19], (IngameOptions.rightScale[num19] - num4) / (num5 - num4), default(Color)))
				{
					IngameOptions.rightHover = num19;
					if (flag4)
					{
						ChildSafety.Disabled = !ChildSafety.Disabled;
					}
				}
				num19++;
				if (IngameOptions.DrawRightSide(sb, Language.GetTextValue("GameUI.ForegroundSunlightEffects", Main.ForegroundSunlightEffects ? Language.GetTextValue("GameUI.Enabled") : Language.GetTextValue("GameUI.Disabled")), num19, vector5, vector6, IngameOptions.rightScale[num19], (IngameOptions.rightScale[num19] - num4) / (num5 - num4), default(Color)))
				{
					IngameOptions.rightHover = num19;
					if (flag4)
					{
						Main.ForegroundSunlightEffects = !Main.ForegroundSunlightEffects;
					}
				}
				num19++;
				if (IngameOptions.DrawRightSide(sb, Language.GetTextValue("GameUI.HeatDistortion", Main.UseHeatDistortion ? Language.GetTextValue("GameUI.Enabled") : Language.GetTextValue("GameUI.Disabled")), num19, vector5, vector6, IngameOptions.rightScale[num19], (IngameOptions.rightScale[num19] - num4) / (num5 - num4), default(Color)))
				{
					IngameOptions.rightHover = num19;
					if (flag4)
					{
						Main.UseHeatDistortion = !Main.UseHeatDistortion;
					}
				}
				num19++;
				if (IngameOptions.DrawRightSide(sb, Language.GetTextValue("GameUI.StormEffects", Main.UseStormEffects ? Language.GetTextValue("GameUI.Enabled") : Language.GetTextValue("GameUI.Disabled")), num19, vector5, vector6, IngameOptions.rightScale[num19], (IngameOptions.rightScale[num19] - num4) / (num5 - num4), default(Color)))
				{
					IngameOptions.rightHover = num19;
					if (flag4)
					{
						Main.UseStormEffects = !Main.UseStormEffects;
					}
				}
				num19++;
				string textValue9;
				switch (Main.WaveQuality)
				{
				case 1:
					textValue9 = Language.GetTextValue("GameUI.QualityLow");
					break;
				case 2:
					textValue9 = Language.GetTextValue("GameUI.QualityMedium");
					break;
				case 3:
					textValue9 = Language.GetTextValue("GameUI.QualityHigh");
					break;
				default:
					textValue9 = Language.GetTextValue("GameUI.QualityOff");
					break;
				}
				if (IngameOptions.DrawRightSide(sb, Language.GetTextValue("GameUI.WaveQuality", textValue9), num19, vector5, vector6, IngameOptions.rightScale[num19], (IngameOptions.rightScale[num19] - num4) / (num5 - num4), default(Color)))
				{
					IngameOptions.rightHover = num19;
					if (flag4)
					{
						Main.WaveQuality = (Main.WaveQuality + 1) % 4;
					}
				}
				num19++;
				if (IngameOptions.DrawRightSide(sb, Language.GetTextValue("UI.TilesSwayInWind" + (Main.SettingsEnabled_TilesSwayInWind ? "On" : "Off")), num19, vector5, vector6, IngameOptions.rightScale[num19], (IngameOptions.rightScale[num19] - num4) / (num5 - num4), default(Color)))
				{
					IngameOptions.rightHover = num19;
					if (flag4)
					{
						Main.SettingsEnabled_TilesSwayInWind = !Main.SettingsEnabled_TilesSwayInWind;
					}
				}
				num19++;
				if (IngameOptions.DrawRightSide(sb, Language.GetTextValue("GameUI.ScreenShake", Main.UseScreenShake ? Language.GetTextValue("GameUI.Enabled") : Language.GetTextValue("GameUI.Disabled")), num19, vector5, vector6, IngameOptions.rightScale[num19], (IngameOptions.rightScale[num19] - num4) / (num5 - num4), default(Color)))
				{
					IngameOptions.rightHover = num19;
					if (flag4)
					{
						Main.UseScreenShake = !Main.UseScreenShake;
					}
				}
				num19++;
				string textValue10 = Language.GetTextValue(Main.FlashyEffectsWorld ? "UI.FlashyEffectsWorldOn" : "UI.FlashyEffectsWorldOff");
				if (IngameOptions.DrawRightSide(sb, textValue10, num19, vector5, vector6, IngameOptions.rightScale[num19], (IngameOptions.rightScale[num19] - num4) / (num5 - num4), default(Color)))
				{
					IngameOptions.rightHover = num19;
					if (flag4)
					{
						Main.FlashyEffectsWorld = !Main.FlashyEffectsWorld;
					}
				}
				num19++;
			}
			if (IngameOptions.category == 3)
			{
				int num22 = 0;
				float num23 = (float)num;
				if (flag)
				{
					num2 = 126f;
				}
				Vector3 hslvector = Main.mouseColorSlider.GetHSLVector();
				Main.mouseColorSlider.ApplyToMainLegacyBars();
				IngameOptions.DrawRightSide(sb, Lang.menu[64].Value, num22, vector5, vector6, IngameOptions.rightScale[num22], 1f, default(Color));
				IngameOptions.skipRightSlot[num22] = true;
				num22++;
				vector5.X -= num23;
				if (IngameOptions.DrawRightSide(sb, "", num22, vector5, vector6, IngameOptions.rightScale[num22], (IngameOptions.rightScale[num22] - num4) / (num5 - num4), default(Color)))
				{
					if (IngameOptions.rightLock == -1)
					{
						IngameOptions.notBar = true;
					}
					IngameOptions.rightHover = num22;
				}
				IngameOptions.valuePosition.X = vector2.X + vector.X - (float)(num3 / 2) - 20f;
				IngameOptions.valuePosition.Y = IngameOptions.valuePosition.Y - 3f;
				IngameOptions.valuePosition.X = IngameOptions.valuePosition.X - num2;
				DelegateMethods.v3_1 = hslvector;
				float num24 = IngameOptions.DrawValueBar(sb, scale, hslvector.X, 0, new Utils.ColorLerpMethod(DelegateMethods.ColorLerp_HSL_H));
				if ((IngameOptions.inBar || IngameOptions.rightLock == num22) && !IngameOptions.notBar)
				{
					IngameOptions.rightHover = num22;
					if (Main.mouseLeft && IngameOptions.rightLock == num22)
					{
						hslvector.X = num24;
						IngameOptions.noSound = true;
					}
				}
				if ((float)Main.mouseX > vector2.X + vector.X * 2f / 3f + (float)num3 && (float)Main.mouseX < IngameOptions.valuePosition.X + 3.75f && (float)Main.mouseY > IngameOptions.valuePosition.Y - 10f && (float)Main.mouseY <= IngameOptions.valuePosition.Y + 10f)
				{
					if (IngameOptions.rightLock == -1)
					{
						IngameOptions.notBar = true;
					}
					IngameOptions.rightHover = num22;
				}
				if (IngameOptions.rightHover == num22)
				{
					UILinkPointNavigator.Shortcuts.OPTIONS_BUTTON_SPECIALFEATURE = 5;
					Main.menuMode = 25;
				}
				num22++;
				if (IngameOptions.DrawRightSide(sb, "", num22, vector5, vector6, IngameOptions.rightScale[num22], (IngameOptions.rightScale[num22] - num4) / (num5 - num4), default(Color)))
				{
					if (IngameOptions.rightLock == -1)
					{
						IngameOptions.notBar = true;
					}
					IngameOptions.rightHover = num22;
				}
				IngameOptions.valuePosition.X = vector2.X + vector.X - (float)(num3 / 2) - 20f;
				IngameOptions.valuePosition.Y = IngameOptions.valuePosition.Y - 3f;
				IngameOptions.valuePosition.X = IngameOptions.valuePosition.X - num2;
				DelegateMethods.v3_1 = hslvector;
				num24 = IngameOptions.DrawValueBar(sb, scale, hslvector.Y, 0, new Utils.ColorLerpMethod(DelegateMethods.ColorLerp_HSL_S));
				if ((IngameOptions.inBar || IngameOptions.rightLock == num22) && !IngameOptions.notBar)
				{
					IngameOptions.rightHover = num22;
					if (Main.mouseLeft && IngameOptions.rightLock == num22)
					{
						hslvector.Y = num24;
						IngameOptions.noSound = true;
					}
				}
				if ((float)Main.mouseX > vector2.X + vector.X * 2f / 3f + (float)num3 && (float)Main.mouseX < IngameOptions.valuePosition.X + 3.75f && (float)Main.mouseY > IngameOptions.valuePosition.Y - 10f && (float)Main.mouseY <= IngameOptions.valuePosition.Y + 10f)
				{
					if (IngameOptions.rightLock == -1)
					{
						IngameOptions.notBar = true;
					}
					IngameOptions.rightHover = num22;
				}
				if (IngameOptions.rightHover == num22)
				{
					UILinkPointNavigator.Shortcuts.OPTIONS_BUTTON_SPECIALFEATURE = 6;
					Main.menuMode = 25;
				}
				num22++;
				if (IngameOptions.DrawRightSide(sb, "", num22, vector5, vector6, IngameOptions.rightScale[num22], (IngameOptions.rightScale[num22] - num4) / (num5 - num4), default(Color)))
				{
					if (IngameOptions.rightLock == -1)
					{
						IngameOptions.notBar = true;
					}
					IngameOptions.rightHover = num22;
				}
				IngameOptions.valuePosition.X = vector2.X + vector.X - (float)(num3 / 2) - 20f;
				IngameOptions.valuePosition.Y = IngameOptions.valuePosition.Y - 3f;
				IngameOptions.valuePosition.X = IngameOptions.valuePosition.X - num2;
				DelegateMethods.v3_1 = hslvector;
				DelegateMethods.v3_1.Z = Utils.GetLerpValue(0.15f, 1f, DelegateMethods.v3_1.Z, true);
				num24 = IngameOptions.DrawValueBar(sb, scale, DelegateMethods.v3_1.Z, 0, new Utils.ColorLerpMethod(DelegateMethods.ColorLerp_HSL_L));
				if ((IngameOptions.inBar || IngameOptions.rightLock == num22) && !IngameOptions.notBar)
				{
					IngameOptions.rightHover = num22;
					if (Main.mouseLeft && IngameOptions.rightLock == num22)
					{
						hslvector.Z = num24 * 0.85f + 0.15f;
						IngameOptions.noSound = true;
					}
				}
				if ((float)Main.mouseX > vector2.X + vector.X * 2f / 3f + (float)num3 && (float)Main.mouseX < IngameOptions.valuePosition.X + 3.75f && (float)Main.mouseY > IngameOptions.valuePosition.Y - 10f && (float)Main.mouseY <= IngameOptions.valuePosition.Y + 10f)
				{
					if (IngameOptions.rightLock == -1)
					{
						IngameOptions.notBar = true;
					}
					IngameOptions.rightHover = num22;
				}
				if (IngameOptions.rightHover == num22)
				{
					UILinkPointNavigator.Shortcuts.OPTIONS_BUTTON_SPECIALFEATURE = 7;
					Main.menuMode = 25;
				}
				num22++;
				if (hslvector.Z < 0.15f)
				{
					hslvector.Z = 0.15f;
				}
				Main.mouseColorSlider.SetHSL(hslvector);
				Main.mouseColor = Main.mouseColorSlider.GetColor();
				vector5.X += num23;
				IngameOptions.DrawRightSide(sb, "", num22, vector5, vector6, IngameOptions.rightScale[num22], 1f, default(Color));
				IngameOptions.skipRightSlot[num22] = true;
				num22++;
				hslvector = Main.mouseBorderColorSlider.GetHSLVector();
				if (PlayerInput.UsingGamepad && IngameOptions.rightHover == -1)
				{
					Main.mouseBorderColorSlider.ApplyToMainLegacyBars();
				}
				IngameOptions.DrawRightSide(sb, Lang.menu[217].Value, num22, vector5, vector6, IngameOptions.rightScale[num22], 1f, default(Color));
				IngameOptions.skipRightSlot[num22] = true;
				num22++;
				vector5.X -= num23;
				if (IngameOptions.DrawRightSide(sb, "", num22, vector5, vector6, IngameOptions.rightScale[num22], (IngameOptions.rightScale[num22] - num4) / (num5 - num4), default(Color)))
				{
					if (IngameOptions.rightLock == -1)
					{
						IngameOptions.notBar = true;
					}
					IngameOptions.rightHover = num22;
				}
				IngameOptions.valuePosition.X = vector2.X + vector.X - (float)(num3 / 2) - 20f;
				IngameOptions.valuePosition.Y = IngameOptions.valuePosition.Y - 3f;
				IngameOptions.valuePosition.X = IngameOptions.valuePosition.X - num2;
				DelegateMethods.v3_1 = hslvector;
				num24 = IngameOptions.DrawValueBar(sb, scale, hslvector.X, 0, new Utils.ColorLerpMethod(DelegateMethods.ColorLerp_HSL_H));
				if ((IngameOptions.inBar || IngameOptions.rightLock == num22) && !IngameOptions.notBar)
				{
					IngameOptions.rightHover = num22;
					if (Main.mouseLeft && IngameOptions.rightLock == num22)
					{
						hslvector.X = num24;
						IngameOptions.noSound = true;
					}
				}
				if ((float)Main.mouseX > vector2.X + vector.X * 2f / 3f + (float)num3 && (float)Main.mouseX < IngameOptions.valuePosition.X + 3.75f && (float)Main.mouseY > IngameOptions.valuePosition.Y - 10f && (float)Main.mouseY <= IngameOptions.valuePosition.Y + 10f)
				{
					if (IngameOptions.rightLock == -1)
					{
						IngameOptions.notBar = true;
					}
					IngameOptions.rightHover = num22;
				}
				if (IngameOptions.rightHover == num22)
				{
					UILinkPointNavigator.Shortcuts.OPTIONS_BUTTON_SPECIALFEATURE = 5;
					Main.menuMode = 252;
				}
				num22++;
				if (IngameOptions.DrawRightSide(sb, "", num22, vector5, vector6, IngameOptions.rightScale[num22], (IngameOptions.rightScale[num22] - num4) / (num5 - num4), default(Color)))
				{
					if (IngameOptions.rightLock == -1)
					{
						IngameOptions.notBar = true;
					}
					IngameOptions.rightHover = num22;
				}
				IngameOptions.valuePosition.X = vector2.X + vector.X - (float)(num3 / 2) - 20f;
				IngameOptions.valuePosition.Y = IngameOptions.valuePosition.Y - 3f;
				IngameOptions.valuePosition.X = IngameOptions.valuePosition.X - num2;
				DelegateMethods.v3_1 = hslvector;
				num24 = IngameOptions.DrawValueBar(sb, scale, hslvector.Y, 0, new Utils.ColorLerpMethod(DelegateMethods.ColorLerp_HSL_S));
				if ((IngameOptions.inBar || IngameOptions.rightLock == num22) && !IngameOptions.notBar)
				{
					IngameOptions.rightHover = num22;
					if (Main.mouseLeft && IngameOptions.rightLock == num22)
					{
						hslvector.Y = num24;
						IngameOptions.noSound = true;
					}
				}
				if ((float)Main.mouseX > vector2.X + vector.X * 2f / 3f + (float)num3 && (float)Main.mouseX < IngameOptions.valuePosition.X + 3.75f && (float)Main.mouseY > IngameOptions.valuePosition.Y - 10f && (float)Main.mouseY <= IngameOptions.valuePosition.Y + 10f)
				{
					if (IngameOptions.rightLock == -1)
					{
						IngameOptions.notBar = true;
					}
					IngameOptions.rightHover = num22;
				}
				if (IngameOptions.rightHover == num22)
				{
					UILinkPointNavigator.Shortcuts.OPTIONS_BUTTON_SPECIALFEATURE = 6;
					Main.menuMode = 252;
				}
				num22++;
				if (IngameOptions.DrawRightSide(sb, "", num22, vector5, vector6, IngameOptions.rightScale[num22], (IngameOptions.rightScale[num22] - num4) / (num5 - num4), default(Color)))
				{
					if (IngameOptions.rightLock == -1)
					{
						IngameOptions.notBar = true;
					}
					IngameOptions.rightHover = num22;
				}
				IngameOptions.valuePosition.X = vector2.X + vector.X - (float)(num3 / 2) - 20f;
				IngameOptions.valuePosition.Y = IngameOptions.valuePosition.Y - 3f;
				IngameOptions.valuePosition.X = IngameOptions.valuePosition.X - num2;
				DelegateMethods.v3_1 = hslvector;
				num24 = IngameOptions.DrawValueBar(sb, scale, hslvector.Z, 0, new Utils.ColorLerpMethod(DelegateMethods.ColorLerp_HSL_L));
				if ((IngameOptions.inBar || IngameOptions.rightLock == num22) && !IngameOptions.notBar)
				{
					IngameOptions.rightHover = num22;
					if (Main.mouseLeft && IngameOptions.rightLock == num22)
					{
						hslvector.Z = num24;
						IngameOptions.noSound = true;
					}
				}
				if ((float)Main.mouseX > vector2.X + vector.X * 2f / 3f + (float)num3 && (float)Main.mouseX < IngameOptions.valuePosition.X + 3.75f && (float)Main.mouseY > IngameOptions.valuePosition.Y - 10f && (float)Main.mouseY <= IngameOptions.valuePosition.Y + 10f)
				{
					if (IngameOptions.rightLock == -1)
					{
						IngameOptions.notBar = true;
					}
					IngameOptions.rightHover = num22;
				}
				if (IngameOptions.rightHover == num22)
				{
					UILinkPointNavigator.Shortcuts.OPTIONS_BUTTON_SPECIALFEATURE = 7;
					Main.menuMode = 252;
				}
				num22++;
				if (IngameOptions.DrawRightSide(sb, "", num22, vector5, vector6, IngameOptions.rightScale[num22], (IngameOptions.rightScale[num22] - num4) / (num5 - num4), default(Color)))
				{
					if (IngameOptions.rightLock == -1)
					{
						IngameOptions.notBar = true;
					}
					IngameOptions.rightHover = num22;
				}
				IngameOptions.valuePosition.X = vector2.X + vector.X - (float)(num3 / 2) - 20f;
				IngameOptions.valuePosition.Y = IngameOptions.valuePosition.Y - 3f;
				IngameOptions.valuePosition.X = IngameOptions.valuePosition.X - num2;
				DelegateMethods.v3_1 = hslvector;
				float num25 = Main.mouseBorderColorSlider.Alpha;
				num24 = IngameOptions.DrawValueBar(sb, scale, num25, 0, new Utils.ColorLerpMethod(DelegateMethods.ColorLerp_HSL_O));
				if ((IngameOptions.inBar || IngameOptions.rightLock == num22) && !IngameOptions.notBar)
				{
					IngameOptions.rightHover = num22;
					if (Main.mouseLeft && IngameOptions.rightLock == num22)
					{
						num25 = num24;
						IngameOptions.noSound = true;
					}
				}
				if ((float)Main.mouseX > vector2.X + vector.X * 2f / 3f + (float)num3 && (float)Main.mouseX < IngameOptions.valuePosition.X + 3.75f && (float)Main.mouseY > IngameOptions.valuePosition.Y - 10f && (float)Main.mouseY <= IngameOptions.valuePosition.Y + 10f)
				{
					if (IngameOptions.rightLock == -1)
					{
						IngameOptions.notBar = true;
					}
					IngameOptions.rightHover = num22;
				}
				if (IngameOptions.rightHover == num22)
				{
					UILinkPointNavigator.Shortcuts.OPTIONS_BUTTON_SPECIALFEATURE = 8;
					Main.menuMode = 252;
				}
				num22++;
				Main.mouseBorderColorSlider.SetHSL(hslvector);
				Main.mouseBorderColorSlider.Alpha = num25;
				Main.MouseBorderColor = Main.mouseBorderColorSlider.GetColor();
				vector5.X += num23;
				IngameOptions.DrawRightSide(sb, "", num22, vector5, vector6, IngameOptions.rightScale[num22], 1f, default(Color));
				IngameOptions.skipRightSlot[num22] = true;
				num22++;
				string txt2 = "";
				switch (LockOnHelper.UseMode)
				{
				case LockOnHelper.LockOnMode.FocusTarget:
					txt2 = Lang.menu[232].Value;
					break;
				case LockOnHelper.LockOnMode.TargetClosest:
					txt2 = Lang.menu[233].Value;
					break;
				case LockOnHelper.LockOnMode.ThreeDS:
					txt2 = Lang.menu[234].Value;
					break;
				}
				if (IngameOptions.DrawRightSide(sb, txt2, num22, vector5, vector6, IngameOptions.rightScale[num22] * 0.9f, (IngameOptions.rightScale[num22] - num4) / (num5 - num4), default(Color)))
				{
					IngameOptions.rightHover = num22;
					if (flag4)
					{
						LockOnHelper.CycleUseModes();
					}
				}
				num22++;
				if (IngameOptions.DrawRightSide(sb, Player.SmartCursorSettings.SmartBlocksEnabled ? Lang.menu[215].Value : Lang.menu[216].Value, num22, vector5, vector6, IngameOptions.rightScale[num22] * 0.9f, (IngameOptions.rightScale[num22] - num4) / (num5 - num4), default(Color)))
				{
					IngameOptions.rightHover = num22;
					if (flag4)
					{
						Player.SmartCursorSettings.SmartBlocksEnabled = !Player.SmartCursorSettings.SmartBlocksEnabled;
					}
				}
				num22++;
				if (IngameOptions.DrawRightSide(sb, Main.cSmartCursorModeIsToggleAndNotHold ? Lang.menu[121].Value : Lang.menu[122].Value, num22, vector5, vector6, IngameOptions.rightScale[num22], (IngameOptions.rightScale[num22] - num4) / (num5 - num4), default(Color)))
				{
					IngameOptions.rightHover = num22;
					if (flag4)
					{
						Main.cSmartCursorModeIsToggleAndNotHold = !Main.cSmartCursorModeIsToggleAndNotHold;
					}
				}
				num22++;
				if (IngameOptions.DrawRightSide(sb, Player.SmartCursorSettings.SmartAxeAfterPickaxe ? Lang.menu[214].Value : Lang.menu[213].Value, num22, vector5, vector6, IngameOptions.rightScale[num22] * 0.9f, (IngameOptions.rightScale[num22] - num4) / (num5 - num4), default(Color)))
				{
					IngameOptions.rightHover = num22;
					if (flag4)
					{
						Player.SmartCursorSettings.SmartAxeAfterPickaxe = !Player.SmartCursorSettings.SmartAxeAfterPickaxe;
					}
				}
				num22++;
			}
			if (IngameOptions.rightHover != -1 && IngameOptions.rightLock == -1)
			{
				IngameOptions.rightLock = IngameOptions.rightHover;
			}
			for (int n = 0; n < num8 + 1; n++)
			{
				UILinkPointNavigator.SetPosition(2900 + n, vector3 + vector4 * (float)(n + 1));
			}
			Vector2 zero = Vector2.Zero;
			if (flag)
			{
				zero.X = -40f;
			}
			for (int num26 = 0; num26 < num13; num26++)
			{
				if (!IngameOptions.skipRightSlot[num26])
				{
					UILinkPointNavigator.SetPosition(2930 + num12, vector5 + zero + vector6 * (float)(num26 + 1));
					num12++;
				}
			}
			UILinkPointNavigator.Shortcuts.INGAMEOPTIONS_BUTTONS_RIGHT = num12;
			Main.DrawInterface_29_SettingsButton();
			Main.DrawGamepadInstructions();
			Main.mouseText = false;
			Main.instance.GUIBarsDraw();
			Main.instance.DrawMouseOver();
			Main.spriteBatch.End();
			Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.SamplerStateForCursor, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.UIScaleMatrix);
			Main.DrawCursor(Main.DrawThickCursor(false), false);
		}

		// Token: 0x0600021B RID: 539 RVA: 0x0001BCD4 File Offset: 0x00019ED4
		public static void MouseOver()
		{
			if (!Main.ingameOptionsWindow)
			{
				return;
			}
			if (IngameOptions._GUIHover.Contains(Main.MouseScreen.ToPoint()))
			{
				Main.mouseText = true;
			}
			if (IngameOptions._mouseOverText != null)
			{
				Main.instance.MouseText(IngameOptions._mouseOverText, 0, 0, -1, -1, -1, -1, 0);
			}
			IngameOptions._mouseOverText = null;
		}

		// Token: 0x0600021C RID: 540 RVA: 0x0001BD28 File Offset: 0x00019F28
		public static bool DrawLeftSide(SpriteBatch sb, string txt, int i, Vector2 anchor, Vector2 offset, float[] scales, float minscale = 0.7f, float maxscale = 0.8f, float scalespeed = 0.01f)
		{
			bool flag = false;
			int num;
			if (IngameOptions._leftSideCategoryMapping.TryGetValue(i, out num))
			{
				flag = (IngameOptions.category == num);
			}
			Color color = Color.Lerp(Color.Gray, Color.White, (scales[i] - minscale) / (maxscale - minscale));
			if (flag)
			{
				color = Color.Gold;
			}
			Vector2 vector = Utils.DrawBorderStringBig(sb, txt, anchor + offset * (float)(1 + i), color, scales[i], 0.5f, 0.5f, -1);
			bool flag2 = new Rectangle((int)anchor.X - (int)vector.X / 2, (int)anchor.Y + (int)(offset.Y * (float)(1 + i)) - (int)vector.Y / 2, (int)vector.X, (int)vector.Y).Contains(new Point(Main.mouseX, Main.mouseY));
			if (!IngameOptions._canConsumeHover)
			{
				return false;
			}
			if (flag2)
			{
				IngameOptions._canConsumeHover = false;
				return true;
			}
			return false;
		}

		// Token: 0x0600021D RID: 541 RVA: 0x0001BE14 File Offset: 0x0001A014
		public static bool DrawRightSide(SpriteBatch sb, string txt, int i, Vector2 anchor, Vector2 offset, float scale, float colorScale, Color over = default(Color))
		{
			Color color = Color.Lerp(Color.Gray, Color.White, colorScale);
			if (over != default(Color))
			{
				color = over;
			}
			Vector2 vector = Utils.DrawBorderStringMeasured(sb, txt, anchor + offset * (float)(1 + i), color, scale, 0.5f, 0.5f, -1);
			IngameOptions.valuePosition = anchor + offset * (float)(1 + i) + vector * new Vector2(0.5f, 0f);
			bool flag = new Rectangle((int)anchor.X - (int)vector.X / 2, (int)anchor.Y + (int)(offset.Y * (float)(1 + i)) - (int)vector.Y / 2, (int)vector.X, (int)vector.Y).Contains(new Point(Main.mouseX, Main.mouseY));
			if (!IngameOptions._canConsumeHover)
			{
				return false;
			}
			if (flag)
			{
				IngameOptions._canConsumeHover = false;
				return true;
			}
			return false;
		}

		// Token: 0x0600021E RID: 542 RVA: 0x0001BF10 File Offset: 0x0001A110
		public static Rectangle GetExpectedRectangleForNotification(int itemIndex, Vector2 anchor, Vector2 offset, int areaWidth)
		{
			return Utils.CenteredRectangle(anchor + offset * (float)(1 + itemIndex), new Vector2((float)areaWidth, offset.Y - 4f));
		}

		// Token: 0x0600021F RID: 543 RVA: 0x0001BF3C File Offset: 0x0001A13C
		public static bool DrawValue(SpriteBatch sb, string txt, int i, float scale, Color over = default(Color))
		{
			Color color = Color.Gray;
			Vector2 vector = FontAssets.MouseText.Value.MeasureString(txt) * scale;
			bool flag = new Rectangle((int)IngameOptions.valuePosition.X, (int)IngameOptions.valuePosition.Y - (int)vector.Y / 2, (int)vector.X, (int)vector.Y).Contains(new Point(Main.mouseX, Main.mouseY));
			if (flag)
			{
				color = Color.White;
			}
			if (over != default(Color))
			{
				color = over;
			}
			Utils.DrawBorderString(sb, txt, IngameOptions.valuePosition, color, scale, 0f, 0.5f, -1);
			IngameOptions.valuePosition.X = IngameOptions.valuePosition.X + vector.X;
			if (!IngameOptions._canConsumeHover)
			{
				return false;
			}
			if (flag)
			{
				IngameOptions._canConsumeHover = false;
				return true;
			}
			return false;
		}

		// Token: 0x06000220 RID: 544 RVA: 0x0001C014 File Offset: 0x0001A214
		public static float DrawValueBar(SpriteBatch sb, float scale, float perc, int lockState = 0, Utils.ColorLerpMethod colorMethod = null)
		{
			if (colorMethod == null)
			{
				colorMethod = new Utils.ColorLerpMethod(Utils.ColorLerp_BlackToWhite);
			}
			Texture2D value = TextureAssets.ColorBar.Value;
			Vector2 vector = new Vector2((float)value.Width, (float)value.Height) * scale;
			IngameOptions.valuePosition.X = IngameOptions.valuePosition.X - (float)((int)vector.X);
			Rectangle rectangle = new Rectangle((int)IngameOptions.valuePosition.X, (int)IngameOptions.valuePosition.Y - (int)vector.Y / 2, (int)vector.X, (int)vector.Y);
			Rectangle destinationRectangle = rectangle;
			sb.Draw(value, rectangle, Color.White);
			int num = 167;
			float num2 = (float)rectangle.X + 5f * scale;
			float num3 = (float)rectangle.Y + 4f * scale;
			for (float num4 = 0f; num4 < (float)num; num4 += 1f)
			{
				float percent = num4 / (float)num;
				sb.Draw(TextureAssets.ColorBlip.Value, new Vector2(num2 + num4 * scale, num3), null, colorMethod(percent), 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
			}
			rectangle.Inflate((int)(-5f * scale), 0);
			bool flag = rectangle.Contains(new Point(Main.mouseX, Main.mouseY));
			if (lockState == 2)
			{
				flag = false;
			}
			if (flag || lockState == 1)
			{
				sb.Draw(TextureAssets.ColorHighlight.Value, destinationRectangle, Main.OurFavoriteColor);
			}
			sb.Draw(TextureAssets.ColorSlider.Value, new Vector2(num2 + 167f * scale * perc, num3 + 4f * scale), null, Color.White, 0f, new Vector2(0.5f * (float)TextureAssets.ColorSlider.Width(), 0.5f * (float)TextureAssets.ColorSlider.Height()), scale, SpriteEffects.None, 0f);
			if (Main.mouseX >= rectangle.X && Main.mouseX <= rectangle.X + rectangle.Width)
			{
				IngameOptions.inBar = flag;
				return (float)(Main.mouseX - rectangle.X) / (float)rectangle.Width;
			}
			IngameOptions.inBar = false;
			if (rectangle.X >= Main.mouseX)
			{
				return 0f;
			}
			return 1f;
		}

		// Token: 0x040001C0 RID: 448
		public const int width = 670;

		// Token: 0x040001C1 RID: 449
		public const int height = 480;

		// Token: 0x040001C2 RID: 450
		public static float[] leftScale = new float[]
		{
			0.7f,
			0.7f,
			0.7f,
			0.7f,
			0.7f,
			0.7f,
			0.7f,
			0.7f,
			0.7f,
			0.7f
		};

		// Token: 0x040001C3 RID: 451
		public static float[] rightScale = new float[]
		{
			0.7f,
			0.7f,
			0.7f,
			0.7f,
			0.7f,
			0.7f,
			0.7f,
			0.7f,
			0.7f,
			0.7f,
			0.7f,
			0.7f,
			0.7f,
			0.7f,
			0.7f,
			0.7f,
			0.7f,
			0.7f,
			0.7f,
			0.7f
		};

		// Token: 0x040001C4 RID: 452
		private static Dictionary<int, int> _leftSideCategoryMapping = new Dictionary<int, int>
		{
			{
				0,
				0
			},
			{
				1,
				1
			},
			{
				2,
				2
			},
			{
				3,
				3
			}
		};

		// Token: 0x040001C5 RID: 453
		public static bool[] skipRightSlot = new bool[20];

		// Token: 0x040001C6 RID: 454
		public static int leftHover = -1;

		// Token: 0x040001C7 RID: 455
		public static int rightHover = -1;

		// Token: 0x040001C8 RID: 456
		public static int oldLeftHover = -1;

		// Token: 0x040001C9 RID: 457
		public static int oldRightHover = -1;

		// Token: 0x040001CA RID: 458
		public static int rightLock = -1;

		// Token: 0x040001CB RID: 459
		public static bool inBar;

		// Token: 0x040001CC RID: 460
		public static bool notBar;

		// Token: 0x040001CD RID: 461
		public static bool noSound;

		// Token: 0x040001CE RID: 462
		private static Rectangle _GUIHover;

		// Token: 0x040001CF RID: 463
		public static int category;

		// Token: 0x040001D0 RID: 464
		public static Vector2 valuePosition = Vector2.Zero;

		// Token: 0x040001D1 RID: 465
		private static string _mouseOverText;

		// Token: 0x040001D2 RID: 466
		private static bool _canConsumeHover;
	}
}

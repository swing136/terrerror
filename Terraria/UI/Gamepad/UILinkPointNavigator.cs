using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Tile_Entities;
using Terraria.GameContent.UI;
using Terraria.GameInput;
using Terraria.Testing;

namespace Terraria.UI.Gamepad
{
	// Token: 0x020002A1 RID: 673
	public class UILinkPointNavigator
	{
		// Token: 0x1700033E RID: 830
		// (get) Token: 0x0600229E RID: 8862 RVA: 0x00548CB8 File Offset: 0x00546EB8
		public static int CurrentPoint
		{
			get
			{
				return UILinkPointNavigator.Pages[UILinkPointNavigator.CurrentPage].CurrentPoint;
			}
		}

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x0600229F RID: 8863 RVA: 0x00548CD0 File Offset: 0x00546ED0
		public static bool Available
		{
			get
			{
				return Main.playerInventory || Main.ingameOptionsWindow || Main.player[Main.myPlayer].talkNPC != -1 || Main.player[Main.myPlayer].sign != -1 || Main.mapFullscreen || Main.clothesWindow || Main.MenuUI.IsVisible || Main.InGameUI.IsVisible;
			}
		}

		// Token: 0x060022A0 RID: 8864 RVA: 0x00548D37 File Offset: 0x00546F37
		public static void SuggestUsage(int PointID)
		{
			if (!UILinkPointNavigator.Points.ContainsKey(PointID))
			{
				return;
			}
			UILinkPointNavigator._suggestedPointID = new int?(PointID);
		}

		// Token: 0x060022A1 RID: 8865 RVA: 0x00548D54 File Offset: 0x00546F54
		public static void ConsumeSuggestion()
		{
			if (UILinkPointNavigator._suggestedPointID == null)
			{
				return;
			}
			int value = UILinkPointNavigator._suggestedPointID.Value;
			UILinkPointNavigator.ClearSuggestion();
			UILinkPointNavigator.CurrentPage = UILinkPointNavigator.Points[value].Page;
			UILinkPointNavigator.OverridePoint = value;
			UILinkPointNavigator.ProcessChanges();
			PlayerInput.Triggers.Current.UsedMovementKey = true;
		}

		// Token: 0x060022A2 RID: 8866 RVA: 0x00548DAE File Offset: 0x00546FAE
		public static void ClearSuggestion()
		{
			UILinkPointNavigator._suggestedPointID = null;
		}

		// Token: 0x060022A3 RID: 8867 RVA: 0x00548DBC File Offset: 0x00546FBC
		public static void GoToDefaultPage(int specialFlag = 0)
		{
			TileEntity tileEntity = Main.LocalPlayer.tileEntityAnchor.GetTileEntity();
			if (Main.MenuUI.IsVisible)
			{
				UILinkPointNavigator.CurrentPage = 1004;
				return;
			}
			if (Main.InGameUI.IsVisible || specialFlag == 1)
			{
				UILinkPointNavigator.CurrentPage = 1004;
				return;
			}
			if (Main.gameMenu)
			{
				UILinkPointNavigator.CurrentPage = 1000;
				return;
			}
			if (Main.ingameOptionsWindow)
			{
				UILinkPointNavigator.CurrentPage = 1001;
				return;
			}
			if (Main.CreativeMenu.Enabled)
			{
				UILinkPointNavigator.CurrentPage = 1005;
				return;
			}
			if (NewCraftingUI.Visible)
			{
				UILinkPointNavigator.CurrentPage = 24;
				return;
			}
			if (Main.hairWindow)
			{
				UILinkPointNavigator.CurrentPage = 12;
				return;
			}
			if (Main.clothesWindow)
			{
				UILinkPointNavigator.CurrentPage = 15;
				return;
			}
			if (Main.npcShop != 0)
			{
				UILinkPointNavigator.CurrentPage = 13;
				return;
			}
			if (Main.InGuideCraftMenu)
			{
				UILinkPointNavigator.CurrentPage = 0;
				return;
			}
			if (Main.InReforgeMenu)
			{
				UILinkPointNavigator.CurrentPage = 0;
				return;
			}
			if (Main.player[Main.myPlayer].chest != -1)
			{
				UILinkPointNavigator.CurrentPage = 4;
				return;
			}
			if (tileEntity is TEDisplayDoll)
			{
				UILinkPointNavigator.CurrentPage = 20;
				return;
			}
			if (tileEntity is TEHatRack)
			{
				UILinkPointNavigator.CurrentPage = 21;
				return;
			}
			if (Main.player[Main.myPlayer].talkNPC != -1 || Main.player[Main.myPlayer].sign != -1)
			{
				UILinkPointNavigator.CurrentPage = 1003;
				return;
			}
			UILinkPointNavigator.CurrentPage = 0;
		}

		// Token: 0x060022A4 RID: 8868 RVA: 0x00548F10 File Offset: 0x00547110
		public static void Update()
		{
			bool inUse = UILinkPointNavigator.InUse;
			UILinkPointNavigator.InUse = false;
			bool flag = true;
			if (flag)
			{
				InputMode currentInputMode = PlayerInput.CurrentInputMode;
				if (currentInputMode <= InputMode.Mouse && !Main.gameMenu)
				{
					flag = false;
				}
			}
			if (flag && PlayerInput.NavigatorRebindingLock > 0)
			{
				flag = false;
			}
			if (flag && !Main.gameMenu && !PlayerInput.UsingGamepadUI)
			{
				flag = false;
			}
			if (flag && !Main.gameMenu && PlayerInput.InBuildingMode)
			{
				flag = false;
			}
			if (flag && !Main.gameMenu && !UILinkPointNavigator.Available)
			{
				flag = false;
			}
			if (flag && Main.gameMenu && Main.MenuUI.IsVisible && Main.MenuUI.CurrentState != null && Main.MenuUI.CurrentState.NoGamepadSupport)
			{
				flag = false;
			}
			bool flag2 = false;
			UILinkPage uilinkPage;
			if (!UILinkPointNavigator.Pages.TryGetValue(UILinkPointNavigator.CurrentPage, out uilinkPage))
			{
				flag2 = true;
			}
			else if (!uilinkPage.IsValid())
			{
				flag2 = true;
			}
			if (flag2)
			{
				UILinkPointNavigator.GoToDefaultPage(0);
				UILinkPointNavigator.ProcessChanges();
				flag = false;
			}
			if (inUse != flag)
			{
				if (!flag)
				{
					uilinkPage.Leave();
					UILinkPointNavigator.GoToDefaultPage(0);
					UILinkPointNavigator.ProcessChanges();
				}
				else
				{
					UILinkPointNavigator.GoToDefaultPage(0);
					UILinkPointNavigator.ProcessChanges();
					UILinkPointNavigator.ConsumeSuggestion();
					uilinkPage.Enter();
				}
				if (flag)
				{
					if (!PlayerInput.SteamDeckIsUsed || PlayerInput.PreventCursorModeSwappingToGamepad)
					{
						Main.player[Main.myPlayer].releaseInventory = false;
					}
					Main.player[Main.myPlayer].releaseUseTile = false;
					PlayerInput.LockGamepadTileUseButton = true;
				}
				if (!Main.gameMenu)
				{
					if (flag)
					{
						PlayerInput.NavigatorCachePosition();
					}
					else
					{
						PlayerInput.NavigatorUnCachePosition();
					}
				}
			}
			UILinkPointNavigator.ClearSuggestion();
			if (!flag)
			{
				return;
			}
			UILinkPointNavigator.InUse = true;
			UILinkPointNavigator.OverridePoint = -1;
			if (UILinkPointNavigator.PageLeftCD > 0)
			{
				UILinkPointNavigator.PageLeftCD--;
			}
			if (UILinkPointNavigator.PageRightCD > 0)
			{
				UILinkPointNavigator.PageRightCD--;
			}
			Vector2 navigatorDirections = PlayerInput.Triggers.Current.GetNavigatorDirections();
			object obj = PlayerInput.Triggers.Current.HotbarMinus && !PlayerInput.Triggers.Current.HotbarPlus;
			bool flag3 = PlayerInput.Triggers.Current.HotbarPlus && !PlayerInput.Triggers.Current.HotbarMinus;
			object obj2 = obj;
			if (obj2 == null)
			{
				UILinkPointNavigator.PageLeftCD = 0;
			}
			if (!flag3)
			{
				UILinkPointNavigator.PageRightCD = 0;
			}
			object obj3 = obj2 != null && UILinkPointNavigator.PageLeftCD == 0;
			flag3 = (flag3 && UILinkPointNavigator.PageRightCD == 0);
			if (UILinkPointNavigator.LastInput.X != navigatorDirections.X)
			{
				UILinkPointNavigator.XCooldown = 0;
			}
			if (UILinkPointNavigator.LastInput.Y != navigatorDirections.Y)
			{
				UILinkPointNavigator.YCooldown = 0;
			}
			if (UILinkPointNavigator.XCooldown > 0)
			{
				UILinkPointNavigator.XCooldown--;
			}
			if (UILinkPointNavigator.YCooldown > 0)
			{
				UILinkPointNavigator.YCooldown--;
			}
			UILinkPointNavigator.LastInput = navigatorDirections;
			object obj4 = obj3;
			if (obj4 != null)
			{
				UILinkPointNavigator.PageLeftCD = 16;
			}
			if (flag3)
			{
				UILinkPointNavigator.PageRightCD = 16;
			}
			UILinkPointNavigator.Pages[UILinkPointNavigator.CurrentPage].Update();
			int num = 10;
			if (!Main.gameMenu && Main.playerInventory && !Main.ingameOptionsWindow && !Main.inFancyUI && (UILinkPointNavigator.CurrentPage == 0 || UILinkPointNavigator.CurrentPage == 4 || UILinkPointNavigator.CurrentPage == 2 || UILinkPointNavigator.CurrentPage == 1 || UILinkPointNavigator.CurrentPage == 20 || UILinkPointNavigator.CurrentPage == 21))
			{
				num = PlayerInput.CurrentProfile.InventoryMoveCD;
			}
			if (navigatorDirections.X == -1f && UILinkPointNavigator.XCooldown == 0)
			{
				UILinkPointNavigator.XCooldown = num;
				UILinkPointNavigator.Pages[UILinkPointNavigator.CurrentPage].TravelLeft();
			}
			if (navigatorDirections.X == 1f && UILinkPointNavigator.XCooldown == 0)
			{
				UILinkPointNavigator.XCooldown = num;
				UILinkPointNavigator.Pages[UILinkPointNavigator.CurrentPage].TravelRight();
			}
			if (navigatorDirections.Y == -1f && UILinkPointNavigator.YCooldown == 0)
			{
				UILinkPointNavigator.YCooldown = num;
				UILinkPointNavigator.Pages[UILinkPointNavigator.CurrentPage].TravelUp();
			}
			if (navigatorDirections.Y == 1f && UILinkPointNavigator.YCooldown == 0)
			{
				UILinkPointNavigator.YCooldown = num;
				UILinkPointNavigator.Pages[UILinkPointNavigator.CurrentPage].TravelDown();
			}
			UILinkPointNavigator.XCooldown = (UILinkPointNavigator.YCooldown = Math.Max(UILinkPointNavigator.XCooldown, UILinkPointNavigator.YCooldown));
			if (obj4 != null)
			{
				UILinkPointNavigator.Pages[UILinkPointNavigator.CurrentPage].SwapPageLeft();
			}
			if (flag3)
			{
				UILinkPointNavigator.Pages[UILinkPointNavigator.CurrentPage].SwapPageRight();
			}
			if (PlayerInput.Triggers.Current.UsedMovementKey)
			{
				Vector2 position = UILinkPointNavigator.Points[UILinkPointNavigator.CurrentPoint].Position;
				Vector2 value = new Vector2((float)PlayerInput.MouseX, (float)PlayerInput.MouseY);
				float amount = 0.3f;
				if (PlayerInput.InvisibleGamepadInMenus)
				{
					amount = 1f;
				}
				Vector2 vector = Vector2.Lerp(value, position, amount);
				if (Main.gameMenu)
				{
					if (Math.Abs(vector.X - position.X) <= 5f)
					{
						vector.X = position.X;
					}
					if (Math.Abs(vector.Y - position.Y) <= 5f)
					{
						vector.Y = position.Y;
					}
				}
				PlayerInput.MouseX = (int)vector.X;
				PlayerInput.MouseY = (int)vector.Y;
			}
			UILinkPointNavigator.ResetFlagsEnd();
			if (DebugOptions.DrawLinkPoints)
			{
				UILinkPointNavigator.DrawLinks();
			}
		}

		// Token: 0x060022A5 RID: 8869 RVA: 0x0054940B File Offset: 0x0054760B
		public static void ResetFlagsEnd()
		{
			UILinkPointNavigator.Shortcuts.OPTIONS_BUTTON_SPECIALFEATURE = 0;
			UILinkPointNavigator.Shortcuts.BackButtonLock = false;
			UILinkPointNavigator.Shortcuts.BackButtonCommand = 0;
		}

		// Token: 0x060022A6 RID: 8870 RVA: 0x00549420 File Offset: 0x00547620
		public static string GetInstructions()
		{
			UILinkPage uilinkPage = UILinkPointNavigator.Pages[UILinkPointNavigator.CurrentPage];
			UILinkPoint uilinkPoint = UILinkPointNavigator.Points[UILinkPointNavigator.CurrentPoint];
			if (UILinkPointNavigator._suggestedPointID != null)
			{
				UILinkPointNavigator.SwapToSuggestion();
				uilinkPoint = UILinkPointNavigator.Points[UILinkPointNavigator._suggestedPointID.Value];
				uilinkPage = UILinkPointNavigator.Pages[uilinkPoint.Page];
				UILinkPointNavigator.CurrentPage = uilinkPage.ID;
				uilinkPage.CurrentPoint = UILinkPointNavigator._suggestedPointID.Value;
			}
			string text = uilinkPage.SpecialInteractions();
			if ((PlayerInput.SettingsForUI.CurrentCursorMode == CursorMode.Gamepad && PlayerInput.Triggers.Current.UsedMovementKey && UILinkPointNavigator.InUse) || UILinkPointNavigator._suggestedPointID != null)
			{
				text += uilinkPoint.SpecialInteractions();
			}
			text += uilinkPage.SpecialInteractionsLate();
			UILinkPointNavigator.ConsumeSuggestionSwap();
			return text;
		}

		// Token: 0x060022A7 RID: 8871 RVA: 0x005494F5 File Offset: 0x005476F5
		public static void SwapToSuggestion()
		{
			UILinkPointNavigator._preSuggestionPoint = new int?(UILinkPointNavigator.CurrentPoint);
		}

		// Token: 0x060022A8 RID: 8872 RVA: 0x00549508 File Offset: 0x00547708
		public static void ConsumeSuggestionSwap()
		{
			if (UILinkPointNavigator._preSuggestionPoint != null)
			{
				int value = UILinkPointNavigator._preSuggestionPoint.Value;
				UILinkPointNavigator.CurrentPage = UILinkPointNavigator.Points[value].Page;
				UILinkPointNavigator.Pages[UILinkPointNavigator.CurrentPage].CurrentPoint = value;
			}
			UILinkPointNavigator._preSuggestionPoint = null;
		}

		// Token: 0x060022A9 RID: 8873 RVA: 0x00549561 File Offset: 0x00547761
		public static void ForceMovementCooldown(int time)
		{
			UILinkPointNavigator.LastInput = PlayerInput.Triggers.Current.GetNavigatorDirections();
			UILinkPointNavigator.XCooldown = time;
			UILinkPointNavigator.YCooldown = time;
		}

		// Token: 0x060022AA RID: 8874 RVA: 0x00549583 File Offset: 0x00547783
		public static void SetPosition(int ID, Vector2 Position)
		{
			UILinkPointNavigator.Points[ID].Position = Position * Main.UIScale;
		}

		// Token: 0x060022AB RID: 8875 RVA: 0x005495A0 File Offset: 0x005477A0
		public static Vector2 GetPosition(int ID)
		{
			UILinkPoint uilinkPoint;
			Vector2 value;
			if (!UILinkPointNavigator.Points.TryGetValue(ID, out uilinkPoint))
			{
				value = Vector2.Zero;
			}
			else
			{
				value = uilinkPoint.Position;
			}
			if (value == Vector2.Zero)
			{
				if (ID >= 180 && ID <= 184)
				{
					value = UILinkPointNavigator.GetPosition(ID - 180 + 100);
				}
				else if (ID >= 185 && ID <= 189)
				{
					value = UILinkPointNavigator.GetPosition(ID - 185 + 110);
				}
			}
			return value / Main.UIScale;
		}

		// Token: 0x060022AC RID: 8876 RVA: 0x00549628 File Offset: 0x00547828
		public static void RegisterPage(UILinkPage page, int ID, bool automatedDefault = true)
		{
			if (automatedDefault)
			{
				page.DefaultPoint = page.LinkMap.Keys.First<int>();
			}
			page.CurrentPoint = page.DefaultPoint;
			page.ID = ID;
			UILinkPointNavigator.Pages.Add(page.ID, page);
			foreach (KeyValuePair<int, UILinkPoint> keyValuePair in page.LinkMap)
			{
				keyValuePair.Value.SetPage(ID);
				UILinkPointNavigator.Points.Add(keyValuePair.Key, keyValuePair.Value);
			}
		}

		// Token: 0x060022AD RID: 8877 RVA: 0x005496D8 File Offset: 0x005478D8
		public static void ChangePage(int PageID)
		{
			if (UILinkPointNavigator.Pages.ContainsKey(PageID) && UILinkPointNavigator.Pages[PageID].CanEnter())
			{
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
				UILinkPointNavigator.CurrentPage = PageID;
				UILinkPointNavigator.ProcessChanges();
			}
		}

		// Token: 0x060022AE RID: 8878 RVA: 0x00549724 File Offset: 0x00547924
		public static void ChangePoint(int PointID)
		{
			if (UILinkPointNavigator.Points.ContainsKey(PointID))
			{
				UILinkPointNavigator.CurrentPage = UILinkPointNavigator.Points[PointID].Page;
				UILinkPointNavigator.OverridePoint = PointID;
				UILinkPointNavigator.ProcessChanges();
			}
		}

		// Token: 0x060022AF RID: 8879 RVA: 0x00549754 File Offset: 0x00547954
		public static void ProcessChanges()
		{
			UILinkPage uilinkPage = UILinkPointNavigator.Pages[UILinkPointNavigator.OldPage];
			if (UILinkPointNavigator.OldPage != UILinkPointNavigator.CurrentPage)
			{
				uilinkPage.Leave();
				if (!UILinkPointNavigator.Pages.TryGetValue(UILinkPointNavigator.CurrentPage, out uilinkPage))
				{
					UILinkPointNavigator.GoToDefaultPage(0);
					UILinkPointNavigator.ProcessChanges();
					UILinkPointNavigator.OverridePoint = -1;
				}
				uilinkPage.CurrentPoint = uilinkPage.DefaultPoint;
				uilinkPage.Enter();
				uilinkPage.Update();
				UILinkPointNavigator.OldPage = UILinkPointNavigator.CurrentPage;
			}
			if (UILinkPointNavigator.OverridePoint != -1 && uilinkPage.LinkMap.ContainsKey(UILinkPointNavigator.OverridePoint))
			{
				uilinkPage.CurrentPoint = UILinkPointNavigator.OverridePoint;
			}
		}

		// Token: 0x060022B0 RID: 8880 RVA: 0x005497F0 File Offset: 0x005479F0
		private static void DrawLinks()
		{
			UILinkPoint item;
			if (!UILinkPointNavigator.Points.TryGetValue(UILinkPointNavigator.CurrentPoint, out item))
			{
				return;
			}
			UILinkPointNavigator._visited.Clear();
			UILinkPointNavigator._visited.Add(item);
			UILinkPointNavigator._queue.Clear();
			UILinkPointNavigator._queue.Enqueue(item);
			while (UILinkPointNavigator._queue.Any<UILinkPoint>())
			{
				UILinkPoint uilinkPoint = UILinkPointNavigator._queue.Dequeue();
				UILinkPointNavigator.DrawLink(uilinkPoint, uilinkPoint.Up, new Vector2(0f, -1f), new Color(120, 0, 20), new Color(255, 0, 255));
				UILinkPointNavigator.DrawLink(uilinkPoint, uilinkPoint.Down, new Vector2(0f, 1f), new Color(0, 0, 255), new Color(0, 255, 255));
				UILinkPointNavigator.DrawLink(uilinkPoint, uilinkPoint.Left, new Vector2(-1f, 0f), new Color(0, 100, 0), new Color(50, 205, 50));
				UILinkPointNavigator.DrawLink(uilinkPoint, uilinkPoint.Right, new Vector2(1f, 0f), new Color(100, 100, 0), new Color(255, 215, 0));
			}
		}

		// Token: 0x060022B1 RID: 8881 RVA: 0x0054992C File Offset: 0x00547B2C
		private static void DrawLink(UILinkPoint src, int targetId, Vector2 dir, Color colorStart, Color colorEnd)
		{
			UILinkPoint uilinkPoint;
			if (!UILinkPointNavigator.Points.TryGetValue(targetId, out uilinkPoint) || uilinkPoint.Position == Vector2.Zero)
			{
				return;
			}
			if (UILinkPointNavigator._visited.Add(uilinkPoint))
			{
				UILinkPointNavigator._queue.Enqueue(uilinkPoint);
			}
			Vector2 vector = dir.RotatedBy(1.5707963267948966, default(Vector2));
			Vector2 vector2 = src.Position / Main.UIScale + vector * 2f;
			Vector2 vector3 = uilinkPoint.Position / Main.UIScale + vector * 2f;
			if (Vector2.Dot(vector3 - vector2, dir) < 0f)
			{
				DebugVisualizer.UI.AddLine(vector2, vector2 += (vector + dir * 2f) * 2f * 2f, colorStart, default(Color), 1, 1f);
				DebugVisualizer.UI.AddLine(vector3, vector3 += (vector - dir * 2f) * 2f * 2f, colorEnd, default(Color), 1, 1f);
			}
			DebugVisualizer.UI.AddLine(vector2, vector3, colorStart, colorEnd, 1, 1f);
		}

		// Token: 0x04001C97 RID: 7319
		public static Dictionary<int, UILinkPage> Pages = new Dictionary<int, UILinkPage>();

		// Token: 0x04001C98 RID: 7320
		public static Dictionary<int, UILinkPoint> Points = new Dictionary<int, UILinkPoint>();

		// Token: 0x04001C99 RID: 7321
		public static int CurrentPage = 1000;

		// Token: 0x04001C9A RID: 7322
		public static int OldPage = 1000;

		// Token: 0x04001C9B RID: 7323
		private static int XCooldown;

		// Token: 0x04001C9C RID: 7324
		private static int YCooldown;

		// Token: 0x04001C9D RID: 7325
		private static Vector2 LastInput;

		// Token: 0x04001C9E RID: 7326
		private static int PageLeftCD;

		// Token: 0x04001C9F RID: 7327
		private static int PageRightCD;

		// Token: 0x04001CA0 RID: 7328
		public static bool InUse;

		// Token: 0x04001CA1 RID: 7329
		public static int OverridePoint = -1;

		// Token: 0x04001CA2 RID: 7330
		private static int? _suggestedPointID;

		// Token: 0x04001CA3 RID: 7331
		private static int? _preSuggestionPoint;

		// Token: 0x04001CA4 RID: 7332
		private static HashSet<UILinkPoint> _visited = new HashSet<UILinkPoint>();

		// Token: 0x04001CA5 RID: 7333
		private static Queue<UILinkPoint> _queue = new Queue<UILinkPoint>();

		// Token: 0x020002A2 RID: 674
		public static class Shortcuts
		{
			// Token: 0x04001CA6 RID: 7334
			public static int NPCS_IconsPerColumn = 100;

			// Token: 0x04001CA7 RID: 7335
			public static int NPCS_IconsTotal = 0;

			// Token: 0x04001CA8 RID: 7336
			public static int NPCS_HoveredBanner = -2;

			// Token: 0x04001CA9 RID: 7337
			public static int NPCS_SelectedNPC = -2;

			// Token: 0x04001CAA RID: 7338
			public static bool NPCS_IconsDisplay = false;

			// Token: 0x04001CAB RID: 7339
			public static int CRAFT_IconsPerRow = 100;

			// Token: 0x04001CAC RID: 7340
			public static int CRAFT_IconsPerColumn = 100;

			// Token: 0x04001CAD RID: 7341
			public static int CRAFT_CurrentIngredientsCount = 0;

			// Token: 0x04001CAE RID: 7342
			public static int CRAFT_CurrentRecipeBig = 0;

			// Token: 0x04001CAF RID: 7343
			public static int CRAFT_CurrentRecipeSmall = 0;

			// Token: 0x04001CB0 RID: 7344
			public static int NewCraftingUI_MaterialIndex = 0;

			// Token: 0x04001CB1 RID: 7345
			public static bool NPCCHAT_ButtonsNew = false;

			// Token: 0x04001CB2 RID: 7346
			public static int NPCCHAT_ButtonsCount = 1;

			// Token: 0x04001CB3 RID: 7347
			public static bool NPCCHAT_ButtonsLeft = false;

			// Token: 0x04001CB4 RID: 7348
			public static bool NPCCHAT_ButtonsMiddle = false;

			// Token: 0x04001CB5 RID: 7349
			public static bool NPCCHAT_ButtonsRight = false;

			// Token: 0x04001CB6 RID: 7350
			public static bool NPCCHAT_ButtonsRight2 = false;

			// Token: 0x04001CB7 RID: 7351
			public static int INGAMEOPTIONS_BUTTONS_LEFT = 0;

			// Token: 0x04001CB8 RID: 7352
			public static int INGAMEOPTIONS_BUTTONS_RIGHT = 0;

			// Token: 0x04001CB9 RID: 7353
			public static bool ItemSlotShouldHighlightAsSelected = false;

			// Token: 0x04001CBA RID: 7354
			public static bool ItemSlotShouldHighlightAsPreviouslySelected = false;

			// Token: 0x04001CBB RID: 7355
			public static int OPTIONS_BUTTON_SPECIALFEATURE;

			// Token: 0x04001CBC RID: 7356
			public static int BackButtonCommand;

			// Token: 0x04001CBD RID: 7357
			public static bool BackButtonInUse = false;

			// Token: 0x04001CBE RID: 7358
			public static bool BackButtonLock;

			// Token: 0x04001CBF RID: 7359
			public static int FANCYUI_HIGHEST_INDEX = 1;

			// Token: 0x04001CC0 RID: 7360
			public static int FANCYUI_SPECIAL_INSTRUCTIONS = 0;

			// Token: 0x04001CC1 RID: 7361
			public static int INFOACCCOUNT = 0;

			// Token: 0x04001CC2 RID: 7362
			public static int BUILDERACCCOUNT = 0;

			// Token: 0x04001CC3 RID: 7363
			public static int BUFFS_PER_COLUMN = 0;

			// Token: 0x04001CC4 RID: 7364
			public static int BUFFS_DRAWN = 0;

			// Token: 0x04001CC5 RID: 7365
			public static int INV_MOVE_OPTION_CD = 0;
		}
	}
}

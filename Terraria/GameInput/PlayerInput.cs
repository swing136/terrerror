using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.UI;
using Terraria.GameContent.UI.Chat;
using Terraria.GameContent.UI.States;
using Terraria.ID;
using Terraria.Localization;
using Terraria.Social;
using Terraria.Testing;
using Terraria.Testing.Cloning;
using Terraria.UI;
using Terraria.UI.Gamepad;

namespace Terraria.GameInput
{
	// Token: 0x0200015A RID: 346
	public class PlayerInput
	{
		// Token: 0x14000018 RID: 24
		// (add) Token: 0x06001BB6 RID: 7094 RVA: 0x0051E9F8 File Offset: 0x0051CBF8
		// (remove) Token: 0x06001BB7 RID: 7095 RVA: 0x0051EA2C File Offset: 0x0051CC2C
		public static event Action OnBindingChange;

		// Token: 0x14000019 RID: 25
		// (add) Token: 0x06001BB8 RID: 7096 RVA: 0x0051EA60 File Offset: 0x0051CC60
		// (remove) Token: 0x06001BB9 RID: 7097 RVA: 0x0051EA94 File Offset: 0x0051CC94
		public static event Action OnActionableInput;

		// Token: 0x06001BBA RID: 7098 RVA: 0x0051EAC7 File Offset: 0x0051CCC7
		public static void ListenFor(string triggerName, InputMode inputmode)
		{
			PlayerInput._listeningTrigger = triggerName;
			PlayerInput._listeningInputMode = inputmode;
		}

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x06001BBB RID: 7099 RVA: 0x0051EAD5 File Offset: 0x0051CCD5
		public static string ListeningTrigger
		{
			get
			{
				return PlayerInput._listeningTrigger;
			}
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x06001BBC RID: 7100 RVA: 0x0051EADC File Offset: 0x0051CCDC
		public static bool CurrentlyRebinding
		{
			get
			{
				return PlayerInput._listeningTrigger != null;
			}
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06001BBD RID: 7101 RVA: 0x0051EAE8 File Offset: 0x0051CCE8
		public static bool InvisibleGamepadInMenus
		{
			get
			{
				return !PlayerInput.ControllerHousingCursorActive && (((Main.gameMenu || Main.ingameOptionsWindow || Main.playerInventory || Main.player[Main.myPlayer].talkNPC != -1 || Main.player[Main.myPlayer].sign != -1 || Main.InGameUI.CurrentState != null) && !PlayerInput._InBuildingMode && Main.InvisibleCursorForGamepad) || (PlayerInput.CursorIsBusy && !PlayerInput._InBuildingMode));
			}
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06001BBE RID: 7102 RVA: 0x0051EB6F File Offset: 0x0051CD6F
		public static PlayerInputProfile CurrentProfile
		{
			get
			{
				return PlayerInput._currentProfile;
			}
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06001BBF RID: 7103 RVA: 0x0051EB76 File Offset: 0x0051CD76
		public static KeyConfiguration ProfileGamepadUI
		{
			get
			{
				return PlayerInput.CurrentProfile.InputModes[InputMode.XBoxGamepadUI];
			}
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06001BC0 RID: 7104 RVA: 0x0051EB88 File Offset: 0x0051CD88
		// (set) Token: 0x06001BC1 RID: 7105 RVA: 0x0051EB90 File Offset: 0x0051CD90
		public static InputMode CurrentInputMode
		{
			get
			{
				return PlayerInput._inputMode;
			}
			set
			{
				bool usingGamepad = PlayerInput.UsingGamepad;
				if (DebugOptions.ForceGamepad && usingGamepad && value != InputMode.XBoxGamepad && value != InputMode.XBoxGamepadUI)
				{
					return;
				}
				PlayerInput._inputMode = value;
				if (PlayerInput.UsingGamepad != usingGamepad && PlayerInput.OnBindingChange != null)
				{
					PlayerInput.OnBindingChange();
				}
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06001BC2 RID: 7106 RVA: 0x0051EBD4 File Offset: 0x0051CDD4
		public static bool UsingGamepad
		{
			get
			{
				return PlayerInput.CurrentInputMode == InputMode.XBoxGamepad || PlayerInput.CurrentInputMode == InputMode.XBoxGamepadUI;
			}
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x06001BC3 RID: 7107 RVA: 0x0051EBE8 File Offset: 0x0051CDE8
		public static bool UsingGamepadUI
		{
			get
			{
				return PlayerInput.CurrentInputMode == InputMode.XBoxGamepadUI;
			}
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06001BC4 RID: 7108 RVA: 0x0051EBF4 File Offset: 0x0051CDF4
		public static bool IgnoreMouseInterface
		{
			get
			{
				if (Main.LocalPlayer.UsingOrReusingItem && !PlayerInput.UsingGamepad && !Main.gamePaused)
				{
					return true;
				}
				bool flag = PlayerInput.UsingGamepad && !UILinkPointNavigator.Available;
				return (!flag || !PlayerInput.SteamDeckIsUsed || PlayerInput.SettingsForUI.CurrentCursorMode != CursorMode.Mouse || Main.mouseRight) && flag;
			}
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06001BC5 RID: 7109 RVA: 0x0051EC4B File Offset: 0x0051CE4B
		public static bool SteamDeckIsUsed
		{
			get
			{
				return PlayerInput.UseSteamDeckIfPossible;
			}
		}

		// Token: 0x06001BC6 RID: 7110 RVA: 0x0051EC54 File Offset: 0x0051CE54
		private static bool InvalidateKeyboardSwap()
		{
			if (PlayerInput._invalidatorCheck.Length == 0)
			{
				return false;
			}
			string text = "";
			List<Keys> pressedKeys = PlayerInput.GetPressedKeys();
			for (int i = 0; i < pressedKeys.Count; i++)
			{
				text = text + pressedKeys[i] + ", ";
			}
			if (text == PlayerInput._invalidatorCheck)
			{
				return true;
			}
			PlayerInput._invalidatorCheck = "";
			return false;
		}

		// Token: 0x06001BC7 RID: 7111 RVA: 0x0051ECC0 File Offset: 0x0051CEC0
		public static void ResetInputsOnActiveStateChange()
		{
			bool allowInputProcessing = FocusHelper.AllowInputProcessing;
			if (PlayerInput._lastActivityState != allowInputProcessing)
			{
				PlayerInput.MouseInfo = default(MouseState);
				PlayerInput.MouseInfoOld = default(MouseState);
				Main.keyState = Keyboard.GetState();
				Main.inputText = Keyboard.GetState();
				Main.oldInputText = Keyboard.GetState();
				Main.keyCount = 0;
				PlayerInput.Triggers.Reset();
				PlayerInput.Triggers.Reset();
				string text = "";
				List<Keys> pressedKeys = PlayerInput.GetPressedKeys();
				for (int i = 0; i < pressedKeys.Count; i++)
				{
					text = text + pressedKeys[i] + ", ";
				}
				PlayerInput._invalidatorCheck = text;
			}
			PlayerInput._lastActivityState = allowInputProcessing;
		}

		// Token: 0x06001BC8 RID: 7112 RVA: 0x0051ED70 File Offset: 0x0051CF70
		public static List<Keys> GetPressedKeys()
		{
			List<Keys> list = Main.keyState.GetPressedKeys().ToList<Keys>();
			for (int i = list.Count - 1; i >= 0; i--)
			{
				Keys keys = list[i];
				if (keys == Keys.None || keys == Keys.Kanji || PlayerInput.IsImeStateKeycode(keys))
				{
					list.RemoveAt(i);
				}
			}
			return list;
		}

		// Token: 0x06001BC9 RID: 7113 RVA: 0x0051EDC0 File Offset: 0x0051CFC0
		private static bool IsImeStateKeycode(Keys k)
		{
			return k >= (Keys)240 && k <= Keys.Pa1;
		}

		// Token: 0x06001BCA RID: 7114 RVA: 0x0051EDD8 File Offset: 0x0051CFD8
		internal static void AddInputSnapshotComponents()
		{
			StateSnapshot.Input.AddRef<TriggersPack>("PlayerInput.Triggers", () => PlayerInput.Triggers, delegate(TriggersPack v)
			{
				PlayerInput.Triggers = v;
			});
			StateSnapshot.Input.AddVal<int>("PlayerInput.MouseX", () => PlayerInput.MouseX, delegate(int v)
			{
				PlayerInput.MouseX = v;
			});
			StateSnapshot.Input.AddVal<int>("PlayerInput.MouseY", () => PlayerInput.MouseY, delegate(int v)
			{
				PlayerInput.MouseY = v;
			});
			StateSnapshot.Input.AddVal<int>("PlayerInput.ScrollWheelDelta", () => PlayerInput.ScrollWheelDelta, delegate(int v)
			{
				PlayerInput.ScrollWheelDelta = v;
			});
			StateSnapshot.Input.AddVal<int>("PlayerInput.ScrollWheelDeltaForUI", () => PlayerInput.ScrollWheelDeltaForUI, delegate(int v)
			{
				PlayerInput.ScrollWheelDeltaForUI = v;
			});
			StateSnapshot.Input.AddVal<Vector2>("PlayerInput.GamepadThumbstickLeft", () => PlayerInput.GamepadThumbstickLeft, delegate(Vector2 v)
			{
				PlayerInput.GamepadThumbstickLeft = v;
			});
			StateSnapshot.Input.AddVal<Vector2>("PlayerInput.GamepadThumbstickRight", () => PlayerInput.GamepadThumbstickRight, delegate(Vector2 v)
			{
				PlayerInput.GamepadThumbstickRight = v;
			});
			StateSnapshot.Input.AddVal<bool>("PlayerInput.GrappleAndInteractAreShared", () => PlayerInput.GrappleAndInteractAreShared, delegate(bool v)
			{
				PlayerInput.GrappleAndInteractAreShared = v;
			});
			StateSnapshot.Input.AddVal<bool>("PlayerInput.WritingText", () => PlayerInput.WritingText, delegate(bool v)
			{
				PlayerInput.WritingText = v;
			});
			StateSnapshot.Input.AddRef<List<string>>("PlayerInput.MouseKeys", () => PlayerInput.MouseKeys, delegate(List<string> v)
			{
				PlayerInput.MouseKeys = v;
			});
			StateSnapshot.Input.AddRef<List<string>>("PlayerInput._buttonsLocked", () => PlayerInput._buttonsLocked, delegate(List<string> v)
			{
				PlayerInput._buttonsLocked = v;
			});
			StateSnapshot.Input.AddVal<InputMode>("PlayerInput._inputMode", () => PlayerInput._inputMode, delegate(InputMode v)
			{
				PlayerInput._inputMode = v;
			});
			StateSnapshot.Input.AddVal<bool>("PlayerInput._InBuildingMode", () => PlayerInput._InBuildingMode, delegate(bool v)
			{
				PlayerInput._InBuildingMode = v;
			});
			StateSnapshot.Input.AddVal<int>("PlayerInput._UIPointForBuildingMode", () => PlayerInput._UIPointForBuildingMode, delegate(int v)
			{
				PlayerInput._UIPointForBuildingMode = v;
			});
			StateSnapshot.Input.AddVal<bool>("PlayerInput.LockGamepadTileUseButton", () => PlayerInput.LockGamepadTileUseButton, delegate(bool v)
			{
				PlayerInput.LockGamepadTileUseButton = v;
			});
			StateSnapshot.Input.AddRef<int[]>("PlayerInput.DpadSnapCooldown", () => PlayerInput.DpadSnapCooldown, delegate(int[] v)
			{
				PlayerInput.DpadSnapCooldown = v;
			});
			StateSnapshot.Input.AddRef<SmartSelectGamepadPointer>("PlayerInput.smartSelectPointer", () => PlayerInput.smartSelectPointer, delegate(SmartSelectGamepadPointer v)
			{
				PlayerInput.smartSelectPointer = v;
			});
			StateSnapshot.Input.AddVal<Vector2>("PlayerInput.HousingMouseOffset", () => PlayerInput.HousingMouseOffset, delegate(Vector2 v)
			{
				PlayerInput.HousingMouseOffset = v;
			});
			StateSnapshot.Input.AddVal<PlayerInput.FastUseItemMemory>("PlayerInput._fastUseMemory", () => PlayerInput._fastUseMemory, delegate(PlayerInput.FastUseItemMemory v)
			{
				PlayerInput._fastUseMemory = v;
			});
			StateSnapshot.Input.AddVal<bool>("PlayerInput.MiscSettingsTEMP.HotbarRadialShouldBeUsed", () => PlayerInput.MiscSettingsTEMP.HotbarRadialShouldBeUsed, delegate(bool v)
			{
				PlayerInput.MiscSettingsTEMP.HotbarRadialShouldBeUsed = v;
			});
			PlayerInput.SettingsForUI.AddInputSnapshotComponents();
		}

		// Token: 0x06001BCB RID: 7115 RVA: 0x0051F3EE File Offset: 0x0051D5EE
		public static void TryEnteringFastUseModeForInventorySlot(int inventorySlot)
		{
			PlayerInput._fastUseMemory.TryStartForItemSlot(Main.LocalPlayer, inventorySlot);
		}

		// Token: 0x06001BCC RID: 7116 RVA: 0x0051F401 File Offset: 0x0051D601
		public static void TryEnteringFastUseModeForMouseItem()
		{
			PlayerInput._fastUseMemory.TryStartForMouse(Main.LocalPlayer);
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06001BCD RID: 7117 RVA: 0x0051F413 File Offset: 0x0051D613
		public static bool ShouldFastUseItem
		{
			get
			{
				return PlayerInput._fastUseMemory.CanFastUse();
			}
		}

		// Token: 0x06001BCE RID: 7118 RVA: 0x0051F41F File Offset: 0x0051D61F
		public static void TryEndingFastUse()
		{
			PlayerInput._fastUseMemory.EndFastUse();
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06001BCF RID: 7119 RVA: 0x0051F42B File Offset: 0x0051D62B
		public static bool InBuildingMode
		{
			get
			{
				return PlayerInput._InBuildingMode;
			}
		}

		// Token: 0x06001BD0 RID: 7120 RVA: 0x0051F434 File Offset: 0x0051D634
		public static void EnterBuildingMode()
		{
			if (Main.LocalPlayer.UsingOrReusingItem)
			{
				return;
			}
			SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
			PlayerInput._InBuildingMode = true;
			PlayerInput._UIPointForBuildingMode = UILinkPointNavigator.CurrentPoint;
			if (Main.mouseItem.IsAir)
			{
				int uipointForBuildingMode = PlayerInput._UIPointForBuildingMode;
				if (uipointForBuildingMode < 50 && uipointForBuildingMode >= 0 && Main.player[Main.myPlayer].inventory[uipointForBuildingMode].stack > 0)
				{
					Utils.Swap<Item>(ref Main.mouseItem, ref Main.player[Main.myPlayer].inventory[uipointForBuildingMode]);
				}
			}
		}

		// Token: 0x06001BD1 RID: 7121 RVA: 0x0051F4C8 File Offset: 0x0051D6C8
		public static void ExitBuildingMode(bool quiet = false)
		{
			if (!quiet)
			{
				SoundEngine.PlaySound(11, -1, -1, 1, 1f, 0f);
			}
			PlayerInput._InBuildingMode = false;
			if (PlayerInput.UsingGamepad)
			{
				Main.LocalPlayer.mouseInterface = true;
			}
			UILinkPointNavigator.ChangePoint(PlayerInput._UIPointForBuildingMode);
			if (Main.mouseItem.stack > 0 && Main.player[Main.myPlayer].itemAnimation == 0)
			{
				int uipointForBuildingMode = PlayerInput._UIPointForBuildingMode;
				if (uipointForBuildingMode < 50 && uipointForBuildingMode >= 0 && Main.player[Main.myPlayer].inventory[uipointForBuildingMode].stack <= 0)
				{
					Utils.Swap<Item>(ref Main.mouseItem, ref Main.player[Main.myPlayer].inventory[uipointForBuildingMode]);
				}
			}
			PlayerInput._UIPointForBuildingMode = -1;
		}

		// Token: 0x06001BD2 RID: 7122 RVA: 0x0051F580 File Offset: 0x0051D780
		public static void VerifyBuildingMode()
		{
			if (PlayerInput._InBuildingMode)
			{
				Player player = Main.player[Main.myPlayer];
				bool flag = false;
				if (Main.mouseItem.stack <= 0)
				{
					flag = true;
				}
				if (player.dead)
				{
					flag = true;
				}
				if (flag)
				{
					PlayerInput.ExitBuildingMode(false);
				}
			}
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06001BD3 RID: 7123 RVA: 0x0051F5C2 File Offset: 0x0051D7C2
		public static int RealScreenWidth
		{
			get
			{
				return PlayerInput._originalScreenWidth;
			}
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06001BD4 RID: 7124 RVA: 0x0051F5C9 File Offset: 0x0051D7C9
		public static int RealScreenHeight
		{
			get
			{
				return PlayerInput._originalScreenHeight;
			}
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06001BD5 RID: 7125 RVA: 0x0051F5D0 File Offset: 0x0051D7D0
		public static int UIScreenWidth
		{
			get
			{
				return (int)((float)PlayerInput._originalScreenWidth / Main.UIScale);
			}
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06001BD6 RID: 7126 RVA: 0x0051F5DF File Offset: 0x0051D7DF
		public static int UIScreenHeight
		{
			get
			{
				return (int)((float)PlayerInput._originalScreenHeight / Main.UIScale);
			}
		}

		// Token: 0x06001BD7 RID: 7127 RVA: 0x0051F5EE File Offset: 0x0051D7EE
		public static void SetSelectedProfile(string name)
		{
			if (PlayerInput.Profiles.ContainsKey(name))
			{
				PlayerInput._selectedProfile = name;
				PlayerInput._currentProfile = PlayerInput.Profiles[PlayerInput._selectedProfile];
			}
		}

		// Token: 0x06001BD8 RID: 7128 RVA: 0x0051F618 File Offset: 0x0051D818
		public static void Initialize()
		{
			Main.InputProfiles.OnProcessText += PlayerInput.PrettyPrintProfiles;
			Player.Hooks.OnEnterWorld += PlayerInput.Hook_OnEnterWorld;
			PlayerInputProfile playerInputProfile = new PlayerInputProfile("Redigit's Pick");
			playerInputProfile.Initialize(PresetProfiles.Redigit);
			PlayerInput.Profiles.Add(playerInputProfile.Name, playerInputProfile);
			playerInputProfile = new PlayerInputProfile("Yoraiz0r's Pick");
			playerInputProfile.Initialize(PresetProfiles.Yoraiz0r);
			PlayerInput.Profiles.Add(playerInputProfile.Name, playerInputProfile);
			playerInputProfile = new PlayerInputProfile("Console (Playstation)");
			playerInputProfile.Initialize(PresetProfiles.ConsolePS);
			PlayerInput.Profiles.Add(playerInputProfile.Name, playerInputProfile);
			playerInputProfile = new PlayerInputProfile("Console (Xbox)");
			playerInputProfile.Initialize(PresetProfiles.ConsoleXBox);
			PlayerInput.Profiles.Add(playerInputProfile.Name, playerInputProfile);
			playerInputProfile = new PlayerInputProfile("Custom");
			playerInputProfile.Initialize(PresetProfiles.Redigit);
			PlayerInput.Profiles.Add(playerInputProfile.Name, playerInputProfile);
			playerInputProfile = new PlayerInputProfile("Redigit's Pick");
			playerInputProfile.Initialize(PresetProfiles.Redigit);
			PlayerInput.OriginalProfiles.Add(playerInputProfile.Name, playerInputProfile);
			playerInputProfile = new PlayerInputProfile("Yoraiz0r's Pick");
			playerInputProfile.Initialize(PresetProfiles.Yoraiz0r);
			PlayerInput.OriginalProfiles.Add(playerInputProfile.Name, playerInputProfile);
			playerInputProfile = new PlayerInputProfile("Console (Playstation)");
			playerInputProfile.Initialize(PresetProfiles.ConsolePS);
			PlayerInput.OriginalProfiles.Add(playerInputProfile.Name, playerInputProfile);
			playerInputProfile = new PlayerInputProfile("Console (Xbox)");
			playerInputProfile.Initialize(PresetProfiles.ConsoleXBox);
			PlayerInput.OriginalProfiles.Add(playerInputProfile.Name, playerInputProfile);
			PlayerInput.SetSelectedProfile("Custom");
			PlayerInput.Triggers.Initialize();
		}

		// Token: 0x06001BD9 RID: 7129 RVA: 0x0051F79B File Offset: 0x0051D99B
		public static void Hook_OnEnterWorld(Player player)
		{
			if (player.whoAmI == Main.myPlayer)
			{
				Main.SmartCursorWanted_GamePad = true;
			}
		}

		// Token: 0x06001BDA RID: 7130 RVA: 0x0051F7B0 File Offset: 0x0051D9B0
		public static bool Save()
		{
			Main.InputProfiles.Clear();
			Main.InputProfiles.Put("Selected Profile", PlayerInput._selectedProfile);
			foreach (KeyValuePair<string, PlayerInputProfile> keyValuePair in PlayerInput.Profiles)
			{
				Main.InputProfiles.Put(keyValuePair.Value.Name, keyValuePair.Value.Save());
			}
			return Main.InputProfiles.Save(true);
		}

		// Token: 0x06001BDB RID: 7131 RVA: 0x0051F848 File Offset: 0x0051DA48
		public static void Load()
		{
			Main.InputProfiles.Load();
			Dictionary<string, PlayerInputProfile> dictionary = new Dictionary<string, PlayerInputProfile>();
			string text = null;
			Main.InputProfiles.Get<string>("Selected Profile", ref text);
			List<string> allKeys = Main.InputProfiles.GetAllKeys();
			for (int i = 0; i < allKeys.Count; i++)
			{
				string text2 = allKeys[i];
				if (!(text2 == "Selected Profile") && !string.IsNullOrEmpty(text2))
				{
					Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
					Main.InputProfiles.Get<Dictionary<string, object>>(text2, ref dictionary2);
					if (dictionary2.Count > 0)
					{
						PlayerInputProfile playerInputProfile = new PlayerInputProfile(text2);
						playerInputProfile.Initialize(PresetProfiles.None);
						if (playerInputProfile.Load(dictionary2))
						{
							dictionary.Add(text2, playerInputProfile);
						}
					}
				}
			}
			if (dictionary.Count > 0)
			{
				PlayerInput.Profiles = dictionary;
				if (!string.IsNullOrEmpty(text) && PlayerInput.Profiles.ContainsKey(text))
				{
					PlayerInput.SetSelectedProfile(text);
					return;
				}
				PlayerInput.SetSelectedProfile(PlayerInput.Profiles.Keys.First<string>());
			}
		}

		// Token: 0x06001BDC RID: 7132 RVA: 0x0051F93C File Offset: 0x0051DB3C
		public static void ManageVersion_1_3()
		{
			PlayerInputProfile playerInputProfile = PlayerInput.Profiles["Custom"];
			string[,] array = new string[20, 2];
			array[0, 0] = "KeyUp";
			array[0, 1] = "Up";
			array[1, 0] = "KeyDown";
			array[1, 1] = "Down";
			array[2, 0] = "KeyLeft";
			array[2, 1] = "Left";
			array[3, 0] = "KeyRight";
			array[3, 1] = "Right";
			array[4, 0] = "KeyJump";
			array[4, 1] = "Jump";
			array[5, 0] = "KeyThrowItem";
			array[5, 1] = "Throw";
			array[6, 0] = "KeyInventory";
			array[6, 1] = "Inventory";
			array[7, 0] = "KeyQuickHeal";
			array[7, 1] = "QuickHeal";
			array[8, 0] = "KeyQuickMana";
			array[8, 1] = "QuickMana";
			array[9, 0] = "KeyQuickBuff";
			array[9, 1] = "QuickBuff";
			array[10, 0] = "KeyUseHook";
			array[10, 1] = "Grapple";
			array[11, 0] = "KeyAutoSelect";
			array[11, 1] = "SmartSelect";
			array[12, 0] = "KeySmartCursor";
			array[12, 1] = "SmartCursor";
			array[13, 0] = "KeyMount";
			array[13, 1] = "QuickMount";
			array[14, 0] = "KeyMapStyle";
			array[14, 1] = "MapStyle";
			array[15, 0] = "KeyFullscreenMap";
			array[15, 1] = "MapFull";
			array[16, 0] = "KeyMapZoomIn";
			array[16, 1] = "MapZoomIn";
			array[17, 0] = "KeyMapZoomOut";
			array[17, 1] = "MapZoomOut";
			array[18, 0] = "KeyMapAlphaUp";
			array[18, 1] = "MapAlphaUp";
			array[19, 0] = "KeyMapAlphaDown";
			array[19, 1] = "MapAlphaDown";
			string[,] array2 = array;
			for (int i = 0; i < array2.GetLength(0); i++)
			{
				string text = null;
				Main.Configuration.Get<string>(array2[i, 0], ref text);
				if (text != null)
				{
					playerInputProfile.InputModes[InputMode.Keyboard].KeyStatus[array2[i, 1]] = new List<string>
					{
						text
					};
					playerInputProfile.InputModes[InputMode.KeyboardUI].KeyStatus[array2[i, 1]] = new List<string>
					{
						text
					};
				}
			}
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06001BDD RID: 7133 RVA: 0x0051FBFF File Offset: 0x0051DDFF
		public static bool CursorIsBusy
		{
			get
			{
				return ItemSlot.CircularRadialOpacity > 0f || ItemSlot.QuicksRadialOpacity > 0f;
			}
		}

		// Token: 0x06001BDE RID: 7134 RVA: 0x0051FC1C File Offset: 0x0051DE1C
		public static void LockGamepadButtons(string TriggerName)
		{
			List<string> collection = null;
			KeyConfiguration keyConfiguration = null;
			if (PlayerInput.CurrentProfile.InputModes.TryGetValue(PlayerInput.CurrentInputMode, out keyConfiguration) && keyConfiguration.KeyStatus.TryGetValue(TriggerName, out collection))
			{
				PlayerInput._buttonsLocked.AddRange(collection);
			}
		}

		// Token: 0x06001BDF RID: 7135 RVA: 0x0051FC60 File Offset: 0x0051DE60
		public static bool IsGamepadButtonLockedFromUse(string keyName)
		{
			return PlayerInput._buttonsLocked.Contains(keyName);
		}

		// Token: 0x06001BE0 RID: 7136 RVA: 0x0051FC70 File Offset: 0x0051DE70
		public static void UpdateInput()
		{
			PlayerInput.SettingsForUI.UpdateCounters();
			PlayerInput.Triggers.Reset();
			PlayerInput.ScrollWheelValueOld = PlayerInput.ScrollWheelValue;
			PlayerInput.ScrollWheelValue = 0;
			PlayerInput.GamepadThumbstickLeft = Vector2.Zero;
			PlayerInput.GamepadThumbstickRight = Vector2.Zero;
			PlayerInput.GrappleAndInteractAreShared = ((PlayerInput.UsingGamepad || PlayerInput.SteamDeckIsUsed) && PlayerInput.CurrentProfile.InputModes[InputMode.XBoxGamepad].DoGrappleAndInteractShareTheSameKey);
			if (PlayerInput.InBuildingMode && !PlayerInput.UsingGamepad)
			{
				PlayerInput.ExitBuildingMode(false);
			}
			if (PlayerInput._canReleaseRebindingLock && PlayerInput.NavigatorRebindingLock > 0)
			{
				PlayerInput.NavigatorRebindingLock--;
				PlayerInput.Triggers.Current.UsedMovementKey = false;
				if (PlayerInput.NavigatorRebindingLock == 0 && PlayerInput._memoOfLastPoint != -1)
				{
					UIManageControls.ForceMoveTo = PlayerInput._memoOfLastPoint;
					PlayerInput._memoOfLastPoint = -1;
				}
			}
			PlayerInput._canReleaseRebindingLock = true;
			PlayerInput.VerifyBuildingMode();
			bool flag = false;
			PlayerInput.MouseInput();
			bool flag2 = flag | PlayerInput.KeyboardInput() | PlayerInput.GamePadInput();
			PlayerInput.Triggers.Update();
			PlayerInput.PostInput();
			PlayerInput.ScrollWheelDelta = PlayerInput.ScrollWheelValue - PlayerInput.ScrollWheelValueOld;
			PlayerInput.ScrollWheelDeltaForUI = PlayerInput.ScrollWheelDelta;
			PlayerInput.WritingText = false;
			PlayerInput.UpdateMainMouse();
			Main.mouseLeft = PlayerInput.Triggers.Current.MouseLeft;
			Main.mouseRight = PlayerInput.Triggers.Current.MouseRight;
			PlayerInput.CacheZoomableValues();
			if (flag2 && PlayerInput.OnActionableInput != null)
			{
				PlayerInput.OnActionableInput();
			}
		}

		// Token: 0x06001BE1 RID: 7137 RVA: 0x0051FDCA File Offset: 0x0051DFCA
		public static void UpdateMainMouse()
		{
			Main.lastMouseX = Main.mouseX;
			Main.lastMouseY = Main.mouseY;
			Main.mouseX = PlayerInput.MouseX;
			Main.mouseY = PlayerInput.MouseY;
		}

		// Token: 0x06001BE2 RID: 7138 RVA: 0x0051FDF4 File Offset: 0x0051DFF4
		public static void CacheZoomableValues()
		{
			PlayerInput.CacheOriginalInput();
			PlayerInput.CacheOriginalScreenDimensions();
		}

		// Token: 0x06001BE3 RID: 7139 RVA: 0x0051FE00 File Offset: 0x0051E000
		public static void CacheMousePositionForZoom()
		{
			float num = 1f;
			PlayerInput._originalMouseX = (int)((float)Main.mouseX * num);
			PlayerInput._originalMouseY = (int)((float)Main.mouseY * num);
		}

		// Token: 0x06001BE4 RID: 7140 RVA: 0x0051FE2F File Offset: 0x0051E02F
		private static void CacheOriginalInput()
		{
			PlayerInput._originalMouseX = Main.mouseX;
			PlayerInput._originalMouseY = Main.mouseY;
			PlayerInput._originalLastMouseX = Main.lastMouseX;
			PlayerInput._originalLastMouseY = Main.lastMouseY;
		}

		// Token: 0x06001BE5 RID: 7141 RVA: 0x0051FE59 File Offset: 0x0051E059
		public static void CacheOriginalScreenDimensions()
		{
			PlayerInput._originalScreenWidth = Main.screenWidth;
			PlayerInput._originalScreenHeight = Main.screenHeight;
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06001BE6 RID: 7142 RVA: 0x0051FE6F File Offset: 0x0051E06F
		public static Vector2 OriginalScreenSize
		{
			get
			{
				return new Vector2((float)PlayerInput._originalScreenWidth, (float)PlayerInput._originalScreenHeight);
			}
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06001BE7 RID: 7143 RVA: 0x0051FE82 File Offset: 0x0051E082
		public static bool ControllerHousingCursorActive
		{
			get
			{
				return PlayerInput.CurrentInputMode == InputMode.XBoxGamepadUI && UILinkPointNavigator.CurrentPoint >= 600 && UILinkPointNavigator.CurrentPoint < 650;
			}
		}

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x06001BE8 RID: 7144 RVA: 0x0051FEA6 File Offset: 0x0051E0A6
		// (set) Token: 0x06001BE9 RID: 7145 RVA: 0x0051FEBC File Offset: 0x0051E0BC
		public static Vector2 HousingWorldPosition
		{
			get
			{
				return Main.LocalPlayer.Center + PlayerInput.HousingMouseOffset;
			}
			set
			{
				PlayerInput.HousingMouseOffset = value - Main.LocalPlayer.Center;
			}
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06001BEA RID: 7146 RVA: 0x0051FED3 File Offset: 0x0051E0D3
		public static Vector2 HousingScreenPosition
		{
			get
			{
				return PlayerInput.HousingWorldPosition.ToScreenPosition();
			}
		}

		// Token: 0x06001BEB RID: 7147 RVA: 0x0051FEE0 File Offset: 0x0051E0E0
		public static void UpdateHousingCursor()
		{
			if (PlayerInput.ControllerHousingCursorActive)
			{
				Vector2 gamepadThumbstickRight = PlayerInput.GamepadThumbstickRight;
				Vector2 value = gamepadThumbstickRight;
				if (value != Vector2.Zero)
				{
					value.Normalize();
				}
				Vector2 center = Main.LocalPlayer.Center;
				float m = Main.GameViewMatrix.ZoomMatrix.M11;
				if (gamepadThumbstickRight != Vector2.Zero)
				{
					Vector2 value2 = new Vector2(10f);
					Vector2 value3 = gamepadThumbstickRight * value2 * m;
					PlayerInput.HousingMouseOffset += value3;
				}
				Vector2 vector = new Vector2(20f, 20f);
				Vector2 value4 = new Vector2((float)Main.screenWidth, (float)Main.screenHeight);
				PlayerInput.HousingWorldPosition = Vector2.Clamp(PlayerInput.HousingWorldPosition, vector.ScreenToWorldPosition(), (value4 - vector).ScreenToWorldPosition());
				return;
			}
			PlayerInput.HousingMouseOffset = Vector2.Zero;
		}

		// Token: 0x06001BEC RID: 7148 RVA: 0x0051FFBC File Offset: 0x0051E1BC
		private static bool GamePadInput()
		{
			bool flag = false;
			PlayerInput.ScrollWheelValue += PlayerInput.GamepadScrollValue;
			GamePadState gamePadState = default(GamePadState);
			bool flag2 = false;
			for (int i = 0; i < 4; i++)
			{
				GamePadState state = GamePad.GetState((PlayerIndex)i);
				if (state.IsConnected)
				{
					flag2 = true;
					gamePadState = state;
					break;
				}
			}
			if (Main.SettingBlockGamepadsEntirely)
			{
				return false;
			}
			if (!flag2)
			{
				return false;
			}
			if (!FocusHelper.AllowInputProcessingForGamepad)
			{
				return false;
			}
			Player player = Main.player[Main.myPlayer];
			bool flag3 = UILinkPointNavigator.Available && !PlayerInput.InBuildingMode;
			InputMode inputMode = InputMode.XBoxGamepad;
			if (Main.gameMenu || flag3 || player.talkNPC != -1 || player.sign != -1 || IngameFancyUI.CanCover())
			{
				inputMode = InputMode.XBoxGamepadUI;
			}
			if (!Main.gameMenu && PlayerInput.InBuildingMode)
			{
				inputMode = InputMode.XBoxGamepad;
			}
			if (PlayerInput.CurrentInputMode == InputMode.XBoxGamepad && inputMode == InputMode.XBoxGamepadUI)
			{
				flag = true;
			}
			if (PlayerInput.CurrentInputMode == InputMode.XBoxGamepadUI && inputMode == InputMode.XBoxGamepad)
			{
				flag = true;
			}
			if (flag)
			{
				PlayerInput.CurrentInputMode = inputMode;
			}
			KeyConfiguration keyConfiguration = PlayerInput.CurrentProfile.InputModes[inputMode];
			int num = 2145386496;
			for (int j = 0; j < PlayerInput.ButtonsGamepad.Length; j++)
			{
				if ((num & (int)PlayerInput.ButtonsGamepad[j]) <= 0)
				{
					string text = PlayerInput.ButtonsGamepad[j].ToString();
					bool flag4 = PlayerInput._buttonsLocked.Contains(text);
					if (gamePadState.IsButtonDown(PlayerInput.ButtonsGamepad[j]))
					{
						if (!flag4)
						{
							if (PlayerInput.CheckRebindingProcessGamepad(text))
							{
								return false;
							}
							keyConfiguration.Processkey(PlayerInput.Triggers.Current, text, inputMode);
							flag = true;
						}
					}
					else
					{
						PlayerInput._buttonsLocked.Remove(text);
					}
				}
			}
			PlayerInput.GamepadThumbstickLeft = gamePadState.ThumbSticks.Left * new Vector2(1f, -1f) * new Vector2((float)(PlayerInput.CurrentProfile.LeftThumbstickInvertX.ToDirectionInt() * -1), (float)(PlayerInput.CurrentProfile.LeftThumbstickInvertY.ToDirectionInt() * -1));
			PlayerInput.GamepadThumbstickRight = gamePadState.ThumbSticks.Right * new Vector2(1f, -1f) * new Vector2((float)(PlayerInput.CurrentProfile.RightThumbstickInvertX.ToDirectionInt() * -1), (float)(PlayerInput.CurrentProfile.RightThumbstickInvertY.ToDirectionInt() * -1));
			Vector2 gamepadThumbstickRight = PlayerInput.GamepadThumbstickRight;
			Vector2 gamepadThumbstickLeft = PlayerInput.GamepadThumbstickLeft;
			Vector2 vector = gamepadThumbstickRight;
			if (vector != Vector2.Zero)
			{
				vector.Normalize();
			}
			Vector2 vector2 = gamepadThumbstickLeft;
			if (vector2 != Vector2.Zero)
			{
				vector2.Normalize();
			}
			float num2 = 0.6f;
			float triggersDeadzone = PlayerInput.CurrentProfile.TriggersDeadzone;
			if (inputMode == InputMode.XBoxGamepadUI)
			{
				num2 = 0.4f;
				if (PlayerInput.GamepadAllowScrolling)
				{
					PlayerInput.GamepadScrollValue -= (int)(gamepadThumbstickRight.Y * 16f);
				}
				PlayerInput.GamepadAllowScrolling = false;
			}
			if (Vector2.Dot(-Vector2.UnitX, vector2) >= num2 && gamepadThumbstickLeft.X < -PlayerInput.CurrentProfile.LeftThumbstickDeadzoneX)
			{
				if (PlayerInput.CheckRebindingProcessGamepad(Buttons.LeftThumbstickLeft.ToString()))
				{
					return false;
				}
				keyConfiguration.Processkey(PlayerInput.Triggers.Current, Buttons.LeftThumbstickLeft.ToString(), inputMode);
				flag = true;
			}
			if (Vector2.Dot(Vector2.UnitX, vector2) >= num2 && gamepadThumbstickLeft.X > PlayerInput.CurrentProfile.LeftThumbstickDeadzoneX)
			{
				if (PlayerInput.CheckRebindingProcessGamepad(Buttons.LeftThumbstickRight.ToString()))
				{
					return false;
				}
				keyConfiguration.Processkey(PlayerInput.Triggers.Current, Buttons.LeftThumbstickRight.ToString(), inputMode);
				flag = true;
			}
			if (Vector2.Dot(-Vector2.UnitY, vector2) >= num2 && gamepadThumbstickLeft.Y < -PlayerInput.CurrentProfile.LeftThumbstickDeadzoneY)
			{
				if (PlayerInput.CheckRebindingProcessGamepad(Buttons.LeftThumbstickUp.ToString()))
				{
					return false;
				}
				keyConfiguration.Processkey(PlayerInput.Triggers.Current, Buttons.LeftThumbstickUp.ToString(), inputMode);
				flag = true;
			}
			if (Vector2.Dot(Vector2.UnitY, vector2) >= num2 && gamepadThumbstickLeft.Y > PlayerInput.CurrentProfile.LeftThumbstickDeadzoneY)
			{
				if (PlayerInput.CheckRebindingProcessGamepad(Buttons.LeftThumbstickDown.ToString()))
				{
					return false;
				}
				keyConfiguration.Processkey(PlayerInput.Triggers.Current, Buttons.LeftThumbstickDown.ToString(), inputMode);
				flag = true;
			}
			if (Vector2.Dot(-Vector2.UnitX, vector) >= num2 && gamepadThumbstickRight.X < -PlayerInput.CurrentProfile.RightThumbstickDeadzoneX)
			{
				if (PlayerInput.CheckRebindingProcessGamepad(Buttons.RightThumbstickLeft.ToString()))
				{
					return false;
				}
				keyConfiguration.Processkey(PlayerInput.Triggers.Current, Buttons.RightThumbstickLeft.ToString(), inputMode);
				flag = true;
			}
			if (Vector2.Dot(Vector2.UnitX, vector) >= num2 && gamepadThumbstickRight.X > PlayerInput.CurrentProfile.RightThumbstickDeadzoneX)
			{
				if (PlayerInput.CheckRebindingProcessGamepad(Buttons.RightThumbstickRight.ToString()))
				{
					return false;
				}
				keyConfiguration.Processkey(PlayerInput.Triggers.Current, Buttons.RightThumbstickRight.ToString(), inputMode);
				flag = true;
			}
			if (Vector2.Dot(-Vector2.UnitY, vector) >= num2 && gamepadThumbstickRight.Y < -PlayerInput.CurrentProfile.RightThumbstickDeadzoneY)
			{
				if (PlayerInput.CheckRebindingProcessGamepad(Buttons.RightThumbstickUp.ToString()))
				{
					return false;
				}
				keyConfiguration.Processkey(PlayerInput.Triggers.Current, Buttons.RightThumbstickUp.ToString(), inputMode);
				flag = true;
			}
			if (Vector2.Dot(Vector2.UnitY, vector) >= num2 && gamepadThumbstickRight.Y > PlayerInput.CurrentProfile.RightThumbstickDeadzoneY)
			{
				if (PlayerInput.CheckRebindingProcessGamepad(Buttons.RightThumbstickDown.ToString()))
				{
					return false;
				}
				keyConfiguration.Processkey(PlayerInput.Triggers.Current, Buttons.RightThumbstickDown.ToString(), inputMode);
				flag = true;
			}
			if (gamePadState.Triggers.Left > triggersDeadzone)
			{
				if (PlayerInput.CheckRebindingProcessGamepad(Buttons.LeftTrigger.ToString()))
				{
					return false;
				}
				keyConfiguration.Processkey(PlayerInput.Triggers.Current, Buttons.LeftTrigger.ToString(), inputMode);
				flag = true;
			}
			if (gamePadState.Triggers.Right > triggersDeadzone)
			{
				string newKey = Buttons.RightTrigger.ToString();
				if (PlayerInput.CheckRebindingProcessGamepad(newKey))
				{
					return false;
				}
				if (inputMode == InputMode.XBoxGamepadUI && PlayerInput.SteamDeckIsUsed && PlayerInput.SettingsForUI.CurrentCursorMode == CursorMode.Mouse)
				{
					PlayerInput.Triggers.Current.MouseLeft = true;
				}
				else
				{
					keyConfiguration.Processkey(PlayerInput.Triggers.Current, newKey, inputMode);
					flag = true;
				}
			}
			bool flag5 = player.scope;
			ButtonControlMode panControl_Gamepad = PlayerInput.CurrentProfile.PanControl_Gamepad;
			if (panControl_Gamepad == ButtonControlMode.OffAlways)
			{
				flag5 = false;
			}
			if (panControl_Gamepad == ButtonControlMode.Click)
			{
				flag5 &= player.hasClickPanOn;
			}
			if (panControl_Gamepad == ButtonControlMode.Hold)
			{
				flag5 &= PlayerInput.Triggers.Current.MouseRight;
			}
			bool flag6 = ItemID.Sets.GamepadWholeScreenUseRange[player.inventory[player.selectedItem].type] || flag5;
			Item item = player.inventory[player.selectedItem];
			bool flag7 = false;
			bool flag8 = !Main.gameMenu && !flag3 && Main.SmartCursorWanted_GamePad;
			bool flag9 = player.rulerGrid && player.builderAccStatus[1] == 0;
			bool flag10 = player.rulerLine && player.builderAccStatus[0] == 0;
			bool flag11 = flag9 || flag10;
			if (!flag8 && flag11)
			{
				flag6 = true;
			}
			int num3 = item.tileBoost + ItemID.Sets.GamepadExtraRange[item.type];
			if (player.yoyoString && ItemID.Sets.Yoyo[item.type])
			{
				num3 += 5;
			}
			else if (item.createTile < 0 && item.createWall <= 0 && item.shoot > 0)
			{
				num3 += 10;
			}
			else if (player.controlTorch)
			{
				num3++;
			}
			if (item.createWall > 0 || item.createTile > 0 || item.tileWand > 0)
			{
				num3 += player.blockRange;
			}
			if (flag6)
			{
				num3 += 30;
			}
			if (player.mount.Active && player.mount.Type == 8)
			{
				num3 = 10;
			}
			if (!PlayerInput.CursorIsBusy)
			{
				bool flag12 = Main.mapFullscreen || (!Main.gameMenu && !flag3);
				int num4 = Main.screenWidth / 2;
				int num5 = Main.screenHeight / 2;
				if (!Main.mapFullscreen && flag12 && !flag6)
				{
					Point point = Main.ReverseGravitySupport(player.Center - Main.screenPosition, 0f).ToPoint();
					num4 = point.X;
					num5 = point.Y;
				}
				if (player.velocity == Vector2.Zero && gamepadThumbstickLeft == Vector2.Zero && gamepadThumbstickRight == Vector2.Zero && flag8)
				{
					num4 += player.direction * 10;
				}
				float m = Main.GameViewMatrix.ZoomMatrix.M11;
				Vector2 vector3 = new Vector2((float)((Player.tileRangeX + num3) * 16), (float)((Player.tileRangeY + num3) * 16));
				PlayerInput.smartSelectPointer.UpdateSize(vector3 * m);
				if (flag6)
				{
					PlayerInput.smartSelectPointer.UpdateSize(new Vector2((float)(Math.Max(Main.screenWidth, Main.screenHeight) / 2)));
				}
				PlayerInput.smartSelectPointer.UpdateCenter(new Vector2((float)num4, (float)num5));
				bool flag13 = false;
				if (gamepadThumbstickRight != Vector2.Zero && flag12)
				{
					Vector2 vector4 = new Vector2(8f);
					if (!Main.gameMenu && Main.mapFullscreen)
					{
						vector4 = new Vector2(16f);
					}
					if (flag8)
					{
						vector4 = vector3;
						if (flag6)
						{
							vector4 = new Vector2((float)(Math.Max(Main.screenWidth, Main.screenHeight) / 2));
						}
					}
					else if (!Main.mapFullscreen)
					{
						if (player.inventory[player.selectedItem].mech)
						{
							vector4 += Vector2.Zero;
						}
						else
						{
							vector4 += new Vector2((float)num3) / 4f;
						}
					}
					float m2 = Main.GameViewMatrix.ZoomMatrix.M11;
					Vector2 vector5 = gamepadThumbstickRight * vector4 * m2;
					int num6 = PlayerInput.MouseX - num4;
					int num7 = PlayerInput.MouseY - num5;
					if (flag8)
					{
						num6 = 0;
						num7 = 0;
					}
					num6 += (int)vector5.X;
					num7 += (int)vector5.Y;
					PlayerInput.MouseX = num6 + num4;
					PlayerInput.MouseY = num7 + num5;
					flag = true;
					flag7 = true;
					PlayerInput.SettingsForUI.SetCursorMode(CursorMode.Gamepad);
					flag13 = true;
				}
				bool allowSecondaryGamepadAim = PlayerInput.SettingsForUI.AllowSecondaryGamepadAim;
				if (gamepadThumbstickLeft != Vector2.Zero && flag12)
				{
					float scaleFactor = 8f;
					if (!Main.gameMenu && Main.mapFullscreen)
					{
						scaleFactor = 3f;
					}
					if (Main.mapFullscreen)
					{
						Vector2 value = gamepadThumbstickLeft * scaleFactor;
						Main.mapFullscreenPos += value * scaleFactor * (1f / Main.mapFullscreenScale);
					}
					else if (!flag7 && Main.SmartCursorWanted_GamePad && allowSecondaryGamepadAim)
					{
						float m3 = Main.GameViewMatrix.ZoomMatrix.M11;
						Vector2 vector6 = gamepadThumbstickLeft * vector3 * m3;
						if (flag6)
						{
							vector6 = new Vector2((float)(Math.Max(Main.screenWidth, Main.screenHeight) / 2)) * gamepadThumbstickLeft;
						}
						int num8 = (int)vector6.X;
						int num9 = (int)vector6.Y;
						PlayerInput.MouseX = num8 + num4;
						PlayerInput.MouseY = num9 + num5;
					}
					flag = true;
				}
				if (PlayerInput.CurrentInputMode == InputMode.XBoxGamepad || flag13)
				{
					PlayerInput.HandleDpadSnap();
					if (PlayerInput.SettingsForUI.AllowSecondaryGamepadAim)
					{
						int num10 = PlayerInput.MouseX - num4;
						int num11 = PlayerInput.MouseY - num5;
						if (!Main.gameMenu && !flag3)
						{
							if (flag6 && !Main.mapFullscreen)
							{
								float num12 = 1f;
								int num13 = Main.screenWidth / 2;
								int num14 = Main.screenHeight / 2;
								num10 = (int)Utils.Clamp<float>((float)num10, (float)(-(float)num13) * num12, (float)num13 * num12);
								num11 = (int)Utils.Clamp<float>((float)num11, (float)(-(float)num14) * num12, (float)num14 * num12);
							}
							else
							{
								int num15;
								int num16;
								int num17;
								int num18;
								TileReachCheckSettings.Simple.GetWorldRegion(Main.LocalPlayer, out num15, out num16, out num17, out num18, num3);
								if (player.HeldItem.createTile > 0 || player.HeldItem.createWall > 0 || player.HeldItem.tileWand >= 0)
								{
									num15 += 8;
									num17 -= 8;
									num16 += 8;
									num18 -= 8;
								}
								float m4 = Main.GameViewMatrix.ZoomMatrix.M11;
								num15 = (int)(((float)num15 - Main.screenPosition.X - (float)num4) * m4);
								num17 = (int)(((float)num17 - Main.screenPosition.X - (float)num4) * m4);
								num16 = (int)(((float)num16 - Main.screenPosition.Y - (float)num5) * m4);
								num18 = (int)(((float)num18 - Main.screenPosition.Y - (float)num5) * m4);
								if (Main.player[Main.myPlayer].gravDir == -1f)
								{
									int num19 = -num16;
									num16 = -num18;
									num18 = num19;
								}
								num10 = Utils.Clamp<int>(num10, num15, num17);
								num11 = Utils.Clamp<int>(num11, num16, num18);
							}
							if (flag8 && (!flag || flag6))
							{
								float num20 = 0.81f;
								if (flag6)
								{
									num20 = 0.95f;
								}
								num10 = (int)((float)num10 * num20);
								num11 = (int)((float)num11 * num20);
							}
						}
						else
						{
							num10 = Utils.Clamp<int>(num10, -num4 + 10, num4 - 10);
							num11 = Utils.Clamp<int>(num11, -num5 + 10, num5 - 10);
						}
						PlayerInput.MouseX = num10 + num4;
						PlayerInput.MouseY = num11 + num5;
					}
				}
			}
			if (flag)
			{
				PlayerInput.CurrentInputMode = inputMode;
			}
			if (PlayerInput.CurrentInputMode != InputMode.XBoxGamepadUI && flag)
			{
				PlayerInput.PreventCursorModeSwappingToGamepad = true;
			}
			if (!flag)
			{
				PlayerInput.PreventCursorModeSwappingToGamepad = false;
			}
			if (PlayerInput.CurrentInputMode == InputMode.XBoxGamepadUI && flag && !PlayerInput.PreventCursorModeSwappingToGamepad)
			{
				PlayerInput.SettingsForUI.SetCursorMode(CursorMode.Gamepad);
			}
			return flag;
		}

		// Token: 0x06001BED RID: 7149 RVA: 0x00520DE8 File Offset: 0x0051EFE8
		private static void MouseInput()
		{
			bool flag = false;
			PlayerInput.MouseInfoOld = PlayerInput.MouseInfo;
			PlayerInput.MouseKeys.Clear();
			if (!FocusHelper.AllowInputProcessing)
			{
				PlayerInput.MouseInfo = new MouseState(PlayerInput.MouseInfo.X, PlayerInput.MouseInfo.Y, 0, ButtonState.Released, ButtonState.Released, ButtonState.Released, ButtonState.Released, ButtonState.Released);
				PlayerInput.ScrollWheelValue = (PlayerInput.ScrollWheelValueOld = Mouse.GetState().ScrollWheelValue);
				return;
			}
			PlayerInput.MouseInfo = Mouse.GetState();
			PlayerInput.ScrollWheelValue += PlayerInput.MouseInfo.ScrollWheelValue;
			if (DebugOptions.ForceGamepad)
			{
				return;
			}
			if (PlayerInput.MouseInfo.X != PlayerInput.MouseInfoOld.X || PlayerInput.MouseInfo.Y != PlayerInput.MouseInfoOld.Y || PlayerInput.MouseInfo.ScrollWheelValue != PlayerInput.MouseInfoOld.ScrollWheelValue)
			{
				PlayerInput.MouseX = (int)((float)PlayerInput.MouseInfo.X * PlayerInput.RawMouseScale.X);
				PlayerInput.MouseY = (int)((float)PlayerInput.MouseInfo.Y * PlayerInput.RawMouseScale.Y);
				if (!PlayerInput.PreventFirstMousePositionGrab)
				{
					flag = true;
					PlayerInput.SettingsForUI.SetCursorMode(CursorMode.Mouse);
				}
				PlayerInput.PreventFirstMousePositionGrab = false;
			}
			if (PlayerInput.MouseInfo.LeftButton == ButtonState.Pressed)
			{
				PlayerInput.MouseKeys.Add("Mouse1");
				flag = true;
			}
			if (PlayerInput.MouseInfo.RightButton == ButtonState.Pressed)
			{
				PlayerInput.MouseKeys.Add("Mouse2");
				flag = true;
			}
			if (PlayerInput.MouseInfo.MiddleButton == ButtonState.Pressed)
			{
				PlayerInput.MouseKeys.Add("Mouse3");
				flag = true;
			}
			if (PlayerInput.MouseInfo.XButton1 == ButtonState.Pressed)
			{
				PlayerInput.MouseKeys.Add("Mouse4");
				flag = true;
			}
			if (PlayerInput.MouseInfo.XButton2 == ButtonState.Pressed)
			{
				PlayerInput.MouseKeys.Add("Mouse5");
				flag = true;
			}
			if (flag)
			{
				PlayerInput.CurrentInputMode = InputMode.Mouse;
				PlayerInput.Triggers.Current.UsedMovementKey = false;
			}
		}

		// Token: 0x06001BEE RID: 7150 RVA: 0x00520FB4 File Offset: 0x0051F1B4
		private static bool KeyboardInput()
		{
			bool flag = false;
			bool flag2 = false;
			List<Keys> pressedKeys = PlayerInput.GetPressedKeys();
			PlayerInput.DebugKeys(pressedKeys);
			if (pressedKeys.Count == 0 && PlayerInput.MouseKeys.Count == 0)
			{
				Main.blockKey = Keys.None.ToString();
				return false;
			}
			for (int i = 0; i < pressedKeys.Count; i++)
			{
				if (pressedKeys[i] == Keys.LeftShift || pressedKeys[i] == Keys.RightShift)
				{
					flag = true;
				}
				else if (pressedKeys[i] == Keys.LeftAlt || pressedKeys[i] == Keys.RightAlt)
				{
					flag2 = true;
				}
				Main.ChromaPainter.PressKey(pressedKeys[i]);
			}
			if (Main.blockKey != Keys.None.ToString())
			{
				bool flag3 = false;
				for (int j = 0; j < pressedKeys.Count; j++)
				{
					if (pressedKeys[j].ToString() == Main.blockKey)
					{
						pressedKeys[j] = Keys.None;
						flag3 = true;
					}
				}
				if (!flag3)
				{
					Main.blockKey = Keys.None.ToString();
				}
			}
			KeyConfiguration keyConfiguration = PlayerInput.CurrentProfile.InputModes[InputMode.Keyboard];
			if (Main.gameMenu && !PlayerInput.WritingText)
			{
				keyConfiguration = PlayerInput.CurrentProfile.InputModes[InputMode.KeyboardUI];
			}
			List<string> list = new List<string>(pressedKeys.Count);
			for (int k = 0; k < pressedKeys.Count; k++)
			{
				list.Add(pressedKeys[k].ToString());
			}
			if (PlayerInput.WritingText)
			{
				list.Clear();
			}
			int count = list.Count;
			list.AddRange(PlayerInput.MouseKeys);
			bool flag4 = false;
			for (int l = 0; l < list.Count; l++)
			{
				if (l >= count || pressedKeys[l] != Keys.None)
				{
					string newKey = list[l];
					if (!(list[l] == Keys.Tab.ToString()) || ((!flag || SocialAPI.Mode != SocialMode.Steam) && !flag2))
					{
						if (PlayerInput.CheckRebindingProcessKeyboard(newKey))
						{
							return false;
						}
						KeyboardState oldKeyState = Main.oldKeyState;
						if (l >= count || !Main.oldKeyState.IsKeyDown(pressedKeys[l]))
						{
							keyConfiguration.Processkey(PlayerInput.Triggers.Current, newKey, InputMode.Keyboard);
						}
						else
						{
							keyConfiguration.CopyKeyState(PlayerInput.Triggers.Old, PlayerInput.Triggers.Current, newKey);
						}
						if (l >= count || pressedKeys[l] != Keys.None)
						{
							flag4 = true;
						}
					}
				}
			}
			if (flag4)
			{
				PlayerInput.CurrentInputMode = InputMode.Keyboard;
			}
			return flag4;
		}

		// Token: 0x06001BEF RID: 7151 RVA: 0x0000B7AA File Offset: 0x000099AA
		private static void DebugKeys(List<Keys> keys)
		{
		}

		// Token: 0x06001BF0 RID: 7152 RVA: 0x00521260 File Offset: 0x0051F460
		private static void FixDerpedRebinds()
		{
			List<string> list = new List<string>
			{
				"MouseLeft",
				"MouseRight",
				"Inventory"
			};
			foreach (object obj in Enum.GetValues(typeof(InputMode)))
			{
				InputMode inputMode = (InputMode)obj;
				if (inputMode != InputMode.Mouse)
				{
					PlayerInput.FixKeysConflict(inputMode, list);
					foreach (string text in list)
					{
						if (PlayerInput.CurrentProfile.InputModes[inputMode].KeyStatus[text].Count < 1)
						{
							PlayerInput.ResetKeyBinding(inputMode, text);
						}
					}
				}
			}
		}

		// Token: 0x06001BF1 RID: 7153 RVA: 0x00521354 File Offset: 0x0051F554
		private static void FixKeysConflict(InputMode inputMode, List<string> triggers)
		{
			for (int i = 0; i < triggers.Count; i++)
			{
				for (int j = i + 1; j < triggers.Count; j++)
				{
					List<string> list = PlayerInput.CurrentProfile.InputModes[inputMode].KeyStatus[triggers[i]];
					List<string> list2 = PlayerInput.CurrentProfile.InputModes[inputMode].KeyStatus[triggers[j]];
					foreach (string item in list.Intersect(list2).ToList<string>())
					{
						list.Remove(item);
						list2.Remove(item);
					}
				}
			}
		}

		// Token: 0x06001BF2 RID: 7154 RVA: 0x00521430 File Offset: 0x0051F630
		private static void ResetKeyBinding(InputMode inputMode, string trigger)
		{
			string key = "Redigit's Pick";
			if (PlayerInput.OriginalProfiles.ContainsKey(PlayerInput._selectedProfile))
			{
				key = PlayerInput._selectedProfile;
			}
			PlayerInput.CurrentProfile.InputModes[inputMode].KeyStatus[trigger].Clear();
			PlayerInput.CurrentProfile.InputModes[inputMode].KeyStatus[trigger].AddRange(PlayerInput.OriginalProfiles[key].InputModes[inputMode].KeyStatus[trigger]);
		}

		// Token: 0x06001BF3 RID: 7155 RVA: 0x005214BC File Offset: 0x0051F6BC
		private static bool CheckRebindingProcessGamepad(string newKey)
		{
			PlayerInput._canReleaseRebindingLock = false;
			if (!PlayerInput.CurrentlyRebinding)
			{
				return PlayerInput.NavigatorRebindingLock > 0;
			}
			if (PlayerInput.CurrentlyRebinding && PlayerInput._listeningInputMode == InputMode.XBoxGamepad)
			{
				PlayerInput.NavigatorRebindingLock = 3;
				PlayerInput._memoOfLastPoint = UILinkPointNavigator.CurrentPoint;
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
				if (PlayerInput.CurrentProfile.InputModes[InputMode.XBoxGamepad].KeyStatus[PlayerInput.ListeningTrigger].Contains(newKey))
				{
					PlayerInput.CurrentProfile.InputModes[InputMode.XBoxGamepad].KeyStatus[PlayerInput.ListeningTrigger].Remove(newKey);
				}
				else
				{
					PlayerInput.CurrentProfile.InputModes[InputMode.XBoxGamepad].KeyStatus[PlayerInput.ListeningTrigger] = new List<string>
					{
						newKey
					};
				}
				PlayerInput.ListenFor(null, InputMode.XBoxGamepad);
			}
			if (PlayerInput.CurrentlyRebinding && PlayerInput._listeningInputMode == InputMode.XBoxGamepadUI)
			{
				PlayerInput.NavigatorRebindingLock = 3;
				PlayerInput._memoOfLastPoint = UILinkPointNavigator.CurrentPoint;
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
				if (PlayerInput.CurrentProfile.InputModes[InputMode.XBoxGamepadUI].KeyStatus[PlayerInput.ListeningTrigger].Contains(newKey))
				{
					PlayerInput.CurrentProfile.InputModes[InputMode.XBoxGamepadUI].KeyStatus[PlayerInput.ListeningTrigger].Remove(newKey);
				}
				else
				{
					PlayerInput.CurrentProfile.InputModes[InputMode.XBoxGamepadUI].KeyStatus[PlayerInput.ListeningTrigger] = new List<string>
					{
						newKey
					};
				}
				PlayerInput.ListenFor(null, InputMode.XBoxGamepadUI);
			}
			PlayerInput.FixDerpedRebinds();
			if (PlayerInput.OnBindingChange != null)
			{
				PlayerInput.OnBindingChange();
			}
			return PlayerInput.NavigatorRebindingLock > 0;
		}

		// Token: 0x06001BF4 RID: 7156 RVA: 0x00521674 File Offset: 0x0051F874
		private static bool CheckRebindingProcessKeyboard(string newKey)
		{
			PlayerInput._canReleaseRebindingLock = false;
			if (!PlayerInput.CurrentlyRebinding)
			{
				return PlayerInput.NavigatorRebindingLock > 0;
			}
			if (PlayerInput.CurrentlyRebinding && PlayerInput._listeningInputMode == InputMode.Keyboard)
			{
				PlayerInput.NavigatorRebindingLock = 3;
				PlayerInput._memoOfLastPoint = UILinkPointNavigator.CurrentPoint;
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
				if (PlayerInput.CurrentProfile.InputModes[InputMode.Keyboard].KeyStatus[PlayerInput.ListeningTrigger].Contains(newKey))
				{
					PlayerInput.CurrentProfile.InputModes[InputMode.Keyboard].KeyStatus[PlayerInput.ListeningTrigger].Remove(newKey);
				}
				else
				{
					PlayerInput.CurrentProfile.InputModes[InputMode.Keyboard].KeyStatus[PlayerInput.ListeningTrigger] = new List<string>
					{
						newKey
					};
				}
				PlayerInput.ListenFor(null, InputMode.Keyboard);
				Main.blockKey = newKey;
				Main.blockInput = false;
				Main.ChromaPainter.CollectBoundKeys();
			}
			if (PlayerInput.CurrentlyRebinding && PlayerInput._listeningInputMode == InputMode.KeyboardUI)
			{
				PlayerInput.NavigatorRebindingLock = 3;
				PlayerInput._memoOfLastPoint = UILinkPointNavigator.CurrentPoint;
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
				if (PlayerInput.CurrentProfile.InputModes[InputMode.KeyboardUI].KeyStatus[PlayerInput.ListeningTrigger].Contains(newKey))
				{
					PlayerInput.CurrentProfile.InputModes[InputMode.KeyboardUI].KeyStatus[PlayerInput.ListeningTrigger].Remove(newKey);
				}
				else
				{
					PlayerInput.CurrentProfile.InputModes[InputMode.KeyboardUI].KeyStatus[PlayerInput.ListeningTrigger] = new List<string>
					{
						newKey
					};
				}
				PlayerInput.ListenFor(null, InputMode.KeyboardUI);
				Main.blockKey = newKey;
				Main.blockInput = false;
				Main.ChromaPainter.CollectBoundKeys();
			}
			PlayerInput.FixDerpedRebinds();
			if (PlayerInput.OnBindingChange != null)
			{
				PlayerInput.OnBindingChange();
			}
			return PlayerInput.NavigatorRebindingLock > 0;
		}

		// Token: 0x06001BF5 RID: 7157 RVA: 0x00521858 File Offset: 0x0051FA58
		private static void PostInput()
		{
			Main.GamepadCursorAlpha = MathHelper.Clamp(Main.GamepadCursorAlpha + ((Main.SmartCursorIsUsed && !UILinkPointNavigator.Available && PlayerInput.GamepadThumbstickLeft == Vector2.Zero && PlayerInput.GamepadThumbstickRight == Vector2.Zero) ? -0.05f : 0.05f), 0f, 1f);
			if (PlayerInput.CurrentProfile.HotbarAllowsRadial)
			{
				int num = PlayerInput.Triggers.Current.HotbarPlus.ToInt() - PlayerInput.Triggers.Current.HotbarMinus.ToInt();
				if (PlayerInput.MiscSettingsTEMP.HotbarRadialShouldBeUsed)
				{
					if (num == 1)
					{
						PlayerInput.Triggers.Current.RadialHotbar = true;
						PlayerInput.Triggers.JustReleased.RadialHotbar = false;
					}
					else if (num == -1)
					{
						PlayerInput.Triggers.Current.RadialQuickbar = true;
						PlayerInput.Triggers.JustReleased.RadialQuickbar = false;
					}
				}
			}
			PlayerInput.MiscSettingsTEMP.HotbarRadialShouldBeUsed = false;
		}

		// Token: 0x06001BF6 RID: 7158 RVA: 0x00521948 File Offset: 0x0051FB48
		private static void HandleDpadSnap()
		{
			Vector2 value = Vector2.Zero;
			Player player = Main.player[Main.myPlayer];
			for (int i = 0; i < 4; i++)
			{
				bool flag = false;
				Vector2 value2 = Vector2.Zero;
				if (Main.gameMenu || (UILinkPointNavigator.Available && !PlayerInput.InBuildingMode))
				{
					return;
				}
				switch (i)
				{
				case 0:
					flag = PlayerInput.Triggers.Current.DpadMouseSnap1;
					value2 = -Vector2.UnitY;
					break;
				case 1:
					flag = PlayerInput.Triggers.Current.DpadMouseSnap2;
					value2 = Vector2.UnitX;
					break;
				case 2:
					flag = PlayerInput.Triggers.Current.DpadMouseSnap3;
					value2 = Vector2.UnitY;
					break;
				case 3:
					flag = PlayerInput.Triggers.Current.DpadMouseSnap4;
					value2 = -Vector2.UnitX;
					break;
				}
				if (PlayerInput.DpadSnapCooldown[i] > 0)
				{
					PlayerInput.DpadSnapCooldown[i]--;
				}
				if (flag)
				{
					if (PlayerInput.DpadSnapCooldown[i] == 0)
					{
						int num = 6;
						if (ItemSlot.IsABuildingItem(player.inventory[player.selectedItem]))
						{
							num = player.inventory[player.selectedItem].useTime;
						}
						PlayerInput.DpadSnapCooldown[i] = num;
						value += value2;
					}
				}
				else
				{
					PlayerInput.DpadSnapCooldown[i] = 0;
				}
			}
			if (value != Vector2.Zero)
			{
				Main.SmartCursorWanted_GamePad = false;
				Matrix matrix = Main.GameViewMatrix.ZoomMatrix * Main.GameViewMatrix.EffectMatrix;
				Matrix matrix2 = Matrix.Invert(matrix);
				Vector2 value3 = Vector2.Transform(Main.MouseScreen, matrix2);
				value.Y *= Main.LocalPlayer.gravDir;
				Vector2 vector = Vector2.Transform((value3 + value * new Vector2(16f) + Main.screenPosition).ToTileCoordinates().ToWorldCoordinates(8f, 8f) - Main.screenPosition, matrix);
				PlayerInput.MouseX = (int)vector.X;
				PlayerInput.MouseY = (int)vector.Y;
				PlayerInput.SettingsForUI.SetCursorMode(CursorMode.Gamepad);
			}
		}

		// Token: 0x06001BF7 RID: 7159 RVA: 0x00521B45 File Offset: 0x0051FD45
		private static bool ShouldShowInstructionsForGamepad()
		{
			return PlayerInput.UsingGamepad || PlayerInput.SteamDeckIsUsed;
		}

		// Token: 0x06001BF8 RID: 7160 RVA: 0x00521B58 File Offset: 0x0051FD58
		public static string ComposeInstructionsForGamepad()
		{
			string text = string.Empty;
			InputMode inputMode = InputMode.XBoxGamepad;
			if (Main.gameMenu || UILinkPointNavigator.Available)
			{
				inputMode = InputMode.XBoxGamepadUI;
			}
			if (PlayerInput.InBuildingMode && !Main.gameMenu)
			{
				inputMode = InputMode.XBoxGamepad;
			}
			KeyConfiguration keyConfiguration = PlayerInput.CurrentProfile.InputModes[inputMode];
			Player localPlayer = Main.LocalPlayer;
			if (Main.mapFullscreen && !Main.gameMenu)
			{
				text += "          ";
				text += PlayerInput.BuildCommand(Lang.misc[56].Value, new List<string>[]
				{
					PlayerInput.ProfileGamepadUI.KeyStatus["Inventory"]
				});
				text += PlayerInput.BuildCommand(Lang.inter[118].Value, new List<string>[]
				{
					PlayerInput.ProfileGamepadUI.KeyStatus["HotbarPlus"]
				});
				text += PlayerInput.BuildCommand(Lang.inter[119].Value, new List<string>[]
				{
					PlayerInput.ProfileGamepadUI.KeyStatus["HotbarMinus"]
				});
				if (Main.netMode == 1 && Main.player[Main.myPlayer].HasItem(2997))
				{
					text += PlayerInput.BuildCommand(Lang.inter[120].Value, new List<string>[]
					{
						PlayerInput.ProfileGamepadUI.KeyStatus["MouseRight"]
					});
				}
			}
			else if (inputMode == InputMode.XBoxGamepadUI && !PlayerInput.InBuildingMode)
			{
				text = UILinkPointNavigator.GetInstructions();
			}
			else if ((localPlayer.dead && localPlayer.CanDeathSpectate && localPlayer.AnyoneToSpectate()) || localPlayer.spectating >= 0)
			{
				string textValue = Language.GetTextValue((localPlayer.spectating >= 0) ? "Game.GamepadSpectateChangeTarget" : "Game.GamepadSpectate");
				text += PlayerInput.BuildCommand(textValue, new List<string>[]
				{
					keyConfiguration.KeyStatus["Left"],
					keyConfiguration.KeyStatus["Right"]
				});
				if (localPlayer.spectating >= 0)
				{
					text += PlayerInput.BuildCommand(Language.GetTextValue("Game.GamepadSpectateCancel"), new List<string>[]
					{
						keyConfiguration.KeyStatus["Jump"]
					});
				}
				if (localPlayer.CanWormholeToSpectating())
				{
					text += PlayerInput.BuildCommand(Language.GetTextValue("Game.GamepadSpectateWormhole"), new List<string>[]
					{
						keyConfiguration.KeyStatus["QuickBuff"]
					});
				}
			}
			else
			{
				if (localPlayer.dead)
				{
					return text;
				}
				text += PlayerInput.BuildCommand(Lang.misc[58].Value, new List<string>[]
				{
					keyConfiguration.KeyStatus["Jump"]
				});
				text += PlayerInput.BuildCommand(Lang.misc[59].Value, new List<string>[]
				{
					keyConfiguration.KeyStatus["HotbarMinus"],
					keyConfiguration.KeyStatus["HotbarPlus"]
				});
				if (PlayerInput.InBuildingMode)
				{
					text += PlayerInput.BuildCommand(Lang.menu[6].Value, new List<string>[]
					{
						keyConfiguration.KeyStatus["Inventory"],
						keyConfiguration.KeyStatus["MouseRight"]
					});
				}
				if (WiresUI.Open)
				{
					text += PlayerInput.BuildCommand(Lang.misc[53].Value, new List<string>[]
					{
						keyConfiguration.KeyStatus["MouseLeft"]
					});
					text += PlayerInput.BuildCommand(Lang.misc[56].Value, new List<string>[]
					{
						keyConfiguration.KeyStatus["MouseRight"]
					});
				}
				else
				{
					Item item = Main.player[Main.myPlayer].inventory[Main.player[Main.myPlayer].selectedItem];
					if (item.damage > 0 && item.ammo == 0)
					{
						text += PlayerInput.BuildCommand(Lang.misc[60].Value, new List<string>[]
						{
							keyConfiguration.KeyStatus["MouseLeft"]
						});
					}
					else if (item.createTile >= 0 || item.createWall > 0)
					{
						text += PlayerInput.BuildCommand(Lang.misc[61].Value, new List<string>[]
						{
							keyConfiguration.KeyStatus["MouseLeft"]
						});
					}
					else
					{
						text += PlayerInput.BuildCommand(Lang.misc[63].Value, new List<string>[]
						{
							keyConfiguration.KeyStatus["MouseLeft"]
						});
					}
					bool showGrapple = true;
					bool flag = Main.SmartInteractProj != -1 || Main.HasInteractableObjectThatIsNotATile;
					bool flag2 = !Main.SmartInteractShowingGenuine && Main.SmartInteractShowingFake;
					if (Main.SmartInteractShowingGenuine || Main.SmartInteractShowingFake || flag)
					{
						if (Main.SmartInteractNPC != -1)
						{
							if (flag2)
							{
								showGrapple = false;
							}
							text += PlayerInput.BuildCommand(Lang.misc[80].Value, new List<string>[]
							{
								keyConfiguration.KeyStatus["MouseRight"]
							});
						}
						else if (flag)
						{
							if (flag2)
							{
								showGrapple = false;
							}
							text += PlayerInput.BuildCommand(Lang.misc[79].Value, new List<string>[]
							{
								keyConfiguration.KeyStatus["MouseRight"]
							});
						}
						else if (Main.SmartInteractX != -1 && Main.SmartInteractY != -1)
						{
							if (flag2)
							{
								showGrapple = false;
							}
							Tile tile = Main.tile[Main.SmartInteractX, Main.SmartInteractY];
							if (TileID.Sets.TileInteractRead[(int)tile.type])
							{
								text += PlayerInput.BuildCommand(Lang.misc[81].Value, new List<string>[]
								{
									keyConfiguration.KeyStatus["MouseRight"]
								});
							}
							else
							{
								text += PlayerInput.BuildCommand(Lang.misc[79].Value, new List<string>[]
								{
									keyConfiguration.KeyStatus["MouseRight"]
								});
							}
						}
					}
					else if (WiresUI.Settings.DrawToolModeUI)
					{
						text += PlayerInput.BuildCommand(Lang.misc[89].Value, new List<string>[]
						{
							keyConfiguration.KeyStatus["MouseRight"]
						});
					}
					else if (ItemID.Sets.HasRightFire[item.type])
					{
						text += PlayerInput.BuildCommand(Language.GetTextValue("UI.ActionAltAction"), new List<string>[]
						{
							keyConfiguration.KeyStatus["MouseRight"]
						});
					}
					if (!PlayerInput.GrappleAndInteractAreShared || !PlayerInput.GrappleInstructionOccupied(item, showGrapple))
					{
						if (PlayerInput.GrappleAndInteractAreShared)
						{
							if (Main.LocalPlayer.CanTogglePanControlModeWithInteract())
							{
								text += PlayerInput.BuildCommand(Language.GetTextValue("UI.LookAheadGamepadInstruction"), new List<string>[]
								{
									keyConfiguration.KeyStatus["MouseRight"]
								});
							}
							else if (Main.LocalPlayer.QuickGrapple_GetItemToUse() != null)
							{
								text += PlayerInput.BuildCommand(Lang.misc[57].Value, new List<string>[]
								{
									keyConfiguration.KeyStatus["Grapple"]
								});
							}
						}
						else
						{
							if (Main.LocalPlayer.CanTogglePanControlModeWithInteract())
							{
								text += PlayerInput.BuildCommand(Language.GetTextValue("UI.LookAheadGamepadInstruction"), new List<string>[]
								{
									keyConfiguration.KeyStatus["MouseRight"]
								});
							}
							if (Main.LocalPlayer.QuickGrapple_GetItemToUse() != null)
							{
								text += PlayerInput.BuildCommand(Lang.misc[57].Value, new List<string>[]
								{
									keyConfiguration.KeyStatus["Grapple"]
								});
							}
						}
					}
				}
			}
			return text;
		}

		// Token: 0x06001BF9 RID: 7161 RVA: 0x005222F4 File Offset: 0x005204F4
		public static bool GrappleInstructionOccupied(Item item, bool showGrapple)
		{
			return WiresUI.Settings.DrawToolModeUI || (Main.SmartInteractShowingGenuine && Main.HasSmartInteractTarget) || (Main.SmartInteractShowingFake && !showGrapple) || ItemID.Sets.HasRightFire[item.type];
		}

		// Token: 0x06001BFA RID: 7162 RVA: 0x00522324 File Offset: 0x00520524
		public static string BuildCommand(string CommandText, params List<string>[] Bindings)
		{
			string text = "";
			if (Bindings.Length == 0)
			{
				return text;
			}
			text += PlayerInput.GenerateGlyphList(Bindings[0]);
			for (int i = 1; i < Bindings.Length; i++)
			{
				string text2 = PlayerInput.GenerateGlyphList(Bindings[i]);
				if (text2.Length > 0)
				{
					text = text + "/" + text2;
				}
			}
			if (text.Length > 0)
			{
				text = text + ": " + CommandText + "   ";
			}
			return text;
		}

		// Token: 0x06001BFB RID: 7163 RVA: 0x00522398 File Offset: 0x00520598
		public static string GenerateInputTag_ForCurrentGamemode(bool tagForGameplay, string triggerName)
		{
			if (PlayerInput.UsingGamepad)
			{
				return PlayerInput.GenerateGlyphList(PlayerInput.CurrentProfile.InputModes[tagForGameplay ? InputMode.XBoxGamepad : InputMode.XBoxGamepadUI].KeyStatus[triggerName]);
			}
			return PlayerInput.GenerateRawInputList(PlayerInput.CurrentProfile.InputModes[InputMode.Keyboard].KeyStatus[triggerName]);
		}

		// Token: 0x06001BFC RID: 7164 RVA: 0x005223F3 File Offset: 0x005205F3
		private static string LocalizeKey(string keyName)
		{
			if (keyName == "Mouse1")
			{
				return Language.GetTextValue("Controls.LeftClick");
			}
			if (keyName == "Mouse2")
			{
				return Language.GetTextValue("Controls.RightClick");
			}
			return keyName;
		}

		// Token: 0x06001BFD RID: 7165 RVA: 0x00522428 File Offset: 0x00520628
		private static string GenerateGlyphList(List<string> list)
		{
			if (list.Count == 0)
			{
				return "";
			}
			string text = GlyphTagHandler.GenerateTag(list[0]);
			for (int i = 1; i < list.Count; i++)
			{
				text = text + "/" + GlyphTagHandler.GenerateTag(list[i]);
			}
			return text;
		}

		// Token: 0x06001BFE RID: 7166 RVA: 0x0052247C File Offset: 0x0052067C
		private static string GenerateRawInputList(List<string> list)
		{
			if (list.Count == 0)
			{
				return "";
			}
			string text = PlayerInput.LocalizeKey(list[0]);
			for (int i = 1; i < list.Count; i++)
			{
				text = text + "/" + PlayerInput.LocalizeKey(list[i]);
			}
			return text;
		}

		// Token: 0x06001BFF RID: 7167 RVA: 0x005224CE File Offset: 0x005206CE
		public static void NavigatorCachePosition()
		{
			PlayerInput.PreUIX = PlayerInput.MouseX;
			PlayerInput.PreUIY = PlayerInput.MouseY;
		}

		// Token: 0x06001C00 RID: 7168 RVA: 0x005224E4 File Offset: 0x005206E4
		public static void NavigatorUnCachePosition()
		{
			PlayerInput.MouseX = PlayerInput.PreUIX;
			PlayerInput.MouseY = PlayerInput.PreUIY;
		}

		// Token: 0x06001C01 RID: 7169 RVA: 0x005224FA File Offset: 0x005206FA
		public static void LockOnCachePosition()
		{
			PlayerInput.PreLockOnX = PlayerInput.MouseX;
			PlayerInput.PreLockOnY = PlayerInput.MouseY;
		}

		// Token: 0x06001C02 RID: 7170 RVA: 0x00522510 File Offset: 0x00520710
		public static void LockOnUnCachePosition()
		{
			PlayerInput.MouseX = PlayerInput.PreLockOnX;
			PlayerInput.MouseY = PlayerInput.PreLockOnY;
		}

		// Token: 0x06001C03 RID: 7171 RVA: 0x00522528 File Offset: 0x00520728
		public static void PrettyPrintProfiles(ref string text)
		{
			foreach (string text2 in text.Split(new string[]
			{
				"\r\n"
			}, StringSplitOptions.None))
			{
				if (text2.Contains(": {"))
				{
					string str = text2.Substring(0, text2.IndexOf('"'));
					string text3 = text2 + "\r\n  ";
					string newValue = text3.Replace(": {\r\n  ", ": \r\n" + str + "{\r\n  ");
					text = text.Replace(text3, newValue);
				}
			}
			text = text.Replace("[\r\n        ", "[");
			text = text.Replace("[\r\n      ", "[");
			text = text.Replace("\"\r\n      ", "\"");
			text = text.Replace("\",\r\n        ", "\", ");
			text = text.Replace("\",\r\n      ", "\", ");
			text = text.Replace("\r\n    ]", "]");
		}

		// Token: 0x06001C04 RID: 7172 RVA: 0x00522628 File Offset: 0x00520828
		public static void PrettyPrintProfilesOld(ref string text)
		{
			text = text.Replace(": {\r\n  ", ": \r\n  {\r\n  ");
			text = text.Replace("[\r\n      ", "[");
			text = text.Replace("\"\r\n      ", "\"");
			text = text.Replace("\",\r\n      ", "\", ");
			text = text.Replace("\r\n    ]", "]");
		}

		// Token: 0x06001C05 RID: 7173 RVA: 0x00522694 File Offset: 0x00520894
		public static void Reset(KeyConfiguration c, PresetProfiles style, InputMode mode)
		{
			switch (style)
			{
			case PresetProfiles.Redigit:
				switch (mode)
				{
				case InputMode.Keyboard:
					c.KeyStatus["MouseLeft"].Add("Mouse1");
					c.KeyStatus["MouseRight"].Add("Mouse2");
					c.KeyStatus["Up"].Add("W");
					c.KeyStatus["Down"].Add("S");
					c.KeyStatus["Left"].Add("A");
					c.KeyStatus["Right"].Add("D");
					c.KeyStatus["Jump"].Add("Space");
					c.KeyStatus["Inventory"].Add("Escape");
					c.KeyStatus["Grapple"].Add("E");
					c.KeyStatus["SmartSelect"].Add("LeftShift");
					c.KeyStatus["SmartCursor"].Add("LeftControl");
					c.KeyStatus["QuickMount"].Add("R");
					c.KeyStatus["QuickHeal"].Add("H");
					c.KeyStatus["QuickMana"].Add("J");
					c.KeyStatus["QuickBuff"].Add("B");
					c.KeyStatus["MapStyle"].Add("Tab");
					c.KeyStatus["MapFull"].Add("M");
					c.KeyStatus["MapZoomIn"].Add("Add");
					c.KeyStatus["MapZoomOut"].Add("Subtract");
					c.KeyStatus["MapAlphaUp"].Add("PageUp");
					c.KeyStatus["MapAlphaDown"].Add("PageDown");
					c.KeyStatus["Hotbar1"].Add("D1");
					c.KeyStatus["Hotbar2"].Add("D2");
					c.KeyStatus["Hotbar3"].Add("D3");
					c.KeyStatus["Hotbar4"].Add("D4");
					c.KeyStatus["Hotbar5"].Add("D5");
					c.KeyStatus["Hotbar6"].Add("D6");
					c.KeyStatus["Hotbar7"].Add("D7");
					c.KeyStatus["Hotbar8"].Add("D8");
					c.KeyStatus["Hotbar9"].Add("D9");
					c.KeyStatus["Hotbar10"].Add("D0");
					c.KeyStatus["ViewZoomOut"].Add("OemMinus");
					c.KeyStatus["ViewZoomIn"].Add("OemPlus");
					c.KeyStatus["ToggleCreativeMenu"].Add("C");
					c.KeyStatus["Loadout1"].Add("F1");
					c.KeyStatus["Loadout2"].Add("F2");
					c.KeyStatus["Loadout3"].Add("F3");
					c.KeyStatus["ToggleCameraMode"].Add("F4");
					return;
				case InputMode.KeyboardUI:
					c.KeyStatus["MouseLeft"].Add("Mouse1");
					c.KeyStatus["MouseLeft"].Add("Space");
					c.KeyStatus["MouseRight"].Add("Mouse2");
					c.KeyStatus["Up"].Add("W");
					c.KeyStatus["Up"].Add("Up");
					c.KeyStatus["Down"].Add("S");
					c.KeyStatus["Down"].Add("Down");
					c.KeyStatus["Left"].Add("A");
					c.KeyStatus["Left"].Add("Left");
					c.KeyStatus["Right"].Add("D");
					c.KeyStatus["Right"].Add("Right");
					c.KeyStatus["Inventory"].Add(Keys.Escape.ToString());
					c.KeyStatus["MenuUp"].Add(string.Concat(Buttons.DPadUp));
					c.KeyStatus["MenuDown"].Add(string.Concat(Buttons.DPadDown));
					c.KeyStatus["MenuLeft"].Add(string.Concat(Buttons.DPadLeft));
					c.KeyStatus["MenuRight"].Add(string.Concat(Buttons.DPadRight));
					return;
				case InputMode.Mouse:
					break;
				case InputMode.XBoxGamepad:
					c.KeyStatus["MouseLeft"].Add(string.Concat(Buttons.RightTrigger));
					c.KeyStatus["MouseRight"].Add(string.Concat(Buttons.B));
					c.KeyStatus["Up"].Add(string.Concat(Buttons.LeftThumbstickUp));
					c.KeyStatus["Down"].Add(string.Concat(Buttons.LeftThumbstickDown));
					c.KeyStatus["Left"].Add(string.Concat(Buttons.LeftThumbstickLeft));
					c.KeyStatus["Right"].Add(string.Concat(Buttons.LeftThumbstickRight));
					c.KeyStatus["Jump"].Add(string.Concat(Buttons.LeftTrigger));
					c.KeyStatus["Inventory"].Add(string.Concat(Buttons.Y));
					c.KeyStatus["Grapple"].Add(string.Concat(Buttons.B));
					c.KeyStatus["LockOn"].Add(string.Concat(Buttons.X));
					c.KeyStatus["QuickMount"].Add(string.Concat(Buttons.A));
					c.KeyStatus["SmartSelect"].Add(string.Concat(Buttons.RightStick));
					c.KeyStatus["SmartCursor"].Add(string.Concat(Buttons.LeftStick));
					c.KeyStatus["HotbarMinus"].Add(string.Concat(Buttons.LeftShoulder));
					c.KeyStatus["HotbarPlus"].Add(string.Concat(Buttons.RightShoulder));
					c.KeyStatus["MapFull"].Add(string.Concat(Buttons.Start));
					c.KeyStatus["DpadSnap1"].Add(string.Concat(Buttons.DPadUp));
					c.KeyStatus["DpadSnap3"].Add(string.Concat(Buttons.DPadDown));
					c.KeyStatus["DpadSnap4"].Add(string.Concat(Buttons.DPadLeft));
					c.KeyStatus["DpadSnap2"].Add(string.Concat(Buttons.DPadRight));
					c.KeyStatus["MapStyle"].Add(string.Concat(Buttons.Back));
					return;
				case InputMode.XBoxGamepadUI:
					c.KeyStatus["MouseLeft"].Add(string.Concat(Buttons.A));
					c.KeyStatus["MouseRight"].Add(string.Concat(Buttons.LeftShoulder));
					c.KeyStatus["SmartCursor"].Add(string.Concat(Buttons.RightShoulder));
					c.KeyStatus["Up"].Add(string.Concat(Buttons.LeftThumbstickUp));
					c.KeyStatus["Down"].Add(string.Concat(Buttons.LeftThumbstickDown));
					c.KeyStatus["Left"].Add(string.Concat(Buttons.LeftThumbstickLeft));
					c.KeyStatus["Right"].Add(string.Concat(Buttons.LeftThumbstickRight));
					c.KeyStatus["Inventory"].Add(string.Concat(Buttons.B));
					c.KeyStatus["Inventory"].Add(string.Concat(Buttons.Y));
					c.KeyStatus["HotbarMinus"].Add(string.Concat(Buttons.LeftTrigger));
					c.KeyStatus["HotbarPlus"].Add(string.Concat(Buttons.RightTrigger));
					c.KeyStatus["Grapple"].Add(string.Concat(Buttons.X));
					c.KeyStatus["MapFull"].Add(string.Concat(Buttons.Start));
					c.KeyStatus["SmartSelect"].Add(string.Concat(Buttons.Back));
					c.KeyStatus["QuickMount"].Add(string.Concat(Buttons.RightStick));
					c.KeyStatus["DpadSnap1"].Add(string.Concat(Buttons.DPadUp));
					c.KeyStatus["DpadSnap3"].Add(string.Concat(Buttons.DPadDown));
					c.KeyStatus["DpadSnap4"].Add(string.Concat(Buttons.DPadLeft));
					c.KeyStatus["DpadSnap2"].Add(string.Concat(Buttons.DPadRight));
					c.KeyStatus["MenuUp"].Add(string.Concat(Buttons.DPadUp));
					c.KeyStatus["MenuDown"].Add(string.Concat(Buttons.DPadDown));
					c.KeyStatus["MenuLeft"].Add(string.Concat(Buttons.DPadLeft));
					c.KeyStatus["MenuRight"].Add(string.Concat(Buttons.DPadRight));
					return;
				default:
					return;
				}
				break;
			case PresetProfiles.Yoraiz0r:
				switch (mode)
				{
				case InputMode.Keyboard:
					c.KeyStatus["MouseLeft"].Add("Mouse1");
					c.KeyStatus["MouseRight"].Add("Mouse2");
					c.KeyStatus["Up"].Add("W");
					c.KeyStatus["Down"].Add("S");
					c.KeyStatus["Left"].Add("A");
					c.KeyStatus["Right"].Add("D");
					c.KeyStatus["Jump"].Add("Space");
					c.KeyStatus["Inventory"].Add("Escape");
					c.KeyStatus["Grapple"].Add("E");
					c.KeyStatus["SmartSelect"].Add("LeftShift");
					c.KeyStatus["SmartCursor"].Add("LeftControl");
					c.KeyStatus["QuickMount"].Add("R");
					c.KeyStatus["QuickHeal"].Add("H");
					c.KeyStatus["QuickMana"].Add("J");
					c.KeyStatus["QuickBuff"].Add("B");
					c.KeyStatus["MapStyle"].Add("Tab");
					c.KeyStatus["MapFull"].Add("M");
					c.KeyStatus["MapZoomIn"].Add("Add");
					c.KeyStatus["MapZoomOut"].Add("Subtract");
					c.KeyStatus["MapAlphaUp"].Add("PageUp");
					c.KeyStatus["MapAlphaDown"].Add("PageDown");
					c.KeyStatus["Hotbar1"].Add("D1");
					c.KeyStatus["Hotbar2"].Add("D2");
					c.KeyStatus["Hotbar3"].Add("D3");
					c.KeyStatus["Hotbar4"].Add("D4");
					c.KeyStatus["Hotbar5"].Add("D5");
					c.KeyStatus["Hotbar6"].Add("D6");
					c.KeyStatus["Hotbar7"].Add("D7");
					c.KeyStatus["Hotbar8"].Add("D8");
					c.KeyStatus["Hotbar9"].Add("D9");
					c.KeyStatus["Hotbar10"].Add("D0");
					c.KeyStatus["ViewZoomOut"].Add("OemMinus");
					c.KeyStatus["ViewZoomIn"].Add("OemPlus");
					c.KeyStatus["ToggleCreativeMenu"].Add("C");
					c.KeyStatus["Loadout1"].Add("F1");
					c.KeyStatus["Loadout2"].Add("F2");
					c.KeyStatus["Loadout3"].Add("F3");
					c.KeyStatus["ToggleCameraMode"].Add("F4");
					return;
				case InputMode.KeyboardUI:
					c.KeyStatus["MouseLeft"].Add("Mouse1");
					c.KeyStatus["MouseLeft"].Add("Space");
					c.KeyStatus["MouseRight"].Add("Mouse2");
					c.KeyStatus["Up"].Add("W");
					c.KeyStatus["Up"].Add("Up");
					c.KeyStatus["Down"].Add("S");
					c.KeyStatus["Down"].Add("Down");
					c.KeyStatus["Left"].Add("A");
					c.KeyStatus["Left"].Add("Left");
					c.KeyStatus["Right"].Add("D");
					c.KeyStatus["Right"].Add("Right");
					c.KeyStatus["Inventory"].Add(Keys.Escape.ToString());
					c.KeyStatus["MenuUp"].Add(string.Concat(Buttons.DPadUp));
					c.KeyStatus["MenuDown"].Add(string.Concat(Buttons.DPadDown));
					c.KeyStatus["MenuLeft"].Add(string.Concat(Buttons.DPadLeft));
					c.KeyStatus["MenuRight"].Add(string.Concat(Buttons.DPadRight));
					return;
				case InputMode.Mouse:
					break;
				case InputMode.XBoxGamepad:
					c.KeyStatus["MouseLeft"].Add(string.Concat(Buttons.RightTrigger));
					c.KeyStatus["MouseRight"].Add(string.Concat(Buttons.B));
					c.KeyStatus["Up"].Add(string.Concat(Buttons.LeftThumbstickUp));
					c.KeyStatus["Down"].Add(string.Concat(Buttons.LeftThumbstickDown));
					c.KeyStatus["Left"].Add(string.Concat(Buttons.LeftThumbstickLeft));
					c.KeyStatus["Right"].Add(string.Concat(Buttons.LeftThumbstickRight));
					c.KeyStatus["Jump"].Add(string.Concat(Buttons.LeftTrigger));
					c.KeyStatus["Inventory"].Add(string.Concat(Buttons.Y));
					c.KeyStatus["Grapple"].Add(string.Concat(Buttons.LeftShoulder));
					c.KeyStatus["SmartSelect"].Add(string.Concat(Buttons.LeftStick));
					c.KeyStatus["SmartCursor"].Add(string.Concat(Buttons.RightStick));
					c.KeyStatus["QuickMount"].Add(string.Concat(Buttons.X));
					c.KeyStatus["QuickHeal"].Add(string.Concat(Buttons.A));
					c.KeyStatus["RadialHotbar"].Add(string.Concat(Buttons.RightShoulder));
					c.KeyStatus["MapFull"].Add(string.Concat(Buttons.Start));
					c.KeyStatus["DpadSnap1"].Add(string.Concat(Buttons.DPadUp));
					c.KeyStatus["DpadSnap3"].Add(string.Concat(Buttons.DPadDown));
					c.KeyStatus["DpadSnap4"].Add(string.Concat(Buttons.DPadLeft));
					c.KeyStatus["DpadSnap2"].Add(string.Concat(Buttons.DPadRight));
					c.KeyStatus["MapStyle"].Add(string.Concat(Buttons.Back));
					return;
				case InputMode.XBoxGamepadUI:
					c.KeyStatus["MouseLeft"].Add(string.Concat(Buttons.A));
					c.KeyStatus["MouseRight"].Add(string.Concat(Buttons.LeftShoulder));
					c.KeyStatus["SmartCursor"].Add(string.Concat(Buttons.RightShoulder));
					c.KeyStatus["Up"].Add(string.Concat(Buttons.LeftThumbstickUp));
					c.KeyStatus["Down"].Add(string.Concat(Buttons.LeftThumbstickDown));
					c.KeyStatus["Left"].Add(string.Concat(Buttons.LeftThumbstickLeft));
					c.KeyStatus["Right"].Add(string.Concat(Buttons.LeftThumbstickRight));
					c.KeyStatus["LockOn"].Add(string.Concat(Buttons.B));
					c.KeyStatus["Inventory"].Add(string.Concat(Buttons.Y));
					c.KeyStatus["HotbarMinus"].Add(string.Concat(Buttons.LeftTrigger));
					c.KeyStatus["HotbarPlus"].Add(string.Concat(Buttons.RightTrigger));
					c.KeyStatus["Grapple"].Add(string.Concat(Buttons.X));
					c.KeyStatus["MapFull"].Add(string.Concat(Buttons.Start));
					c.KeyStatus["SmartSelect"].Add(string.Concat(Buttons.Back));
					c.KeyStatus["QuickMount"].Add(string.Concat(Buttons.RightStick));
					c.KeyStatus["DpadSnap1"].Add(string.Concat(Buttons.DPadUp));
					c.KeyStatus["DpadSnap3"].Add(string.Concat(Buttons.DPadDown));
					c.KeyStatus["DpadSnap4"].Add(string.Concat(Buttons.DPadLeft));
					c.KeyStatus["DpadSnap2"].Add(string.Concat(Buttons.DPadRight));
					c.KeyStatus["MenuUp"].Add(string.Concat(Buttons.DPadUp));
					c.KeyStatus["MenuDown"].Add(string.Concat(Buttons.DPadDown));
					c.KeyStatus["MenuLeft"].Add(string.Concat(Buttons.DPadLeft));
					c.KeyStatus["MenuRight"].Add(string.Concat(Buttons.DPadRight));
					return;
				default:
					return;
				}
				break;
			case PresetProfiles.ConsolePS:
				switch (mode)
				{
				case InputMode.Keyboard:
					c.KeyStatus["MouseLeft"].Add("Mouse1");
					c.KeyStatus["MouseRight"].Add("Mouse2");
					c.KeyStatus["Up"].Add("W");
					c.KeyStatus["Down"].Add("S");
					c.KeyStatus["Left"].Add("A");
					c.KeyStatus["Right"].Add("D");
					c.KeyStatus["Jump"].Add("Space");
					c.KeyStatus["Inventory"].Add("Escape");
					c.KeyStatus["Grapple"].Add("E");
					c.KeyStatus["SmartSelect"].Add("LeftShift");
					c.KeyStatus["SmartCursor"].Add("LeftControl");
					c.KeyStatus["QuickMount"].Add("R");
					c.KeyStatus["QuickHeal"].Add("H");
					c.KeyStatus["QuickMana"].Add("J");
					c.KeyStatus["QuickBuff"].Add("B");
					c.KeyStatus["MapStyle"].Add("Tab");
					c.KeyStatus["MapFull"].Add("M");
					c.KeyStatus["MapZoomIn"].Add("Add");
					c.KeyStatus["MapZoomOut"].Add("Subtract");
					c.KeyStatus["MapAlphaUp"].Add("PageUp");
					c.KeyStatus["MapAlphaDown"].Add("PageDown");
					c.KeyStatus["Hotbar1"].Add("D1");
					c.KeyStatus["Hotbar2"].Add("D2");
					c.KeyStatus["Hotbar3"].Add("D3");
					c.KeyStatus["Hotbar4"].Add("D4");
					c.KeyStatus["Hotbar5"].Add("D5");
					c.KeyStatus["Hotbar6"].Add("D6");
					c.KeyStatus["Hotbar7"].Add("D7");
					c.KeyStatus["Hotbar8"].Add("D8");
					c.KeyStatus["Hotbar9"].Add("D9");
					c.KeyStatus["Hotbar10"].Add("D0");
					c.KeyStatus["ViewZoomOut"].Add("OemMinus");
					c.KeyStatus["ViewZoomIn"].Add("OemPlus");
					c.KeyStatus["ToggleCreativeMenu"].Add("C");
					c.KeyStatus["Loadout1"].Add("F1");
					c.KeyStatus["Loadout2"].Add("F2");
					c.KeyStatus["Loadout3"].Add("F3");
					c.KeyStatus["ToggleCameraMode"].Add("F4");
					return;
				case InputMode.KeyboardUI:
					c.KeyStatus["MouseLeft"].Add("Mouse1");
					c.KeyStatus["MouseLeft"].Add("Space");
					c.KeyStatus["MouseRight"].Add("Mouse2");
					c.KeyStatus["Up"].Add("W");
					c.KeyStatus["Up"].Add("Up");
					c.KeyStatus["Down"].Add("S");
					c.KeyStatus["Down"].Add("Down");
					c.KeyStatus["Left"].Add("A");
					c.KeyStatus["Left"].Add("Left");
					c.KeyStatus["Right"].Add("D");
					c.KeyStatus["Right"].Add("Right");
					c.KeyStatus["MenuUp"].Add(string.Concat(Buttons.DPadUp));
					c.KeyStatus["MenuDown"].Add(string.Concat(Buttons.DPadDown));
					c.KeyStatus["MenuLeft"].Add(string.Concat(Buttons.DPadLeft));
					c.KeyStatus["MenuRight"].Add(string.Concat(Buttons.DPadRight));
					c.KeyStatus["Inventory"].Add(Keys.Escape.ToString());
					return;
				case InputMode.Mouse:
					break;
				case InputMode.XBoxGamepad:
					c.KeyStatus["MouseLeft"].Add(string.Concat(Buttons.RightShoulder));
					c.KeyStatus["MouseRight"].Add(string.Concat(Buttons.B));
					c.KeyStatus["Up"].Add(string.Concat(Buttons.LeftThumbstickUp));
					c.KeyStatus["Down"].Add(string.Concat(Buttons.LeftThumbstickDown));
					c.KeyStatus["Left"].Add(string.Concat(Buttons.LeftThumbstickLeft));
					c.KeyStatus["Right"].Add(string.Concat(Buttons.LeftThumbstickRight));
					c.KeyStatus["Jump"].Add(string.Concat(Buttons.A));
					c.KeyStatus["LockOn"].Add(string.Concat(Buttons.X));
					c.KeyStatus["Inventory"].Add(string.Concat(Buttons.Y));
					c.KeyStatus["Grapple"].Add(string.Concat(Buttons.LeftShoulder));
					c.KeyStatus["SmartSelect"].Add(string.Concat(Buttons.LeftStick));
					c.KeyStatus["SmartCursor"].Add(string.Concat(Buttons.RightStick));
					c.KeyStatus["HotbarMinus"].Add(string.Concat(Buttons.LeftTrigger));
					c.KeyStatus["HotbarPlus"].Add(string.Concat(Buttons.RightTrigger));
					c.KeyStatus["MapFull"].Add(string.Concat(Buttons.Start));
					c.KeyStatus["DpadRadial1"].Add(string.Concat(Buttons.DPadUp));
					c.KeyStatus["DpadRadial3"].Add(string.Concat(Buttons.DPadDown));
					c.KeyStatus["DpadRadial4"].Add(string.Concat(Buttons.DPadLeft));
					c.KeyStatus["DpadRadial2"].Add(string.Concat(Buttons.DPadRight));
					c.KeyStatus["QuickMount"].Add(string.Concat(Buttons.Back));
					return;
				case InputMode.XBoxGamepadUI:
					c.KeyStatus["MouseLeft"].Add(string.Concat(Buttons.A));
					c.KeyStatus["MouseRight"].Add(string.Concat(Buttons.LeftShoulder));
					c.KeyStatus["SmartCursor"].Add(string.Concat(Buttons.RightShoulder));
					c.KeyStatus["Up"].Add(string.Concat(Buttons.LeftThumbstickUp));
					c.KeyStatus["Down"].Add(string.Concat(Buttons.LeftThumbstickDown));
					c.KeyStatus["Left"].Add(string.Concat(Buttons.LeftThumbstickLeft));
					c.KeyStatus["Right"].Add(string.Concat(Buttons.LeftThumbstickRight));
					c.KeyStatus["Inventory"].Add(string.Concat(Buttons.B));
					c.KeyStatus["Inventory"].Add(string.Concat(Buttons.Y));
					c.KeyStatus["HotbarMinus"].Add(string.Concat(Buttons.LeftTrigger));
					c.KeyStatus["HotbarPlus"].Add(string.Concat(Buttons.RightTrigger));
					c.KeyStatus["Grapple"].Add(string.Concat(Buttons.X));
					c.KeyStatus["MapFull"].Add(string.Concat(Buttons.Start));
					c.KeyStatus["SmartSelect"].Add(string.Concat(Buttons.Back));
					c.KeyStatus["QuickMount"].Add(string.Concat(Buttons.RightStick));
					c.KeyStatus["DpadRadial1"].Add(string.Concat(Buttons.DPadUp));
					c.KeyStatus["DpadRadial3"].Add(string.Concat(Buttons.DPadDown));
					c.KeyStatus["DpadRadial4"].Add(string.Concat(Buttons.DPadLeft));
					c.KeyStatus["DpadRadial2"].Add(string.Concat(Buttons.DPadRight));
					c.KeyStatus["MenuUp"].Add(string.Concat(Buttons.DPadUp));
					c.KeyStatus["MenuDown"].Add(string.Concat(Buttons.DPadDown));
					c.KeyStatus["MenuLeft"].Add(string.Concat(Buttons.DPadLeft));
					c.KeyStatus["MenuRight"].Add(string.Concat(Buttons.DPadRight));
					return;
				default:
					return;
				}
				break;
			case PresetProfiles.ConsoleXBox:
				switch (mode)
				{
				case InputMode.Keyboard:
					c.KeyStatus["MouseLeft"].Add("Mouse1");
					c.KeyStatus["MouseRight"].Add("Mouse2");
					c.KeyStatus["Up"].Add("W");
					c.KeyStatus["Down"].Add("S");
					c.KeyStatus["Left"].Add("A");
					c.KeyStatus["Right"].Add("D");
					c.KeyStatus["Jump"].Add("Space");
					c.KeyStatus["Inventory"].Add("Escape");
					c.KeyStatus["Grapple"].Add("E");
					c.KeyStatus["SmartSelect"].Add("LeftShift");
					c.KeyStatus["SmartCursor"].Add("LeftControl");
					c.KeyStatus["QuickMount"].Add("R");
					c.KeyStatus["QuickHeal"].Add("H");
					c.KeyStatus["QuickMana"].Add("J");
					c.KeyStatus["QuickBuff"].Add("B");
					c.KeyStatus["MapStyle"].Add("Tab");
					c.KeyStatus["MapFull"].Add("M");
					c.KeyStatus["MapZoomIn"].Add("Add");
					c.KeyStatus["MapZoomOut"].Add("Subtract");
					c.KeyStatus["MapAlphaUp"].Add("PageUp");
					c.KeyStatus["MapAlphaDown"].Add("PageDown");
					c.KeyStatus["Hotbar1"].Add("D1");
					c.KeyStatus["Hotbar2"].Add("D2");
					c.KeyStatus["Hotbar3"].Add("D3");
					c.KeyStatus["Hotbar4"].Add("D4");
					c.KeyStatus["Hotbar5"].Add("D5");
					c.KeyStatus["Hotbar6"].Add("D6");
					c.KeyStatus["Hotbar7"].Add("D7");
					c.KeyStatus["Hotbar8"].Add("D8");
					c.KeyStatus["Hotbar9"].Add("D9");
					c.KeyStatus["Hotbar10"].Add("D0");
					c.KeyStatus["ViewZoomOut"].Add("OemMinus");
					c.KeyStatus["ViewZoomIn"].Add("OemPlus");
					c.KeyStatus["ToggleCreativeMenu"].Add("C");
					c.KeyStatus["Loadout1"].Add("F1");
					c.KeyStatus["Loadout2"].Add("F2");
					c.KeyStatus["Loadout3"].Add("F3");
					c.KeyStatus["ToggleCameraMode"].Add("F4");
					return;
				case InputMode.KeyboardUI:
					c.KeyStatus["MouseLeft"].Add("Mouse1");
					c.KeyStatus["MouseLeft"].Add("Space");
					c.KeyStatus["MouseRight"].Add("Mouse2");
					c.KeyStatus["Up"].Add("W");
					c.KeyStatus["Up"].Add("Up");
					c.KeyStatus["Down"].Add("S");
					c.KeyStatus["Down"].Add("Down");
					c.KeyStatus["Left"].Add("A");
					c.KeyStatus["Left"].Add("Left");
					c.KeyStatus["Right"].Add("D");
					c.KeyStatus["Right"].Add("Right");
					c.KeyStatus["MenuUp"].Add(string.Concat(Buttons.DPadUp));
					c.KeyStatus["MenuDown"].Add(string.Concat(Buttons.DPadDown));
					c.KeyStatus["MenuLeft"].Add(string.Concat(Buttons.DPadLeft));
					c.KeyStatus["MenuRight"].Add(string.Concat(Buttons.DPadRight));
					c.KeyStatus["Inventory"].Add(Keys.Escape.ToString());
					return;
				case InputMode.Mouse:
					break;
				case InputMode.XBoxGamepad:
					c.KeyStatus["MouseLeft"].Add(string.Concat(Buttons.RightTrigger));
					c.KeyStatus["MouseRight"].Add(string.Concat(Buttons.B));
					c.KeyStatus["Up"].Add(string.Concat(Buttons.LeftThumbstickUp));
					c.KeyStatus["Down"].Add(string.Concat(Buttons.LeftThumbstickDown));
					c.KeyStatus["Left"].Add(string.Concat(Buttons.LeftThumbstickLeft));
					c.KeyStatus["Right"].Add(string.Concat(Buttons.LeftThumbstickRight));
					c.KeyStatus["Jump"].Add(string.Concat(Buttons.A));
					c.KeyStatus["LockOn"].Add(string.Concat(Buttons.X));
					c.KeyStatus["Inventory"].Add(string.Concat(Buttons.Y));
					c.KeyStatus["Grapple"].Add(string.Concat(Buttons.LeftTrigger));
					c.KeyStatus["SmartSelect"].Add(string.Concat(Buttons.LeftStick));
					c.KeyStatus["SmartCursor"].Add(string.Concat(Buttons.RightStick));
					c.KeyStatus["HotbarMinus"].Add(string.Concat(Buttons.LeftShoulder));
					c.KeyStatus["HotbarPlus"].Add(string.Concat(Buttons.RightShoulder));
					c.KeyStatus["MapFull"].Add(string.Concat(Buttons.Start));
					c.KeyStatus["DpadRadial1"].Add(string.Concat(Buttons.DPadUp));
					c.KeyStatus["DpadRadial3"].Add(string.Concat(Buttons.DPadDown));
					c.KeyStatus["DpadRadial4"].Add(string.Concat(Buttons.DPadLeft));
					c.KeyStatus["DpadRadial2"].Add(string.Concat(Buttons.DPadRight));
					c.KeyStatus["QuickMount"].Add(string.Concat(Buttons.Back));
					return;
				case InputMode.XBoxGamepadUI:
					c.KeyStatus["MouseLeft"].Add(string.Concat(Buttons.A));
					c.KeyStatus["MouseRight"].Add(string.Concat(Buttons.LeftShoulder));
					c.KeyStatus["SmartCursor"].Add(string.Concat(Buttons.RightShoulder));
					c.KeyStatus["Up"].Add(string.Concat(Buttons.LeftThumbstickUp));
					c.KeyStatus["Down"].Add(string.Concat(Buttons.LeftThumbstickDown));
					c.KeyStatus["Left"].Add(string.Concat(Buttons.LeftThumbstickLeft));
					c.KeyStatus["Right"].Add(string.Concat(Buttons.LeftThumbstickRight));
					c.KeyStatus["Inventory"].Add(string.Concat(Buttons.B));
					c.KeyStatus["Inventory"].Add(string.Concat(Buttons.Y));
					c.KeyStatus["HotbarMinus"].Add(string.Concat(Buttons.LeftTrigger));
					c.KeyStatus["HotbarPlus"].Add(string.Concat(Buttons.RightTrigger));
					c.KeyStatus["Grapple"].Add(string.Concat(Buttons.X));
					c.KeyStatus["MapFull"].Add(string.Concat(Buttons.Start));
					c.KeyStatus["SmartSelect"].Add(string.Concat(Buttons.Back));
					c.KeyStatus["QuickMount"].Add(string.Concat(Buttons.RightStick));
					c.KeyStatus["DpadRadial1"].Add(string.Concat(Buttons.DPadUp));
					c.KeyStatus["DpadRadial3"].Add(string.Concat(Buttons.DPadDown));
					c.KeyStatus["DpadRadial4"].Add(string.Concat(Buttons.DPadLeft));
					c.KeyStatus["DpadRadial2"].Add(string.Concat(Buttons.DPadRight));
					c.KeyStatus["MenuUp"].Add(string.Concat(Buttons.DPadUp));
					c.KeyStatus["MenuDown"].Add(string.Concat(Buttons.DPadDown));
					c.KeyStatus["MenuLeft"].Add(string.Concat(Buttons.DPadLeft));
					c.KeyStatus["MenuRight"].Add(string.Concat(Buttons.DPadRight));
					break;
				default:
					return;
				}
				break;
			default:
				return;
			}
		}

		// Token: 0x06001C06 RID: 7174 RVA: 0x00525509 File Offset: 0x00523709
		public static void SetZoom_UI()
		{
			PlayerInput.SetZoom_Scaled(1f / Main.UIScale);
		}

		// Token: 0x06001C07 RID: 7175 RVA: 0x0052551B File Offset: 0x0052371B
		public static void SetZoom_Background()
		{
			PlayerInput.SetZoom_Scaled(1f / Main.BackgroundViewMatrix.RenderZoom.X);
		}

		// Token: 0x06001C08 RID: 7176 RVA: 0x00525537 File Offset: 0x00523737
		public static void SetZoom_World()
		{
			PlayerInput.SetZoom_Unscaled();
			PlayerInput.SetZoom_MouseInWorld();
		}

		// Token: 0x06001C09 RID: 7177 RVA: 0x00525543 File Offset: 0x00523743
		public static void SetZoom_Unscaled()
		{
			Main.lastMouseX = PlayerInput._originalLastMouseX;
			Main.lastMouseY = PlayerInput._originalLastMouseY;
			Main.mouseX = PlayerInput._originalMouseX;
			Main.mouseY = PlayerInput._originalMouseY;
			Main.screenWidth = PlayerInput._originalScreenWidth;
			Main.screenHeight = PlayerInput._originalScreenHeight;
		}

		// Token: 0x06001C0A RID: 7178 RVA: 0x00525584 File Offset: 0x00523784
		public static void SetZoom_MouseInWorld()
		{
			Vector2 vector = Main.screenPosition + new Vector2((float)Main.screenWidth, (float)Main.screenHeight) / 2f;
			Vector2 value = Main.screenPosition + new Vector2((float)PlayerInput._originalMouseX, (float)PlayerInput._originalMouseY);
			Vector2 value2 = Main.screenPosition + new Vector2((float)PlayerInput._originalLastMouseX, (float)PlayerInput._originalLastMouseY);
			Vector2 value3 = value - vector;
			Vector2 value4 = value2 - vector;
			float scaleFactor = 1f / Main.GameViewMatrix.RenderZoom.X;
			Vector2 vector2 = vector - Main.screenPosition + value3 * scaleFactor;
			Main.mouseX = (int)vector2.X;
			Main.mouseY = (int)vector2.Y;
			Vector2 vector3 = vector - Main.screenPosition + value4 * scaleFactor;
			Main.lastMouseX = (int)vector3.X;
			Main.lastMouseY = (int)vector3.Y;
		}

		// Token: 0x06001C0B RID: 7179 RVA: 0x00525674 File Offset: 0x00523874
		private static void SetZoom_Scaled(float scale)
		{
			Main.lastMouseX = (int)((float)PlayerInput._originalLastMouseX * scale);
			Main.lastMouseY = (int)((float)PlayerInput._originalLastMouseY * scale);
			Main.mouseX = (int)((float)PlayerInput._originalMouseX * scale);
			Main.mouseY = (int)((float)PlayerInput._originalMouseY * scale);
			Main.screenWidth = (int)((float)PlayerInput._originalScreenWidth * scale);
			Main.screenHeight = (int)((float)PlayerInput._originalScreenHeight * scale);
		}

		// Token: 0x040016F9 RID: 5881
		public static Vector2 RawMouseScale = Vector2.One;

		// Token: 0x040016FA RID: 5882
		public static TriggersPack Triggers = new TriggersPack();

		// Token: 0x040016FB RID: 5883
		public static List<string> KnownTriggers = new List<string>
		{
			"MouseLeft",
			"MouseRight",
			"Up",
			"Down",
			"Left",
			"Right",
			"Jump",
			"Throw",
			"Inventory",
			"Grapple",
			"SmartSelect",
			"SmartCursor",
			"QuickMount",
			"QuickHeal",
			"QuickMana",
			"QuickBuff",
			"MapZoomIn",
			"MapZoomOut",
			"MapAlphaUp",
			"MapAlphaDown",
			"MapFull",
			"MapStyle",
			"Hotbar1",
			"Hotbar2",
			"Hotbar3",
			"Hotbar4",
			"Hotbar5",
			"Hotbar6",
			"Hotbar7",
			"Hotbar8",
			"Hotbar9",
			"Hotbar10",
			"HotbarMinus",
			"HotbarPlus",
			"DpadRadial1",
			"DpadRadial2",
			"DpadRadial3",
			"DpadRadial4",
			"RadialHotbar",
			"RadialQuickbar",
			"DpadSnap1",
			"DpadSnap2",
			"DpadSnap3",
			"DpadSnap4",
			"MenuUp",
			"MenuDown",
			"MenuLeft",
			"MenuRight",
			"LockOn",
			"ViewZoomIn",
			"ViewZoomOut",
			"Loadout1",
			"Loadout2",
			"Loadout3",
			"PreviousLoadout",
			"NextLoadout",
			"ToggleCameraMode",
			"ToggleCreativeMenu",
			"ArmorSetAbility",
			"Dash"
		};

		// Token: 0x040016FC RID: 5884
		private static bool _canReleaseRebindingLock = true;

		// Token: 0x040016FD RID: 5885
		private static int _memoOfLastPoint = -1;

		// Token: 0x040016FE RID: 5886
		public static int NavigatorRebindingLock;

		// Token: 0x040016FF RID: 5887
		public static string BlockedKey = "";

		// Token: 0x04001700 RID: 5888
		private static string _listeningTrigger;

		// Token: 0x04001701 RID: 5889
		private static InputMode _listeningInputMode;

		// Token: 0x04001702 RID: 5890
		public static Dictionary<string, PlayerInputProfile> Profiles = new Dictionary<string, PlayerInputProfile>();

		// Token: 0x04001703 RID: 5891
		public static Dictionary<string, PlayerInputProfile> OriginalProfiles = new Dictionary<string, PlayerInputProfile>();

		// Token: 0x04001704 RID: 5892
		private static string _selectedProfile;

		// Token: 0x04001705 RID: 5893
		private static PlayerInputProfile _currentProfile;

		// Token: 0x04001706 RID: 5894
		private static InputMode _inputMode = InputMode.Keyboard;

		// Token: 0x04001707 RID: 5895
		private static Buttons[] ButtonsGamepad = (Buttons[])Enum.GetValues(typeof(Buttons));

		// Token: 0x04001708 RID: 5896
		public static bool GrappleAndInteractAreShared;

		// Token: 0x04001709 RID: 5897
		public static SmartSelectGamepadPointer smartSelectPointer = new SmartSelectGamepadPointer();

		// Token: 0x0400170A RID: 5898
		public static bool UseSteamDeckIfPossible;

		// Token: 0x0400170B RID: 5899
		private static string _invalidatorCheck = "";

		// Token: 0x0400170C RID: 5900
		private static bool _lastActivityState;

		// Token: 0x0400170D RID: 5901
		public static MouseState MouseInfo;

		// Token: 0x0400170E RID: 5902
		public static MouseState MouseInfoOld;

		// Token: 0x0400170F RID: 5903
		public static int MouseX;

		// Token: 0x04001710 RID: 5904
		public static int MouseY;

		// Token: 0x04001711 RID: 5905
		public static bool LockGamepadTileUseButton = false;

		// Token: 0x04001712 RID: 5906
		public static List<string> MouseKeys = new List<string>();

		// Token: 0x04001713 RID: 5907
		public static int PreUIX;

		// Token: 0x04001714 RID: 5908
		public static int PreUIY;

		// Token: 0x04001715 RID: 5909
		public static int PreLockOnX;

		// Token: 0x04001716 RID: 5910
		public static int PreLockOnY;

		// Token: 0x04001717 RID: 5911
		public static int ScrollWheelValue;

		// Token: 0x04001718 RID: 5912
		public static int ScrollWheelValueOld;

		// Token: 0x04001719 RID: 5913
		public static int ScrollWheelDelta;

		// Token: 0x0400171A RID: 5914
		public static int ScrollWheelDeltaForUI;

		// Token: 0x0400171B RID: 5915
		public static bool GamepadAllowScrolling;

		// Token: 0x0400171C RID: 5916
		public static int GamepadScrollValue;

		// Token: 0x0400171D RID: 5917
		public static Vector2 GamepadThumbstickLeft = Vector2.Zero;

		// Token: 0x0400171E RID: 5918
		public static Vector2 GamepadThumbstickRight = Vector2.Zero;

		// Token: 0x0400171F RID: 5919
		private static PlayerInput.FastUseItemMemory _fastUseMemory;

		// Token: 0x04001720 RID: 5920
		private static bool _InBuildingMode;

		// Token: 0x04001721 RID: 5921
		private static int _UIPointForBuildingMode = -1;

		// Token: 0x04001722 RID: 5922
		public static bool WritingText;

		// Token: 0x04001723 RID: 5923
		private static int _originalMouseX;

		// Token: 0x04001724 RID: 5924
		private static int _originalMouseY;

		// Token: 0x04001725 RID: 5925
		private static int _originalLastMouseX;

		// Token: 0x04001726 RID: 5926
		private static int _originalLastMouseY;

		// Token: 0x04001727 RID: 5927
		private static int _originalScreenWidth;

		// Token: 0x04001728 RID: 5928
		private static int _originalScreenHeight;

		// Token: 0x04001729 RID: 5929
		private static List<string> _buttonsLocked = new List<string>();

		// Token: 0x0400172A RID: 5930
		public static Vector2 HousingMouseOffset;

		// Token: 0x0400172B RID: 5931
		public static bool PreventCursorModeSwappingToGamepad = false;

		// Token: 0x0400172C RID: 5932
		public static bool PreventFirstMousePositionGrab = false;

		// Token: 0x0400172D RID: 5933
		private static int[] DpadSnapCooldown = new int[4];

		// Token: 0x0400172E RID: 5934
		public static bool AllowExecutionOfGamepadInstructions = true;

		// Token: 0x0400172F RID: 5935
		private static readonly List<string> _keysToLocalize = new List<string>();

		// Token: 0x0200015B RID: 347
		public class MiscSettingsTEMP
		{
			// Token: 0x04001730 RID: 5936
			public static bool HotbarRadialShouldBeUsed = true;
		}

		// Token: 0x0200015C RID: 348
		public static class SettingsForUI
		{
			// Token: 0x1700029C RID: 668
			// (get) Token: 0x06001C10 RID: 7184 RVA: 0x00525A57 File Offset: 0x00523C57
			// (set) Token: 0x06001C11 RID: 7185 RVA: 0x00525A5E File Offset: 0x00523C5E
			public static CursorMode CurrentCursorMode { get; private set; }

			// Token: 0x06001C12 RID: 7186 RVA: 0x00525A66 File Offset: 0x00523C66
			public static void SetCursorMode(CursorMode cursorMode)
			{
				if (DebugOptions.ForceGamepad && cursorMode == CursorMode.Mouse)
				{
					return;
				}
				PlayerInput.SettingsForUI.CurrentCursorMode = cursorMode;
				if (PlayerInput.SettingsForUI.CurrentCursorMode == CursorMode.Mouse)
				{
					PlayerInput.SettingsForUI.FramesSinceLastTimeInMouseMode = 0;
				}
			}

			// Token: 0x1700029D RID: 669
			// (get) Token: 0x06001C13 RID: 7187 RVA: 0x00521B45 File Offset: 0x0051FD45
			public static bool ShowGamepadHints
			{
				get
				{
					return PlayerInput.UsingGamepad || PlayerInput.SteamDeckIsUsed;
				}
			}

			// Token: 0x1700029E RID: 670
			// (get) Token: 0x06001C14 RID: 7188 RVA: 0x00525A86 File Offset: 0x00523C86
			public static bool AllowSecondaryGamepadAim
			{
				get
				{
					return PlayerInput.SettingsForUI.CurrentCursorMode == CursorMode.Gamepad || !PlayerInput.SteamDeckIsUsed;
				}
			}

			// Token: 0x1700029F RID: 671
			// (get) Token: 0x06001C15 RID: 7189 RVA: 0x00525A9A File Offset: 0x00523C9A
			public static bool PushEquipmentAreaUp
			{
				get
				{
					return PlayerInput.UsingGamepad && !PlayerInput.SteamDeckIsUsed && (Main.showFrameRate || !Main.GamepadDisableInstructionsDisplay);
				}
			}

			// Token: 0x170002A0 RID: 672
			// (get) Token: 0x06001C16 RID: 7190 RVA: 0x00525ABD File Offset: 0x00523CBD
			public static bool ShowGamepadCursor
			{
				get
				{
					if (PlayerInput.ControllerHousingCursorActive)
					{
						return true;
					}
					if (!PlayerInput.SteamDeckIsUsed)
					{
						return PlayerInput.UsingGamepad;
					}
					return PlayerInput.SettingsForUI.CurrentCursorMode == CursorMode.Gamepad;
				}
			}

			// Token: 0x170002A1 RID: 673
			// (get) Token: 0x06001C17 RID: 7191 RVA: 0x00525ADD File Offset: 0x00523CDD
			public static bool HighlightThingsForMouse
			{
				get
				{
					return !PlayerInput.UsingGamepadUI || PlayerInput.SettingsForUI.CurrentCursorMode == CursorMode.Mouse;
				}
			}

			// Token: 0x170002A2 RID: 674
			// (get) Token: 0x06001C18 RID: 7192 RVA: 0x00525AF0 File Offset: 0x00523CF0
			// (set) Token: 0x06001C19 RID: 7193 RVA: 0x00525AF7 File Offset: 0x00523CF7
			public static int FramesSinceLastTimeInMouseMode { get; private set; }

			// Token: 0x170002A3 RID: 675
			// (get) Token: 0x06001C1A RID: 7194 RVA: 0x00525AFF File Offset: 0x00523CFF
			public static bool PreventHighlightsForGamepad
			{
				get
				{
					return PlayerInput.SettingsForUI.FramesSinceLastTimeInMouseMode == 0;
				}
			}

			// Token: 0x06001C1B RID: 7195 RVA: 0x00525B09 File Offset: 0x00523D09
			public static void UpdateCounters()
			{
				if (PlayerInput.SettingsForUI.CurrentCursorMode != CursorMode.Mouse)
				{
					PlayerInput.SettingsForUI.FramesSinceLastTimeInMouseMode++;
				}
			}

			// Token: 0x06001C1C RID: 7196 RVA: 0x00525B1E File Offset: 0x00523D1E
			public static void TryRevertingToMouseMode()
			{
				if (PlayerInput.SettingsForUI.FramesSinceLastTimeInMouseMode > 0)
				{
					return;
				}
				PlayerInput.SettingsForUI.SetCursorMode(CursorMode.Mouse);
				PlayerInput.CurrentInputMode = InputMode.Mouse;
				PlayerInput.Triggers.Current.UsedMovementKey = false;
				PlayerInput.NavigatorUnCachePosition();
			}

			// Token: 0x06001C1D RID: 7197 RVA: 0x00525B4C File Offset: 0x00523D4C
			internal static void AddInputSnapshotComponents()
			{
				StateSnapshot.Input.AddVal<CursorMode>("PlayerInput.SettingsForUI.CurrentCursorMode", () => PlayerInput.SettingsForUI.CurrentCursorMode, delegate(CursorMode v)
				{
					PlayerInput.SettingsForUI.CurrentCursorMode = v;
				});
				StateSnapshot.Input.AddVal<int>("PlayerInput.SettingsForUI.FramesSinceLastTimeInMouseMode", () => PlayerInput.SettingsForUI.FramesSinceLastTimeInMouseMode, delegate(int v)
				{
					PlayerInput.SettingsForUI.FramesSinceLastTimeInMouseMode = v;
				});
			}
		}

		// Token: 0x0200015E RID: 350
		private struct FastUseItemMemory
		{
			// Token: 0x06001C24 RID: 7204 RVA: 0x00525C20 File Offset: 0x00523E20
			public bool TryStartForItemSlot(Player player, int itemSlot)
			{
				if (player.UsingOrReusingItem)
				{
					return false;
				}
				if (itemSlot < 0 || itemSlot >= 50)
				{
					this.Clear();
					return false;
				}
				this._player = player;
				this._slot = itemSlot;
				this._itemType = this._player.inventory[itemSlot].type;
				this._shouldFastUse = true;
				this._isMouseItem = false;
				ItemSlot.PickupItemIntoMouse(player.inventory, 0, itemSlot, player);
				return true;
			}

			// Token: 0x06001C25 RID: 7205 RVA: 0x00525C8B File Offset: 0x00523E8B
			public bool TryStartForMouse(Player player)
			{
				if (player.UsingOrReusingItem)
				{
					return false;
				}
				this._player = player;
				this._slot = -1;
				this._itemType = Main.mouseItem.type;
				this._shouldFastUse = true;
				this._isMouseItem = true;
				return true;
			}

			// Token: 0x06001C26 RID: 7206 RVA: 0x00525CC4 File Offset: 0x00523EC4
			public void Clear()
			{
				this._shouldFastUse = false;
			}

			// Token: 0x06001C27 RID: 7207 RVA: 0x00525CD0 File Offset: 0x00523ED0
			public bool CanFastUse()
			{
				if (!this._shouldFastUse)
				{
					return false;
				}
				if (this._isMouseItem)
				{
					return Main.mouseItem.type == this._itemType;
				}
				return this._player.inventory[this._slot].type == this._itemType;
			}

			// Token: 0x06001C28 RID: 7208 RVA: 0x00525D24 File Offset: 0x00523F24
			public void EndFastUse()
			{
				if (!this._shouldFastUse)
				{
					return;
				}
				if (!this._isMouseItem && this._player.inventory[this._slot].IsAir)
				{
					Utils.Swap<Item>(ref Main.mouseItem, ref this._player.inventory[this._slot]);
				}
				this.Clear();
			}

			// Token: 0x04001738 RID: 5944
			private int _slot;

			// Token: 0x04001739 RID: 5945
			private int _itemType;

			// Token: 0x0400173A RID: 5946
			private bool _shouldFastUse;

			// Token: 0x0400173B RID: 5947
			private bool _isMouseItem;

			// Token: 0x0400173C RID: 5948
			[CloneByReference]
			private Player _player;
		}
	}
}

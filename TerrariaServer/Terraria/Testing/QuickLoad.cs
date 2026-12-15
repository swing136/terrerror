using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Newtonsoft.Json;
using ReLogic.OS;
using Terraria.GameContent.UI.States;
using Terraria.IO;
using Terraria.Localization;
using Terraria.Utilities;
using Terraria.WorldBuilding;

namespace Terraria.Testing
{
	// Token: 0x0200026A RID: 618
	public abstract class QuickLoad
	{
		// Token: 0x06001F97 RID: 8087
		protected abstract void Start();

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06001F98 RID: 8088 RVA: 0x0052564C File Offset: 0x0052384C
		public static bool QuickLoading
		{
			get
			{
				return QuickLoad._loadedConfig != null;
			}
		}

		// Token: 0x06001F99 RID: 8089 RVA: 0x00525658 File Offset: 0x00523858
		public static void Load()
		{
			if (!QuickLoad.TryRead(out QuickLoad._loadedConfig))
			{
				return;
			}
			if (QuickLoad.ShiftHeld())
			{
				QuickLoad._loadedConfig = null;
				Platform.Get<IWindowService>().Activate(Main.instance.Window);
				if (MessageBox.Show("Quick Load skipped. Do you want to delete the configuration?", "", MessageBoxButtons.YesNo, MessageBoxIcon.None) == DialogResult.Yes)
				{
					QuickLoad.Clear();
				}
			}
		}

		// Token: 0x06001F9A RID: 8090 RVA: 0x005256AC File Offset: 0x005238AC
		public static void OnContentLoaded()
		{
			try
			{
				if (QuickLoad._loadedConfig != null)
				{
					QuickLoad._loadedConfig.Start();
				}
			}
			catch (Exception arg)
			{
				if (MessageBox.Show("Do you want to delete the configuration?\n\n" + arg, "Quickload Error", MessageBoxButtons.YesNo, MessageBoxIcon.Error) == DialogResult.Yes)
				{
					QuickLoad.Clear();
				}
			}
		}

		// Token: 0x06001F9B RID: 8091 RVA: 0x00525700 File Offset: 0x00523900
		public static QuickLoad Deserialize(string json)
		{
			return JsonConvert.DeserializeObject<QuickLoad>(json, QuickLoad.SerializerSettings);
		}

		// Token: 0x06001F9C RID: 8092 RVA: 0x0052570D File Offset: 0x0052390D
		public static string Serialize(QuickLoad config)
		{
			return JsonConvert.SerializeObject(config, typeof(QuickLoad), QuickLoad.SerializerSettings);
		}

		// Token: 0x06001F9D RID: 8093 RVA: 0x00525724 File Offset: 0x00523924
		public static bool TryRead(out QuickLoad config)
		{
			config = null;
			bool result;
			try
			{
				if (!File.Exists(QuickLoad.FilePath))
				{
					result = false;
				}
				else
				{
					config = QuickLoad.Deserialize(File.ReadAllText(QuickLoad.FilePath));
					result = true;
				}
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06001F9E RID: 8094 RVA: 0x00525770 File Offset: 0x00523970
		public static void Set(QuickLoad config)
		{
			File.WriteAllText(QuickLoad.FilePath, QuickLoad.Serialize(config));
		}

		// Token: 0x06001F9F RID: 8095 RVA: 0x00525782 File Offset: 0x00523982
		public static void Clear()
		{
			if (File.Exists(QuickLoad.FilePath))
			{
				File.Delete(QuickLoad.FilePath);
			}
		}

		// Token: 0x06001FA0 RID: 8096 RVA: 0x0052579C File Offset: 0x0052399C
		private static bool ShiftHeld()
		{
			if (Keyboard.GetState().PressingShift())
			{
				return true;
			}
			try
			{
				if (Platform.IsWindows)
				{
					return QuickLoad.ShiftHeldWin();
				}
				if (Platform.IsOSX)
				{
					return QuickLoad.ShiftHeldOSX();
				}
				if (Platform.IsLinux)
				{
					return QuickLoad.ShiftHeldX11();
				}
			}
			catch (Exception)
			{
			}
			return false;
		}

		// Token: 0x06001FA1 RID: 8097
		[DllImport("user32.dll")]
		private static extern short GetAsyncKeyState(int vKey);

		// Token: 0x06001FA2 RID: 8098 RVA: 0x00525800 File Offset: 0x00523A00
		private static bool ShiftHeldWin()
		{
			return ((int)QuickLoad.GetAsyncKeyState(160) & 32768) != 0 || ((int)QuickLoad.GetAsyncKeyState(161) & 32768) != 0;
		}

		// Token: 0x06001FA3 RID: 8099
		[DllImport("/System/Library/Frameworks/CoreGraphics.framework/CoreGraphics")]
		private static extern ulong CGEventSourceFlagsState(uint stateID);

		// Token: 0x06001FA4 RID: 8100 RVA: 0x00525829 File Offset: 0x00523A29
		private static bool ShiftHeldOSX()
		{
			return (QuickLoad.CGEventSourceFlagsState(1U) & 131072UL) > 0UL;
		}

		// Token: 0x06001FA5 RID: 8101
		[DllImport("libX11")]
		private static extern IntPtr XOpenDisplay(IntPtr display);

		// Token: 0x06001FA6 RID: 8102
		[DllImport("libX11")]
		private static extern void XCloseDisplay(IntPtr display);

		// Token: 0x06001FA7 RID: 8103
		[DllImport("libX11")]
		private static extern int XQueryKeymap(IntPtr display, byte[] keys_return);

		// Token: 0x06001FA8 RID: 8104
		[DllImport("libX11")]
		private static extern int XKeysymToKeycode(IntPtr display, ulong keysym);

		// Token: 0x06001FA9 RID: 8105 RVA: 0x0052583C File Offset: 0x00523A3C
		private static bool ShiftHeldX11()
		{
			IntPtr intPtr = QuickLoad.XOpenDisplay(IntPtr.Zero);
			if (intPtr == IntPtr.Zero)
			{
				return false;
			}
			bool result;
			try
			{
				int num = QuickLoad.XKeysymToKeycode(intPtr, 65505UL);
				int num2 = QuickLoad.XKeysymToKeycode(intPtr, 65506UL);
				byte[] array = new byte[32];
				QuickLoad.XQueryKeymap(intPtr, array);
				bool flag = ((int)array[num / 8] & 1 << num % 8) != 0;
				bool flag2 = ((int)array[num2 / 8] & 1 << num2 % 8) != 0;
				result = (flag || flag2);
			}
			finally
			{
				QuickLoad.XCloseDisplay(intPtr);
			}
			return result;
		}

		// Token: 0x04001AEE RID: 6894
		private static readonly string FilePath = Path.Combine(Main.SavePath, "dev-quickload.json");

		// Token: 0x04001AEF RID: 6895
		private static readonly JsonSerializerSettings SerializerSettings = new JsonSerializerSettings
		{
			ContractResolver = new EasyDeserializationJsonContractResolver(),
			TypeNameHandling = 4
		};

		// Token: 0x04001AF0 RID: 6896
		private static QuickLoad _loadedConfig;

		// Token: 0x0200026B RID: 619
		public class JoinWorld : QuickLoad
		{
			// Token: 0x06001FAC RID: 8108 RVA: 0x00525908 File Offset: 0x00523B08
			protected override void Start()
			{
				string s;
				int num;
				if (Program.LaunchParameters.TryGetValue("-quickloadclient", out s) && int.TryParse(s, out num) && num < this.ExtraClients.Count)
				{
					this.ExtraClients[num].Start();
					return;
				}
				if (this.ExtraClients != null)
				{
					this.LaunchExtraClients();
				}
				this.RestoreWindowBounds();
				this.SelectPlayerAndWorld();
				this.PlayWorldOrJoinServer();
			}

			// Token: 0x06001FAD RID: 8109 RVA: 0x00525974 File Offset: 0x00523B74
			private void RestoreWindowBounds()
			{
				if (this.WindowedBounds == null)
				{
					return;
				}
				Rectangle value = this.WindowedBounds.Value;
				if (Platform.Get<IWindowService>().IsSizeable(Main.instance.Window))
				{
					Main.SetResolution(value.Width, value.Height);
					Platform.Get<IWindowService>().SetPosition(Main.instance.Window, value.X, value.Y);
				}
			}

			// Token: 0x06001FAE RID: 8110 RVA: 0x005259E2 File Offset: 0x00523BE2
			private void SaveWindowBounds()
			{
				if (Platform.Get<IWindowService>().IsSizeable(Main.instance.Window))
				{
					this.WindowedBounds = new Rectangle?(Platform.Get<IWindowService>().GetBounds(Main.instance.Window));
				}
			}

			// Token: 0x06001FAF RID: 8111 RVA: 0x00525A1C File Offset: 0x00523C1C
			private void LaunchExtraClients()
			{
				for (int i = 0; i < this.ExtraClients.Count; i++)
				{
					Process.Start(Process.GetCurrentProcess().ProcessName, "-quickloadclient " + i);
				}
			}

			// Token: 0x06001FB0 RID: 8112 RVA: 0x00525A60 File Offset: 0x00523C60
			protected void SelectPlayerAndWorld()
			{
				Main.LoadPlayers();
				Main.SelectPlayer(Main.PlayerList.Single((PlayerFileData p) => p.Path == this.PlayerPath));
				if (!string.IsNullOrEmpty(this.WorldPath))
				{
					Main.LoadWorlds();
					Main.WorldList.Single((WorldFileData w) => w.Path == this.WorldPath).SetAsActive();
				}
			}

			// Token: 0x06001FB1 RID: 8113 RVA: 0x00525ABC File Offset: 0x00523CBC
			protected void PlayWorldOrJoinServer()
			{
				WorldGen.Hooks.OnWorldLoad += this.OnWorldLoad;
				Main.menuMode = 10;
				if (this.ServerIPText == null)
				{
					WorldGen.playWorld();
					return;
				}
				Netplay.ServerPassword = this.ServerPassword;
				if (this.IsHostAndPlay)
				{
					Main.HostAndPlay();
					return;
				}
				Main.autoPass = true;
				Netplay.SetRemoteIP(this.ServerIPText);
				Netplay.StartTcpClient();
				Main.statusText = Language.GetTextValue("Net.ConnectingTo", this.ServerIPText);
			}

			// Token: 0x06001FB2 RID: 8114 RVA: 0x00525B34 File Offset: 0x00523D34
			private void OnWorldLoad()
			{
				WorldGen.Hooks.OnWorldLoad -= this.OnWorldLoad;
				if (Main.ActiveWorldFileData.Path != this.WorldPath || Main.ActivePlayerFileData.Path != this.PlayerPath || (this.ServerIPText != null && Main.netMode != 1) || (Main.netMode == 1 && this.ServerIPText != Netplay.ServerIPText))
				{
					return;
				}
				if (this.PlayerPosition != Vector2.Zero)
				{
					Main.LocalPlayer.position = this.PlayerPosition;
					Main.LocalPlayer.ResetFallDamage();
				}
				if (this.MountType != 0)
				{
					Main.LocalPlayer.mount.SetMount(this.MountType, Main.LocalPlayer);
				}
				DebugUtils.QuickSPMessage("/onquickload");
			}

			// Token: 0x06001FB3 RID: 8115 RVA: 0x00525C04 File Offset: 0x00523E04
			public virtual QuickLoad.JoinWorld WithCurrentState()
			{
				this.SaveWindowBounds();
				Main.SaveSettings();
				if (!Main.gameMenu)
				{
					Player.SavePlayer(Main.ActivePlayerFileData, false, false);
				}
				if (Main.WorldFileMetadata == null)
				{
					Main.WorldFileMetadata = FileMetadata.FromCurrentSettings(FileType.World);
				}
				if (Main.netMode != 1)
				{
					WorldFile.SaveWorld(false, false, false);
				}
				this.PlayerPath = Main.ActivePlayerFileData.Path;
				this.WorldPath = Main.ActiveWorldFileData.Path;
				if (Main.netMode == 1)
				{
					this.ServerIPText = Netplay.ServerIPText;
					this.ServerPassword = Netplay.ServerPassword;
					this.IsHostAndPlay = Netplay.IsHostAndPlay;
					if (this.IsHostAndPlay)
					{
						NetMessage.SendData(94, -1, -1, NetworkText.FromLiteral("/quickload-clientprobe"), 0, 0f, 0f, 0f, 0, 0, 0);
					}
				}
				if (!Main.gameMenu)
				{
					this.PlayerPosition = Main.LocalPlayer.position;
					this.MountType = Main.LocalPlayer.mount.Type;
				}
				this.InDebugRegenUI = (UIWorldGenDebug.ActiveInstance != null);
				if (this.InDebugRegenUI)
				{
					if (UIWorldGenDebug.CurrentTargetOrLatestPass != null)
					{
						this.RegenTargetPassName = UIWorldGenDebug.CurrentTargetOrLatestPass.Name;
					}
					this.RegenSnapshotFrequency = WorldGenerator.CurrentController.SnapshotFrequency;
					this.RegenPauseOnHashMismatch = WorldGenerator.CurrentController.PauseOnHashMismatch;
				}
				return this;
			}

			// Token: 0x06001FB4 RID: 8116 RVA: 0x00525D44 File Offset: 0x00523F44
			protected WorldGenerator.Controller CreateRegenController()
			{
				WorldGen.PrepForRegen();
				return new WorldGenerator.Controller(WorldGen.Manifest)
				{
					Paused = (this.InDebugRegenUI && this.RegenTargetPassName == null),
					SnapshotFrequency = this.RegenSnapshotFrequency,
					PauseOnHashMismatch = this.RegenPauseOnHashMismatch,
					OnPassesLoaded = delegate(WorldGenerator.Controller c)
					{
						c.PauseAfterPass = c.Passes.FirstOrDefault((GenPass p) => p.Name == this.RegenTargetPassName);
						if (c.PauseAfterPass != null)
						{
							c.TryRunToEndOfPass(c.PauseAfterPass, true, true);
						}
					}
				};
			}

			// Token: 0x04001AF1 RID: 6897
			public Rectangle? WindowedBounds;

			// Token: 0x04001AF2 RID: 6898
			public string PlayerPath;

			// Token: 0x04001AF3 RID: 6899
			public string WorldPath;

			// Token: 0x04001AF4 RID: 6900
			public string ServerIPText;

			// Token: 0x04001AF5 RID: 6901
			public string ServerPassword;

			// Token: 0x04001AF6 RID: 6902
			public bool IsHostAndPlay;

			// Token: 0x04001AF7 RID: 6903
			public List<QuickLoad.JoinWorld> ExtraClients = new List<QuickLoad.JoinWorld>();

			// Token: 0x04001AF8 RID: 6904
			public Vector2 PlayerPosition;

			// Token: 0x04001AF9 RID: 6905
			public int MountType;

			// Token: 0x04001AFA RID: 6906
			public bool InDebugRegenUI;

			// Token: 0x04001AFB RID: 6907
			public string RegenTargetPassName;

			// Token: 0x04001AFC RID: 6908
			public WorldGenerator.SnapshotFrequency RegenSnapshotFrequency;

			// Token: 0x04001AFD RID: 6909
			public bool RegenPauseOnHashMismatch;
		}

		// Token: 0x0200026C RID: 620
		public class RegenWorld : QuickLoad.JoinWorld
		{
			// Token: 0x06001FBA RID: 8122 RVA: 0x00525E26 File Offset: 0x00524026
			protected override void Start()
			{
				base.SelectPlayerAndWorld();
				this.GenerateWorld();
			}

			// Token: 0x06001FBB RID: 8123 RVA: 0x00525E34 File Offset: 0x00524034
			private void GenerateWorld()
			{
				WorldGen.CreateNewWorld(null, base.CreateRegenController(), new WorldGen.WorldGenerationFinishCallback(this.OnGenerationFinished));
			}

			// Token: 0x06001FBC RID: 8124 RVA: 0x00525E4F File Offset: 0x0052404F
			private void OnGenerationFinished(bool playable)
			{
				if (!playable)
				{
					return;
				}
				this.InDebugRegenUI = false;
				base.PlayWorldOrJoinServer();
			}
		}
	}
}

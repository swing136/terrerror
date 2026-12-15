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
	// Token: 0x020002D1 RID: 721
	public abstract class QuickLoad
	{
		// Token: 0x0600243B RID: 9275
		protected abstract void Start();

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x0600243C RID: 9276 RVA: 0x0054F814 File Offset: 0x0054DA14
		public static bool QuickLoading
		{
			get
			{
				return QuickLoad._loadedConfig != null;
			}
		}

		// Token: 0x0600243D RID: 9277 RVA: 0x0054F820 File Offset: 0x0054DA20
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

		// Token: 0x0600243E RID: 9278 RVA: 0x0054F874 File Offset: 0x0054DA74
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

		// Token: 0x0600243F RID: 9279 RVA: 0x0054F8C8 File Offset: 0x0054DAC8
		public static QuickLoad Deserialize(string json)
		{
			return JsonConvert.DeserializeObject<QuickLoad>(json, QuickLoad.SerializerSettings);
		}

		// Token: 0x06002440 RID: 9280 RVA: 0x0054F8D5 File Offset: 0x0054DAD5
		public static string Serialize(QuickLoad config)
		{
			return JsonConvert.SerializeObject(config, typeof(QuickLoad), QuickLoad.SerializerSettings);
		}

		// Token: 0x06002441 RID: 9281 RVA: 0x0054F8EC File Offset: 0x0054DAEC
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

		// Token: 0x06002442 RID: 9282 RVA: 0x0054F938 File Offset: 0x0054DB38
		public static void Set(QuickLoad config)
		{
			File.WriteAllText(QuickLoad.FilePath, QuickLoad.Serialize(config));
		}

		// Token: 0x06002443 RID: 9283 RVA: 0x0054F94A File Offset: 0x0054DB4A
		public static void Clear()
		{
			if (File.Exists(QuickLoad.FilePath))
			{
				File.Delete(QuickLoad.FilePath);
			}
		}

		// Token: 0x06002444 RID: 9284 RVA: 0x0054F964 File Offset: 0x0054DB64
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

		// Token: 0x06002445 RID: 9285
		[DllImport("user32.dll")]
		private static extern short GetAsyncKeyState(int vKey);

		// Token: 0x06002446 RID: 9286 RVA: 0x0054F9C8 File Offset: 0x0054DBC8
		private static bool ShiftHeldWin()
		{
			return ((int)QuickLoad.GetAsyncKeyState(160) & 32768) != 0 || ((int)QuickLoad.GetAsyncKeyState(161) & 32768) != 0;
		}

		// Token: 0x06002447 RID: 9287
		[DllImport("/System/Library/Frameworks/CoreGraphics.framework/CoreGraphics")]
		private static extern ulong CGEventSourceFlagsState(uint stateID);

		// Token: 0x06002448 RID: 9288 RVA: 0x0054F9F1 File Offset: 0x0054DBF1
		private static bool ShiftHeldOSX()
		{
			return (QuickLoad.CGEventSourceFlagsState(1U) & 131072UL) > 0UL;
		}

		// Token: 0x06002449 RID: 9289
		[DllImport("libX11")]
		private static extern IntPtr XOpenDisplay(IntPtr display);

		// Token: 0x0600244A RID: 9290
		[DllImport("libX11")]
		private static extern void XCloseDisplay(IntPtr display);

		// Token: 0x0600244B RID: 9291
		[DllImport("libX11")]
		private static extern int XQueryKeymap(IntPtr display, byte[] keys_return);

		// Token: 0x0600244C RID: 9292
		[DllImport("libX11")]
		private static extern int XKeysymToKeycode(IntPtr display, ulong keysym);

		// Token: 0x0600244D RID: 9293 RVA: 0x0054FA04 File Offset: 0x0054DC04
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

		// Token: 0x04001E2B RID: 7723
		private static readonly string FilePath = Path.Combine(Main.SavePath, "dev-quickload.json");

		// Token: 0x04001E2C RID: 7724
		private static readonly JsonSerializerSettings SerializerSettings = new JsonSerializerSettings
		{
			ContractResolver = new EasyDeserializationJsonContractResolver(),
			TypeNameHandling = 4
		};

		// Token: 0x04001E2D RID: 7725
		private static QuickLoad _loadedConfig;

		// Token: 0x020002D2 RID: 722
		public class JoinWorld : QuickLoad
		{
			// Token: 0x06002450 RID: 9296 RVA: 0x0054FAD0 File Offset: 0x0054DCD0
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

			// Token: 0x06002451 RID: 9297 RVA: 0x0054FB3C File Offset: 0x0054DD3C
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

			// Token: 0x06002452 RID: 9298 RVA: 0x0054FBAA File Offset: 0x0054DDAA
			private void SaveWindowBounds()
			{
				if (Platform.Get<IWindowService>().IsSizeable(Main.instance.Window))
				{
					this.WindowedBounds = new Rectangle?(Platform.Get<IWindowService>().GetBounds(Main.instance.Window));
				}
			}

			// Token: 0x06002453 RID: 9299 RVA: 0x0054FBE4 File Offset: 0x0054DDE4
			private void LaunchExtraClients()
			{
				for (int i = 0; i < this.ExtraClients.Count; i++)
				{
					Process.Start(Process.GetCurrentProcess().ProcessName, "-quickloadclient " + i);
				}
			}

			// Token: 0x06002454 RID: 9300 RVA: 0x0054FC28 File Offset: 0x0054DE28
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

			// Token: 0x06002455 RID: 9301 RVA: 0x0054FC84 File Offset: 0x0054DE84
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

			// Token: 0x06002456 RID: 9302 RVA: 0x0054FCFC File Offset: 0x0054DEFC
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

			// Token: 0x06002457 RID: 9303 RVA: 0x0054FDCC File Offset: 0x0054DFCC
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

			// Token: 0x06002458 RID: 9304 RVA: 0x0054FF0C File Offset: 0x0054E10C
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

			// Token: 0x04001E2E RID: 7726
			public Rectangle? WindowedBounds;

			// Token: 0x04001E2F RID: 7727
			public string PlayerPath;

			// Token: 0x04001E30 RID: 7728
			public string WorldPath;

			// Token: 0x04001E31 RID: 7729
			public string ServerIPText;

			// Token: 0x04001E32 RID: 7730
			public string ServerPassword;

			// Token: 0x04001E33 RID: 7731
			public bool IsHostAndPlay;

			// Token: 0x04001E34 RID: 7732
			public List<QuickLoad.JoinWorld> ExtraClients = new List<QuickLoad.JoinWorld>();

			// Token: 0x04001E35 RID: 7733
			public Vector2 PlayerPosition;

			// Token: 0x04001E36 RID: 7734
			public int MountType;

			// Token: 0x04001E37 RID: 7735
			public bool InDebugRegenUI;

			// Token: 0x04001E38 RID: 7736
			public string RegenTargetPassName;

			// Token: 0x04001E39 RID: 7737
			public WorldGenerator.SnapshotFrequency RegenSnapshotFrequency;

			// Token: 0x04001E3A RID: 7738
			public bool RegenPauseOnHashMismatch;
		}

		// Token: 0x020002D3 RID: 723
		public class RegenWorld : QuickLoad.JoinWorld
		{
			// Token: 0x0600245E RID: 9310 RVA: 0x0054FFEE File Offset: 0x0054E1EE
			protected override void Start()
			{
				base.SelectPlayerAndWorld();
				this.GenerateWorld();
			}

			// Token: 0x0600245F RID: 9311 RVA: 0x0054FFFC File Offset: 0x0054E1FC
			private void GenerateWorld()
			{
				WorldGen.CreateNewWorld(null, base.CreateRegenController(), new WorldGen.WorldGenerationFinishCallback(this.OnGenerationFinished));
			}

			// Token: 0x06002460 RID: 9312 RVA: 0x00550017 File Offset: 0x0054E217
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

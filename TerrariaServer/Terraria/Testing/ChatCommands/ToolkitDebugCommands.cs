using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Microsoft.Xna.Framework;
using ReLogic.OS;
using Terraria.Chat;
using Terraria.GameContent;
using Terraria.GameContent.UI.States;
using Terraria.ID;
using Terraria.IO;
using Terraria.Localization;
using Terraria.Map;
using Terraria.Net.Sockets;
using Terraria.UI;
using Terraria.Utilities;
using Terraria.WorldBuilding;

namespace Terraria.Testing.ChatCommands
{
	// Token: 0x020002B6 RID: 694
	public static class ToolkitDebugCommands
	{
		// Token: 0x060021C9 RID: 8649 RVA: 0x0052BF8F File Offset: 0x0052A18F
		[DebugCommand("hh", "Opens a list of all the debug commands", CommandRequirement.Client)]
		public static bool HelpCommand(DebugMessage message)
		{
			IngameFancyUI.OpenUIState(new UIDebugCommandsList());
			return true;
		}

		// Token: 0x060021CA RID: 8650 RVA: 0x0052BF9C File Offset: 0x0052A19C
		[DebugCommand("memo", "Creates a shortcut command with a given name. Opens the file to write in. One command per line. Accepts arg substitions ({0}, {1}, etc)", CommandRequirement.Client, HelpText = "Usage: /memo <custom-command-name>")]
		public static bool MemoCommand(DebugMessage message)
		{
			if (string.IsNullOrWhiteSpace(message.Arguments) || message.Arguments.Contains(" "))
			{
				return false;
			}
			DebugCommandProcessor.OpenMemo(message.Arguments);
			return true;
		}

		// Token: 0x060021CB RID: 8651 RVA: 0x0052BFCC File Offset: 0x0052A1CC
		[DebugCommand("memonum", "Creates a memo for a numpad key (0-9). Shorthand for /memo numpad{i}", CommandRequirement.Client, HelpText = "Usage: /memonum <0-9>")]
		public static bool MemoNumCommand(DebugMessage message)
		{
			int num;
			if (!int.TryParse(message.Arguments, out num) || num < 0 || num > 9)
			{
				message.ReplyError("Invalid numpad key number");
				return false;
			}
			DebugCommandProcessor.OpenMemo("numpad" + num);
			return true;
		}

		// Token: 0x060021CC RID: 8652 RVA: 0x0052C014 File Offset: 0x0052A214
		[DebugCommand("setserverping", "Sets a target ping for all players on the server. Clients will automatically adjust /latency to achieve it.", CommandRequirement.MultiplayerRPC, HelpText = "Usage: /setserverping <ms>")]
		public static bool SetServerPingCommand(DebugMessage message)
		{
			int num;
			if (!int.TryParse(message.Arguments, out num) || num < 0 || num > 10000)
			{
				return false;
			}
			DebugOptions.Shared_ServerPing = num;
			ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(string.Format("Target ping set {0}ms", num)), new Color(250, 250, 0), -1);
			NetMessage.SendData(94, -1, -1, NetworkText.FromLiteral("/setserverping"), 0, (float)DebugOptions.Shared_ServerPing, 0f, 0f, 0, 0, 0);
			return true;
		}

		// Token: 0x060021CD RID: 8653 RVA: 0x0052C098 File Offset: 0x0052A298
		[DebugCommand("latency", "Adds latency to incoming and outgoing packets sent by this client.", CommandRequirement.MultiplayerClient, HelpText = "Usage: /latency <ms>")]
		public static bool LatencyCommand(DebugMessage message)
		{
			uint num = 0U;
			if (!uint.TryParse(message.Arguments, out num))
			{
				return false;
			}
			DebugNetworkStream.Latency = num;
			message.Reply(string.Format("Latency set to {0}ms", num));
			return true;
		}

		// Token: 0x060021CE RID: 8654 RVA: 0x0052C0D8 File Offset: 0x0052A2D8
		[DebugCommand("setdrawwait", "Sets a fixed waiting period to occur during each engine draw call.", CommandRequirement.Client, HelpText = "Usage: /setdrawwait <delay in ms>")]
		public static bool SetDrawWaitCommand(DebugMessage message)
		{
			double num;
			if (!double.TryParse(message.Arguments, out num) || num < 0.0 || num > 100.0)
			{
				return false;
			}
			DebugOptions.DrawWaitInMs = num;
			message.Reply(string.Format("Draw wait time set to {0}ms", num));
			return true;
		}

		// Token: 0x060021CF RID: 8655 RVA: 0x0052C12C File Offset: 0x0052A32C
		[DebugCommand("setupdatewait", "Sets a fixed waiting period to occur during each engine update call.", CommandRequirement.Client, HelpText = "Usage: /setupdatewait <delay in ms>")]
		public static bool SetUpdateWaitCommand(DebugMessage message)
		{
			double num;
			if (!double.TryParse(message.Arguments, out num) || num < 0.0 || num > 100.0)
			{
				return false;
			}
			DebugOptions.UpdateWaitInMs = num;
			message.Reply(string.Format("Update wait time set to {0}ms", num));
			return true;
		}

		// Token: 0x060021D0 RID: 8656 RVA: 0x0052C17F File Offset: 0x0052A37F
		[DebugCommand("toggleinactivewait", "Toggles main thread sleeping when window is unfocused (this setting is saved).", CommandRequirement.Client)]
		public static bool ToggleInactiveWait(DebugMessage message)
		{
			Main.ThrottleWhenInactive = !Main.ThrottleWhenInactive;
			Main.SaveSettings();
			message.Reply("Inactive CPU throttling " + (Main.ThrottleWhenInactive ? "enabled" : "disabled"));
			return true;
		}

		// Token: 0x060021D1 RID: 8657 RVA: 0x0052C1B8 File Offset: 0x0052A3B8
		[DebugCommand("togglecore0pinning", "Toggles core 0 unpinning on load (this setting is saved).", CommandRequirement.Client)]
		public static bool ToggleCore0Pinning(DebugMessage message)
		{
			if (!Platform.IsWindows)
			{
				message.ReplyError("Only supported on windows");
				return false;
			}
			Main.UnpinFromCore0 = !Main.UnpinFromCore0;
			Main.SaveSettings();
			message.Reply("Core 0 pinning " + ((!Main.UnpinFromCore0) ? "enabled" : "disabled"));
			WindowsPerformanceDiagnostics.SetCore0Affinity(!Main.UnpinFromCore0);
			return true;
		}

		// Token: 0x060021D2 RID: 8658 RVA: 0x0052C220 File Offset: 0x0052A420
		[DebugCommand("quickload", "Automatically rejoin this world/server with this player whenever the game is launched. Executes /onquickload memo when joining the world. Will relaunch all local clients when used with  Host & Play", CommandRequirement.Client, HelpText = "/quickload  [stop]")]
		public static bool QuickLoadRejoinCommand(DebugMessage message)
		{
			string a = message.Arguments.ToLowerInvariant().Trim();
			if (a == "stop" || a == "disable" || a == "clear" || a == "cancel" || a == "exit")
			{
				QuickLoad.Clear();
				message.Reply("Quick Load configuration cleared.");
				return true;
			}
			QuickLoad.Set(new QuickLoad.JoinWorld().WithCurrentState());
			message.Reply("Quick Load configuration set. Hold shift while loading to clear it.");
			return true;
		}

		// Token: 0x060021D3 RID: 8659 RVA: 0x0052C2AC File Offset: 0x0052A4AC
		[DebugCommand("quickload-regen", "Automatically regenerate this world whenever the game is launched. Executes /onquickload memo when joining the world", CommandRequirement.SinglePlayer)]
		public static bool QuickLoadRegenCommand(DebugMessage message)
		{
			QuickLoad.Set(new QuickLoad.RegenWorld().WithCurrentState());
			message.Reply("Quick Load configuration set. Hold shift while loading to clear it.");
			return true;
		}

		// Token: 0x060021D4 RID: 8660 RVA: 0x0052C2C9 File Offset: 0x0052A4C9
		[DebugCommand("light", "Toggles the lighting system between active and fullbright.", CommandRequirement.Client)]
		public static bool LightCommand(DebugMessage message)
		{
			if (DebugOptions.devLightTilesCheat)
			{
				DebugOptions.devLightTilesCheat = false;
				message.Reply("Lighting enabled");
			}
			else
			{
				DebugOptions.devLightTilesCheat = true;
				message.Reply("Lighting disabled");
			}
			return true;
		}

		// Token: 0x060021D5 RID: 8661 RVA: 0x0052C2F7 File Offset: 0x0052A4F7
		[DebugCommand("nolimits", "No border restrictions", CommandRequirement.Client)]
		public static bool NoLimitsCommand(DebugMessage message)
		{
			if (DebugOptions.noLimits)
			{
				DebugOptions.noLimits = false;
				message.Reply("No limits disabled");
			}
			else
			{
				DebugOptions.noLimits = true;
				message.Reply("No limits enabled");
			}
			return true;
		}

		// Token: 0x060021D6 RID: 8662 RVA: 0x0052C325 File Offset: 0x0052A525
		[DebugCommand("save", "Save the player (and the world if single player)", CommandRequirement.Client)]
		public static bool SaveCommand(DebugMessage message)
		{
			Player.SavePlayer(Main.ActivePlayerFileData, false, false);
			if (Main.netMode == 0)
			{
				WorldFile.SaveWorld(false, false, false);
				message.Reply("Player and world saved!");
			}
			else
			{
				message.Reply("Player saved!");
			}
			return true;
		}

		// Token: 0x060021D7 RID: 8663 RVA: 0x0052C35C File Offset: 0x0052A55C
		[DebugCommand("reload", "Reloads the last save", CommandRequirement.SinglePlayer)]
		public static bool ReloadCommand(DebugMessage message)
		{
			Stopwatch stopwatch = Stopwatch.StartNew();
			WorldFile.LoadWorld();
			Main.sectionManager.SetAllSectionsLoaded();
			message.Reply(string.Format("Reloaded in {0}ms", stopwatch.ElapsedMilliseconds));
			return true;
		}

		// Token: 0x060021D8 RID: 8664 RVA: 0x0052C39A File Offset: 0x0052A59A
		[DebugCommand("quit", "Exit world without saving.", CommandRequirement.Client)]
		public static bool QuitCommand(DebugMessage message)
		{
			WorldGen.JustQuit();
			return true;
		}

		// Token: 0x060021D9 RID: 8665 RVA: 0x0052C3A2 File Offset: 0x0052A5A2
		[DebugCommand("reloadpacks", "Reloads resource packs.", CommandRequirement.Client)]
		public static bool ReloadPacksCommand(DebugMessage message)
		{
			Main.instance.ResetAllContentBasedRenderTargets();
			Main.AssetSourceController.Refresh();
			message.Reply("Resource Packs Reloaded.");
			return true;
		}

		// Token: 0x060021DA RID: 8666 RVA: 0x0052C3C4 File Offset: 0x0052A5C4
		[DebugCommand("frame", "Resets all frame data", CommandRequirement.Client)]
		public static bool FrameCommand(DebugMessage message)
		{
			Main.sectionManager.SetAllSectionsLoaded();
			message.Reply("World frame data cleared");
			return true;
		}

		// Token: 0x060021DB RID: 8667 RVA: 0x0052C3DC File Offset: 0x0052A5DC
		[DebugCommand("hash", "Prints out the hash of all saved (non-volatile) tile data", CommandRequirement.AnyAuthority)]
		public static bool HashCommand(DebugMessage message)
		{
			message.Reply(string.Format("Tile data hash: {0:X8}", WorldGenerator.HashWorld()));
			return true;
		}

		// Token: 0x060021DC RID: 8668 RVA: 0x0052C3F9 File Offset: 0x0052A5F9
		[DebugCommand("snapshot", "Creates a snapshot of the current tile state for the world.", CommandRequirement.AnyAuthority)]
		public static bool SnapshotCommand(DebugMessage message)
		{
			TileSnapshot.Create(null);
			message.Reply("Tile Snapshot Created.");
			return true;
		}

		// Token: 0x060021DD RID: 8669 RVA: 0x0052C40D File Offset: 0x0052A60D
		[DebugCommand("snapclear", "Clears previously created snapshot.", CommandRequirement.AnyAuthority)]
		public static bool SnapshotClearCommand(DebugMessage message)
		{
			TileSnapshot.Clear();
			message.Reply("Tile Snapshot Cleared.");
			return true;
		}

		// Token: 0x060021DE RID: 8670 RVA: 0x0052C420 File Offset: 0x0052A620
		[DebugCommand("snapsave", "Saves a snapshot in dev-snapshots.", CommandRequirement.AnyAuthority, HelpText = "Usage: /snapsave <name>")]
		public static bool SnapshotSaveCommand(DebugMessage message)
		{
			if (string.IsNullOrWhiteSpace(message.Arguments))
			{
				message.ReplyError("Snapshot name required");
				return true;
			}
			if (!TileSnapshot.IsCreated)
			{
				TileSnapshot.Create(null);
			}
			Directory.CreateDirectory(Path.Combine(Main.SavePath, "dev-snapshots"));
			TileSnapshot.Save(Path.Combine(Main.SavePath, "dev-snapshots", message.Arguments + ".gensnapshot"));
			message.Reply("Tile Snapshot Saved to dev-snapshots/" + message.Arguments + ".gensnapshot");
			return true;
		}

		// Token: 0x060021DF RID: 8671 RVA: 0x0052C4AC File Offset: 0x0052A6AC
		[DebugCommand("snapload", "Loads a snapshot in dev-snapshots.", CommandRequirement.AnyAuthority, HelpText = "Usage: /snapsave <name>")]
		public static bool SnapshotLoadCommand(DebugMessage message)
		{
			if (string.IsNullOrWhiteSpace(message.Arguments))
			{
				message.ReplyError("Snapshot name required");
				return true;
			}
			if (!TileSnapshot.IsCreated)
			{
				TileSnapshot.Create(null);
			}
			string path = Path.Combine(Main.SavePath, "dev-snapshots", message.Arguments + ".gensnapshot");
			if (!File.Exists(path))
			{
				message.ReplyError("File not found: dev-snapshots/" + message.Arguments + ".gensnapshot");
				return true;
			}
			TileSnapshot.Load(path, null);
			message.Reply("Tile Snapshot Loaded. Use /swap or /restore to apply.");
			return true;
		}

		// Token: 0x060021E0 RID: 8672 RVA: 0x0052C538 File Offset: 0x0052A738
		[DebugCommand("restore", "Restores the world's tiles to the previously created snapshot.", CommandRequirement.AnyAuthority)]
		public static bool RestoreCommand(DebugMessage message)
		{
			if (!TileSnapshot.IsCreated)
			{
				message.ReplyError("No snapshot to restore");
			}
			else if (!TileSnapshot.SizeMatches)
			{
				message.ReplyError("Tile snapshot does not match current world size");
			}
			else
			{
				Stopwatch stopwatch = Stopwatch.StartNew();
				TileSnapshot.Restore();
				message.Reply(string.Format("Tile snapshot restored in {0}ms", stopwatch.ElapsedMilliseconds));
			}
			return true;
		}

		// Token: 0x060021E1 RID: 8673 RVA: 0x0052C594 File Offset: 0x0052A794
		[DebugCommand("swap", "Swaps the world's tiles with the previously created snapshot.", CommandRequirement.AnyAuthority)]
		public static bool SwapCommand(DebugMessage message)
		{
			if (!TileSnapshot.IsCreated)
			{
				message.ReplyError("No snapshot to restore");
			}
			else if (!TileSnapshot.SizeMatches)
			{
				message.ReplyError("Tile snapshot does not match current world size");
			}
			else
			{
				Stopwatch stopwatch = Stopwatch.StartNew();
				TileSnapshot.Swap();
				message.Reply(string.Format("Tile snapshot swapped in {0}ms", stopwatch.ElapsedMilliseconds));
			}
			return true;
		}

		// Token: 0x060021E2 RID: 8674 RVA: 0x0052C5F0 File Offset: 0x0052A7F0
		[DebugCommand("snapshotdiff", "Finds differences between the current map and saved snapshot. Use /next to skip through them.", CommandRequirement.SinglePlayer)]
		public static bool SnapshotDiffCommand(DebugMessage message)
		{
			if (!TileSnapshot.IsCreated)
			{
				message.ReplyError("No snapshot to compare");
			}
			else if (!TileSnapshot.SizeMatches)
			{
				message.ReplyError("Tile snapshot does not match current world size");
			}
			else
			{
				ToolkitDebugCommands.FindNextEnumerable = TileSnapshot.Compare();
				ToolkitDebugCommands.FindNext();
			}
			return true;
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x060021E3 RID: 8675 RVA: 0x0052C62A File Offset: 0x0052A82A
		// (set) Token: 0x060021E4 RID: 8676 RVA: 0x0052C631 File Offset: 0x0052A831
		public static IEnumerable<Point> FindNextEnumerable
		{
			get
			{
				return ToolkitDebugCommands._findNextEnumerable;
			}
			set
			{
				ToolkitDebugCommands._findNextEnumerable = value;
				ToolkitDebugCommands.FindNextEnumerator = null;
			}
		}

		// Token: 0x060021E5 RID: 8677 RVA: 0x0052C640 File Offset: 0x0052A840
		[DebugCommand("find", "Iterates through all instances of a tile in the world. Use /next to skip through them", CommandRequirement.Client, HelpText = "Usage: /find <id>")]
		public static bool FindCommand(DebugMessage message)
		{
			int tileType;
			if (!int.TryParse(message.Arguments, out tileType))
			{
				return false;
			}
			if (tileType < 0 || tileType >= (int)TileID.Count)
			{
				return false;
			}
			string text = string.Empty;
			if (MapHelper.HasOption(tileType, 0))
			{
				text = Lang.GetMapObjectName(MapHelper.TileToLookup(tileType, 0));
			}
			if (text == string.Empty)
			{
				text = "#" + tileType;
			}
			ToolkitDebugCommands.FindNextEnumerable = ToolkitDebugCommands.FindTiles(message, (Tile t) => (int)t.type == tileType, "Tile " + text, 3);
			ToolkitDebugCommands.FindNext();
			return true;
		}

		// Token: 0x060021E6 RID: 8678 RVA: 0x0052C6F4 File Offset: 0x0052A8F4
		[DebugCommand("findwall", "Iterates through all instances of a wall in the world. Use /next to skip through them", CommandRequirement.Client, HelpText = "Usage: /findwall <id>")]
		public static bool FindWallCommand(DebugMessage message)
		{
			int wallType;
			if (!int.TryParse(message.Arguments, out wallType))
			{
				return false;
			}
			if (wallType <= 0 || wallType >= (int)WallID.Count)
			{
				return false;
			}
			ToolkitDebugCommands.FindNextEnumerable = ToolkitDebugCommands.FindTiles(message, (Tile t) => (int)t.wall == wallType, "Wall #" + wallType, 10);
			ToolkitDebugCommands.FindNext();
			return true;
		}

		// Token: 0x060021E7 RID: 8679 RVA: 0x0052C768 File Offset: 0x0052A968
		[DebugCommand("next", "Finds the next instance of a tile/wall/object. Requires calling /find, /findwall or /snapshotdiff first", CommandRequirement.Client)]
		public static bool NextCommand(DebugMessage message)
		{
			if (ToolkitDebugCommands.FindNextEnumerable == null)
			{
				message.ReplyError("Scan not started. Nothing to find.");
				return true;
			}
			ToolkitDebugCommands.FindNext();
			return true;
		}

		// Token: 0x060021E8 RID: 8680 RVA: 0x0052C784 File Offset: 0x0052A984
		public static void FindNext()
		{
			if (ToolkitDebugCommands.FindNextEnumerator == null)
			{
				ToolkitDebugCommands.FindNextEnumerator = ToolkitDebugCommands.FindNextEnumerable.GetEnumerator();
			}
			if (ToolkitDebugCommands.FindNextEnumerator.MoveNext())
			{
				ToolkitDebugCommands.GoToTile(ToolkitDebugCommands.FindNextEnumerator.Current);
				return;
			}
			ToolkitDebugCommands.FindNextEnumerator = null;
		}

		// Token: 0x060021E9 RID: 8681 RVA: 0x0052C7BE File Offset: 0x0052A9BE
		private static IEnumerable<Point> FindTiles(DebugMessage message, Func<Tile, bool> predicate, string descriptor, int skipDistance)
		{
			Point lastPoint = Point.Zero;
			int num;
			for (int x = 0; x < Main.maxTilesX; x = num + 1)
			{
				for (int y = 0; y < Main.maxTilesY; y = num + 1)
				{
					Tile tile = Main.tile[x, y];
					if (tile != null && predicate(tile) && (x - lastPoint.X >= skipDistance || Math.Abs(y - lastPoint.Y) >= skipDistance))
					{
						lastPoint = new Point(x, y);
						message.Reply(descriptor + " found at " + lastPoint);
						yield return lastPoint;
					}
					num = y;
				}
				num = x;
			}
			message.Reply(descriptor + " scan complete.");
			yield break;
		}

		// Token: 0x060021EA RID: 8682 RVA: 0x0052C7E3 File Offset: 0x0052A9E3
		private static void GoToTile(Point coordinates)
		{
			Main.mapFullscreenPos = coordinates.ToVector2() + new Vector2(0.5f, 0.5f);
			Main.Pings.Add(Main.mapFullscreenPos);
		}

		// Token: 0x060021EB RID: 8683 RVA: 0x0052C813 File Offset: 0x0052AA13
		[DebugCommand("showsections", "Toggles net section overlay.", CommandRequirement.Client)]
		public static bool ShowNetSectionsCommand(DebugMessage message)
		{
			DebugOptions.ShowSections = !DebugOptions.ShowSections;
			return true;
		}

		// Token: 0x060021EC RID: 8684 RVA: 0x0052C824 File Offset: 0x0052AA24
		[DebugCommand("map", "Reveals the full map for the world.", CommandRequirement.Client, HelpText = "Usage: /map [pretty]")]
		public static bool MapCommand(DebugMessage message)
		{
			Main.clearMap = true;
			if (DebugOptions.unlockMap == 0)
			{
				DebugOptions.unlockMap = ((message.Arguments.ToLower().Trim() == "pretty") ? 2 : 1);
				Main.refreshMap = true;
			}
			else
			{
				DebugOptions.unlockMap = 0;
			}
			return true;
		}

		// Token: 0x060021ED RID: 8685 RVA: 0x0052C872 File Offset: 0x0052AA72
		[DebugCommand("clearmap", "Deletes the full map for the world.", CommandRequirement.Client)]
		public static bool ClearMapCommand(DebugMessage message)
		{
			Main.clearMap = true;
			Main.Map.Clear();
			Main.refreshMap = true;
			return true;
		}

		// Token: 0x060021EE RID: 8686 RVA: 0x0052C88C File Offset: 0x0052AA8C
		[DebugCommand("hideall", "Stops tiles, walls, and water from drawing", CommandRequirement.Client)]
		public static bool HideAll(DebugMessage message)
		{
			int num = 0;
			bool flag = false;
			if (!DebugOptions.hideTiles)
			{
				num++;
			}
			if (!DebugOptions.hideTiles2)
			{
				num++;
			}
			if (!DebugOptions.hideWalls)
			{
				num++;
			}
			if (!DebugOptions.hideWater)
			{
				num++;
			}
			if (num >= 2)
			{
				flag = true;
			}
			DebugOptions.hideTiles = flag;
			DebugOptions.hideTiles2 = flag;
			DebugOptions.hideWalls = flag;
			DebugOptions.hideWater = flag;
			if (flag)
			{
				message.Reply("Everything is hidden");
			}
			else
			{
				message.Reply("Everything is shown");
			}
			return true;
		}

		// Token: 0x060021EF RID: 8687 RVA: 0x0052C903 File Offset: 0x0052AB03
		[DebugCommand("hidetiles", "Stops tiles from drawing on the screen", CommandRequirement.Client)]
		public static bool HideTiles(DebugMessage message)
		{
			DebugOptions.hideTiles = !DebugOptions.hideTiles;
			if (DebugOptions.hideTiles)
			{
				message.Reply("Tiles are hidden");
			}
			else
			{
				message.Reply("Tiles are shown");
			}
			return true;
		}

		// Token: 0x060021F0 RID: 8688 RVA: 0x0052C932 File Offset: 0x0052AB32
		[DebugCommand("hidetiles2", "Stops non-solid tiles from drawing on the screen", CommandRequirement.Client)]
		public static bool HideTiles2(DebugMessage message)
		{
			DebugOptions.hideTiles2 = !DebugOptions.hideTiles2;
			if (DebugOptions.hideTiles2)
			{
				message.Reply("Secondary tiles are hidden");
			}
			else
			{
				message.Reply("Secondary tiles are shown");
			}
			return true;
		}

		// Token: 0x060021F1 RID: 8689 RVA: 0x0052C961 File Offset: 0x0052AB61
		[DebugCommand("hidewalls", "Stops walls from drawing on the screen", CommandRequirement.Client)]
		public static bool HideWalls(DebugMessage message)
		{
			DebugOptions.hideWalls = !DebugOptions.hideWalls;
			if (DebugOptions.hideWalls)
			{
				message.Reply("Walls are hidden");
			}
			else
			{
				message.Reply("Walls are shown");
			}
			return true;
		}

		// Token: 0x060021F2 RID: 8690 RVA: 0x0052C990 File Offset: 0x0052AB90
		[DebugCommand("=", "repeats latest command", CommandRequirement.Client)]
		public static bool Repeat(DebugMessage message)
		{
			DebugCommandProcessor.RepeatLatestMessage();
			return true;
		}

		// Token: 0x060021F3 RID: 8691 RVA: 0x0052C998 File Offset: 0x0052AB98
		[DebugCommand("drawhitboxes", "Draws hitboxes on the screen", CommandRequirement.Client)]
		public static bool DrawHitboxes(DebugMessage message)
		{
			DebugOptions.DrawHitboxes = !DebugOptions.DrawHitboxes;
			if (DebugOptions.DrawHitboxes)
			{
				message.Reply("Hitboxes are on");
			}
			else
			{
				message.Reply("Hitboxes are hidden");
			}
			return true;
		}

		// Token: 0x060021F4 RID: 8692 RVA: 0x0052C9C7 File Offset: 0x0052ABC7
		[DebugCommand("drawaggro", "Draws aggro on the screen", CommandRequirement.Client)]
		public static bool DrawAggro(DebugMessage message)
		{
			DebugOptions.DrawAggro = !DebugOptions.DrawAggro;
			if (DebugOptions.DrawAggro)
			{
				message.Reply("Aggro is on");
			}
			else
			{
				message.Reply("Aggro is hidden");
			}
			return true;
		}

		// Token: 0x060021F5 RID: 8693 RVA: 0x0052C9F6 File Offset: 0x0052ABF6
		[DebugCommand("hidewater", "Stops water from drawing on the screen", CommandRequirement.Client)]
		public static bool HideWater(DebugMessage message)
		{
			DebugOptions.hideWater = !DebugOptions.hideWater;
			if (DebugOptions.hideWater)
			{
				message.Reply("Water is hidden");
			}
			else
			{
				message.Reply("Water is shown");
			}
			return true;
		}

		// Token: 0x060021F6 RID: 8694 RVA: 0x0052CA25 File Offset: 0x0052AC25
		[DebugCommand("showunbreakablewalls", "Forces unbreakable walls to be visible even when covered by tiles", CommandRequirement.Client)]
		public static bool ShowUnbreakableWall(DebugMessage message)
		{
			DebugOptions.ShowUnbreakableWall = !DebugOptions.ShowUnbreakableWall;
			if (DebugOptions.ShowUnbreakableWall)
			{
				message.Reply("Unbreakable walls are shown");
			}
			else
			{
				message.Reply("Unbreakable walls are hidden");
			}
			return true;
		}

		// Token: 0x060021F7 RID: 8695 RVA: 0x0052CA54 File Offset: 0x0052AC54
		[DebugCommand("showlinks", "Draws gamepad link points as an interface overlay", CommandRequirement.Client)]
		public static bool DrawLinkPoints(DebugMessage message)
		{
			DebugOptions.DrawLinkPoints = !DebugOptions.DrawLinkPoints;
			message.Reply("Gamepad link points are " + (DebugOptions.DrawLinkPoints ? "shown" : "hidden"));
			return true;
		}

		// Token: 0x060021F8 RID: 8696 RVA: 0x0052CA87 File Offset: 0x0052AC87
		[DebugCommand("forcegamepad", "Prevents keyboard and mouse input from overriding gamepad input state. Keyboard can still use commands and chat", CommandRequirement.Client)]
		public static bool ForceGamepad(DebugMessage message)
		{
			DebugOptions.ForceGamepad = !DebugOptions.ForceGamepad;
			message.Reply("Gamepad input " + (DebugOptions.ForceGamepad ? "forced on" : "normal"));
			return true;
		}

		// Token: 0x060021F9 RID: 8697 RVA: 0x0052CABA File Offset: 0x0052ACBA
		[DebugCommand("logitemuse", "Reports Player.ApplyItem/AnimTime calls in local chat.", CommandRequirement.Client)]
		public static bool LogItemUseCommand(DebugMessage message)
		{
			DebugOptions.LogItemUse = !DebugOptions.LogItemUse;
			return true;
		}

		// Token: 0x060021FA RID: 8698 RVA: 0x0052CACA File Offset: 0x0052ACCA
		[DebugCommand("shownetoffset", "Draws indicators for debugging netOffset", CommandRequirement.Client)]
		public static bool ShowNetOffset(DebugMessage message)
		{
			DebugOptions.ShowNetOffset = !DebugOptions.ShowNetOffset;
			message.Reply("netOffset debug " + (DebugOptions.ShowNetOffset ? "shown" : "hidden"));
			return true;
		}

		// Token: 0x060021FB RID: 8699 RVA: 0x0052CB00 File Offset: 0x0052AD00
		[DebugCommand("fakenetoffset", "Sets the netOffset for all entities to a given value (in pixels).", CommandRequirement.Client, HelpText = "Usage: /fakenetoffset <dx> <dy>")]
		public static bool FakeNetOffset(DebugMessage message)
		{
			string[] array = message.Arguments.Split(new char[]
			{
				' ',
				','
			}, StringSplitOptions.RemoveEmptyEntries);
			float num;
			float num2;
			if (array.Length < 2 || !float.TryParse(array[0], out num) || !float.TryParse(array[1], out num2))
			{
				return false;
			}
			DebugOptions.FakeNetOffset = new Vector2(num, num2);
			message.Reply(string.Concat(new object[]
			{
				"netOffset set to (",
				num,
				", ",
				num2,
				")"
			}));
			return true;
		}

		// Token: 0x060021FC RID: 8700 RVA: 0x0052CB92 File Offset: 0x0052AD92
		[DebugCommand("nodamagevar", "Removes damage variation (the inherent +/- 15% from damage). Useful for gathering specific data on true damage.", CommandRequirement.Client)]
		public static bool NoDamageVarCommand(DebugMessage message)
		{
			DebugOptions.NoDamageVar = !DebugOptions.NoDamageVar;
			message.Reply("No Damage Vars: " + (DebugOptions.NoDamageVar ? "On" : "Off"));
			return true;
		}

		// Token: 0x060021FD RID: 8701 RVA: 0x0052CBC5 File Offset: 0x0052ADC5
		[DebugCommand("hurtdummies", "Allows projectiles to aim at target dummies.", CommandRequirement.Client)]
		public static bool HurtDummiesCommand(DebugMessage message)
		{
			DebugOptions.LetProjectilesAimAtTargetDummies = !DebugOptions.LetProjectilesAimAtTargetDummies;
			message.Reply("Aim At Dummies: " + (DebugOptions.LetProjectilesAimAtTargetDummies ? "Enabled" : "Disabled"));
			return true;
		}

		// Token: 0x060021FE RID: 8702 RVA: 0x0052CBF8 File Offset: 0x0052ADF8
		[DebugCommand("practice", "Toggles practice mode, which returns you to the last checkpoint when you take lethal damage.", CommandRequirement.SinglePlayer)]
		public static bool PracticeCommand(DebugMessage message)
		{
			DebugOptions.PracticeMode = !DebugOptions.PracticeMode;
			if (DebugOptions.PracticeMode)
			{
				if (Main.LocalPlayer.dead)
				{
					Main.LocalPlayer.Spawn(PlayerSpawnContext.ReviveFromDeath);
				}
				Main.LocalPlayer.DamageTracker.Reset();
				ToolkitDebugCommands.Checkpoint(message);
			}
			message.Reply("Practice Mode " + (DebugOptions.PracticeMode ? "enabled" : "disabled"));
			return true;
		}

		// Token: 0x060021FF RID: 8703 RVA: 0x0052CC6A File Offset: 0x0052AE6A
		[DebugCommand("expandedbossdamage", "Toggles expanded boss damage, which separates damage, and shows hit count per source.", CommandRequirement.SinglePlayer)]
		public static bool ExpandedBossDamage(DebugMessage message)
		{
			NPCDamageTracker.UseExpandedSources = !NPCDamageTracker.UseExpandedSources;
			message.Reply("Boss Damage Expanded Sources " + (NPCDamageTracker.UseExpandedSources ? "enabled" : "disabled"));
			return true;
		}

		// Token: 0x06002200 RID: 8704 RVA: 0x0052CC9D File Offset: 0x0052AE9D
		[DebugCommand("pauseworld", "Pauses world updates. Use Numpad+/End/Mouse4 to step", CommandRequirement.Client)]
		public static bool PauseWorld(DebugMessage message)
		{
			WorldUpdateStepper.TogglePaused();
			message.Reply("World updates " + (WorldUpdateStepper.Paused ? "paused" : "resumed"));
			return true;
		}

		// Token: 0x06002201 RID: 8705 RVA: 0x0052CCC8 File Offset: 0x0052AEC8
		[DebugCommand("checkpoint", "Saves a gameplay checkpoint", CommandRequirement.SinglePlayer)]
		public static bool Checkpoint(DebugMessage message)
		{
			return ToolkitDebugCommands.UseCommandEndpoint(message, new ToolkitDebugCommands.CommandImpl(RecordReplay.Checkpoint));
		}

		// Token: 0x06002202 RID: 8706 RVA: 0x0052CCDC File Offset: 0x0052AEDC
		[DebugCommand("return", "Returns to the last checkpoint", CommandRequirement.SinglePlayer)]
		public static bool Return(DebugMessage message)
		{
			return ToolkitDebugCommands.UseCommandEndpoint(message, new ToolkitDebugCommands.CommandImpl(RecordReplay.Return));
		}

		// Token: 0x06002203 RID: 8707 RVA: 0x0052CCF0 File Offset: 0x0052AEF0
		[DebugCommand("record", "Creates a checkpoint and starts recording inputs", CommandRequirement.SinglePlayer, HelpText = "Usage: /record [stop]")]
		public static bool Record(DebugMessage message)
		{
			if (message.Arguments.Equals("stop", StringComparison.OrdinalIgnoreCase))
			{
				return ToolkitDebugCommands.UseCommandEndpoint(message, new ToolkitDebugCommands.CommandImpl(RecordReplay.Cancel));
			}
			return ToolkitDebugCommands.UseCommandEndpoint(message, new ToolkitDebugCommands.CommandImpl(RecordReplay.Record));
		}

		// Token: 0x06002204 RID: 8708 RVA: 0x0052CD2A File Offset: 0x0052AF2A
		[DebugCommand("replay", "Replays the recorded input capture on loop", CommandRequirement.SinglePlayer, HelpText = "Usage: /replay [stop]")]
		public static bool Replay(DebugMessage message)
		{
			if (message.Arguments.Equals("stop", StringComparison.OrdinalIgnoreCase))
			{
				return ToolkitDebugCommands.UseCommandEndpoint(message, new ToolkitDebugCommands.CommandImpl(RecordReplay.Cancel));
			}
			return ToolkitDebugCommands.UseCommandEndpoint(message, new ToolkitDebugCommands.CommandImpl(RecordReplay.Replay));
		}

		// Token: 0x06002205 RID: 8709 RVA: 0x0052CD64 File Offset: 0x0052AF64
		private static bool UseCommandEndpoint(DebugMessage message, ToolkitDebugCommands.CommandImpl impl)
		{
			try
			{
				string message2;
				impl(out message2);
				message.Reply(message2);
			}
			catch (Exception ex)
			{
				message.ReplyError(ex.Message);
			}
			return true;
		}

		// Token: 0x06002206 RID: 8710 RVA: 0x0052CDA4 File Offset: 0x0052AFA4
		[DebugCommand("notimeouts-server", "Toggles server-side timeouts", CommandRequirement.MultiplayerRPC)]
		public static bool NoTimeoutsServer(DebugMessage message)
		{
			Main.stopTimeOuts = !Main.stopTimeOuts;
			message.Reply("Server timeouts for inactive clients: " + (Main.stopTimeOuts ? "Off" : "On"));
			return true;
		}

		// Token: 0x06002207 RID: 8711 RVA: 0x0052CDD7 File Offset: 0x0052AFD7
		[DebugCommand("notimeouts-client", "Toggles client-side timeouts", CommandRequirement.MultiplayerClient)]
		public static bool NoTimeoutsClient(DebugMessage message)
		{
			Main.stopTimeOuts = !Main.stopTimeOuts;
			message.Reply("Client timeouts for inactive server: " + (Main.stopTimeOuts ? "Off" : "On"));
			return true;
		}

		// Token: 0x06002208 RID: 8712 RVA: 0x0052CE0C File Offset: 0x0052B00C
		[DebugCommand("showdebug", "Toggles command reporting.", CommandRequirement.MultiplayerRPC | CommandRequirement.LocalServer)]
		public static bool ShowDebugCommand(DebugMessage message)
		{
			if (message.Author != 255 && !Main.player[(int)message.Author].host)
			{
				message.ReplyError("/showdebug can only be toggled by the host or server console.");
				return true;
			}
			if (DebugOptions.Shared_ReportCommandUsage)
			{
				DebugOptions.Shared_ReportCommandUsage = false;
				ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral("Command reporting disabled"), new Color(250, 250, 0), -1);
			}
			else
			{
				DebugOptions.Shared_ReportCommandUsage = true;
				ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral("Command reporting enabled"), new Color(250, 250, 0), -1);
			}
			NetMessage.SendData(94, -1, -1, NetworkText.FromLiteral("/showdebug"), 0, (float)(DebugOptions.Shared_ReportCommandUsage ? 1 : 0), 0f, 0f, 0, 0, 0);
			return true;
		}

		// Token: 0x06002209 RID: 8713 RVA: 0x0052CECC File Offset: 0x0052B0CC
		[DebugCommand("randomizeprojslots", "Toggles randomization of projectile slots (whoAmI).", CommandRequirement.AnyAuthority)]
		public static bool RandomizeProjSlotsCommand(DebugMessage message)
		{
			if (Main.netMode != 0 && message.Author != 255 && !Main.player[(int)message.Author].host)
			{
				message.ReplyError("/randomizeprojslots can only be toggled by the host or server console.");
				return true;
			}
			DebugOptions.Shared_RandomizeProjectileSlots = !DebugOptions.Shared_RandomizeProjectileSlots;
			message.Reply("Projectiles now spawn " + (DebugOptions.Shared_RandomizeProjectileSlots ? "in random slots" : "in order"));
			NetMessage.SendData(94, -1, -1, NetworkText.FromLiteral("/randomizeprojslots"), 0, (float)(DebugOptions.Shared_RandomizeProjectileSlots ? 1 : 0), 0f, 0f, 0, 0, 0);
			return true;
		}

		// Token: 0x0600220A RID: 8714 RVA: 0x0052CF6C File Offset: 0x0052B16C
		[DebugCommand("saveloadout", "saves a loadout to the loadouts menu.", CommandRequirement.Client, HelpText = "Usage: /saveloadout (name)")]
		public static bool LoadoutSaveCommand(DebugMessage message)
		{
			if (message.Arguments.Length < 1)
			{
				return false;
			}
			ScenarioTestLoadout scenarioTestLoadout = new ScenarioTestLoadout();
			scenarioTestLoadout.Prepare(Main.LocalPlayer);
			ScenarioTestLoadout.Set(scenarioTestLoadout, message.Arguments);
			message.Reply("Loadout saved! " + message.Arguments);
			return true;
		}

		// Token: 0x0600220B RID: 8715 RVA: 0x0052CFBC File Offset: 0x0052B1BC
		[DebugCommand("loadout", "creates a loadout.", CommandRequirement.Client, HelpText = "Usage: /loadout (name)")]
		public static bool LoadoutLoadCommand(DebugMessage message)
		{
			if (message.Arguments.Length == 0)
			{
				string[] array = ScenarioTestLoadout.FindAll();
				message.Reply("Available loadouts:");
				if (array.Length != 0)
				{
					foreach (string fileName in array)
					{
						message.Reply("    " + new FileInfo(fileName).Name.Replace(".json", ""));
					}
				}
				return false;
			}
			ScenarioTestLoadout scenarioTestLoadout;
			ScenarioTestLoadout.TryReadFromFriendlyName(out scenarioTestLoadout, message.Arguments);
			if (scenarioTestLoadout != null)
			{
				scenarioTestLoadout.Apply(Main.LocalPlayer);
			}
			return true;
		}

		// Token: 0x0600220C RID: 8716 RVA: 0x0052D04A File Offset: 0x0052B24A
		[DebugCommand("loadouts", "Opens a list of all the loadouts", CommandRequirement.Client)]
		public static bool LoadoutsCommand(DebugMessage message)
		{
			IngameFancyUI.OpenUIState(new UIDebugLoadoutsList());
			return true;
		}

		// Token: 0x04001C78 RID: 7288
		private static IEnumerable<Point> _findNextEnumerable;

		// Token: 0x04001C79 RID: 7289
		private static IEnumerator<Point> FindNextEnumerator;

		// Token: 0x020002B7 RID: 695
		// (Invoke) Token: 0x0600220F RID: 8719
		private delegate void CommandImpl(out string reply);
	}
}

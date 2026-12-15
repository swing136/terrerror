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
	// Token: 0x020002FF RID: 767
	public static class ToolkitDebugCommands
	{
		// Token: 0x06002546 RID: 9542 RVA: 0x00552F0F File Offset: 0x0055110F
		[DebugCommand("hh", "Opens a list of all the debug commands", CommandRequirement.Client)]
		public static bool HelpCommand(DebugMessage message)
		{
			IngameFancyUI.OpenUIState(new UIDebugCommandsList());
			return true;
		}

		// Token: 0x06002547 RID: 9543 RVA: 0x00552F1C File Offset: 0x0055111C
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

		// Token: 0x06002548 RID: 9544 RVA: 0x00552F4C File Offset: 0x0055114C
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

		// Token: 0x06002549 RID: 9545 RVA: 0x00552F94 File Offset: 0x00551194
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

		// Token: 0x0600254A RID: 9546 RVA: 0x00553018 File Offset: 0x00551218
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

		// Token: 0x0600254B RID: 9547 RVA: 0x00553058 File Offset: 0x00551258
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

		// Token: 0x0600254C RID: 9548 RVA: 0x005530AC File Offset: 0x005512AC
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

		// Token: 0x0600254D RID: 9549 RVA: 0x005530FF File Offset: 0x005512FF
		[DebugCommand("toggleinactivewait", "Toggles main thread sleeping when window is unfocused (this setting is saved).", CommandRequirement.Client)]
		public static bool ToggleInactiveWait(DebugMessage message)
		{
			Main.ThrottleWhenInactive = !Main.ThrottleWhenInactive;
			Main.SaveSettings();
			message.Reply("Inactive CPU throttling " + (Main.ThrottleWhenInactive ? "enabled" : "disabled"));
			return true;
		}

		// Token: 0x0600254E RID: 9550 RVA: 0x00553138 File Offset: 0x00551338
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

		// Token: 0x0600254F RID: 9551 RVA: 0x005531A0 File Offset: 0x005513A0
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

		// Token: 0x06002550 RID: 9552 RVA: 0x0055322C File Offset: 0x0055142C
		[DebugCommand("quickload-regen", "Automatically regenerate this world whenever the game is launched. Executes /onquickload memo when joining the world", CommandRequirement.SinglePlayer)]
		public static bool QuickLoadRegenCommand(DebugMessage message)
		{
			QuickLoad.Set(new QuickLoad.RegenWorld().WithCurrentState());
			message.Reply("Quick Load configuration set. Hold shift while loading to clear it.");
			return true;
		}

		// Token: 0x06002551 RID: 9553 RVA: 0x00553249 File Offset: 0x00551449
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

		// Token: 0x06002552 RID: 9554 RVA: 0x00553277 File Offset: 0x00551477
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

		// Token: 0x06002553 RID: 9555 RVA: 0x005532A5 File Offset: 0x005514A5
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

		// Token: 0x06002554 RID: 9556 RVA: 0x005532DC File Offset: 0x005514DC
		[DebugCommand("reload", "Reloads the last save", CommandRequirement.SinglePlayer)]
		public static bool ReloadCommand(DebugMessage message)
		{
			Stopwatch stopwatch = Stopwatch.StartNew();
			WorldFile.LoadWorld();
			Main.sectionManager.SetAllSectionsLoaded();
			message.Reply(string.Format("Reloaded in {0}ms", stopwatch.ElapsedMilliseconds));
			return true;
		}

		// Token: 0x06002555 RID: 9557 RVA: 0x0055331A File Offset: 0x0055151A
		[DebugCommand("quit", "Exit world without saving.", CommandRequirement.Client)]
		public static bool QuitCommand(DebugMessage message)
		{
			WorldGen.JustQuit();
			return true;
		}

		// Token: 0x06002556 RID: 9558 RVA: 0x00553322 File Offset: 0x00551522
		[DebugCommand("reloadpacks", "Reloads resource packs.", CommandRequirement.Client)]
		public static bool ReloadPacksCommand(DebugMessage message)
		{
			Main.instance.ResetAllContentBasedRenderTargets();
			Main.AssetSourceController.Refresh();
			message.Reply("Resource Packs Reloaded.");
			return true;
		}

		// Token: 0x06002557 RID: 9559 RVA: 0x00553344 File Offset: 0x00551544
		[DebugCommand("frame", "Resets all frame data", CommandRequirement.Client)]
		public static bool FrameCommand(DebugMessage message)
		{
			Main.sectionManager.SetAllSectionsLoaded();
			message.Reply("World frame data cleared");
			return true;
		}

		// Token: 0x06002558 RID: 9560 RVA: 0x0055335C File Offset: 0x0055155C
		[DebugCommand("hash", "Prints out the hash of all saved (non-volatile) tile data", CommandRequirement.AnyAuthority)]
		public static bool HashCommand(DebugMessage message)
		{
			message.Reply(string.Format("Tile data hash: {0:X8}", WorldGenerator.HashWorld()));
			return true;
		}

		// Token: 0x06002559 RID: 9561 RVA: 0x00553379 File Offset: 0x00551579
		[DebugCommand("snapshot", "Creates a snapshot of the current tile state for the world.", CommandRequirement.AnyAuthority)]
		public static bool SnapshotCommand(DebugMessage message)
		{
			TileSnapshot.Create(null);
			message.Reply("Tile Snapshot Created.");
			return true;
		}

		// Token: 0x0600255A RID: 9562 RVA: 0x0055338D File Offset: 0x0055158D
		[DebugCommand("snapclear", "Clears previously created snapshot.", CommandRequirement.AnyAuthority)]
		public static bool SnapshotClearCommand(DebugMessage message)
		{
			TileSnapshot.Clear();
			message.Reply("Tile Snapshot Cleared.");
			return true;
		}

		// Token: 0x0600255B RID: 9563 RVA: 0x005533A0 File Offset: 0x005515A0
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

		// Token: 0x0600255C RID: 9564 RVA: 0x0055342C File Offset: 0x0055162C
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

		// Token: 0x0600255D RID: 9565 RVA: 0x005534B8 File Offset: 0x005516B8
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

		// Token: 0x0600255E RID: 9566 RVA: 0x00553514 File Offset: 0x00551714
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

		// Token: 0x0600255F RID: 9567 RVA: 0x00553570 File Offset: 0x00551770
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

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06002560 RID: 9568 RVA: 0x005535AA File Offset: 0x005517AA
		// (set) Token: 0x06002561 RID: 9569 RVA: 0x005535B1 File Offset: 0x005517B1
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

		// Token: 0x06002562 RID: 9570 RVA: 0x005535C0 File Offset: 0x005517C0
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

		// Token: 0x06002563 RID: 9571 RVA: 0x00553674 File Offset: 0x00551874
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

		// Token: 0x06002564 RID: 9572 RVA: 0x005536E8 File Offset: 0x005518E8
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

		// Token: 0x06002565 RID: 9573 RVA: 0x00553704 File Offset: 0x00551904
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

		// Token: 0x06002566 RID: 9574 RVA: 0x0055373E File Offset: 0x0055193E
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

		// Token: 0x06002567 RID: 9575 RVA: 0x00553763 File Offset: 0x00551963
		private static void GoToTile(Point coordinates)
		{
			Main.mapFullscreenPos = coordinates.ToVector2() + new Vector2(0.5f, 0.5f);
			Main.Pings.Add(Main.mapFullscreenPos);
		}

		// Token: 0x06002568 RID: 9576 RVA: 0x00553793 File Offset: 0x00551993
		[DebugCommand("showsections", "Toggles net section overlay.", CommandRequirement.Client)]
		public static bool ShowNetSectionsCommand(DebugMessage message)
		{
			DebugOptions.ShowSections = !DebugOptions.ShowSections;
			return true;
		}

		// Token: 0x06002569 RID: 9577 RVA: 0x005537A4 File Offset: 0x005519A4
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

		// Token: 0x0600256A RID: 9578 RVA: 0x005537F2 File Offset: 0x005519F2
		[DebugCommand("clearmap", "Deletes the full map for the world.", CommandRequirement.Client)]
		public static bool ClearMapCommand(DebugMessage message)
		{
			Main.clearMap = true;
			Main.Map.Clear();
			Main.refreshMap = true;
			return true;
		}

		// Token: 0x0600256B RID: 9579 RVA: 0x0055380C File Offset: 0x00551A0C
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

		// Token: 0x0600256C RID: 9580 RVA: 0x00553883 File Offset: 0x00551A83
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

		// Token: 0x0600256D RID: 9581 RVA: 0x005538B2 File Offset: 0x00551AB2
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

		// Token: 0x0600256E RID: 9582 RVA: 0x005538E1 File Offset: 0x00551AE1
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

		// Token: 0x0600256F RID: 9583 RVA: 0x00553910 File Offset: 0x00551B10
		[DebugCommand("=", "repeats latest command", CommandRequirement.Client)]
		public static bool Repeat(DebugMessage message)
		{
			DebugCommandProcessor.RepeatLatestMessage();
			return true;
		}

		// Token: 0x06002570 RID: 9584 RVA: 0x00553918 File Offset: 0x00551B18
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

		// Token: 0x06002571 RID: 9585 RVA: 0x00553947 File Offset: 0x00551B47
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

		// Token: 0x06002572 RID: 9586 RVA: 0x00553976 File Offset: 0x00551B76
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

		// Token: 0x06002573 RID: 9587 RVA: 0x005539A5 File Offset: 0x00551BA5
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

		// Token: 0x06002574 RID: 9588 RVA: 0x005539D4 File Offset: 0x00551BD4
		[DebugCommand("showlinks", "Draws gamepad link points as an interface overlay", CommandRequirement.Client)]
		public static bool DrawLinkPoints(DebugMessage message)
		{
			DebugOptions.DrawLinkPoints = !DebugOptions.DrawLinkPoints;
			message.Reply("Gamepad link points are " + (DebugOptions.DrawLinkPoints ? "shown" : "hidden"));
			return true;
		}

		// Token: 0x06002575 RID: 9589 RVA: 0x00553A07 File Offset: 0x00551C07
		[DebugCommand("forcegamepad", "Prevents keyboard and mouse input from overriding gamepad input state. Keyboard can still use commands and chat", CommandRequirement.Client)]
		public static bool ForceGamepad(DebugMessage message)
		{
			DebugOptions.ForceGamepad = !DebugOptions.ForceGamepad;
			message.Reply("Gamepad input " + (DebugOptions.ForceGamepad ? "forced on" : "normal"));
			return true;
		}

		// Token: 0x06002576 RID: 9590 RVA: 0x00553A3A File Offset: 0x00551C3A
		[DebugCommand("logitemuse", "Reports Player.ApplyItem/AnimTime calls in local chat.", CommandRequirement.Client)]
		public static bool LogItemUseCommand(DebugMessage message)
		{
			DebugOptions.LogItemUse = !DebugOptions.LogItemUse;
			return true;
		}

		// Token: 0x06002577 RID: 9591 RVA: 0x00553A4A File Offset: 0x00551C4A
		[DebugCommand("shownetoffset", "Draws indicators for debugging netOffset", CommandRequirement.Client)]
		public static bool ShowNetOffset(DebugMessage message)
		{
			DebugOptions.ShowNetOffset = !DebugOptions.ShowNetOffset;
			message.Reply("netOffset debug " + (DebugOptions.ShowNetOffset ? "shown" : "hidden"));
			return true;
		}

		// Token: 0x06002578 RID: 9592 RVA: 0x00553A80 File Offset: 0x00551C80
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

		// Token: 0x06002579 RID: 9593 RVA: 0x00553B12 File Offset: 0x00551D12
		[DebugCommand("nodamagevar", "Removes damage variation (the inherent +/- 15% from damage). Useful for gathering specific data on true damage.", CommandRequirement.Client)]
		public static bool NoDamageVarCommand(DebugMessage message)
		{
			DebugOptions.NoDamageVar = !DebugOptions.NoDamageVar;
			message.Reply("No Damage Vars: " + (DebugOptions.NoDamageVar ? "On" : "Off"));
			return true;
		}

		// Token: 0x0600257A RID: 9594 RVA: 0x00553B45 File Offset: 0x00551D45
		[DebugCommand("hurtdummies", "Allows projectiles to aim at target dummies.", CommandRequirement.Client)]
		public static bool HurtDummiesCommand(DebugMessage message)
		{
			DebugOptions.LetProjectilesAimAtTargetDummies = !DebugOptions.LetProjectilesAimAtTargetDummies;
			message.Reply("Aim At Dummies: " + (DebugOptions.LetProjectilesAimAtTargetDummies ? "Enabled" : "Disabled"));
			return true;
		}

		// Token: 0x0600257B RID: 9595 RVA: 0x00553B78 File Offset: 0x00551D78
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

		// Token: 0x0600257C RID: 9596 RVA: 0x00553BEA File Offset: 0x00551DEA
		[DebugCommand("expandedbossdamage", "Toggles expanded boss damage, which separates damage, and shows hit count per source.", CommandRequirement.SinglePlayer)]
		public static bool ExpandedBossDamage(DebugMessage message)
		{
			NPCDamageTracker.UseExpandedSources = !NPCDamageTracker.UseExpandedSources;
			message.Reply("Boss Damage Expanded Sources " + (NPCDamageTracker.UseExpandedSources ? "enabled" : "disabled"));
			return true;
		}

		// Token: 0x0600257D RID: 9597 RVA: 0x00553C1D File Offset: 0x00551E1D
		[DebugCommand("pauseworld", "Pauses world updates. Use Numpad+/End/Mouse4 to step", CommandRequirement.Client)]
		public static bool PauseWorld(DebugMessage message)
		{
			WorldUpdateStepper.TogglePaused();
			message.Reply("World updates " + (WorldUpdateStepper.Paused ? "paused" : "resumed"));
			return true;
		}

		// Token: 0x0600257E RID: 9598 RVA: 0x00553C48 File Offset: 0x00551E48
		[DebugCommand("checkpoint", "Saves a gameplay checkpoint", CommandRequirement.SinglePlayer)]
		public static bool Checkpoint(DebugMessage message)
		{
			return ToolkitDebugCommands.UseCommandEndpoint(message, new ToolkitDebugCommands.CommandImpl(RecordReplay.Checkpoint));
		}

		// Token: 0x0600257F RID: 9599 RVA: 0x00553C5C File Offset: 0x00551E5C
		[DebugCommand("return", "Returns to the last checkpoint", CommandRequirement.SinglePlayer)]
		public static bool Return(DebugMessage message)
		{
			return ToolkitDebugCommands.UseCommandEndpoint(message, new ToolkitDebugCommands.CommandImpl(RecordReplay.Return));
		}

		// Token: 0x06002580 RID: 9600 RVA: 0x00553C70 File Offset: 0x00551E70
		[DebugCommand("record", "Creates a checkpoint and starts recording inputs", CommandRequirement.SinglePlayer, HelpText = "Usage: /record [stop]")]
		public static bool Record(DebugMessage message)
		{
			if (message.Arguments.Equals("stop", StringComparison.OrdinalIgnoreCase))
			{
				return ToolkitDebugCommands.UseCommandEndpoint(message, new ToolkitDebugCommands.CommandImpl(RecordReplay.Cancel));
			}
			return ToolkitDebugCommands.UseCommandEndpoint(message, new ToolkitDebugCommands.CommandImpl(RecordReplay.Record));
		}

		// Token: 0x06002581 RID: 9601 RVA: 0x00553CAA File Offset: 0x00551EAA
		[DebugCommand("replay", "Replays the recorded input capture on loop", CommandRequirement.SinglePlayer, HelpText = "Usage: /replay [stop]")]
		public static bool Replay(DebugMessage message)
		{
			if (message.Arguments.Equals("stop", StringComparison.OrdinalIgnoreCase))
			{
				return ToolkitDebugCommands.UseCommandEndpoint(message, new ToolkitDebugCommands.CommandImpl(RecordReplay.Cancel));
			}
			return ToolkitDebugCommands.UseCommandEndpoint(message, new ToolkitDebugCommands.CommandImpl(RecordReplay.Replay));
		}

		// Token: 0x06002582 RID: 9602 RVA: 0x00553CE4 File Offset: 0x00551EE4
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

		// Token: 0x06002583 RID: 9603 RVA: 0x00553D24 File Offset: 0x00551F24
		[DebugCommand("notimeouts-server", "Toggles server-side timeouts", CommandRequirement.MultiplayerRPC)]
		public static bool NoTimeoutsServer(DebugMessage message)
		{
			Main.stopTimeOuts = !Main.stopTimeOuts;
			message.Reply("Server timeouts for inactive clients: " + (Main.stopTimeOuts ? "Off" : "On"));
			return true;
		}

		// Token: 0x06002584 RID: 9604 RVA: 0x00553D57 File Offset: 0x00551F57
		[DebugCommand("notimeouts-client", "Toggles client-side timeouts", CommandRequirement.MultiplayerClient)]
		public static bool NoTimeoutsClient(DebugMessage message)
		{
			Main.stopTimeOuts = !Main.stopTimeOuts;
			message.Reply("Client timeouts for inactive server: " + (Main.stopTimeOuts ? "Off" : "On"));
			return true;
		}

		// Token: 0x06002585 RID: 9605 RVA: 0x00553D8C File Offset: 0x00551F8C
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

		// Token: 0x06002586 RID: 9606 RVA: 0x00553E4C File Offset: 0x0055204C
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

		// Token: 0x06002587 RID: 9607 RVA: 0x00553EEC File Offset: 0x005520EC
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

		// Token: 0x06002588 RID: 9608 RVA: 0x00553F3C File Offset: 0x0055213C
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

		// Token: 0x06002589 RID: 9609 RVA: 0x00553FCA File Offset: 0x005521CA
		[DebugCommand("loadouts", "Opens a list of all the loadouts", CommandRequirement.Client)]
		public static bool LoadoutsCommand(DebugMessage message)
		{
			IngameFancyUI.OpenUIState(new UIDebugLoadoutsList());
			return true;
		}

		// Token: 0x04001EC8 RID: 7880
		private static IEnumerable<Point> _findNextEnumerable;

		// Token: 0x04001EC9 RID: 7881
		private static IEnumerator<Point> FindNextEnumerator;

		// Token: 0x02000300 RID: 768
		// (Invoke) Token: 0x0600258C RID: 9612
		private delegate void CommandImpl(out string reply);
	}
}

using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria.Chat;

namespace Terraria.Testing
{
	// Token: 0x02000274 RID: 628
	public class RecordReplay
	{
		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06001FDE RID: 8158 RVA: 0x005267CB File Offset: 0x005249CB
		// (set) Token: 0x06001FDF RID: 8159 RVA: 0x005267D2 File Offset: 0x005249D2
		public static RecordReplay.ReplayMode Mode { get; private set; }

		// Token: 0x06001FE0 RID: 8160 RVA: 0x005267DA File Offset: 0x005249DA
		public static void Reset()
		{
			RecordReplay.GameplaySnapshot = null;
			RecordReplay.RecordedInputs = null;
			RecordReplay.Mode = RecordReplay.ReplayMode.None;
		}

		// Token: 0x06001FE1 RID: 8161 RVA: 0x005267F0 File Offset: 0x005249F0
		public static void Checkpoint(out string reply)
		{
			RecordReplay.ReplayMode mode = RecordReplay.Mode;
			if (mode == RecordReplay.ReplayMode.Recording)
			{
				RecordReplay.Record(out reply);
				return;
			}
			if (mode != RecordReplay.ReplayMode.Replaying)
			{
				RecordReplay.GameplaySnapshot = StateSnapshot.Gameplay.Capture();
				reply = "Checkpoint saved";
				if (RecordReplay.RecordedInputs != null)
				{
					RecordReplay.RecordedInputs = null;
					reply += " and replay discarded";
				}
				return;
			}
			if (RecordReplay.NextReplayInputIndex >= RecordReplay.RecordedInputs.Count)
			{
				throw new Exception("Cannot create checkpoint on last frame of replay");
			}
			reply = string.Concat(new object[]
			{
				"Replay now starts at update ",
				RecordReplay.NextReplayInputIndex,
				" / ",
				RecordReplay.RecordedInputs.Count
			});
			RecordReplay.GameplaySnapshot = StateSnapshot.Gameplay.Capture();
			RecordReplay.RecordedInputs.RemoveRange(0, RecordReplay.NextReplayInputIndex);
			RecordReplay.NextReplayInputIndex = 0;
		}

		// Token: 0x06001FE2 RID: 8162 RVA: 0x005268C4 File Offset: 0x00524AC4
		public static void Return(out string reply)
		{
			if (RecordReplay.GameplaySnapshot == null)
			{
				throw new Exception("Use /checkpoint or /record to create a checkpoint or start recording");
			}
			RecordReplay.ReplayMode mode = RecordReplay.Mode;
			if (mode != RecordReplay.ReplayMode.Recording)
			{
				if (mode != RecordReplay.ReplayMode.Replaying)
				{
					reply = "Checkpoint loaded";
				}
				else
				{
					reply = "Replay restarted";
				}
			}
			else
			{
				RecordReplay.RecordedInputs = new List<StateSnapshot>();
				reply = "Recording restarted";
			}
			RecordReplay.GameplaySnapshot.Restore();
			RecordReplay.NextReplayInputIndex = 0;
		}

		// Token: 0x06001FE3 RID: 8163 RVA: 0x00526924 File Offset: 0x00524B24
		public static void Record(out string reply)
		{
			if (RecordReplay.Mode == RecordReplay.ReplayMode.Replaying)
			{
				throw new Exception("Cannot record a new replay while one is playing. /replay stop to exit");
			}
			reply = ((RecordReplay.Mode == RecordReplay.ReplayMode.None) ? "Recording gameplay" : "Recording restarted");
			RecordReplay.GameplaySnapshot = StateSnapshot.Gameplay.Capture();
			RecordReplay.RecordedInputs = new List<StateSnapshot>();
			RecordReplay.Mode = RecordReplay.ReplayMode.Recording;
		}

		// Token: 0x06001FE4 RID: 8164 RVA: 0x00526978 File Offset: 0x00524B78
		public static void Replay(out string reply)
		{
			RecordReplay.ReplayMode mode = RecordReplay.Mode;
			if (mode != RecordReplay.ReplayMode.Replaying)
			{
				if (RecordReplay.RecordedInputs == null)
				{
					throw new Exception("Use /record to create a replay first");
				}
				reply = "Replaying " + RecordReplay.RecordedInputs.Count + " updates on loop. /replay stop to exit";
			}
			else
			{
				if (RecordReplay.NextReplayInputIndex == 0)
				{
					throw new Exception("Already at start of replay");
				}
				reply = string.Concat(new object[]
				{
					"Replay truncated ",
					RecordReplay.RecordedInputs.Count,
					" -> ",
					RecordReplay.NextReplayInputIndex,
					" updates"
				});
				RecordReplay.RecordedInputs.RemoveRange(RecordReplay.NextReplayInputIndex, RecordReplay.RecordedInputs.Count - RecordReplay.NextReplayInputIndex);
			}
			RecordReplay.GameplaySnapshot.Restore();
			RecordReplay.NextReplayInputIndex = 0;
			RecordReplay.Mode = RecordReplay.ReplayMode.Replaying;
		}

		// Token: 0x06001FE5 RID: 8165 RVA: 0x00526A50 File Offset: 0x00524C50
		public static void Cancel(out string reply)
		{
			RecordReplay.ReplayMode mode = RecordReplay.Mode;
			if (mode != RecordReplay.ReplayMode.Recording)
			{
				if (mode != RecordReplay.ReplayMode.Replaying)
				{
					reply = "Nothing to cancel";
				}
				else
				{
					reply = "Replay stopped";
				}
			}
			else
			{
				reply = "Recording stopped";
			}
			RecordReplay.Mode = RecordReplay.ReplayMode.None;
		}

		// Token: 0x06001FE6 RID: 8166 RVA: 0x00526A8C File Offset: 0x00524C8C
		internal static StateSnapshot RecordOrReplayInput()
		{
			RecordReplay.ReplayMode mode = RecordReplay.Mode;
			if (mode != RecordReplay.ReplayMode.Recording)
			{
				if (mode != RecordReplay.ReplayMode.Replaying)
				{
					return null;
				}
				StateSnapshot result = StateSnapshot.Input.Capture();
				RecordReplay.RecordedInputs[RecordReplay.NextReplayInputIndex++].Restore();
				return result;
			}
			else
			{
				if (Main.playerInventory || Main.mapFullscreen || Main.InGameUI.IsVisible)
				{
					string text;
					RecordReplay.Cancel(out text);
					Main.NewText("Recording cancelled. Cannot record UI interactions due to technical limitations", ChatColors.Error);
					return null;
				}
				RecordReplay.RecordedInputs.Add(StateSnapshot.Input.Capture());
				return null;
			}
		}

		// Token: 0x06001FE7 RID: 8167 RVA: 0x00526B19 File Offset: 0x00524D19
		internal static void ResetIfReplayEnded()
		{
			if (RecordReplay.Mode == RecordReplay.ReplayMode.Replaying && RecordReplay.NextReplayInputIndex >= RecordReplay.RecordedInputs.Count)
			{
				RecordReplay.GameplaySnapshot.Restore();
				RecordReplay.NextReplayInputIndex = 0;
			}
		}

		// Token: 0x06001FE8 RID: 8168 RVA: 0x00526B44 File Offset: 0x00524D44
		internal static void DrawHUD()
		{
			if (RecordReplay.Mode != RecordReplay.ReplayMode.Replaying)
			{
				return;
			}
			Vector2 pos = Main.ScreenSize.ToVector2() - new Vector2(5f, 22f);
			Utils.DrawBorderString(Main.spriteBatch, string.Concat(new object[]
			{
				"Replaying Update: ",
				RecordReplay.NextReplayInputIndex,
				" / ",
				RecordReplay.RecordedInputs.Count
			}), pos, Color.White, 1f, 1f, 0f, -1);
		}

		// Token: 0x04001B20 RID: 6944
		private static StateSnapshot GameplaySnapshot;

		// Token: 0x04001B21 RID: 6945
		private static List<StateSnapshot> RecordedInputs;

		// Token: 0x04001B22 RID: 6946
		private static int NextReplayInputIndex;

		// Token: 0x02000275 RID: 629
		public enum ReplayMode
		{
			// Token: 0x04001B25 RID: 6949
			None,
			// Token: 0x04001B26 RID: 6950
			Recording,
			// Token: 0x04001B27 RID: 6951
			Replaying
		}
	}
}

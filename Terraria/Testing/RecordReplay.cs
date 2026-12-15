using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria.Chat;

namespace Terraria.Testing
{
	// Token: 0x020002C1 RID: 705
	public class RecordReplay
	{
		// Token: 0x17000345 RID: 837
		// (get) Token: 0x060023D7 RID: 9175 RVA: 0x0054D5B5 File Offset: 0x0054B7B5
		// (set) Token: 0x060023D8 RID: 9176 RVA: 0x0054D5BC File Offset: 0x0054B7BC
		public static RecordReplay.ReplayMode Mode { get; private set; }

		// Token: 0x060023D9 RID: 9177 RVA: 0x0054D5C4 File Offset: 0x0054B7C4
		public static void Reset()
		{
			RecordReplay.GameplaySnapshot = null;
			RecordReplay.RecordedInputs = null;
			RecordReplay.Mode = RecordReplay.ReplayMode.None;
		}

		// Token: 0x060023DA RID: 9178 RVA: 0x0054D5D8 File Offset: 0x0054B7D8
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

		// Token: 0x060023DB RID: 9179 RVA: 0x0054D6AC File Offset: 0x0054B8AC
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

		// Token: 0x060023DC RID: 9180 RVA: 0x0054D70C File Offset: 0x0054B90C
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

		// Token: 0x060023DD RID: 9181 RVA: 0x0054D760 File Offset: 0x0054B960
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

		// Token: 0x060023DE RID: 9182 RVA: 0x0054D838 File Offset: 0x0054BA38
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

		// Token: 0x060023DF RID: 9183 RVA: 0x0054D874 File Offset: 0x0054BA74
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

		// Token: 0x060023E0 RID: 9184 RVA: 0x0054D901 File Offset: 0x0054BB01
		internal static void ResetIfReplayEnded()
		{
			if (RecordReplay.Mode == RecordReplay.ReplayMode.Replaying && RecordReplay.NextReplayInputIndex >= RecordReplay.RecordedInputs.Count)
			{
				RecordReplay.GameplaySnapshot.Restore();
				RecordReplay.NextReplayInputIndex = 0;
			}
		}

		// Token: 0x060023E1 RID: 9185 RVA: 0x0054D92C File Offset: 0x0054BB2C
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

		// Token: 0x04001DAF RID: 7599
		private static StateSnapshot GameplaySnapshot;

		// Token: 0x04001DB0 RID: 7600
		private static List<StateSnapshot> RecordedInputs;

		// Token: 0x04001DB1 RID: 7601
		private static int NextReplayInputIndex;

		// Token: 0x020002C2 RID: 706
		public enum ReplayMode
		{
			// Token: 0x04001DB4 RID: 7604
			None,
			// Token: 0x04001DB5 RID: 7605
			Recording,
			// Token: 0x04001DB6 RID: 7606
			Replaying
		}
	}
}

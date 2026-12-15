using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using ReLogic.Graphics;
using Terraria.GameContent;
using Terraria.Utilities;

namespace Terraria.Testing
{
	// Token: 0x02000261 RID: 609
	public static class DetailedFPS
	{
		// Token: 0x06001F5D RID: 8029 RVA: 0x00524028 File Offset: 0x00522228
		static DetailedFPS()
		{
			for (int i = 0; i < DetailedFPS.Frames.Length; i++)
			{
				DetailedFPS.Frames[i].Init();
			}
		}

		// Token: 0x06001F5E RID: 8030 RVA: 0x005240AC File Offset: 0x005222AC
		public static void StartNextFrame()
		{
			TimeLogger.StartNextFrame();
			DetailedFPS.Frames[DetailedFPS.newest].Finish();
			DetailedFPS.newest++;
			if (DetailedFPS.newest == DetailedFPS.Frames.Length)
			{
				DetailedFPS.newest = 0;
			}
			if (DetailedFPS.newest == DetailedFPS.oldest)
			{
				DetailedFPS.oldest++;
			}
			if (DetailedFPS.oldest == DetailedFPS.Frames.Length)
			{
				DetailedFPS.oldest = 0;
			}
			DetailedFPS.Frames[DetailedFPS.newest].Start();
		}

		// Token: 0x06001F5F RID: 8031 RVA: 0x00524132 File Offset: 0x00522332
		public static void Begin(DetailedFPS.OperationCategory category)
		{
			DetailedFPS.Frames[DetailedFPS.newest].Begin(category);
		}

		// Token: 0x06001F60 RID: 8032 RVA: 0x00524149 File Offset: 0x00522349
		public static void End()
		{
			TimeLogger.EndDrawFrame();
			DetailedFPS.Begin(DetailedFPS.OperationCategory.Idle);
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06001F61 RID: 8033 RVA: 0x00524158 File Offset: 0x00522358
		public static TimeSpan CurrentFrameTime
		{
			get
			{
				DetailedFPS.Frame frame = DetailedFPS.Frames[DetailedFPS.newest];
				return Utils.SWTicksToTimeSpan(frame.events.Last<DetailedFPS.Frame.Event>().timestamp - frame.events[0].timestamp);
			}
		}

		// Token: 0x06001F62 RID: 8034 RVA: 0x0052419C File Offset: 0x0052239C
		public static float GetCPUUtilization(int numFrames)
		{
			long[] array = new long[6];
			int num = 0;
			foreach (DetailedFPS.Frame frame in DetailedFPS.EnumerateFrames())
			{
				if (num++ == numFrames)
				{
					break;
				}
				if (frame.events.Count >= 2)
				{
					DetailedFPS.Frame.Event @event = frame.events[0];
					foreach (DetailedFPS.Frame.Event event2 in frame.events)
					{
						array[(int)@event.category] += event2.timestamp - @event.timestamp;
						@event = event2;
					}
				}
			}
			long num2 = array.Sum();
			return (float)((double)(array[2] + array[1]) / (double)num2);
		}

		// Token: 0x06001F63 RID: 8035 RVA: 0x00524294 File Offset: 0x00522494
		public static bool VsyncAppearsActive()
		{
			long num = 0L;
			int num2 = 60;
			int num3 = 0;
			foreach (DetailedFPS.Frame frame in DetailedFPS.EnumerateFrames())
			{
				if (num3++ == num2)
				{
					break;
				}
				if (frame.events.Count >= 2)
				{
					DetailedFPS.Frame.Event @event = frame.events[0];
					foreach (DetailedFPS.Frame.Event event2 in frame.events)
					{
						if (@event.category == DetailedFPS.OperationCategory.Present)
						{
							num += event2.timestamp - @event.timestamp;
						}
						@event = event2;
					}
				}
			}
			return Utils.SWTicksToTimeSpan(num / (long)num2).TotalSeconds >= Main.TARGET_FRAME_TIME * 0.1;
		}

		// Token: 0x06001F64 RID: 8036 RVA: 0x00524398 File Offset: 0x00522598
		private static TimeSpan GetGCPauseTime()
		{
			TimeSpan timeSpan = NewRuntimeMethods.GC_GetTotalPauseDuration();
			TimeSpan result = timeSpan - DetailedFPS.LastGCPauseTime;
			DetailedFPS.LastGCPauseTime = timeSpan;
			return result;
		}

		// Token: 0x06001F65 RID: 8037 RVA: 0x005243BC File Offset: 0x005225BC
		private static int GetCollectionCount(int gen)
		{
			int num = GC.CollectionCount(gen);
			int result = num - DetailedFPS.LastCollectionCount[gen];
			DetailedFPS.LastCollectionCount[gen] = num;
			return result;
		}

		// Token: 0x06001F66 RID: 8038 RVA: 0x005243E4 File Offset: 0x005225E4
		private static int GetAllocatedBytes()
		{
			long num = NewRuntimeMethods.GC_GetTotalAllocatedBytes();
			long num2 = num - DetailedFPS.LastAllocatedBytes;
			DetailedFPS.LastAllocatedBytes = num;
			return (int)num2;
		}

		// Token: 0x06001F67 RID: 8039 RVA: 0x00524405 File Offset: 0x00522605
		private static IEnumerable<DetailedFPS.Frame> EnumerateFrames()
		{
			int i = DetailedFPS.newest;
			while (i != DetailedFPS.oldest)
			{
				int num = i - 1;
				i = num;
				if (num < 0)
				{
					i = DetailedFPS.Frames.Length - 1;
				}
				yield return DetailedFPS.Frames[i];
			}
			yield break;
		}

		// Token: 0x06001F68 RID: 8040 RVA: 0x00524410 File Offset: 0x00522610
		public static void Draw()
		{
			Rectangle rectangle = new Rectangle((Main.screenWidth - DetailedFPS.Frames.Length * 2) / 2, Main.screenHeight - 100, DetailedFPS.Frames.Length * 2, 100);
			DetailedFPS.DrawFlickerTests(rectangle);
			DetailedFPS.DrawFPSBox(rectangle);
			int num = 0;
			long num2 = 0L;
			foreach (DetailedFPS.Frame frame in DetailedFPS.EnumerateFrames())
			{
				num++;
				DetailedFPS.DrawFrame(rectangle.Right - num * 2, frame);
				num2 += frame.Allocated;
			}
			if (num2 > 0L)
			{
				long num3 = num2 / (long)num;
				DynamicSpriteFontExtensionMethods.DrawString(Main.spriteBatch, FontAssets.MouseText.Value, string.Format("Avg Alloc: {0,5} bytes/frame", num3), rectangle.TopRight() + new Vector2(10f, -20f), Color.White);
			}
			if (WindowsPerformanceDiagnostics.Supported)
			{
				DetailedFPS.DrawWindowsDisplayDiagnostics(rectangle.Right + 100);
			}
			if (Main.keyState.PressingAlt())
			{
				DynamicSpriteFontExtensionMethods.DrawString(Main.spriteBatch, FontAssets.MouseText.Value, string.Format("Time Acc: {0,5:0.0} ms", Main.UpdateTimeAccumulator * 1000.0), new Vector2((float)(Main.screenWidth - 200), (float)(Main.screenHeight - 24)), Color.White);
			}
		}

		// Token: 0x06001F69 RID: 8041 RVA: 0x00524574 File Offset: 0x00522774
		private static void DrawFPSBox(Rectangle r)
		{
			Color white = Color.White;
			DetailedFPS.DrawRect(new Rectangle(r.Left, r.Y, 2, r.Height), white);
			DetailedFPS.DrawRect(new Rectangle(r.Right, r.Y, 2, r.Height), white);
			DetailedFPS.DrawRect(new Rectangle(r.Left, r.Y, r.Width, 1), white);
			int num = 24;
			DetailedFPS.OperationCategory operationCategory = DetailedFPS.OperationCategory.Idle;
			while (operationCategory <= DetailedFPS.OperationCategory.GC)
			{
				if (operationCategory != DetailedFPS.OperationCategory.GC || !(DetailedFPS.LastGCPauseTime == TimeSpan.Zero))
				{
					DetailedFPS.DrawRect(new Rectangle(r.Right + 8, r.Bottom - num + 8, 8, 8), DetailedFPS.GetColor(operationCategory));
					DynamicSpriteFontExtensionMethods.DrawString(Main.spriteBatch, FontAssets.MouseText.Value, operationCategory.ToString(), new Vector2((float)(r.Right + 20), (float)(r.Bottom - num)), Color.White);
				}
				operationCategory++;
				num += 24;
			}
		}

		// Token: 0x06001F6A RID: 8042 RVA: 0x0052467C File Offset: 0x0052287C
		private static void DrawFrame(int x, DetailedFPS.Frame frame)
		{
			if (frame.events.Count < 2)
			{
				return;
			}
			int num = 0;
			DetailedFPS.Frame.Event @event = frame.events[0];
			long timestamp = @event.timestamp;
			for (int i = 1; i < frame.events.Count; i++)
			{
				DetailedFPS.Frame.Event event2 = frame.events[i];
				int num2 = (int)(Utils.SWTicksToTimeSpan(@event.timestamp - timestamp).TotalMilliseconds * 6.0);
				int num3 = (int)(Utils.SWTicksToTimeSpan(event2.timestamp - timestamp).TotalMilliseconds * 6.0);
				DetailedFPS.DrawRect(new Rectangle(x, Main.screenHeight - num3, 2, num3 - num2), DetailedFPS.GetColor(@event.category));
				@event = event2;
				num = num3;
			}
			num = Math.Max(num, 100);
			for (int j = 0; j <= GC.MaxGeneration; j++)
			{
				for (int k = 0; k < frame.CollectionCount[j]; k++)
				{
					DynamicSpriteFontExtensionMethods.DrawString(Main.spriteBatch, FontAssets.MouseText.Value, DetailedFPS._gcGenText[j], new Vector2((float)(x - 10), (float)(Main.screenHeight - num - 15)), Color.White, 0f, Vector2.Zero, 0.75f, SpriteEffects.None, 0f, null, null);
					num += 10;
				}
			}
		}

		// Token: 0x06001F6B RID: 8043 RVA: 0x005247C8 File Offset: 0x005229C8
		private static Color GetColor(DetailedFPS.OperationCategory category)
		{
			switch (category)
			{
			case DetailedFPS.OperationCategory.Idle:
				return Color.Gray;
			case DetailedFPS.OperationCategory.Update:
				return Color.Orange;
			case DetailedFPS.OperationCategory.Draw:
				return Color.Green;
			case DetailedFPS.OperationCategory.Present:
				return Color.Magenta;
			case DetailedFPS.OperationCategory.GC:
				return Color.Blue;
			default:
				return Color.Black;
			}
		}

		// Token: 0x06001F6C RID: 8044 RVA: 0x00524814 File Offset: 0x00522A14
		private static void DrawFlickerTests(Rectangle fpsRect)
		{
			int height = fpsRect.Height;
			Rectangle rectangle = new Rectangle(fpsRect.X - height * 4, fpsRect.Y, height * 4, fpsRect.Height);
			DetailedFPS.DrawBoxFlickerTest(new Rectangle(rectangle.X, rectangle.Y, height, height));
			DetailedFPS.DrawScrollFlickerTest(new Rectangle(rectangle.X + height, rectangle.Y, rectangle.Width - height, height));
			DynamicSpriteFontExtensionMethods.DrawString(Main.spriteBatch, FontAssets.MouseText.Value, "Frame Skip: " + Main.FrameSkipMode, new Vector2((float)rectangle.Left, (float)(rectangle.Top - 20)), Color.White);
			DynamicSpriteFontExtensionMethods.DrawString(Main.spriteBatch, FontAssets.MouseText.Value, "[R] to Render Now", new Vector2((float)(rectangle.Left + 180), (float)(rectangle.Top - 20)), Color.White);
			if (Main.keyState.IsKeyDown(Keys.R))
			{
				Main.renderNow = true;
			}
		}

		// Token: 0x06001F6D RID: 8045 RVA: 0x00524918 File Offset: 0x00522B18
		private static void DrawScrollFlickerTest(Rectangle r)
		{
			DetailedFPS.DrawRect(r, Color.LightGray);
			Rectangle value = r;
			value.Inflate(-10, -10);
			int num = 100;
			int num2 = 51;
			int num3 = (int)((ulong)DetailedFPS.NonRepeatedFrameCount * (ulong)((long)num2) % (ulong)((long)num));
			for (int i = -1; i <= 3; i++)
			{
				DetailedFPS.DrawRect(Rectangle.Intersect(new Rectangle(r.X + num3 + i * num, r.Y, 12, r.Height), value), Color.Magenta);
			}
		}

		// Token: 0x06001F6E RID: 8046 RVA: 0x00524994 File Offset: 0x00522B94
		private static void DrawBoxFlickerTest(Rectangle r)
		{
			DetailedFPS.DrawRect(r, Color.Black);
			for (int i = 0; i < 5; i++)
			{
				DetailedFPS.DrawRect(new Rectangle(r.X + i * r.Width / 4, r.Y, 1, r.Height), Color.White);
				DetailedFPS.DrawRect(new Rectangle(r.X, r.Y + i * r.Height / 4, r.Width, 1), Color.White);
			}
			int num = (int)(DetailedFPS.NonRepeatedFrameCount % 16U);
			r.Width /= 4;
			r.Height /= 4;
			r.X += num / 4 * r.Width;
			r.Y += num % 4 * r.Width;
			DetailedFPS.DrawRect(r, Color.Magenta);
		}

		// Token: 0x06001F6F RID: 8047 RVA: 0x00524A68 File Offset: 0x00522C68
		private static void DrawRect(Rectangle r, Color c)
		{
			Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, r, c);
		}

		// Token: 0x06001F70 RID: 8048 RVA: 0x00524A80 File Offset: 0x00522C80
		private static void DrawWindowsDisplayDiagnostics(int x)
		{
			int num = Main.screenHeight - 84;
			WindowsPerformanceDiagnostics.DisplayData displayData = WindowsPerformanceDiagnostics.GetDisplayData();
			string str = (displayData.RefreshRate != null) ? (displayData.RefreshRate.Value + " Hz") : "?";
			DynamicSpriteFontExtensionMethods.DrawString(Main.spriteBatch, FontAssets.MouseText.Value, "Refresh Rate: " + str, new Vector2((float)x, (float)num), Color.White);
			num += 16;
			DynamicSpriteFontExtensionMethods.DrawString(Main.spriteBatch, FontAssets.MouseText.Value, "VRR: " + DetailedFPS.OptStr(displayData.VRREnabled), new Vector2((float)x, (float)num), Color.White);
			num += 16;
			DynamicSpriteFontExtensionMethods.DrawString(Main.spriteBatch, FontAssets.MouseText.Value, "MPO: " + DetailedFPS.OptStr(displayData.MPOEnabled), new Vector2((float)x, (float)num), Color.White);
			num += 16;
			DynamicSpriteFontExtensionMethods.DrawString(Main.spriteBatch, FontAssets.MouseText.Value, "HAGS: " + DetailedFPS.OptStr(displayData.HagsEnabled), new Vector2((float)x, (float)num), Color.White);
			num += 16;
			DynamicSpriteFontExtensionMethods.DrawString(Main.spriteBatch, FontAssets.MouseText.Value, "Windowed Swap Opt: " + DetailedFPS.OptStr(displayData.WindowedGameOptimizationsEnabled), new Vector2((float)x, (float)num), Color.White);
			num += 16;
		}

		// Token: 0x06001F71 RID: 8049 RVA: 0x00524BEF File Offset: 0x00522DEF
		private static string OptStr(bool? v)
		{
			if (v == null)
			{
				return "?";
			}
			if (!v.Value)
			{
				return "Off";
			}
			return "On";
		}

		// Token: 0x04001ABB RID: 6843
		public static readonly int FrameCount = 300;

		// Token: 0x04001ABC RID: 6844
		private static DetailedFPS.Frame[] Frames = new DetailedFPS.Frame[DetailedFPS.FrameCount];

		// Token: 0x04001ABD RID: 6845
		private static int oldest;

		// Token: 0x04001ABE RID: 6846
		private static int newest;

		// Token: 0x04001ABF RID: 6847
		private static TimeSpan LastGCPauseTime;

		// Token: 0x04001AC0 RID: 6848
		private static int[] LastCollectionCount = new int[GC.MaxGeneration + 1];

		// Token: 0x04001AC1 RID: 6849
		private static long LastAllocatedBytes;

		// Token: 0x04001AC2 RID: 6850
		private const int PixelsPerMs = 6;

		// Token: 0x04001AC3 RID: 6851
		private const int FrameWidth = 2;

		// Token: 0x04001AC4 RID: 6852
		private const int BoxHeight = 100;

		// Token: 0x04001AC5 RID: 6853
		private static string[] _gcGenText = new string[]
		{
			"G0",
			"G1",
			"G2"
		};

		// Token: 0x04001AC6 RID: 6854
		public static uint NonRepeatedFrameCount = 0U;

		// Token: 0x02000262 RID: 610
		public enum OperationCategory
		{
			// Token: 0x04001AC8 RID: 6856
			Idle,
			// Token: 0x04001AC9 RID: 6857
			Update,
			// Token: 0x04001ACA RID: 6858
			Draw,
			// Token: 0x04001ACB RID: 6859
			Present,
			// Token: 0x04001ACC RID: 6860
			GC,
			// Token: 0x04001ACD RID: 6861
			End,
			// Token: 0x04001ACE RID: 6862
			Count
		}

		// Token: 0x02000263 RID: 611
		private struct Frame
		{
			// Token: 0x06001F72 RID: 8050 RVA: 0x00524C14 File Offset: 0x00522E14
			public void Init()
			{
				this.events = new List<DetailedFPS.Frame.Event>(16);
				this.CollectionCount = new int[GC.MaxGeneration + 1];
			}

			// Token: 0x06001F73 RID: 8051 RVA: 0x00524C35 File Offset: 0x00522E35
			public void Start()
			{
				this.events.Clear();
				this.Begin(DetailedFPS.OperationCategory.Idle);
			}

			// Token: 0x06001F74 RID: 8052 RVA: 0x00524C4C File Offset: 0x00522E4C
			public void Begin(DetailedFPS.OperationCategory category)
			{
				if (this.events.Count >= 1000)
				{
					return;
				}
				if (this.events.Count > 0 && this.events.Last<DetailedFPS.Frame.Event>().category == category)
				{
					return;
				}
				long timestamp = Stopwatch.GetTimestamp();
				if (this.events.Count > 0)
				{
					DetailedFPS.Frame.Event @event = this.events.Last<DetailedFPS.Frame.Event>();
					if (@event.category == DetailedFPS.OperationCategory.Draw || @event.category == DetailedFPS.OperationCategory.Update)
					{
						TimeLogger.TotalDrawAndUpdate.Add((int)(timestamp - @event.timestamp));
					}
				}
				this.events.Add(new DetailedFPS.Frame.Event(category, timestamp));
				TimeSpan gcpauseTime = DetailedFPS.GetGCPauseTime();
				if (gcpauseTime > TimeSpan.Zero)
				{
					long num = Utils.TimeSpanToSWTicks(gcpauseTime);
					this.events.Insert(this.events.Count - 1, new DetailedFPS.Frame.Event(DetailedFPS.OperationCategory.GC, timestamp - num));
					TimeLogger.GCPause.Add((int)num);
				}
			}

			// Token: 0x06001F75 RID: 8053 RVA: 0x00524D2C File Offset: 0x00522F2C
			public void Finish()
			{
				this.Begin(DetailedFPS.OperationCategory.End);
				for (int i = 0; i <= GC.MaxGeneration; i++)
				{
					this.CollectionCount[i] = DetailedFPS.GetCollectionCount(i);
				}
				if (Main.CollectGen0EveryFrame)
				{
					this.CollectionCount[0]--;
				}
				this.Allocated = (long)DetailedFPS.GetAllocatedBytes();
			}

			// Token: 0x04001ACF RID: 6863
			public List<DetailedFPS.Frame.Event> events;

			// Token: 0x04001AD0 RID: 6864
			public int[] CollectionCount;

			// Token: 0x04001AD1 RID: 6865
			public long Allocated;

			// Token: 0x02000264 RID: 612
			public struct Event
			{
				// Token: 0x06001F76 RID: 8054 RVA: 0x00524D82 File Offset: 0x00522F82
				public Event(DetailedFPS.OperationCategory category, long timestamp)
				{
					this.category = category;
					this.timestamp = timestamp;
				}

				// Token: 0x04001AD2 RID: 6866
				public DetailedFPS.OperationCategory category;

				// Token: 0x04001AD3 RID: 6867
				public long timestamp;
			}
		}
	}
}

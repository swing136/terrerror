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
	// Token: 0x020002C4 RID: 708
	public static class DetailedFPS
	{
		// Token: 0x060023E9 RID: 9193 RVA: 0x0054DB18 File Offset: 0x0054BD18
		static DetailedFPS()
		{
			for (int i = 0; i < DetailedFPS.Frames.Length; i++)
			{
				DetailedFPS.Frames[i].Init();
			}
		}

		// Token: 0x060023EA RID: 9194 RVA: 0x0054DB9C File Offset: 0x0054BD9C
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

		// Token: 0x060023EB RID: 9195 RVA: 0x0054DC22 File Offset: 0x0054BE22
		public static void Begin(DetailedFPS.OperationCategory category)
		{
			DetailedFPS.Frames[DetailedFPS.newest].Begin(category);
		}

		// Token: 0x060023EC RID: 9196 RVA: 0x0054DC39 File Offset: 0x0054BE39
		public static void End()
		{
			TimeLogger.EndDrawFrame();
			DetailedFPS.Begin(DetailedFPS.OperationCategory.Idle);
		}

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x060023ED RID: 9197 RVA: 0x0054DC48 File Offset: 0x0054BE48
		public static TimeSpan CurrentFrameTime
		{
			get
			{
				DetailedFPS.Frame frame = DetailedFPS.Frames[DetailedFPS.newest];
				return Utils.SWTicksToTimeSpan(frame.events.Last<DetailedFPS.Frame.Event>().timestamp - frame.events[0].timestamp);
			}
		}

		// Token: 0x060023EE RID: 9198 RVA: 0x0054DC8C File Offset: 0x0054BE8C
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

		// Token: 0x060023EF RID: 9199 RVA: 0x0054DD84 File Offset: 0x0054BF84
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

		// Token: 0x060023F0 RID: 9200 RVA: 0x0054DE88 File Offset: 0x0054C088
		private static TimeSpan GetGCPauseTime()
		{
			TimeSpan timeSpan = NewRuntimeMethods.GC_GetTotalPauseDuration();
			TimeSpan result = timeSpan - DetailedFPS.LastGCPauseTime;
			DetailedFPS.LastGCPauseTime = timeSpan;
			return result;
		}

		// Token: 0x060023F1 RID: 9201 RVA: 0x0054DEAC File Offset: 0x0054C0AC
		private static int GetCollectionCount(int gen)
		{
			int num = GC.CollectionCount(gen);
			int result = num - DetailedFPS.LastCollectionCount[gen];
			DetailedFPS.LastCollectionCount[gen] = num;
			return result;
		}

		// Token: 0x060023F2 RID: 9202 RVA: 0x0054DED4 File Offset: 0x0054C0D4
		private static int GetAllocatedBytes()
		{
			long num = NewRuntimeMethods.GC_GetTotalAllocatedBytes();
			long num2 = num - DetailedFPS.LastAllocatedBytes;
			DetailedFPS.LastAllocatedBytes = num;
			return (int)num2;
		}

		// Token: 0x060023F3 RID: 9203 RVA: 0x0054DEF5 File Offset: 0x0054C0F5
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

		// Token: 0x060023F4 RID: 9204 RVA: 0x0054DF00 File Offset: 0x0054C100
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

		// Token: 0x060023F5 RID: 9205 RVA: 0x0054E064 File Offset: 0x0054C264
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

		// Token: 0x060023F6 RID: 9206 RVA: 0x0054E16C File Offset: 0x0054C36C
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

		// Token: 0x060023F7 RID: 9207 RVA: 0x0054E2B8 File Offset: 0x0054C4B8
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

		// Token: 0x060023F8 RID: 9208 RVA: 0x0054E304 File Offset: 0x0054C504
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

		// Token: 0x060023F9 RID: 9209 RVA: 0x0054E408 File Offset: 0x0054C608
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

		// Token: 0x060023FA RID: 9210 RVA: 0x0054E484 File Offset: 0x0054C684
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

		// Token: 0x060023FB RID: 9211 RVA: 0x0054E558 File Offset: 0x0054C758
		private static void DrawRect(Rectangle r, Color c)
		{
			Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, r, c);
		}

		// Token: 0x060023FC RID: 9212 RVA: 0x0054E570 File Offset: 0x0054C770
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

		// Token: 0x060023FD RID: 9213 RVA: 0x0054E6DF File Offset: 0x0054C8DF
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

		// Token: 0x04001DBB RID: 7611
		public static readonly int FrameCount = 300;

		// Token: 0x04001DBC RID: 7612
		private static DetailedFPS.Frame[] Frames = new DetailedFPS.Frame[DetailedFPS.FrameCount];

		// Token: 0x04001DBD RID: 7613
		private static int oldest;

		// Token: 0x04001DBE RID: 7614
		private static int newest;

		// Token: 0x04001DBF RID: 7615
		private static TimeSpan LastGCPauseTime;

		// Token: 0x04001DC0 RID: 7616
		private static int[] LastCollectionCount = new int[GC.MaxGeneration + 1];

		// Token: 0x04001DC1 RID: 7617
		private static long LastAllocatedBytes;

		// Token: 0x04001DC2 RID: 7618
		private const int PixelsPerMs = 6;

		// Token: 0x04001DC3 RID: 7619
		private const int FrameWidth = 2;

		// Token: 0x04001DC4 RID: 7620
		private const int BoxHeight = 100;

		// Token: 0x04001DC5 RID: 7621
		private static string[] _gcGenText = new string[]
		{
			"G0",
			"G1",
			"G2"
		};

		// Token: 0x04001DC6 RID: 7622
		public static uint NonRepeatedFrameCount = 0U;

		// Token: 0x020002C5 RID: 709
		public enum OperationCategory
		{
			// Token: 0x04001DC8 RID: 7624
			Idle,
			// Token: 0x04001DC9 RID: 7625
			Update,
			// Token: 0x04001DCA RID: 7626
			Draw,
			// Token: 0x04001DCB RID: 7627
			Present,
			// Token: 0x04001DCC RID: 7628
			GC,
			// Token: 0x04001DCD RID: 7629
			End,
			// Token: 0x04001DCE RID: 7630
			Count
		}

		// Token: 0x020002C6 RID: 710
		private struct Frame
		{
			// Token: 0x060023FE RID: 9214 RVA: 0x0054E704 File Offset: 0x0054C904
			public void Init()
			{
				this.events = new List<DetailedFPS.Frame.Event>(16);
				this.CollectionCount = new int[GC.MaxGeneration + 1];
			}

			// Token: 0x060023FF RID: 9215 RVA: 0x0054E725 File Offset: 0x0054C925
			public void Start()
			{
				this.events.Clear();
				this.Begin(DetailedFPS.OperationCategory.Idle);
			}

			// Token: 0x06002400 RID: 9216 RVA: 0x0054E73C File Offset: 0x0054C93C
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

			// Token: 0x06002401 RID: 9217 RVA: 0x0054E81C File Offset: 0x0054CA1C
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

			// Token: 0x04001DCF RID: 7631
			public List<DetailedFPS.Frame.Event> events;

			// Token: 0x04001DD0 RID: 7632
			public int[] CollectionCount;

			// Token: 0x04001DD1 RID: 7633
			public long Allocated;

			// Token: 0x020002C7 RID: 711
			public struct Event
			{
				// Token: 0x06002402 RID: 9218 RVA: 0x0054E872 File Offset: 0x0054CA72
				public Event(DetailedFPS.OperationCategory category, long timestamp)
				{
					this.category = category;
					this.timestamp = timestamp;
				}

				// Token: 0x04001DD2 RID: 7634
				public DetailedFPS.OperationCategory category;

				// Token: 0x04001DD3 RID: 7635
				public long timestamp;
			}
		}
	}
}

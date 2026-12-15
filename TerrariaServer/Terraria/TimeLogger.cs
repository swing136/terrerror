using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Text;
using Microsoft.Xna.Framework;
using ReLogic.OS;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.GameInput;
using Terraria.Testing;
using Terraria.UI.Chat;

namespace Terraria
{
	// Token: 0x020000C5 RID: 197
	public static class TimeLogger
	{
		// Token: 0x0600120C RID: 4620 RVA: 0x004263B8 File Offset: 0x004245B8
		private static TimeLogger.TimeLogData NewEntry(string name, TimeSpan? budget = null)
		{
			TimeLogger.TimeLogData timeLogData = new TimeLogger.TimeLogData
			{
				name = name,
				format = new Func<int, string>(TimeLogger.FormatTicks),
				budget = (int)Utils.TimeSpanToSWTicks(budget ?? TimeSpan.FromMilliseconds(2.0))
			};
			TimeLogger.entries.Add(timeLogData);
			return timeLogData;
		}

		// Token: 0x0600120D RID: 4621 RVA: 0x00426420 File Offset: 0x00424620
		private static TimeLogger.TimeLogData NewCounterEntry(string name, int budget)
		{
			TimeLogger.TimeLogData timeLogData = new TimeLogger.TimeLogData();
			timeLogData.name = name;
			timeLogData.format = ((int i) => TimeLogger._intFormat.Format((double)i));
			timeLogData.budget = budget;
			TimeLogger.TimeLogData timeLogData2 = timeLogData;
			TimeLogger.entries.Add(timeLogData2);
			return timeLogData2;
		}

		// Token: 0x0600120E RID: 4622 RVA: 0x00426474 File Offset: 0x00424674
		static TimeLogger()
		{
			TimeLogger.TotalDrawByRenderCount = new TimeLogger.TimeLogData[9];
			for (int i = 0; i < TimeLogger.TotalDrawByRenderCount.Length; i++)
			{
				TimeLogger.TotalDrawByRenderCount[i] = TimeLogger.NewEntry("Total Draw (Render #" + i + ")", new TimeSpan?(TimeSpan.FromMilliseconds(15.0)));
			}
			TimeLogger.LightingByPass = new TimeLogger.TimeLogData[4];
			for (int j = 0; j < TimeLogger.LightingByPass.Length; j++)
			{
				TimeLogger.LightingByPass[j] = TimeLogger.NewEntry("Lighting Pass #" + j, new TimeSpan?(TimeSpan.FromMilliseconds(1.0)));
			}
		}

		// Token: 0x0600120F RID: 4623 RVA: 0x00426EA6 File Offset: 0x004250A6
		public static void Reset()
		{
			TimeLogger.OnNextFrame(delegate
			{
				foreach (TimeLogger.TimeLogData timeLogData in TimeLogger.entries)
				{
					timeLogData.Reset();
				}
			});
		}

		// Token: 0x06001210 RID: 4624 RVA: 0x00426ECC File Offset: 0x004250CC
		public static void ToggleLogging()
		{
			if (TimeLogger.currentlyLogging)
			{
				TimeLogger.endLoggingThisFrame = true;
				TimeLogger.startLoggingNextFrame = false;
				return;
			}
			TimeLogger.startLoggingNextFrame = true;
			TimeLogger.endLoggingThisFrame = false;
			Main.NewText("Detailed logging started", 250, 250, 0);
		}

		// Token: 0x06001211 RID: 4625 RVA: 0x00426F03 File Offset: 0x00425103
		public static void OnNextFrame(Action action)
		{
			TimeLogger._onNextFrame.Enqueue(action);
		}

		// Token: 0x06001212 RID: 4626 RVA: 0x00426F10 File Offset: 0x00425110
		public static void StartNextFrame()
		{
			while (TimeLogger._onNextFrame.Count > 0)
			{
				TimeLogger._onNextFrame.Dequeue()();
			}
			TimeLogger.ABTest();
			foreach (TimeLogger.TimeLogData timeLogData in TimeLogger.entries)
			{
				timeLogData.StartNextFrame();
			}
			if (TimeLogger.startLoggingNextFrame)
			{
				TimeLogger.startLoggingNextFrame = false;
				DateTime now = DateTime.Now;
				string path = Main.SavePath + Path.DirectorySeparatorChar.ToString() + "TerrariaDrawLog.7z";
				try
				{
					TimeLogger.logWriter = new StreamWriter(new GZipStream(new FileStream(path, FileMode.Create), CompressionMode.Compress));
					TimeLogger.logBuilder = new StringBuilder(5000);
					TimeLogger.framesToLog = 600;
					TimeLogger.currentFrame = 1;
					TimeLogger.currentlyLogging = true;
				}
				catch
				{
					Main.NewText("Detailed logging could not be started.", 250, 250, 0);
				}
			}
			if (TimeLogger.currentlyLogging)
			{
				TimeLogger.logBuilder.AppendLine(string.Format("Start of Frame #{0}", TimeLogger.currentFrame));
			}
		}

		// Token: 0x06001213 RID: 4627 RVA: 0x0042703C File Offset: 0x0042523C
		public static void EndDrawFrame()
		{
			if (TimeLogger.currentFrame <= TimeLogger.framesToLog)
			{
				TimeLogger.logBuilder.AppendLine(string.Format("End of Frame #{0}", TimeLogger.currentFrame));
				TimeLogger.logBuilder.AppendLine();
				if (TimeLogger.endLoggingThisFrame)
				{
					TimeLogger.endLoggingThisFrame = false;
					TimeLogger.logBuilder.AppendLine("Logging ended early");
					TimeLogger.currentFrame = TimeLogger.framesToLog;
				}
				if (TimeLogger.logBuilder.Length > 4000)
				{
					TimeLogger.logWriter.Write(TimeLogger.logBuilder.ToString());
					TimeLogger.logBuilder.Clear();
				}
				TimeLogger.currentFrame++;
				if (TimeLogger.currentFrame > TimeLogger.framesToLog)
				{
					Main.NewText("Detailed logging ended.", 250, 250, 0);
					TimeLogger.logWriter.Write(TimeLogger.logBuilder.ToString());
					TimeLogger.logBuilder.Clear();
					TimeLogger.logBuilder = null;
					TimeLogger.logWriter.Flush();
					TimeLogger.logWriter.Close();
					TimeLogger.logWriter = null;
					TimeLogger.framesToLog = -1;
					TimeLogger.currentFrame = 0;
					TimeLogger.currentlyLogging = false;
				}
			}
		}

		// Token: 0x06001214 RID: 4628 RVA: 0x00427158 File Offset: 0x00425358
		private static void LogAdd(string logText, int ticks, bool newMax)
		{
			if (TimeLogger.currentFrame != 0)
			{
				TimeLogger.logBuilder.AppendLine(string.Format("    {0} : {1:F4}ms {2}", logText, Utils.SWTicksToTimeSpan((long)ticks).TotalMilliseconds, newMax ? " - New Maximum" : string.Empty));
			}
		}

		// Token: 0x06001215 RID: 4629 RVA: 0x004271A8 File Offset: 0x004253A8
		public static TimeLogger.StartTimestamp Start()
		{
			return new TimeLogger.StartTimestamp
			{
				ticks = Stopwatch.GetTimestamp()
			};
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06001216 RID: 4630 RVA: 0x004271CA File Offset: 0x004253CA
		// (set) Token: 0x06001217 RID: 4631 RVA: 0x004271D1 File Offset: 0x004253D1
		public static bool ABTestFlag
		{
			get
			{
				return TileDrawingBase.DrawOwnBlacks;
			}
			set
			{
				TileDrawingBase.DrawOwnBlacks = value;
			}
		}

		// Token: 0x06001218 RID: 4632 RVA: 0x004271DC File Offset: 0x004253DC
		public static void ABTest()
		{
			if (Main.renderCount == 0 && TimeLogger.ABTestMode == 2)
			{
				TimeLogger.ABTestFlag = !TimeLogger.ABTestFlag;
			}
			if (TimeLogger.ABTestFlag)
			{
				TimeLogger.DataSeriesHeaders[0] = "Baseline";
				TimeLogger.DataSeriesHeaders[1] = TimeLogger.ABTestName;
			}
			TimeLogger.activeDataSeries = (TimeLogger.ABTestFlag ? 1 : 0);
		}

		// Token: 0x06001219 RID: 4633 RVA: 0x00427234 File Offset: 0x00425434
		public static void DrawException(Exception e)
		{
			if (TimeLogger.currentlyLogging)
			{
				TimeLogger.logBuilder.AppendLine(e.ToString());
			}
		}

		// Token: 0x0600121A RID: 4634 RVA: 0x0042724E File Offset: 0x0042544E
		public static void Draw()
		{
			TimeLogger.DrawTimes();
			TimeLogger.DrawExtras();
		}

		// Token: 0x0600121B RID: 4635 RVA: 0x0042725C File Offset: 0x0042545C
		private static void DrawTimes()
		{
			TimeLogger.DrawnEntryNumber = 0;
			foreach (TimeLogger.TimeLogData timeLogData in TimeLogger.entries)
			{
				timeLogData.pendingDisplay = timeLogData.ShouldDrawByDefault;
			}
			int num = 100;
			TimeLogger.TableWidth = ((TimeLogger.DataSeriesHeaders[1] != null) ? 900 : 440);
			Main.tileBatch.SetLayer(TimeLogger.DrawLayer_Background, 0);
			Main.tileBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(0, num, TimeLogger.TableWidth, 800), new Color(60, 60, 60, 80));
			TimeLogger.DrawString("Render Time (ms) F7 to hide", new Vector2(80f, (float)(num - 16)), Color.White);
			TimeLogger.DrawString("Median", new Vector2(273f, (float)num), Color.White);
			TimeLogger.DrawString("P90", new Vector2(325f, (float)num), Color.White);
			TimeLogger.DrawString("Max", new Vector2(365f, (float)num), Color.White);
			TimeLogger.DrawString("Freq", new Vector2(400f, (float)num), Color.White);
			if (TimeLogger.DataSeriesHeaders[1] != null)
			{
				TimeLogger.DrawString(TimeLogger.DataSeriesHeaders[0], new Vector2(280f, (float)(num - 16)), (TimeLogger.activeDataSeries == 0) ? Color.LightGreen : Color.White);
				TimeLogger.DrawString(TimeLogger.DataSeriesHeaders[1], new Vector2((float)(280 + TimeLogger.ColumnSpacing), (float)(num - 16)), (TimeLogger.activeDataSeries == 1) ? Color.LightGreen : Color.White);
				TimeLogger.DrawString("Delta", new Vector2((float)(320 + 2 * TimeLogger.ColumnSpacing), (float)(num - 16)), Color.White);
				TimeLogger.DrawString("Median", new Vector2((float)(273 + TimeLogger.ColumnSpacing), (float)num), Color.White);
				TimeLogger.DrawString("P90", new Vector2((float)(325 + TimeLogger.ColumnSpacing), (float)num), Color.White);
				TimeLogger.DrawString("Max", new Vector2((float)(365 + TimeLogger.ColumnSpacing), (float)num), Color.White);
				TimeLogger.DrawString("Freq", new Vector2((float)(400 + TimeLogger.ColumnSpacing), (float)num), Color.White);
				TimeLogger.DrawString("Median", new Vector2((float)(250 + 2 * TimeLogger.ColumnSpacing), (float)num), Color.White);
				TimeLogger.DrawString("P90", new Vector2((float)(360 + 2 * TimeLogger.ColumnSpacing), (float)num), Color.White);
			}
			num += 16;
			TimeLogger.DrawEntry(TimeLogger.TotalDrawAndUpdate, ref num, -1);
			TimeLogger.DrawEntry(TimeLogger.TotalDraw, ref num, -1);
			if (!Main.drawToScreen)
			{
				TimeLogger.DrawEntry(TimeLogger.TotalDrawByRenderCount[0], ref num, 0);
				TimeLogger.DrawEntry(TimeLogger.TotalDrawByRenderCount[1], ref num, 0);
				TimeLogger.DrawEntry(TimeLogger.RenderLiquid, ref num, 1);
				TimeLogger.DrawEntry(TimeLogger.LiquidDrawCalls, ref num, 2);
				TimeLogger.DrawEntry(TimeLogger.TotalDrawByRenderCount[2], ref num, 0);
				if (TimeLogger.RenderUndergroundBackground.pendingDisplay)
				{
					TimeLogger.DrawEntry(TimeLogger.RenderUndergroundBackground, ref num, 1);
					TimeLogger.DrawEntry(TimeLogger.DrawUndergroundBackground, ref num, 2);
				}
				TimeLogger.DrawEntry(TimeLogger.RenderBackgroundLiquid, ref num, 1);
				TimeLogger.DrawEntry(TimeLogger.LiquidBackgroundDrawCalls, ref num, 2);
				TimeLogger.DrawEntry(TimeLogger.TotalDrawByRenderCount[3], ref num, 0);
				TimeLogger.DrawEntry(TimeLogger.RenderBlacksAndWalls, ref num, 1);
				TimeLogger.DrawEntry(TimeLogger.DrawBlackTiles, ref num, 2);
				TimeLogger.DrawEntry(TimeLogger.DrawWallTiles, ref num, 2);
				TimeLogger.DrawEntry(TimeLogger.FlushWallTiles, ref num, 3);
				TimeLogger.DrawEntry(TimeLogger.WallDrawCalls, ref num, 4);
				TimeLogger.DrawEntry(TimeLogger.RenderSolidTiles, ref num, 1);
				TimeLogger.DrawEntry(TimeLogger.FlushSolidTiles, ref num, 2);
				TimeLogger.DrawEntry(TimeLogger.SolidDrawCalls, ref num, 3);
				TimeLogger.DrawEntry(TimeLogger.RenderNonSolidTiles, ref num, 1);
				TimeLogger.DrawEntry(TimeLogger.FlushNonSolidTiles, ref num, 2);
				TimeLogger.DrawEntry(TimeLogger.NonSolidDrawCalls, ref num, 3);
				TimeLogger.DrawWaterTiles.pendingDisplay = false;
				TimeLogger.DrawBackgroundWaterTiles.pendingDisplay = false;
				TimeLogger.DrawSolidTiles.pendingDisplay = false;
				TimeLogger.DrawNonSolidTiles.pendingDisplay = false;
			}
			foreach (TimeLogger.TimeLogData timeLogData2 in TimeLogger.TotalDrawByRenderCount)
			{
				if (timeLogData2.pendingDisplay)
				{
					TimeLogger.DrawEntry(timeLogData2, ref num, 0);
				}
			}
			if (TimeLogger.TotalDrawRenderNow.pendingDisplay)
			{
				TimeLogger.DrawEntry(TimeLogger.TotalDrawRenderNow, ref num, 0);
			}
			num += 12;
			TimeLogger.DrawEntry(TimeLogger.Lighting, ref num, 0);
			if (TimeLogger.LightingInit.pendingDisplay)
			{
				TimeLogger.DrawEntry(TimeLogger.LightingInit, ref num, 1);
			}
			foreach (TimeLogger.TimeLogData timeLogData3 in TimeLogger.LightingByPass)
			{
				if (timeLogData3.pendingDisplay)
				{
					TimeLogger.DrawEntry(timeLogData3, ref num, 1);
				}
			}
			num += 12;
			TimeLogger.DrawEntry(TimeLogger.TotalUpdate, ref num, 0);
			TimeLogger.DrawEntry(TimeLogger.UpdatesInWorld, ref num, 1);
			num += 12;
			foreach (TimeLogger.TimeLogData timeLogData4 in TimeLogger.entries)
			{
				if (timeLogData4.pendingDisplay)
				{
					TimeLogger.DrawEntry(timeLogData4, ref num, 0);
				}
			}
		}

		// Token: 0x0600121C RID: 4636 RVA: 0x00427794 File Offset: 0x00425994
		private static void DrawExtras()
		{
			if (Platform.IsWindows)
			{
				WindowsPerformanceDiagnostics.Data data = WindowsPerformanceDiagnostics.GetData();
				int num = Main.screenWidth - 180;
				int num2 = Main.screenHeight - 100;
				TimeLogger.DrawString((data.PinnedToProcessor ? TimeLogger._PinnedCPUFormat : TimeLogger._AssignedCPUFormat).Format((double)data.CurrentProcessor), new Vector2((float)num, (float)(num2 += 12)), Color.White);
				TimeLogger.DrawString(TimeLogger._procThrottleFormat.Format(data.ProcessorThrottlePercent), new Vector2((float)num, (float)(num2 += 12)), Color.White);
				TimeLogger.DrawString(TimeLogger._expectedCPUFormat.Format(data.ExpectedCPUPercent), new Vector2((float)num, (float)(num2 += 12)), Color.White);
				if (data.PinnedToProcessor)
				{
					TimeLogger.DrawString(TimeLogger._terrariaCPUFormat.Format(data.MainThreadCPUPercent), new Vector2((float)num, (float)(num2 += 12)), Color.White);
				}
				TimeLogger.FormatPool pendingCPUFormat = TimeLogger._pendingCPUFormat;
				long? contentionQueueLength = data.ContentionQueueLength;
				TimeLogger.DrawString(pendingCPUFormat.Format((contentionQueueLength != null) ? new double?((double)contentionQueueLength.GetValueOrDefault()) : null), new Vector2((float)num, (float)(num2 += 12)), Color.White);
				num2 += 2;
				if (data.RecommendUnpinning)
				{
					TimeLogger.DrawString("Core pinning may be", new Vector2((float)num, (float)(num2 += 11)), Color.Orange);
					TimeLogger.DrawString("reducing performance", new Vector2((float)num, (float)(num2 + 12)), Color.Orange);
				}
			}
			if (PlayerInput.UsingGamepad)
			{
				for (int i = 0; i < 2; i++)
				{
					string text = "";
					int num3 = Main.screenWidth - 220;
					int num4 = Main.screenHeight - 140 + i * 12;
					if (i == 0)
					{
						text = string.Format("Thumbstick (L): {0,7:P2} ,{1,7:P2}", PlayerInput.GamepadThumbstickLeft.X, PlayerInput.GamepadThumbstickLeft.Y);
					}
					if (i == 1)
					{
						text = string.Format("Thumbstick (R): {0,7:P2} ,{1,7:P2}", PlayerInput.GamepadThumbstickRight.X, PlayerInput.GamepadThumbstickRight.Y);
					}
					TimeLogger.DrawString(text, new Vector2((float)num3, (float)num4), Color.White);
				}
			}
		}

		// Token: 0x0600121D RID: 4637 RVA: 0x004279CC File Offset: 0x00425BCC
		private static void DrawEntry(TimeLogger.TimeLogData e, ref int y, int indent = 0)
		{
			e.pendingDisplay = false;
			if (TimeLogger.DrawnEntryNumber++ % 2 == 1)
			{
				Main.tileBatch.SetLayer(TimeLogger.DrawLayer_Background, 0);
				Main.tileBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(0, y, TimeLogger.TableWidth, 12), new Color(0, 0, 0, 80));
			}
			int num = 0;
			TimeLogger.DrawString(e.name, new Vector2((float)(num + 20 + indent * 12), (float)y), TimeLogger.PerformanceColor((long)e.data[0].median, (long)e.budget));
			TimeLogger.DrawEntryData(num, y, e.data[0], e.format, e.budget);
			num += TimeLogger.ColumnSpacing;
			TimeLogger.DrawEntryData(num, y, e.data[1], e.format, e.budget);
			num += TimeLogger.ColumnSpacing;
			TimeLogger.DrawDelta(num, y, e.data[0], e.data[1], e.format, e.budget);
			y += 12;
		}

		// Token: 0x0600121E RID: 4638 RVA: 0x00427AE0 File Offset: 0x00425CE0
		private static void DrawEntryData(int x, int y, TimeLogger.DataSeries data, Func<int, string> format, int budget)
		{
			if (!data.HasData)
			{
				return;
			}
			TimeLogger.DrawValue(data.previous, new Vector2((float)(x + 240), (float)y), format, budget);
			TimeLogger.DrawValue(data.median, new Vector2((float)(x + 280), (float)y), format, budget);
			TimeLogger.DrawValue(data.p90, new Vector2((float)(x + 320), (float)y), format, budget);
			TimeLogger.DrawValue(data.max, new Vector2((float)(x + 360), (float)y), format, budget);
			if (data.frequency < 1f)
			{
				TimeLogger.DrawString(TimeLogger._percentFormat.Format((double)(data.frequency * 100f)), new Vector2((float)(x + 400), (float)y), Color.White);
			}
		}

		// Token: 0x0600121F RID: 4639 RVA: 0x00427BA8 File Offset: 0x00425DA8
		private static void DrawDelta(int x, int y, TimeLogger.DataSeries data0, TimeLogger.DataSeries data1, Func<int, string> format, int budget)
		{
			if (!data0.HasData || !data1.HasData)
			{
				return;
			}
			TimeLogger.DrawDelta(data0.median, data1.median, new Vector2((float)(x + 240), (float)y), format, budget);
			TimeLogger.DrawDelta(data0.p90, data1.p90, new Vector2((float)(x + 340), (float)y), format, budget);
		}

		// Token: 0x06001220 RID: 4640 RVA: 0x00427C10 File Offset: 0x00425E10
		private static string FormatTicks(int ticks)
		{
			TimeSpan timeSpan = Utils.SWTicksToTimeSpan((long)ticks);
			string text = TimeLogger._msFormat.Format((double)((float)timeSpan.TotalMilliseconds));
			if (text.Length > 5)
			{
				text = text.Substring(0, 5);
			}
			return text;
		}

		// Token: 0x06001221 RID: 4641 RVA: 0x00427C4C File Offset: 0x00425E4C
		private static void DrawValue(int value, Vector2 pos, Func<int, string> format, int budget)
		{
			TimeLogger.DrawString(format(value), pos, TimeLogger.PerformanceColor((long)value, (long)budget));
		}

		// Token: 0x06001222 RID: 4642 RVA: 0x00427C64 File Offset: 0x00425E64
		private static void DrawDelta(int value0, int value1, Vector2 pos, Func<int, string> format, int budget)
		{
			int num = value1 - value0;
			int num2 = (int)Math.Round((double)value1 * 100.0 / (double)value0 - 100.0);
			if (value0 == 0 || Math.Abs(num2) <= 1 || Math.Abs(num * 100) <= budget)
			{
				return;
			}
			Color color = (num2 < 0) ? Color.Lerp(Color.White, new Color(0, 200, 0), (float)(-(float)num2) / 100f) : Color.Lerp(Color.White, new Color(200, 0, 0), (float)num2 / 100f);
			TimeLogger.DrawString(format(num), pos, color);
			pos.X += 40f;
			TimeLogger.DrawString(TimeLogger._percentFormat.Format((double)num2), pos, color);
		}

		// Token: 0x06001223 RID: 4643 RVA: 0x00427D24 File Offset: 0x00425F24
		private static void DrawString(string text, Vector2 pos, Color color)
		{
			ChatManager.DrawStringWithShadowFast(Main.tileBatch, FontAssets.MouseText.Value, text, pos, color, Vector2.Zero, 0.75f, TimeLogger.DrawLayer_Text, 1.5f);
		}

		// Token: 0x06001224 RID: 4644 RVA: 0x00427D5C File Offset: 0x00425F5C
		private static Color PerformanceColor(long value, long budget)
		{
			Color white = Color.White;
			Color color = new Color(255, 255, 170);
			Color color2 = new Color(255, 160, 50);
			Color color3 = new Color(255, 50, 50);
			Color value2 = new Color(200, 0, 0);
			float num = (float)((double)value / (double)budget);
			if ((double)num <= 0.33)
			{
				return Color.Lerp(white, color, num / 0.33f);
			}
			if ((double)num <= 0.67)
			{
				return Color.Lerp(color, color2, (num - 0.33f) / 0.34f);
			}
			if (num <= 1f)
			{
				return Color.Lerp(color2, color3, (num - 0.67f) / 0.32999998f);
			}
			return Color.Lerp(color3, value2, Utils.Clamp<float>(num - 1f, 0f, 1f));
		}

		// Token: 0x040011C1 RID: 4545
		public static readonly int FrameCount = DetailedFPS.FrameCount;

		// Token: 0x040011C2 RID: 4546
		private static StreamWriter logWriter;

		// Token: 0x040011C3 RID: 4547
		private static StringBuilder logBuilder;

		// Token: 0x040011C4 RID: 4548
		private static int framesToLog = -1;

		// Token: 0x040011C5 RID: 4549
		private static int currentFrame;

		// Token: 0x040011C6 RID: 4550
		private static bool startLoggingNextFrame;

		// Token: 0x040011C7 RID: 4551
		private static bool endLoggingThisFrame;

		// Token: 0x040011C8 RID: 4552
		private static bool currentlyLogging;

		// Token: 0x040011C9 RID: 4553
		private static string[] DataSeriesHeaders = new string[2];

		// Token: 0x040011CA RID: 4554
		private static int activeDataSeries = 0;

		// Token: 0x040011CB RID: 4555
		private static List<TimeLogger.TimeLogData> entries = new List<TimeLogger.TimeLogData>();

		// Token: 0x040011CC RID: 4556
		public static TimeLogger.TimeLogData TotalDrawAndUpdate = TimeLogger.NewEntry("Total Draw+Update", new TimeSpan?(TimeSpan.FromSeconds(Main.TARGET_FRAME_TIME)));

		// Token: 0x040011CD RID: 4557
		public static TimeLogger.TimeLogData DrawSolidTiles = TimeLogger.NewEntry("Draw Solid Tiles", null);

		// Token: 0x040011CE RID: 4558
		public static TimeLogger.TimeLogData FlushSolidTiles = TimeLogger.NewEntry("Flush Solid Tiles", null);

		// Token: 0x040011CF RID: 4559
		public static TimeLogger.TimeLogData SolidDrawCalls = TimeLogger.NewCounterEntry("Solid Draw Calls", 200);

		// Token: 0x040011D0 RID: 4560
		public static TimeLogger.TimeLogData DrawNonSolidTiles = TimeLogger.NewEntry("Draw Non-Solid Tiles", null);

		// Token: 0x040011D1 RID: 4561
		public static TimeLogger.TimeLogData FlushNonSolidTiles = TimeLogger.NewEntry("Flush Non-Solid Tiles", null);

		// Token: 0x040011D2 RID: 4562
		public static TimeLogger.TimeLogData NonSolidDrawCalls = TimeLogger.NewCounterEntry("Non-Solid Draw Calls", 200);

		// Token: 0x040011D3 RID: 4563
		public static TimeLogger.TimeLogData DrawBlackTiles = TimeLogger.NewEntry("Draw Black Tiles", null);

		// Token: 0x040011D4 RID: 4564
		public static TimeLogger.TimeLogData DrawWallTiles = TimeLogger.NewEntry("Draw Wall Tiles", null);

		// Token: 0x040011D5 RID: 4565
		public static TimeLogger.TimeLogData FlushWallTiles = TimeLogger.NewEntry("Flush Wall Tiles", null);

		// Token: 0x040011D6 RID: 4566
		public static TimeLogger.TimeLogData WallDrawCalls = TimeLogger.NewCounterEntry("Wall Draw Calls", 200);

		// Token: 0x040011D7 RID: 4567
		public static TimeLogger.TimeLogData DrawWaterTiles = TimeLogger.NewEntry("Draw Liquid Tiles", null);

		// Token: 0x040011D8 RID: 4568
		public static TimeLogger.TimeLogData LiquidDrawCalls = TimeLogger.NewCounterEntry("Liquid Draw Calls", 200);

		// Token: 0x040011D9 RID: 4569
		public static TimeLogger.TimeLogData DrawBackgroundWaterTiles = TimeLogger.NewEntry("Draw Bg Liquid Tiles", null);

		// Token: 0x040011DA RID: 4570
		public static TimeLogger.TimeLogData LiquidBackgroundDrawCalls = TimeLogger.NewCounterEntry("Bg Liquid Draw Calls", 200);

		// Token: 0x040011DB RID: 4571
		public static TimeLogger.TimeLogData DrawUndergroundBackground = TimeLogger.NewEntry("Draw Underground Bg", null);

		// Token: 0x040011DC RID: 4572
		public static TimeLogger.TimeLogData DrawOldUndergroundBackground = TimeLogger.NewEntry("Draw Old Underground Bg", null);

		// Token: 0x040011DD RID: 4573
		public static TimeLogger.TimeLogData DrawWireTiles = TimeLogger.NewEntry("Draw Wire Tiles", null);

		// Token: 0x040011DE RID: 4574
		public static TimeLogger.TimeLogData ClothingRacks = TimeLogger.NewEntry("Hat Racks & Display Dolls", null);

		// Token: 0x040011DF RID: 4575
		public static TimeLogger.TimeLogData TileExtras = TimeLogger.NewEntry("Tile Extras", null);

		// Token: 0x040011E0 RID: 4576
		public static TimeLogger.TimeLogData Nature = TimeLogger.NewEntry("Nature Renderer", null);

		// Token: 0x040011E1 RID: 4577
		public static TimeLogger.TimeLogData RenderSolidTiles = TimeLogger.NewEntry("Render Solid Tiles", new TimeSpan?(TimeSpan.FromMilliseconds(3.0)));

		// Token: 0x040011E2 RID: 4578
		public static TimeLogger.TimeLogData RenderNonSolidTiles = TimeLogger.NewEntry("Render Non-Solid Tiles", new TimeSpan?(TimeSpan.FromMilliseconds(3.0)));

		// Token: 0x040011E3 RID: 4579
		public static TimeLogger.TimeLogData RenderBlacksAndWalls = TimeLogger.NewEntry("Render Black Tiles & Walls", new TimeSpan?(TimeSpan.FromMilliseconds(3.0)));

		// Token: 0x040011E4 RID: 4580
		public static TimeLogger.TimeLogData RenderUndergroundBackground = TimeLogger.NewEntry("Render Underground Bg", new TimeSpan?(TimeSpan.FromMilliseconds(3.0)));

		// Token: 0x040011E5 RID: 4581
		public static TimeLogger.TimeLogData RenderBackgroundLiquid = TimeLogger.NewEntry("Render Bg Water Tiles", new TimeSpan?(TimeSpan.FromMilliseconds(3.0)));

		// Token: 0x040011E6 RID: 4582
		public static TimeLogger.TimeLogData RenderLiquid = TimeLogger.NewEntry("Render Water Tiles", new TimeSpan?(TimeSpan.FromMilliseconds(3.0)));

		// Token: 0x040011E7 RID: 4583
		public static TimeLogger.TimeLogData[] TotalDrawByRenderCount;

		// Token: 0x040011E8 RID: 4584
		public static TimeLogger.TimeLogData TotalDrawRenderNow = TimeLogger.NewEntry("Total Draw, Render Now", new TimeSpan?(TimeSpan.FromMilliseconds(12.0)));

		// Token: 0x040011E9 RID: 4585
		public static TimeLogger.TimeLogData TotalDraw = TimeLogger.NewEntry("Total Draw", new TimeSpan?(TimeSpan.FromMilliseconds(12.0)));

		// Token: 0x040011EA RID: 4586
		public static TimeLogger.TimeLogData Lighting = TimeLogger.NewEntry("Lighting", null);

		// Token: 0x040011EB RID: 4587
		public static TimeLogger.TimeLogData LightingInit = TimeLogger.NewEntry("Lighting Init", null);

		// Token: 0x040011EC RID: 4588
		public static TimeLogger.TimeLogData[] LightingByPass;

		// Token: 0x040011ED RID: 4589
		public static TimeLogger.TimeLogData FindPaintedTiles = TimeLogger.NewEntry("Find Painted Tiles", null);

		// Token: 0x040011EE RID: 4590
		public static TimeLogger.TimeLogData PrepareRequests = TimeLogger.NewEntry("Prep Render Target Content", null);

		// Token: 0x040011EF RID: 4591
		public static TimeLogger.TimeLogData FindingWaterfalls = TimeLogger.NewEntry("Find Waterfalls", null);

		// Token: 0x040011F0 RID: 4592
		public static TimeLogger.TimeLogData MapChanges = TimeLogger.NewEntry("Queued Map Updates", null);

		// Token: 0x040011F1 RID: 4593
		public static TimeLogger.TimeLogData MapSectionUpdate = TimeLogger.NewEntry("Map Section Update", null);

		// Token: 0x040011F2 RID: 4594
		public static TimeLogger.TimeLogData MapUpdate = TimeLogger.NewEntry("Map Update", null);

		// Token: 0x040011F3 RID: 4595
		public static TimeLogger.TimeLogData SectionFraming = TimeLogger.NewEntry("Section Framing", null);

		// Token: 0x040011F4 RID: 4596
		public static TimeLogger.TimeLogData SectionRefresh = TimeLogger.NewEntry("Section Refresh", null);

		// Token: 0x040011F5 RID: 4597
		public static TimeLogger.TimeLogData SkyBackground = TimeLogger.NewEntry("Sky Background", null);

		// Token: 0x040011F6 RID: 4598
		public static TimeLogger.TimeLogData SunMoonStars = TimeLogger.NewEntry("Sun, Moon & Stars", null);

		// Token: 0x040011F7 RID: 4599
		public static TimeLogger.TimeLogData SurfaceBackground = TimeLogger.NewEntry("Surface Background", null);

		// Token: 0x040011F8 RID: 4600
		public static TimeLogger.TimeLogData Map = TimeLogger.NewEntry("Map", null);

		// Token: 0x040011F9 RID: 4601
		public static TimeLogger.TimeLogData PlayerChat = TimeLogger.NewEntry("Player Chat", null);

		// Token: 0x040011FA RID: 4602
		public static TimeLogger.TimeLogData Waterfalls = TimeLogger.NewEntry("Waterfalls", null);

		// Token: 0x040011FB RID: 4603
		public static TimeLogger.TimeLogData NPCs = TimeLogger.NewEntry("NPC", null);

		// Token: 0x040011FC RID: 4604
		public static TimeLogger.TimeLogData Projectiles = TimeLogger.NewEntry("Projectiles", null);

		// Token: 0x040011FD RID: 4605
		public static TimeLogger.TimeLogData Players = TimeLogger.NewEntry("Players", null);

		// Token: 0x040011FE RID: 4606
		public static TimeLogger.TimeLogData Items = TimeLogger.NewEntry("Items", null);

		// Token: 0x040011FF RID: 4607
		public static TimeLogger.TimeLogData Rain = TimeLogger.NewEntry("Rain", null);

		// Token: 0x04001200 RID: 4608
		public static TimeLogger.TimeLogData Gore = TimeLogger.NewEntry("Gore", null);

		// Token: 0x04001201 RID: 4609
		public static TimeLogger.TimeLogData Dust = TimeLogger.NewEntry("Dust", null);

		// Token: 0x04001202 RID: 4610
		public static TimeLogger.TimeLogData Particles = TimeLogger.NewEntry("Particles", null);

		// Token: 0x04001203 RID: 4611
		public static TimeLogger.TimeLogData LeashedEntities = TimeLogger.NewEntry("Leashed Entities", null);

		// Token: 0x04001204 RID: 4612
		public static TimeLogger.TimeLogData Interface = TimeLogger.NewEntry("Interface", null);

		// Token: 0x04001205 RID: 4613
		public static TimeLogger.TimeLogData DrawFPSGraph = TimeLogger.NewEntry("Draw FPS Graph", null);

		// Token: 0x04001206 RID: 4614
		public static TimeLogger.TimeLogData DrawTimeLogger = TimeLogger.NewEntry("Draw Render Timings", null);

		// Token: 0x04001207 RID: 4615
		public static TimeLogger.TimeLogData Overlays = TimeLogger.NewEntry("Overlays", null);

		// Token: 0x04001208 RID: 4616
		public static TimeLogger.TimeLogData Filters = TimeLogger.NewEntry("Screen Filters/Blit", null);

		// Token: 0x04001209 RID: 4617
		public static TimeLogger.TimeLogData SunVisibility = TimeLogger.NewEntry("Sun Visibility", null);

		// Token: 0x0400120A RID: 4618
		public static TimeLogger.TimeLogData MenuDrawTime = TimeLogger.NewEntry("Menu", null);

		// Token: 0x0400120B RID: 4619
		public static TimeLogger.TimeLogData SplashDrawTime = TimeLogger.NewEntry("Splash", null);

		// Token: 0x0400120C RID: 4620
		public static TimeLogger.TimeLogData DrawFullscreenMap = TimeLogger.NewEntry("Full Screen Map", null);

		// Token: 0x0400120D RID: 4621
		public static TimeLogger.TimeLogData GCPause = TimeLogger.NewEntry("GC Pause", new TimeSpan?(TimeSpan.FromMilliseconds(1.0)));

		// Token: 0x0400120E RID: 4622
		public static TimeLogger.TimeLogData TotalUpdate = TimeLogger.NewEntry("Total Update", new TimeSpan?(TimeSpan.FromMilliseconds(4.0)));

		// Token: 0x0400120F RID: 4623
		public static TimeLogger.TimeLogData UpdatesInWorld = TimeLogger.NewEntry("Updates in World", new TimeSpan?(TimeSpan.FromMilliseconds(4.0)));

		// Token: 0x04001210 RID: 4624
		public static TimeLogger.TimeLogData UpdatePlayers = TimeLogger.NewEntry("Update Players", null);

		// Token: 0x04001211 RID: 4625
		public static TimeLogger.TimeLogData SpawnNPCs = TimeLogger.NewEntry("Spawn NPCs", null);

		// Token: 0x04001212 RID: 4626
		public static TimeLogger.TimeLogData UpdateNPCs = TimeLogger.NewEntry("Update NPCs", null);

		// Token: 0x04001213 RID: 4627
		public static TimeLogger.TimeLogData UpdateProjectiles = TimeLogger.NewEntry("Update Projectiles", null);

		// Token: 0x04001214 RID: 4628
		public static TimeLogger.TimeLogData UpdateItems = TimeLogger.NewEntry("Update Items", null);

		// Token: 0x04001215 RID: 4629
		public static TimeLogger.TimeLogData UpdateDust = TimeLogger.NewEntry("Update Dust", null);

		// Token: 0x04001216 RID: 4630
		public static TimeLogger.TimeLogData UpdateGore = TimeLogger.NewEntry("Update Gore", null);

		// Token: 0x04001217 RID: 4631
		public static TimeLogger.TimeLogData UpdateWorld = TimeLogger.NewEntry("Update World (tiles)", null);

		// Token: 0x04001218 RID: 4632
		public static TimeLogger.TimeLogData UpdateTime = TimeLogger.NewEntry("Update Time", null);

		// Token: 0x04001219 RID: 4633
		public static TimeLogger.TimeLogData UpdateLeashedEntities = TimeLogger.NewEntry("Update Leashed Entities", null);

		// Token: 0x0400121A RID: 4634
		public static TimeLogger.TimeLogData UpdateFloatingText = TimeLogger.NewEntry("Update Floating Text", null);

		// Token: 0x0400121B RID: 4635
		private static Queue<Action> _onNextFrame = new Queue<Action>();

		// Token: 0x0400121C RID: 4636
		public static int ABTestMode = TimeLogger.ABTestFlag ? 1 : 0;

		// Token: 0x0400121D RID: 4637
		public static readonly string ABTestName = "New Draw Blacks";

		// Token: 0x0400121E RID: 4638
		private static int TableWidth;

		// Token: 0x0400121F RID: 4639
		private static int ColumnSpacing = 220;

		// Token: 0x04001220 RID: 4640
		private static int DrawnEntryNumber = 0;

		// Token: 0x04001221 RID: 4641
		private static readonly uint DrawLayer_Background = 0U;

		// Token: 0x04001222 RID: 4642
		private static readonly uint DrawLayer_Text = 1U;

		// Token: 0x04001223 RID: 4643
		private static Queue<TimeLogger.TimeLogData> _entriesToDraw = new Queue<TimeLogger.TimeLogData>();

		// Token: 0x04001224 RID: 4644
		private static TimeLogger.FormatPool _PinnedCPUFormat = new TimeLogger.FormatPool("Pinned to CPU #{0}", 64.0, 0.0, 1.0);

		// Token: 0x04001225 RID: 4645
		private static TimeLogger.FormatPool _AssignedCPUFormat = new TimeLogger.FormatPool("Assigned CPU #{0}", 64.0, 0.0, 1.0);

		// Token: 0x04001226 RID: 4646
		private static TimeLogger.FormatPool _procThrottleFormat = new TimeLogger.FormatPool("CPU Throttle/Boost {0:0}%", 200.0, 0.0, 1.0);

		// Token: 0x04001227 RID: 4647
		private static TimeLogger.FormatPool _expectedCPUFormat = new TimeLogger.FormatPool("Expected CPU Usage {0:0}%", 200.0, 0.0, 1.0);

		// Token: 0x04001228 RID: 4648
		private static TimeLogger.FormatPool _terrariaCPUFormat = new TimeLogger.FormatPool("Terraria CPU Usage {0:0}%", 200.0, 0.0, 1.0);

		// Token: 0x04001229 RID: 4649
		private static TimeLogger.FormatPool _pendingCPUFormat = new TimeLogger.FormatPool("#Threads pending CPU {0}", 100.0, 0.0, 1.0);

		// Token: 0x0400122A RID: 4650
		private static TimeLogger.FormatPool _percentFormat = new TimeLogger.FormatPool("{0,3:00}%", 100.0, 0.0, 1.0);

		// Token: 0x0400122B RID: 4651
		private static TimeLogger.FormatPool _msFormat = new TimeLogger.FormatPool("{0,5:F2}", 20.0, -10.0, 0.009999999776482582);

		// Token: 0x0400122C RID: 4652
		private static TimeLogger.FormatPool _intFormat = new TimeLogger.FormatPool("{0,5}", 5000.0, 0.0, 1.0);

		// Token: 0x020000C6 RID: 198
		public class DataSeries
		{
			// Token: 0x1700019D RID: 413
			// (get) Token: 0x06001225 RID: 4645 RVA: 0x00427E3E File Offset: 0x0042603E
			public bool HasData
			{
				get
				{
					return this.usedCount > 0;
				}
			}

			// Token: 0x1700019E RID: 414
			// (get) Token: 0x06001226 RID: 4646 RVA: 0x00427E49 File Offset: 0x00426049
			public float frequency
			{
				get
				{
					if (this.count <= 0)
					{
						return 0f;
					}
					return (float)this.usedCount / (float)this.count;
				}
			}

			// Token: 0x06001227 RID: 4647 RVA: 0x00427E69 File Offset: 0x00426069
			public void Add(int value, out bool newMax)
			{
				this.values[this.next] += value;
				this.used[this.next] = true;
				newMax = (this.values[this.next] > this.max);
			}

			// Token: 0x06001228 RID: 4648 RVA: 0x00427EA8 File Offset: 0x004260A8
			public void StartNextFrame()
			{
				if (this.used[this.next])
				{
					this.previous = this.values[this.next];
				}
				if (this.count < this.values.Length)
				{
					this.count++;
				}
				this.next = (this.next + 1) % this.values.Length;
				this.usedCount = 0;
				for (int i = 0; i < this.count; i++)
				{
					if (this.used[i])
					{
						int[] sort = TimeLogger.DataSeries._sort;
						int num = this.usedCount;
						this.usedCount = num + 1;
						sort[num] = this.values[i];
					}
				}
				if (this.usedCount > 0)
				{
					Array.Sort<int>(TimeLogger.DataSeries._sort, 0, this.usedCount);
					this.median = TimeLogger.DataSeries.Quantile(TimeLogger.DataSeries._sort, this.usedCount, 0.5f);
					this.p90 = TimeLogger.DataSeries.Quantile(TimeLogger.DataSeries._sort, this.usedCount, 0.9f);
					this.max = TimeLogger.DataSeries.Quantile(TimeLogger.DataSeries._sort, this.usedCount, 1f);
				}
				else
				{
					this.previous = (this.median = (this.p90 = (this.max = 0)));
				}
				this.values[this.next] = 0;
				this.used[this.next] = false;
			}

			// Token: 0x06001229 RID: 4649 RVA: 0x00427FF8 File Offset: 0x004261F8
			public void Reset()
			{
				this.next = (this.count = (this.usedCount = 0));
				this.previous = (this.median = (this.p90 = (this.max = 0)));
			}

			// Token: 0x0600122A RID: 4650 RVA: 0x00428040 File Offset: 0x00426240
			private static int Quantile(int[] sorted, int len, float quantile)
			{
				quantile *= (float)(len - 1);
				return (int)MathHelper.Lerp((float)sorted[(int)Math.Floor((double)quantile)], (float)sorted[(int)Math.Ceiling((double)quantile)], quantile % 1f);
			}

			// Token: 0x0400122D RID: 4653
			private int[] values = new int[TimeLogger.FrameCount];

			// Token: 0x0400122E RID: 4654
			private bool[] used = new bool[TimeLogger.FrameCount];

			// Token: 0x0400122F RID: 4655
			private int next;

			// Token: 0x04001230 RID: 4656
			private int count;

			// Token: 0x04001231 RID: 4657
			private int usedCount;

			// Token: 0x04001232 RID: 4658
			public int previous;

			// Token: 0x04001233 RID: 4659
			public int median;

			// Token: 0x04001234 RID: 4660
			public int p90;

			// Token: 0x04001235 RID: 4661
			public int max;

			// Token: 0x04001236 RID: 4662
			private static int[] _sort = new int[TimeLogger.FrameCount];
		}

		// Token: 0x020000C7 RID: 199
		public class TimeLogData
		{
			// Token: 0x1700019F RID: 415
			// (get) Token: 0x0600122D RID: 4653 RVA: 0x004280A8 File Offset: 0x004262A8
			public bool ShouldDrawByDefault
			{
				get
				{
					foreach (TimeLogger.DataSeries dataSeries in this.data)
					{
						if (dataSeries.HasData && (float)dataSeries.p90 >= (float)this.budget * 0.05f)
						{
							return true;
						}
					}
					return false;
				}
			}

			// Token: 0x0600122E RID: 4654 RVA: 0x004280EF File Offset: 0x004262EF
			public void AddTime(TimeLogger.StartTimestamp fromTimestamp)
			{
				this.Add(fromTimestamp.ElapsedTicks);
			}

			// Token: 0x0600122F RID: 4655 RVA: 0x00428100 File Offset: 0x00426300
			public void Add(int value)
			{
				bool newMax;
				this.data[TimeLogger.activeDataSeries].Add(value, out newMax);
				TimeLogger.LogAdd(this.name, value, newMax);
			}

			// Token: 0x06001230 RID: 4656 RVA: 0x00428130 File Offset: 0x00426330
			public void Reset()
			{
				TimeLogger.DataSeries[] array = this.data;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].Reset();
				}
			}

			// Token: 0x06001231 RID: 4657 RVA: 0x0042815A File Offset: 0x0042635A
			public void StartNextFrame()
			{
				this.data[TimeLogger.activeDataSeries].StartNextFrame();
			}

			// Token: 0x04001237 RID: 4663
			public string name;

			// Token: 0x04001238 RID: 4664
			public Func<int, string> format;

			// Token: 0x04001239 RID: 4665
			public int budget;

			// Token: 0x0400123A RID: 4666
			public bool pendingDisplay;

			// Token: 0x0400123B RID: 4667
			public TimeLogger.DataSeries[] data = new TimeLogger.DataSeries[]
			{
				new TimeLogger.DataSeries(),
				new TimeLogger.DataSeries()
			};
		}

		// Token: 0x020000C8 RID: 200
		public struct StartTimestamp
		{
			// Token: 0x170001A0 RID: 416
			// (get) Token: 0x06001233 RID: 4659 RVA: 0x00428191 File Offset: 0x00426391
			public int ElapsedTicks
			{
				get
				{
					return (int)(Stopwatch.GetTimestamp() - this.ticks);
				}
			}

			// Token: 0x170001A1 RID: 417
			// (get) Token: 0x06001234 RID: 4660 RVA: 0x004281A0 File Offset: 0x004263A0
			public TimeSpan Elapsed
			{
				get
				{
					return Utils.SWTicksToTimeSpan((long)this.ElapsedTicks);
				}
			}

			// Token: 0x0400123C RID: 4668
			public long ticks;
		}

		// Token: 0x020000C9 RID: 201
		private class FormatPool
		{
			// Token: 0x06001235 RID: 4661 RVA: 0x004281B0 File Offset: 0x004263B0
			public FormatPool(string format, double maxValue, double minValue = 0.0, double rounding = 1.0)
			{
				this._format = format;
				this._minValue = minValue;
				this._rounding = rounding;
				this._strings = new string[(int)((maxValue - minValue) / rounding) + 1];
				this._nullString = string.Format(this._format, null);
			}

			// Token: 0x06001236 RID: 4662 RVA: 0x00428200 File Offset: 0x00426400
			public string Format(double value)
			{
				int num = (int)Math.Round((value - this._minValue) / this._rounding);
				if (num < 0 || num >= this._strings.Length)
				{
					return string.Format(this._format, value);
				}
				string text = this._strings[num];
				if (text == null)
				{
					text = (this._strings[num] = string.Format(this._format, value));
				}
				return text;
			}

			// Token: 0x06001237 RID: 4663 RVA: 0x0042826C File Offset: 0x0042646C
			public string Format(double? value)
			{
				if (value != null)
				{
					return this.Format(value.Value);
				}
				return this._nullString;
			}

			// Token: 0x0400123D RID: 4669
			private readonly string _format;

			// Token: 0x0400123E RID: 4670
			private readonly double _minValue;

			// Token: 0x0400123F RID: 4671
			private readonly double _rounding;

			// Token: 0x04001240 RID: 4672
			private readonly string[] _strings;

			// Token: 0x04001241 RID: 4673
			private string _nullString;
		}
	}
}

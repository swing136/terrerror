using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace ReLogic.Utilities
{
	// Token: 0x02000030 RID: 48
	public class MultiTimer
	{
		// Token: 0x060000F8 RID: 248 RVA: 0x00004C5F File Offset: 0x00002E5F
		public MultiTimer(int ticksBetweenPrint = 100)
		{
			this._ticksBetweenPrint = ticksBetweenPrint;
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00004C84 File Offset: 0x00002E84
		public void Start()
		{
			this._timer.Reset();
			this._timer.Start();
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00004C9C File Offset: 0x00002E9C
		public void Record(string key)
		{
			double totalMilliseconds = this._timer.Elapsed.TotalMilliseconds;
			MultiTimer.TimerData timerData;
			if (!this._timerDataMap.TryGetValue(key, out timerData))
			{
				this._timerDataMap.Add(key, new MultiTimer.TimerData(totalMilliseconds));
			}
			else
			{
				this._timerDataMap[key] = timerData.AddTick(totalMilliseconds);
			}
			this._timer.Restart();
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00004D00 File Offset: 0x00002F00
		public bool StopAndPrint()
		{
			this._ticksElapsedForPrint++;
			if (this._ticksElapsedForPrint == this._ticksBetweenPrint)
			{
				this._ticksElapsedForPrint = 0;
				Console.WriteLine("Average elapsed time: ");
				double num = 0.0;
				int num2 = 0;
				foreach (KeyValuePair<string, MultiTimer.TimerData> keyValuePair in this._timerDataMap)
				{
					num2 = Math.Max(keyValuePair.Key.Length, num2);
				}
				foreach (KeyValuePair<string, MultiTimer.TimerData> keyValuePair2 in this._timerDataMap)
				{
					MultiTimer.TimerData value = keyValuePair2.Value;
					string text = new string(' ', num2 - keyValuePair2.Key.Length);
					Console.WriteLine(string.Concat(new object[]
					{
						keyValuePair2.Key,
						text,
						" : (Average: ",
						value.Average.ToString("F4"),
						" Min: ",
						value.Min.ToString("F4"),
						" Max: ",
						value.Max.ToString("F4"),
						" from ",
						(int)value.Ticks,
						" records)"
					}));
					num += value.Total;
				}
				this._timerDataMap.Clear();
				Console.WriteLine("Total : " + (float)num / (float)this._ticksBetweenPrint + "ms");
				return true;
			}
			return false;
		}

		// Token: 0x04000225 RID: 549
		private int _ticksBetweenPrint;

		// Token: 0x04000226 RID: 550
		private int _ticksElapsedForPrint;

		// Token: 0x04000227 RID: 551
		private Stopwatch _timer = new Stopwatch();

		// Token: 0x04000228 RID: 552
		private Dictionary<string, MultiTimer.TimerData> _timerDataMap = new Dictionary<string, MultiTimer.TimerData>();

		// Token: 0x02000031 RID: 49
		private struct TimerData
		{
			// Token: 0x1700002B RID: 43
			// (get) Token: 0x060000FC RID: 252 RVA: 0x00004EEC File Offset: 0x000030EC
			public double Average
			{
				get
				{
					return this.Total / this.Ticks;
				}
			}

			// Token: 0x060000FD RID: 253 RVA: 0x00004EFB File Offset: 0x000030FB
			private TimerData(double min, double max, double ticks, double total)
			{
				this.Min = min;
				this.Max = max;
				this.Ticks = ticks;
				this.Total = total;
			}

			// Token: 0x060000FE RID: 254 RVA: 0x00004F1A File Offset: 0x0000311A
			public TimerData(double startTime)
			{
				this.Min = startTime;
				this.Max = startTime;
				this.Ticks = 1.0;
				this.Total = startTime;
			}

			// Token: 0x060000FF RID: 255 RVA: 0x00004F40 File Offset: 0x00003140
			public MultiTimer.TimerData AddTick(double time)
			{
				return new MultiTimer.TimerData(Math.Min(this.Min, time), Math.Max(this.Max, time), this.Ticks + 1.0, this.Total + time);
			}

			// Token: 0x04000229 RID: 553
			public readonly double Min;

			// Token: 0x0400022A RID: 554
			public readonly double Max;

			// Token: 0x0400022B RID: 555
			public readonly double Ticks;

			// Token: 0x0400022C RID: 556
			public readonly double Total;
		}
	}
}

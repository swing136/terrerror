using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.Xna.Framework;
using ReLogic.Utilities;

namespace Terraria
{
	// Token: 0x0200002A RID: 42
	public class FrameSkipTest
	{
		// Token: 0x06000113 RID: 275 RVA: 0x0000DDC0 File Offset: 0x0000BFC0
		public static void Update(GameTime gameTime)
		{
			float num = 60f;
			float num2 = 1f / num;
			float num3 = (float)gameTime.ElapsedGameTime.TotalSeconds;
			Thread.Sleep((int)MathHelper.Clamp((num2 - num3) * 1000f + 1f, 0f, 1000f));
		}

		// Token: 0x06000114 RID: 276 RVA: 0x0000DE10 File Offset: 0x0000C010
		public static void CheckReset(GameTime gameTime)
		{
			if (FrameSkipTest.LastRecordedSecondNumber != gameTime.TotalGameTime.Seconds)
			{
				FrameSkipTest.DeltaSamples.Add(FrameSkipTest.DeltasThisSecond / FrameSkipTest.CallsThisSecond);
				if (FrameSkipTest.DeltaSamples.Count > 5)
				{
					FrameSkipTest.DeltaSamples.RemoveAt(0);
				}
				FrameSkipTest.CallsThisSecond = 0f;
				FrameSkipTest.DeltasThisSecond = 0f;
				FrameSkipTest.LastRecordedSecondNumber = gameTime.TotalGameTime.Seconds;
			}
		}

		// Token: 0x06000115 RID: 277 RVA: 0x0000DE86 File Offset: 0x0000C086
		public static void UpdateServerTest()
		{
			FrameSkipTest.serverFramerateTest.Record("frame time");
			FrameSkipTest.serverFramerateTest.StopAndPrint();
			FrameSkipTest.serverFramerateTest.Start();
		}

		// Token: 0x040000CA RID: 202
		private static int LastRecordedSecondNumber;

		// Token: 0x040000CB RID: 203
		private static float CallsThisSecond;

		// Token: 0x040000CC RID: 204
		private static float DeltasThisSecond;

		// Token: 0x040000CD RID: 205
		private static List<float> DeltaSamples = new List<float>();

		// Token: 0x040000CE RID: 206
		private const int SamplesCount = 5;

		// Token: 0x040000CF RID: 207
		private static MultiTimer serverFramerateTest = new MultiTimer(60);
	}
}

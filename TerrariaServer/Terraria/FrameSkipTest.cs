using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.Xna.Framework;
using ReLogic.Utilities;

namespace Terraria
{
	// Token: 0x02000035 RID: 53
	public class FrameSkipTest
	{
		// Token: 0x060001D5 RID: 469 RVA: 0x0002230C File Offset: 0x0002050C
		public static void Update(GameTime gameTime)
		{
			float num = 60f;
			float num2 = 1f / num;
			float num3 = (float)gameTime.ElapsedGameTime.TotalSeconds;
			Thread.Sleep((int)MathHelper.Clamp((num2 - num3) * 1000f + 1f, 0f, 1000f));
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x0002235C File Offset: 0x0002055C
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

		// Token: 0x060001D7 RID: 471 RVA: 0x000223D2 File Offset: 0x000205D2
		public static void UpdateServerTest()
		{
			FrameSkipTest.serverFramerateTest.Record("frame time");
			FrameSkipTest.serverFramerateTest.StopAndPrint();
			FrameSkipTest.serverFramerateTest.Start();
		}

		// Token: 0x0400013A RID: 314
		private static int LastRecordedSecondNumber;

		// Token: 0x0400013B RID: 315
		private static float CallsThisSecond;

		// Token: 0x0400013C RID: 316
		private static float DeltasThisSecond;

		// Token: 0x0400013D RID: 317
		private static List<float> DeltaSamples = new List<float>();

		// Token: 0x0400013E RID: 318
		private const int SamplesCount = 5;

		// Token: 0x0400013F RID: 319
		private static MultiTimer serverFramerateTest = new MultiTimer(60);
	}
}

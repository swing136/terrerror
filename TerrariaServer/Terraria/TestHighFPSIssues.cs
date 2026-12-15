using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria.GameInput;

namespace Terraria
{
	// Token: 0x02000036 RID: 54
	public class TestHighFPSIssues
	{
		// Token: 0x060001DA RID: 474 RVA: 0x00022410 File Offset: 0x00020610
		public static void TapUpdate(GameTime gt)
		{
			TestHighFPSIssues._tapUpdates.Add(gt.TotalGameTime.TotalMilliseconds);
			TestHighFPSIssues.conD = 0;
			TestHighFPSIssues.race--;
			if (++TestHighFPSIssues.conU > TestHighFPSIssues.conUH)
			{
				TestHighFPSIssues.conUH = TestHighFPSIssues.conU;
			}
		}

		// Token: 0x060001DB RID: 475 RVA: 0x00022468 File Offset: 0x00020668
		public static void TapUpdateEnd(GameTime gt)
		{
			TestHighFPSIssues._tapUpdateEnds.Add(gt.TotalGameTime.TotalMilliseconds);
		}

		// Token: 0x060001DC RID: 476 RVA: 0x00022490 File Offset: 0x00020690
		public static void TapDraw(GameTime gt)
		{
			TestHighFPSIssues._tapDraws.Add(gt.TotalGameTime.TotalMilliseconds);
			TestHighFPSIssues.conU = 0;
			TestHighFPSIssues.race++;
			if (++TestHighFPSIssues.conD > TestHighFPSIssues.conDH)
			{
				TestHighFPSIssues.conDH = TestHighFPSIssues.conD;
			}
		}

		// Token: 0x060001DD RID: 477 RVA: 0x000224E8 File Offset: 0x000206E8
		public static void Update(GameTime gt)
		{
			if (PlayerInput.Triggers.Current.Down)
			{
				TestHighFPSIssues.race = (TestHighFPSIssues.conUH = (TestHighFPSIssues.conDH = 0));
			}
			double num = gt.TotalGameTime.TotalMilliseconds - 5000.0;
			while (TestHighFPSIssues._tapUpdates.Count > 0)
			{
				if (TestHighFPSIssues._tapUpdates[0] >= num)
				{
					IL_7F:
					while (TestHighFPSIssues._tapDraws.Count > 0)
					{
						if (TestHighFPSIssues._tapDraws[0] >= num)
						{
							IL_A7:
							while (TestHighFPSIssues._tapUpdateEnds.Count > 0 && TestHighFPSIssues._tapUpdateEnds[0] < num)
							{
								TestHighFPSIssues._tapUpdateEnds.RemoveAt(0);
							}
							Main.versionNumber = string.Concat(new object[]
							{
								"total (u/d)   ",
								TestHighFPSIssues._tapUpdates.Count,
								" ",
								TestHighFPSIssues._tapUpdateEnds.Count,
								"  ",
								TestHighFPSIssues.race,
								" ",
								TestHighFPSIssues.conUH,
								" ",
								TestHighFPSIssues.conDH
							});
							Main.NewText(Main.versionNumber, byte.MaxValue, byte.MaxValue, byte.MaxValue);
							return;
						}
						TestHighFPSIssues._tapDraws.RemoveAt(0);
					}
					goto IL_A7;
				}
				TestHighFPSIssues._tapUpdates.RemoveAt(0);
			}
			goto IL_7F;
		}

		// Token: 0x04000140 RID: 320
		private static List<double> _tapUpdates = new List<double>();

		// Token: 0x04000141 RID: 321
		private static List<double> _tapUpdateEnds = new List<double>();

		// Token: 0x04000142 RID: 322
		private static List<double> _tapDraws = new List<double>();

		// Token: 0x04000143 RID: 323
		private static int conU;

		// Token: 0x04000144 RID: 324
		private static int conUH;

		// Token: 0x04000145 RID: 325
		private static int conD;

		// Token: 0x04000146 RID: 326
		private static int conDH;

		// Token: 0x04000147 RID: 327
		private static int race;
	}
}

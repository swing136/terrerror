using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria.GameInput;

namespace Terraria
{
	// Token: 0x0200002B RID: 43
	public class TestHighFPSIssues
	{
		// Token: 0x06000118 RID: 280 RVA: 0x0000DEC4 File Offset: 0x0000C0C4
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

		// Token: 0x06000119 RID: 281 RVA: 0x0000DF1C File Offset: 0x0000C11C
		public static void TapUpdateEnd(GameTime gt)
		{
			TestHighFPSIssues._tapUpdateEnds.Add(gt.TotalGameTime.TotalMilliseconds);
		}

		// Token: 0x0600011A RID: 282 RVA: 0x0000DF44 File Offset: 0x0000C144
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

		// Token: 0x0600011B RID: 283 RVA: 0x0000DF9C File Offset: 0x0000C19C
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

		// Token: 0x040000D0 RID: 208
		private static List<double> _tapUpdates = new List<double>();

		// Token: 0x040000D1 RID: 209
		private static List<double> _tapUpdateEnds = new List<double>();

		// Token: 0x040000D2 RID: 210
		private static List<double> _tapDraws = new List<double>();

		// Token: 0x040000D3 RID: 211
		private static int conU;

		// Token: 0x040000D4 RID: 212
		private static int conUH;

		// Token: 0x040000D5 RID: 213
		private static int conD;

		// Token: 0x040000D6 RID: 214
		private static int conDH;

		// Token: 0x040000D7 RID: 215
		private static int race;
	}
}

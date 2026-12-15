using System;

namespace Terraria
{
	// Token: 0x02000047 RID: 71
	public struct LiquidBuffer
	{
		// Token: 0x060002D6 RID: 726 RVA: 0x000247AC File Offset: 0x000229AC
		public static void AddBuffer(int x, int y)
		{
			if (LiquidBuffer.numLiquidBuffer >= Liquid.maxLiquidBuffer - 2)
			{
				return;
			}
			if (Main.tile[x, y].checkingLiquid())
			{
				return;
			}
			Main.tile[x, y].checkingLiquid(true);
			Main.liquidBuffer[LiquidBuffer.numLiquidBuffer].x = x;
			Main.liquidBuffer[LiquidBuffer.numLiquidBuffer].y = y;
			LiquidBuffer.numLiquidBuffer++;
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x00024824 File Offset: 0x00022A24
		public static void DelBuffer(int l)
		{
			LiquidBuffer.numLiquidBuffer--;
			Main.liquidBuffer[l].x = Main.liquidBuffer[LiquidBuffer.numLiquidBuffer].x;
			Main.liquidBuffer[l].y = Main.liquidBuffer[LiquidBuffer.numLiquidBuffer].y;
		}

		// Token: 0x0400026B RID: 619
		public static int numLiquidBuffer;

		// Token: 0x0400026C RID: 620
		public int x;

		// Token: 0x0400026D RID: 621
		public int y;
	}
}

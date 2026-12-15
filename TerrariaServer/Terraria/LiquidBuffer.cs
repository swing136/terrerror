using System;

namespace Terraria
{
	// Token: 0x02000057 RID: 87
	public struct LiquidBuffer
	{
		// Token: 0x06000444 RID: 1092 RVA: 0x0008717C File Offset: 0x0008537C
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

		// Token: 0x06000445 RID: 1093 RVA: 0x000871F4 File Offset: 0x000853F4
		public static void DelBuffer(int l)
		{
			LiquidBuffer.numLiquidBuffer--;
			Main.liquidBuffer[l].x = Main.liquidBuffer[LiquidBuffer.numLiquidBuffer].x;
			Main.liquidBuffer[l].y = Main.liquidBuffer[LiquidBuffer.numLiquidBuffer].y;
		}

		// Token: 0x04000387 RID: 903
		public static int numLiquidBuffer;

		// Token: 0x04000388 RID: 904
		public int x;

		// Token: 0x04000389 RID: 905
		public int y;
	}
}

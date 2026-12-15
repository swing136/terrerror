using System;

namespace Terraria
{
	// Token: 0x020000C1 RID: 193
	public class Sign
	{
		// Token: 0x060011AB RID: 4523 RVA: 0x00423300 File Offset: 0x00421500
		public static void KillSign(int x, int y)
		{
			for (int i = 0; i < 32000; i++)
			{
				if (Main.sign[i] != null && Main.sign[i].x == x && Main.sign[i].y == y)
				{
					Main.sign[i] = null;
				}
			}
		}

		// Token: 0x060011AC RID: 4524 RVA: 0x0042334C File Offset: 0x0042154C
		public static int ReadSign(int i, int j, bool CreateIfMissing = true)
		{
			int num = (int)(Main.tile[i, j].frameX / 18);
			int num2 = (int)(Main.tile[i, j].frameY / 18);
			num %= 2;
			int num3 = i - num;
			int num4 = j - num2;
			if (!Main.tileSign[(int)Main.tile[num3, num4].type])
			{
				Sign.KillSign(num3, num4);
				return -1;
			}
			int num5 = -1;
			for (int k = 0; k < 32000; k++)
			{
				if (Main.sign[k] != null && Main.sign[k].x == num3 && Main.sign[k].y == num4)
				{
					num5 = k;
					break;
				}
			}
			if (num5 < 0 && CreateIfMissing)
			{
				for (int l = 0; l < 32000; l++)
				{
					if (Main.sign[l] == null)
					{
						num5 = l;
						Main.sign[l] = new Sign();
						Main.sign[l].x = num3;
						Main.sign[l].y = num4;
						Main.sign[l].text = "";
						break;
					}
				}
			}
			return num5;
		}

		// Token: 0x060011AD RID: 4525 RVA: 0x00423464 File Offset: 0x00421664
		public static void TextSign(int i, string text)
		{
			if (Main.tile[Main.sign[i].x, Main.sign[i].y] == null || !Main.tile[Main.sign[i].x, Main.sign[i].y].active() || !Main.tileSign[(int)Main.tile[Main.sign[i].x, Main.sign[i].y].type])
			{
				Main.sign[i] = null;
				return;
			}
			Main.sign[i].text = text;
		}

		// Token: 0x060011AE RID: 4526 RVA: 0x00423504 File Offset: 0x00421704
		public override string ToString()
		{
			return string.Concat(new object[]
			{
				"x",
				this.x,
				"\ty",
				this.y,
				"\t",
				this.text
			});
		}

		// Token: 0x04001194 RID: 4500
		public const int maxSigns = 32000;

		// Token: 0x04001195 RID: 4501
		public int x;

		// Token: 0x04001196 RID: 4502
		public int y;

		// Token: 0x04001197 RID: 4503
		public string text;
	}
}

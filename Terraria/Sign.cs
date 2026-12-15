using System;

namespace Terraria
{
	// Token: 0x020000AC RID: 172
	public class Sign
	{
		// Token: 0x06000DAF RID: 3503 RVA: 0x00369690 File Offset: 0x00367890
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

		// Token: 0x06000DB0 RID: 3504 RVA: 0x003696DC File Offset: 0x003678DC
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

		// Token: 0x06000DB1 RID: 3505 RVA: 0x003697F4 File Offset: 0x003679F4
		public static void TextSign(int i, string text)
		{
			if (Main.tile[Main.sign[i].x, Main.sign[i].y] == null || !Main.tile[Main.sign[i].x, Main.sign[i].y].active() || !Main.tileSign[(int)Main.tile[Main.sign[i].x, Main.sign[i].y].type])
			{
				Main.sign[i] = null;
				return;
			}
			Main.sign[i].text = text;
		}

		// Token: 0x06000DB2 RID: 3506 RVA: 0x00369894 File Offset: 0x00367A94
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

		// Token: 0x04000C3D RID: 3133
		public const int maxSigns = 32000;

		// Token: 0x04000C3E RID: 3134
		public int x;

		// Token: 0x04000C3F RID: 3135
		public int y;

		// Token: 0x04000C40 RID: 3136
		public string text;
	}
}

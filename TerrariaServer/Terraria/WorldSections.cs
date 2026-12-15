using System;
using Microsoft.Xna.Framework;

namespace Terraria
{
	// Token: 0x020000FE RID: 254
	public class WorldSections
	{
		// Token: 0x060017F6 RID: 6134 RVA: 0x004F1024 File Offset: 0x004EF224
		public WorldSections(int numSectionsX, int numSectionsY)
		{
			this.width = numSectionsX;
			this.height = numSectionsY;
			this.data = new BitsByte[this.width * this.height];
			this.mapSectionsLeft = this.width * this.height;
			this.prevFrame.Reset();
			this.prevMap.Reset();
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x060017F7 RID: 6135 RVA: 0x004F1086 File Offset: 0x004EF286
		public bool AnyUnfinishedSections
		{
			get
			{
				return this.frameSectionsLeft > 0;
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x060017F8 RID: 6136 RVA: 0x004F1091 File Offset: 0x004EF291
		public bool AnyNeedRefresh
		{
			get
			{
				return this._sectionsNeedingRefresh > 0;
			}
		}

		// Token: 0x060017F9 RID: 6137 RVA: 0x004F109C File Offset: 0x004EF29C
		public void SetSectionAsRefreshed(int x, int y)
		{
			if (x < 0 || x >= this.width)
			{
				return;
			}
			if (y < 0 || y >= this.height)
			{
				return;
			}
			if (!this.data[y * this.width + x][3])
			{
				return;
			}
			this.data[y * this.width + x][3] = false;
			this._sectionsNeedingRefresh--;
		}

		// Token: 0x060017FA RID: 6138 RVA: 0x004F110D File Offset: 0x004EF30D
		public bool SectionNeedsRefresh(int x, int y)
		{
			return x >= 0 && x < this.width && y >= 0 && y < this.height && this.data[y * this.width + x][3];
		}

		// Token: 0x060017FB RID: 6139 RVA: 0x004F1148 File Offset: 0x004EF348
		public void SetAllFramedSectionsAsNeedingRefresh()
		{
			for (int i = 0; i < this.data.Length; i++)
			{
				if (this.data[i][1])
				{
					this.data[i][3] = true;
					this._sectionsNeedingRefresh++;
				}
			}
		}

		// Token: 0x060017FC RID: 6140 RVA: 0x004F119D File Offset: 0x004EF39D
		public bool TileLoaded(int tileX, int tileY)
		{
			return this.SectionLoaded(Netplay.GetSectionX(tileX), Netplay.GetSectionY(tileY));
		}

		// Token: 0x060017FD RID: 6141 RVA: 0x004F11B1 File Offset: 0x004EF3B1
		public bool SectionLoaded(int x, int y)
		{
			return x >= 0 && x < this.width && y >= 0 && y < this.height && this.data[y * this.width + x][0];
		}

		// Token: 0x060017FE RID: 6142 RVA: 0x004F11EC File Offset: 0x004EF3EC
		public bool SectionFramed(int x, int y)
		{
			return x >= 0 && x < this.width && y >= 0 && y < this.height && this.data[y * this.width + x][1];
		}

		// Token: 0x060017FF RID: 6143 RVA: 0x004F1227 File Offset: 0x004EF427
		public bool MapSectionDrawn(int x, int y)
		{
			return x >= 0 && x < this.width && y >= 0 && y < this.height && this.data[y * this.width + x][2];
		}

		// Token: 0x06001800 RID: 6144 RVA: 0x004F1264 File Offset: 0x004EF464
		public void ClearMapDraw()
		{
			for (int i = 0; i < this.data.Length; i++)
			{
				this.data[i][2] = false;
			}
			this.prevMap.Reset();
			this.mapSectionsLeft = this.data.Length;
		}

		// Token: 0x06001801 RID: 6145 RVA: 0x004F12B0 File Offset: 0x004EF4B0
		public void SetSectionFramed(int x, int y)
		{
			if (x < 0 || x >= this.width)
			{
				return;
			}
			if (y < 0 || y >= this.height)
			{
				return;
			}
			BitsByte bitsByte = this.data[y * this.width + x];
			if (bitsByte[0] && !bitsByte[1])
			{
				bitsByte[1] = true;
				this.data[y * this.width + x] = bitsByte;
				this.frameSectionsLeft--;
			}
		}

		// Token: 0x06001802 RID: 6146 RVA: 0x004F1330 File Offset: 0x004EF530
		public void SetSectionLoaded(int x, int y)
		{
			if (x < 0 || x >= this.width)
			{
				return;
			}
			if (y < 0 || y >= this.height)
			{
				return;
			}
			this.SetSectionLoaded(ref this.data[y * this.width + x]);
		}

		// Token: 0x06001803 RID: 6147 RVA: 0x004F136C File Offset: 0x004EF56C
		private void SetSectionLoaded(ref BitsByte section)
		{
			if (!section[0])
			{
				section[0] = true;
				this.frameSectionsLeft++;
				return;
			}
			if (section[1])
			{
				section[1] = false;
				this.frameSectionsLeft++;
			}
		}

		// Token: 0x06001804 RID: 6148 RVA: 0x004F13B8 File Offset: 0x004EF5B8
		public void SetAllSectionsLoaded()
		{
			for (int i = 0; i < this.data.Length; i++)
			{
				this.SetSectionLoaded(ref this.data[i]);
			}
		}

		// Token: 0x06001805 RID: 6149 RVA: 0x004F13EC File Offset: 0x004EF5EC
		public void SetTilesLoaded(int startX, int startY, int endXInclusive, int endYInclusive)
		{
			int sectionX = Netplay.GetSectionX(startX);
			int sectionY = Netplay.GetSectionY(startY);
			int sectionX2 = Netplay.GetSectionX(endXInclusive);
			int sectionY2 = Netplay.GetSectionY(endYInclusive);
			for (int i = sectionX; i <= sectionX2; i++)
			{
				for (int j = sectionY; j <= sectionY2; j++)
				{
					this.SetSectionLoaded(i, j);
				}
			}
		}

		// Token: 0x06001806 RID: 6150 RVA: 0x004F143C File Offset: 0x004EF63C
		public bool GetNextMapDraw(Vector2 playerPos, out int x, out int y)
		{
			if (this.mapSectionsLeft <= 0)
			{
				x = -1;
				y = -1;
				return false;
			}
			int num = 0;
			int num2 = 0;
			Vector2 vector = this.prevMap.centerPos;
			playerPos *= 0.0625f;
			int sectionX = Netplay.GetSectionX((int)playerPos.X);
			int sectionY = Netplay.GetSectionY((int)playerPos.Y);
			int num3 = Netplay.GetSectionX((int)vector.X);
			int num4 = Netplay.GetSectionY((int)vector.Y);
			int num5;
			if (num3 != sectionX || num4 != sectionY)
			{
				vector = playerPos;
				num3 = sectionX;
				num4 = sectionY;
				num5 = 4;
				x = sectionX;
				y = sectionY;
			}
			else
			{
				num5 = this.prevMap.leg;
				x = this.prevMap.X;
				y = this.prevMap.Y;
				num = this.prevMap.xDir;
				num2 = this.prevMap.yDir;
			}
			int num6 = (int)(playerPos.X - ((float)num3 + 0.5f) * 200f);
			int num7 = (int)(playerPos.Y - ((float)num4 + 0.5f) * 150f);
			if (num == 0)
			{
				if (num6 > 0)
				{
					num = -1;
				}
				else
				{
					num = 1;
				}
				if (num7 > 0)
				{
					num2 = -1;
				}
				else
				{
					num2 = 1;
				}
			}
			int num8 = 0;
			bool flag = false;
			bool flag2 = false;
			for (;;)
			{
				if (num8 == 4)
				{
					if (flag2)
					{
						break;
					}
					flag2 = true;
					x = num3;
					y = num4;
					num6 = (int)(vector.X - ((float)num3 + 0.5f) * 200f);
					num7 = (int)(vector.Y - ((float)num4 + 0.5f) * 150f);
					if (num6 > 0)
					{
						num = -1;
					}
					else
					{
						num = 1;
					}
					if (num7 > 0)
					{
						num2 = -1;
					}
					else
					{
						num2 = 1;
					}
					num5 = 4;
					num8 = 0;
				}
				if (y >= 0 && y < this.height && x >= 0 && x < this.width)
				{
					flag = false;
					if (!this.data[y * this.width + x][2])
					{
						goto Block_14;
					}
				}
				int num9 = x - num3;
				int num10 = y - num4;
				if (num9 == 0 || num10 == 0)
				{
					if (num5 == 4)
					{
						if (num9 == 0 && num10 == 0)
						{
							if (Math.Abs(num6) > Math.Abs(num7))
							{
								y -= num2;
							}
							else
							{
								x -= num;
							}
						}
						else
						{
							if (num9 != 0)
							{
								x += num9 / Math.Abs(num9);
							}
							if (num10 != 0)
							{
								y += num10 / Math.Abs(num10);
							}
						}
						num5 = 0;
						num8 = -2;
						flag = true;
					}
					else
					{
						if (num9 == 0)
						{
							if (num10 > 0)
							{
								num2 = -1;
							}
							else
							{
								num2 = 1;
							}
						}
						else if (num9 > 0)
						{
							num = -1;
						}
						else
						{
							num = 1;
						}
						x += num;
						y += num2;
						num5++;
					}
					if (flag)
					{
						num8++;
					}
					else
					{
						flag = true;
					}
				}
				else
				{
					x += num;
					y += num2;
				}
			}
			throw new Exception("Infinite loop in WorldSections.GetNextMapDraw");
			Block_14:
			this.data[y * this.width + x][2] = true;
			this.mapSectionsLeft--;
			this.prevMap.centerPos = playerPos;
			this.prevMap.X = x;
			this.prevMap.Y = y;
			this.prevMap.leg = num5;
			this.prevMap.xDir = num;
			this.prevMap.yDir = num2;
			return true;
		}

		// Token: 0x04001478 RID: 5240
		public const int BitIndex_SectionLoaded = 0;

		// Token: 0x04001479 RID: 5241
		public const int BitIndex_SectionFramed = 1;

		// Token: 0x0400147A RID: 5242
		public const int BitIndex_SectionMapDrawn = 2;

		// Token: 0x0400147B RID: 5243
		public const int BitIndex_SectionNeedsRefresh = 3;

		// Token: 0x0400147C RID: 5244
		private int width;

		// Token: 0x0400147D RID: 5245
		private int height;

		// Token: 0x0400147E RID: 5246
		private BitsByte[] data;

		// Token: 0x0400147F RID: 5247
		private int mapSectionsLeft;

		// Token: 0x04001480 RID: 5248
		private int frameSectionsLeft;

		// Token: 0x04001481 RID: 5249
		private int _sectionsNeedingRefresh;

		// Token: 0x04001482 RID: 5250
		private WorldSections.IterationState prevFrame;

		// Token: 0x04001483 RID: 5251
		private WorldSections.IterationState prevMap;

		// Token: 0x020000FF RID: 255
		private struct IterationState
		{
			// Token: 0x06001807 RID: 6151 RVA: 0x004F175C File Offset: 0x004EF95C
			public void Reset()
			{
				this.centerPos = new Vector2(-3200f, -2400f);
				this.X = 0;
				this.Y = 0;
				this.leg = 0;
				this.xDir = 0;
				this.yDir = 0;
			}

			// Token: 0x04001484 RID: 5252
			public Vector2 centerPos;

			// Token: 0x04001485 RID: 5253
			public int X;

			// Token: 0x04001486 RID: 5254
			public int Y;

			// Token: 0x04001487 RID: 5255
			public int leg;

			// Token: 0x04001488 RID: 5256
			public int xDir;

			// Token: 0x04001489 RID: 5257
			public int yDir;
		}
	}
}

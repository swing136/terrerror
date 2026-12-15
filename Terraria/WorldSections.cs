using System;
using Microsoft.Xna.Framework;

namespace Terraria
{
	// Token: 0x020000FB RID: 251
	public class WorldSections
	{
		// Token: 0x060017DF RID: 6111 RVA: 0x004EFE1C File Offset: 0x004EE01C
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
		// (get) Token: 0x060017E0 RID: 6112 RVA: 0x004EFE7E File Offset: 0x004EE07E
		public bool AnyUnfinishedSections
		{
			get
			{
				return this.frameSectionsLeft > 0;
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x060017E1 RID: 6113 RVA: 0x004EFE89 File Offset: 0x004EE089
		public bool AnyNeedRefresh
		{
			get
			{
				return this._sectionsNeedingRefresh > 0;
			}
		}

		// Token: 0x060017E2 RID: 6114 RVA: 0x004EFE94 File Offset: 0x004EE094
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

		// Token: 0x060017E3 RID: 6115 RVA: 0x004EFF05 File Offset: 0x004EE105
		public bool SectionNeedsRefresh(int x, int y)
		{
			return x >= 0 && x < this.width && y >= 0 && y < this.height && this.data[y * this.width + x][3];
		}

		// Token: 0x060017E4 RID: 6116 RVA: 0x004EFF40 File Offset: 0x004EE140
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

		// Token: 0x060017E5 RID: 6117 RVA: 0x004EFF95 File Offset: 0x004EE195
		public bool TileLoaded(int tileX, int tileY)
		{
			return this.SectionLoaded(Netplay.GetSectionX(tileX), Netplay.GetSectionY(tileY));
		}

		// Token: 0x060017E6 RID: 6118 RVA: 0x004EFFA9 File Offset: 0x004EE1A9
		public bool SectionLoaded(int x, int y)
		{
			return x >= 0 && x < this.width && y >= 0 && y < this.height && this.data[y * this.width + x][0];
		}

		// Token: 0x060017E7 RID: 6119 RVA: 0x004EFFE4 File Offset: 0x004EE1E4
		public bool SectionFramed(int x, int y)
		{
			return x >= 0 && x < this.width && y >= 0 && y < this.height && this.data[y * this.width + x][1];
		}

		// Token: 0x060017E8 RID: 6120 RVA: 0x004F001F File Offset: 0x004EE21F
		public bool MapSectionDrawn(int x, int y)
		{
			return x >= 0 && x < this.width && y >= 0 && y < this.height && this.data[y * this.width + x][2];
		}

		// Token: 0x060017E9 RID: 6121 RVA: 0x004F005C File Offset: 0x004EE25C
		public void ClearMapDraw()
		{
			for (int i = 0; i < this.data.Length; i++)
			{
				this.data[i][2] = false;
			}
			this.prevMap.Reset();
			this.mapSectionsLeft = this.data.Length;
		}

		// Token: 0x060017EA RID: 6122 RVA: 0x004F00A8 File Offset: 0x004EE2A8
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

		// Token: 0x060017EB RID: 6123 RVA: 0x004F0128 File Offset: 0x004EE328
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

		// Token: 0x060017EC RID: 6124 RVA: 0x004F0164 File Offset: 0x004EE364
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

		// Token: 0x060017ED RID: 6125 RVA: 0x004F01B0 File Offset: 0x004EE3B0
		public void SetAllSectionsLoaded()
		{
			for (int i = 0; i < this.data.Length; i++)
			{
				this.SetSectionLoaded(ref this.data[i]);
			}
		}

		// Token: 0x060017EE RID: 6126 RVA: 0x004F01E4 File Offset: 0x004EE3E4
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

		// Token: 0x060017EF RID: 6127 RVA: 0x004F0234 File Offset: 0x004EE434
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

		// Token: 0x04001460 RID: 5216
		public const int BitIndex_SectionLoaded = 0;

		// Token: 0x04001461 RID: 5217
		public const int BitIndex_SectionFramed = 1;

		// Token: 0x04001462 RID: 5218
		public const int BitIndex_SectionMapDrawn = 2;

		// Token: 0x04001463 RID: 5219
		public const int BitIndex_SectionNeedsRefresh = 3;

		// Token: 0x04001464 RID: 5220
		private int width;

		// Token: 0x04001465 RID: 5221
		private int height;

		// Token: 0x04001466 RID: 5222
		private BitsByte[] data;

		// Token: 0x04001467 RID: 5223
		private int mapSectionsLeft;

		// Token: 0x04001468 RID: 5224
		private int frameSectionsLeft;

		// Token: 0x04001469 RID: 5225
		private int _sectionsNeedingRefresh;

		// Token: 0x0400146A RID: 5226
		private WorldSections.IterationState prevFrame;

		// Token: 0x0400146B RID: 5227
		private WorldSections.IterationState prevMap;

		// Token: 0x020000FC RID: 252
		private struct IterationState
		{
			// Token: 0x060017F0 RID: 6128 RVA: 0x004F0554 File Offset: 0x004EE754
			public void Reset()
			{
				this.centerPos = new Vector2(-3200f, -2400f);
				this.X = 0;
				this.Y = 0;
				this.leg = 0;
				this.xDir = 0;
				this.yDir = 0;
			}

			// Token: 0x0400146C RID: 5228
			public Vector2 centerPos;

			// Token: 0x0400146D RID: 5229
			public int X;

			// Token: 0x0400146E RID: 5230
			public int Y;

			// Token: 0x0400146F RID: 5231
			public int leg;

			// Token: 0x04001470 RID: 5232
			public int xDir;

			// Token: 0x04001471 RID: 5233
			public int yDir;
		}
	}
}

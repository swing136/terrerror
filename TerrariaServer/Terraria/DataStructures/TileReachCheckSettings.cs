using System;
using Microsoft.Xna.Framework;

namespace Terraria.DataStructures
{
	// Token: 0x02000AD4 RID: 2772
	public struct TileReachCheckSettings
	{
		// Token: 0x06004FF4 RID: 20468 RVA: 0x006D55E4 File Offset: 0x006D37E4
		public void GetRanges(out int x, out int y)
		{
			x = Player.tileRangeX * this.TileRangeMultiplier;
			y = Player.tileRangeY * this.TileRangeMultiplier;
			if (this.TileReachLimit != null)
			{
				if (x > this.TileReachLimit.Value)
				{
					x = this.TileReachLimit.Value;
				}
				if (y > this.TileReachLimit.Value)
				{
					y = this.TileReachLimit.Value;
				}
			}
			if (this.OverrideXReach != null)
			{
				x = this.OverrideXReach.Value;
			}
			if (this.OverrideYReach != null)
			{
				y = this.OverrideYReach.Value;
			}
		}

		// Token: 0x06004FF5 RID: 20469 RVA: 0x006D5688 File Offset: 0x006D3888
		public void GetTileRegion(Player player, out int LX, out int LY, out int HX, out int HY, int TB = 0)
		{
			int num;
			int num2;
			this.GetRanges(out num, out num2);
			num += TB;
			num2 += TB;
			LX = (int)(player.position.X / 16f) - num;
			HX = (int)Math.Ceiling((double)((player.position.X + (float)player.width) / 16f)) - 1 + num;
			LY = (int)(player.position.Y / 16f) - num2;
			HY = (int)Math.Ceiling((double)((player.position.Y + (float)player.height) / 16f)) - 1 + num2;
		}

		// Token: 0x06004FF6 RID: 20470 RVA: 0x006D5724 File Offset: 0x006D3924
		public Rectangle GetTileRegion(Player player, int TB = 0)
		{
			int num;
			int num2;
			int num3;
			int num4;
			this.GetTileRegion(player, out num, out num2, out num3, out num4, TB);
			return new Rectangle(num, num2, num3 - num, num4 - num2);
		}

		// Token: 0x06004FF7 RID: 20471 RVA: 0x006D5750 File Offset: 0x006D3950
		public void GetWorldRegion(Player player, out int LX, out int LY, out int HX, out int HY, int TB = 0)
		{
			this.GetTileRegion(player, out LX, out LY, out HX, out HY, TB);
			LX *= 16;
			LY *= 16;
			HX *= 16;
			HY *= 16;
			HX += 15;
			HY += 15;
		}

		// Token: 0x06004FF8 RID: 20472 RVA: 0x006D57A0 File Offset: 0x006D39A0
		public Rectangle GetWorldRegion(Player player, int TB = 0)
		{
			int num;
			int num2;
			int num3;
			int num4;
			this.GetWorldRegion(player, out num, out num2, out num3, out num4, TB);
			return new Rectangle(num, num2, num3 - num, num4 - num2);
		}

		// Token: 0x0400774B RID: 30539
		public int TileRangeMultiplier;

		// Token: 0x0400774C RID: 30540
		public int? TileReachLimit;

		// Token: 0x0400774D RID: 30541
		public int? OverrideXReach;

		// Token: 0x0400774E RID: 30542
		public int? OverrideYReach;

		// Token: 0x0400774F RID: 30543
		public static readonly TileReachCheckSettings Simple = new TileReachCheckSettings
		{
			TileRangeMultiplier = 1,
			TileReachLimit = new int?(20)
		};

		// Token: 0x04007750 RID: 30544
		public static readonly TileReachCheckSettings Pylons = new TileReachCheckSettings
		{
			OverrideXReach = new int?(60),
			OverrideYReach = new int?(60)
		};
	}
}

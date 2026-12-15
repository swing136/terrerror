using System;
using Microsoft.Xna.Framework;

namespace Terraria.DataStructures
{
	// Token: 0x02000AA6 RID: 2726
	public struct TileReachCheckSettings
	{
		// Token: 0x06004FC0 RID: 20416 RVA: 0x006D6D40 File Offset: 0x006D4F40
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

		// Token: 0x06004FC1 RID: 20417 RVA: 0x006D6DE4 File Offset: 0x006D4FE4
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

		// Token: 0x06004FC2 RID: 20418 RVA: 0x006D6E80 File Offset: 0x006D5080
		public Rectangle GetTileRegion(Player player, int TB = 0)
		{
			int num;
			int num2;
			int num3;
			int num4;
			this.GetTileRegion(player, out num, out num2, out num3, out num4, TB);
			return new Rectangle(num, num2, num3 - num, num4 - num2);
		}

		// Token: 0x06004FC3 RID: 20419 RVA: 0x006D6EAC File Offset: 0x006D50AC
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

		// Token: 0x06004FC4 RID: 20420 RVA: 0x006D6EFC File Offset: 0x006D50FC
		public Rectangle GetWorldRegion(Player player, int TB = 0)
		{
			int num;
			int num2;
			int num3;
			int num4;
			this.GetWorldRegion(player, out num, out num2, out num3, out num4, TB);
			return new Rectangle(num, num2, num3 - num, num4 - num2);
		}

		// Token: 0x040076EE RID: 30446
		public int TileRangeMultiplier;

		// Token: 0x040076EF RID: 30447
		public int? TileReachLimit;

		// Token: 0x040076F0 RID: 30448
		public int? OverrideXReach;

		// Token: 0x040076F1 RID: 30449
		public int? OverrideYReach;

		// Token: 0x040076F2 RID: 30450
		public static readonly TileReachCheckSettings Simple = new TileReachCheckSettings
		{
			TileRangeMultiplier = 1,
			TileReachLimit = new int?(20)
		};

		// Token: 0x040076F3 RID: 30451
		public static readonly TileReachCheckSettings Pylons = new TileReachCheckSettings
		{
			OverrideXReach = new int?(60),
			OverrideYReach = new int?(60)
		};
	}
}

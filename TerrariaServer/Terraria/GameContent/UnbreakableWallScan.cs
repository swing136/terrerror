using System;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria.Net;

namespace Terraria.GameContent
{
	// Token: 0x0200056A RID: 1386
	public static class UnbreakableWallScan
	{
		// Token: 0x06003196 RID: 12694 RVA: 0x005C6A8F File Offset: 0x005C4C8F
		public static void Update(Player player)
		{
			int netMode = Main.netMode;
		}

		// Token: 0x06003197 RID: 12695 RVA: 0x005C6A9C File Offset: 0x005C4C9C
		public static bool InsideUnbreakableWalls(Point pt)
		{
			int num = 0;
			for (int i = 0; i < UnbreakableWallScan.Directions.Length; i++)
			{
				if (UnbreakableWallScan.LineScan(pt, UnbreakableWallScan.Directions[i]))
				{
					num |= 1 << i;
				}
			}
			for (int j = 0; j < UnbreakableWallScan.Directions.Length; j++)
			{
				if ((num & 31) == 0)
				{
					return false;
				}
				num = ((num << 1 & 255) | num >> 7);
			}
			return true;
		}

		// Token: 0x06003198 RID: 12696 RVA: 0x005C6B04 File Offset: 0x005C4D04
		public static bool LineScan(Point pt, Point dir)
		{
			int i = 0;
			while (i < UnbreakableWallScan.ScanDistance)
			{
				if (!WorldGen.InWorld(pt, 0))
				{
					return false;
				}
				Tile tile = Main.tile[pt.X, pt.Y];
				if (tile == null)
				{
					return false;
				}
				if (tile.wall == 350)
				{
					return tile.wallColor() >= 16;
				}
				i++;
				pt.X += dir.X;
				pt.Y += dir.Y;
			}
			return false;
		}

		// Token: 0x040060F7 RID: 24823
		public static readonly int ScanDistance = 250;

		// Token: 0x040060F8 RID: 24824
		public static readonly Point[] Directions = new Point[]
		{
			new Point(1, 0),
			new Point(1, 1),
			new Point(0, 1),
			new Point(-1, 1),
			new Point(-1, 0),
			new Point(-1, -1),
			new Point(0, -1),
			new Point(1, -1)
		};

		// Token: 0x0200056B RID: 1387
		public class NetModule : Terraria.Net.NetModule
		{
			// Token: 0x0600319A RID: 12698 RVA: 0x005C6C1A File Offset: 0x005C4E1A
			public override bool Deserialize(BinaryReader reader, int userId)
			{
				if (Main.netMode != 1)
				{
					return false;
				}
				Main.player[(int)reader.ReadByte()].insideUnbreakableWalls = reader.ReadBoolean();
				return true;
			}

			// Token: 0x0600319B RID: 12699 RVA: 0x005C6C40 File Offset: 0x005C4E40
			internal static void BroadcastChange(Player player)
			{
				NetPacket packet = Terraria.Net.NetModule.CreatePacket<UnbreakableWallScan.NetModule>(65530);
				packet.Writer.Write((byte)player.whoAmI);
				packet.Writer.Write(player.insideUnbreakableWalls);
				NetManager.Instance.Broadcast(packet, -1);
			}
		}
	}
}

using System;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria.Net;

namespace Terraria.GameContent
{
	// Token: 0x0200053E RID: 1342
	public static class UnbreakableWallScan
	{
		// Token: 0x0600307A RID: 12410 RVA: 0x005BBA74 File Offset: 0x005B9C74
		public static void Update(Player player)
		{
			int netMode = Main.netMode;
		}

		// Token: 0x0600307B RID: 12411 RVA: 0x005BBA80 File Offset: 0x005B9C80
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

		// Token: 0x0600307C RID: 12412 RVA: 0x005BBAE8 File Offset: 0x005B9CE8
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

		// Token: 0x04006080 RID: 24704
		public static readonly int ScanDistance = 250;

		// Token: 0x04006081 RID: 24705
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

		// Token: 0x0200053F RID: 1343
		public class NetModule : Terraria.Net.NetModule
		{
			// Token: 0x0600307E RID: 12414 RVA: 0x005BBBFE File Offset: 0x005B9DFE
			public override bool Deserialize(BinaryReader reader, int userId)
			{
				if (Main.netMode != 1)
				{
					return false;
				}
				Main.player[(int)reader.ReadByte()].insideUnbreakableWalls = reader.ReadBoolean();
				return true;
			}

			// Token: 0x0600307F RID: 12415 RVA: 0x005BBC24 File Offset: 0x005B9E24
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

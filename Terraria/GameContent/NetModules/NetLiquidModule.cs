using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria.Net;

namespace Terraria.GameContent.NetModules
{
	// Token: 0x0200063F RID: 1599
	public class NetLiquidModule : NetModule
	{
		// Token: 0x06003505 RID: 13573 RVA: 0x005E0C5C File Offset: 0x005DEE5C
		public static NetPacket Serialize(HashSet<int> changes)
		{
			NetPacket result = NetModule.CreatePacket<NetLiquidModule>(65530);
			result.Writer.Write((ushort)changes.Count);
			foreach (int num in changes)
			{
				int num2 = num >> 16 & 65535;
				int num3 = num & 65535;
				result.Writer.Write(num);
				result.Writer.Write(Main.tile[num2, num3].liquid);
				result.Writer.Write(Main.tile[num2, num3].liquidType());
			}
			return result;
		}

		// Token: 0x06003506 RID: 13574 RVA: 0x005E0D20 File Offset: 0x005DEF20
		public static NetPacket SerializeForPlayer(int playerIndex)
		{
			NetLiquidModule._changesForPlayerCache.Clear();
			foreach (KeyValuePair<Point, NetLiquidModule.ChunkChanges> keyValuePair in NetLiquidModule._changesByChunkCoords)
			{
				if (keyValuePair.Value.BroadcastingCondition(playerIndex))
				{
					NetLiquidModule._changesForPlayerCache.AddRange(keyValuePair.Value.DirtiedPackedTileCoords);
				}
			}
			NetPacket result = NetModule.CreatePacket<NetLiquidModule>(65530);
			result.Writer.Write((ushort)NetLiquidModule._changesForPlayerCache.Count);
			foreach (int num in NetLiquidModule._changesForPlayerCache)
			{
				int num2 = num >> 16 & 65535;
				int num3 = num & 65535;
				result.Writer.Write(num);
				result.Writer.Write(Main.tile[num2, num3].liquid);
				result.Writer.Write(Main.tile[num2, num3].liquidType());
			}
			return result;
		}

		// Token: 0x06003507 RID: 13575 RVA: 0x005E0E5C File Offset: 0x005DF05C
		public override bool Deserialize(BinaryReader reader, int userId)
		{
			int num = (int)reader.ReadUInt16();
			for (int i = 0; i < num; i++)
			{
				int num2 = reader.ReadInt32();
				byte liquid = reader.ReadByte();
				byte liquidType = reader.ReadByte();
				int num3 = num2 >> 16 & 65535;
				int num4 = num2 & 65535;
				Tile tile = Main.tile[num3, num4];
				if (tile != null)
				{
					tile.liquid = liquid;
					tile.liquidType((int)liquidType);
				}
			}
			return true;
		}

		// Token: 0x06003508 RID: 13576 RVA: 0x005E0EC9 File Offset: 0x005DF0C9
		public static void CreateAndBroadcastByChunk(HashSet<int> dirtiedPackedTileCoords)
		{
			NetLiquidModule.PrepareChunks(dirtiedPackedTileCoords);
			NetLiquidModule.PrepareAndSendToEachPlayerSeparately();
		}

		// Token: 0x06003509 RID: 13577 RVA: 0x005E0ED8 File Offset: 0x005DF0D8
		private static void PrepareAndSendToEachPlayerSeparately()
		{
			for (int i = 0; i < 256; i++)
			{
				if (Netplay.Clients[i].IsConnected())
				{
					NetManager.Instance.SendToClient(NetLiquidModule.SerializeForPlayer(i), i);
				}
			}
		}

		// Token: 0x0600350A RID: 13578 RVA: 0x005E0F14 File Offset: 0x005DF114
		private static void BroadcastEachChunkSeparately()
		{
			foreach (KeyValuePair<Point, NetLiquidModule.ChunkChanges> keyValuePair in NetLiquidModule._changesByChunkCoords)
			{
				NetManager.Instance.Broadcast(NetLiquidModule.Serialize(keyValuePair.Value.DirtiedPackedTileCoords), new NetManager.BroadcastCondition(keyValuePair.Value.BroadcastingCondition), -1);
			}
		}

		// Token: 0x0600350B RID: 13579 RVA: 0x005E0F90 File Offset: 0x005DF190
		private static void PrepareChunks(HashSet<int> dirtiedPackedTileCoords)
		{
			foreach (KeyValuePair<Point, NetLiquidModule.ChunkChanges> keyValuePair in NetLiquidModule._changesByChunkCoords)
			{
				keyValuePair.Value.DirtiedPackedTileCoords.Clear();
			}
			NetLiquidModule.DistributeChangesIntoChunks(dirtiedPackedTileCoords);
		}

		// Token: 0x0600350C RID: 13580 RVA: 0x005E0FF4 File Offset: 0x005DF1F4
		private static void BroadcastAllChanges(HashSet<int> dirtiedPackedTileCoords)
		{
			NetManager.Instance.Broadcast(NetLiquidModule.Serialize(dirtiedPackedTileCoords), -1);
		}

		// Token: 0x0600350D RID: 13581 RVA: 0x005E1008 File Offset: 0x005DF208
		private static void DistributeChangesIntoChunks(HashSet<int> dirtiedPackedTileCoords)
		{
			foreach (int num in dirtiedPackedTileCoords)
			{
				int x = num >> 16 & 65535;
				int y = num & 65535;
				Point point;
				point.X = Netplay.GetSectionX(x);
				point.Y = Netplay.GetSectionY(y);
				NetLiquidModule.ChunkChanges chunkChanges;
				if (!NetLiquidModule._changesByChunkCoords.TryGetValue(point, out chunkChanges))
				{
					chunkChanges = new NetLiquidModule.ChunkChanges(point.X, point.Y);
					NetLiquidModule._changesByChunkCoords[point] = chunkChanges;
				}
				chunkChanges.DirtiedPackedTileCoords.Add(num);
			}
		}

		// Token: 0x04006506 RID: 25862
		private static List<int> _changesForPlayerCache = new List<int>();

		// Token: 0x04006507 RID: 25863
		private static Dictionary<Point, NetLiquidModule.ChunkChanges> _changesByChunkCoords = new Dictionary<Point, NetLiquidModule.ChunkChanges>();

		// Token: 0x02000640 RID: 1600
		private class ChunkChanges
		{
			// Token: 0x06003510 RID: 13584 RVA: 0x005E10D2 File Offset: 0x005DF2D2
			public ChunkChanges(int x, int y)
			{
				this.ChunkX = x;
				this.ChunkY = y;
				this.DirtiedPackedTileCoords = new HashSet<int>();
			}

			// Token: 0x06003511 RID: 13585 RVA: 0x005E10F3 File Offset: 0x005DF2F3
			public bool BroadcastingCondition(int clientIndex)
			{
				return Netplay.Clients[clientIndex].TileSections[this.ChunkX, this.ChunkY];
			}

			// Token: 0x04006508 RID: 25864
			public HashSet<int> DirtiedPackedTileCoords;

			// Token: 0x04006509 RID: 25865
			public int ChunkX;

			// Token: 0x0400650A RID: 25866
			public int ChunkY;
		}
	}
}

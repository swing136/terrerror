using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria.Net;

namespace Terraria.GameContent.NetModules
{
	// Token: 0x02000789 RID: 1929
	public class NetLiquidModule : NetModule
	{
		// Token: 0x06003F7B RID: 16251 RVA: 0x006350E4 File Offset: 0x006332E4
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

		// Token: 0x06003F7C RID: 16252 RVA: 0x006351A8 File Offset: 0x006333A8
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

		// Token: 0x06003F7D RID: 16253 RVA: 0x006352E4 File Offset: 0x006334E4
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

		// Token: 0x06003F7E RID: 16254 RVA: 0x00635351 File Offset: 0x00633551
		public static void CreateAndBroadcastByChunk(HashSet<int> dirtiedPackedTileCoords)
		{
			NetLiquidModule.PrepareChunks(dirtiedPackedTileCoords);
			NetLiquidModule.PrepareAndSendToEachPlayerSeparately();
		}

		// Token: 0x06003F7F RID: 16255 RVA: 0x00635360 File Offset: 0x00633560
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

		// Token: 0x06003F80 RID: 16256 RVA: 0x0063539C File Offset: 0x0063359C
		private static void BroadcastEachChunkSeparately()
		{
			foreach (KeyValuePair<Point, NetLiquidModule.ChunkChanges> keyValuePair in NetLiquidModule._changesByChunkCoords)
			{
				NetManager.Instance.Broadcast(NetLiquidModule.Serialize(keyValuePair.Value.DirtiedPackedTileCoords), new NetManager.BroadcastCondition(keyValuePair.Value.BroadcastingCondition), -1);
			}
		}

		// Token: 0x06003F81 RID: 16257 RVA: 0x00635418 File Offset: 0x00633618
		private static void PrepareChunks(HashSet<int> dirtiedPackedTileCoords)
		{
			foreach (KeyValuePair<Point, NetLiquidModule.ChunkChanges> keyValuePair in NetLiquidModule._changesByChunkCoords)
			{
				keyValuePair.Value.DirtiedPackedTileCoords.Clear();
			}
			NetLiquidModule.DistributeChangesIntoChunks(dirtiedPackedTileCoords);
		}

		// Token: 0x06003F82 RID: 16258 RVA: 0x0063547C File Offset: 0x0063367C
		private static void BroadcastAllChanges(HashSet<int> dirtiedPackedTileCoords)
		{
			NetManager.Instance.Broadcast(NetLiquidModule.Serialize(dirtiedPackedTileCoords), -1);
		}

		// Token: 0x06003F83 RID: 16259 RVA: 0x00635490 File Offset: 0x00633690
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

		// Token: 0x04006CEC RID: 27884
		private static List<int> _changesForPlayerCache = new List<int>();

		// Token: 0x04006CED RID: 27885
		private static Dictionary<Point, NetLiquidModule.ChunkChanges> _changesByChunkCoords = new Dictionary<Point, NetLiquidModule.ChunkChanges>();

		// Token: 0x0200078A RID: 1930
		private class ChunkChanges
		{
			// Token: 0x06003F86 RID: 16262 RVA: 0x0063555A File Offset: 0x0063375A
			public ChunkChanges(int x, int y)
			{
				this.ChunkX = x;
				this.ChunkY = y;
				this.DirtiedPackedTileCoords = new HashSet<int>();
			}

			// Token: 0x06003F87 RID: 16263 RVA: 0x0063557B File Offset: 0x0063377B
			public bool BroadcastingCondition(int clientIndex)
			{
				return Netplay.Clients[clientIndex].TileSections[this.ChunkX, this.ChunkY];
			}

			// Token: 0x04006CEE RID: 27886
			public HashSet<int> DirtiedPackedTileCoords;

			// Token: 0x04006CEF RID: 27887
			public int ChunkX;

			// Token: 0x04006CF0 RID: 27888
			public int ChunkY;
		}
	}
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Xna.Framework;
using ReLogic.Threading;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.IO;

namespace Terraria.Utilities
{
	// Token: 0x020001B5 RID: 437
	public static class TileSnapshot
	{
		// Token: 0x17000254 RID: 596
		// (get) Token: 0x06001AC8 RID: 6856 RVA: 0x004F99E8 File Offset: 0x004F7BE8
		// (set) Token: 0x06001AC9 RID: 6857 RVA: 0x004F99EF File Offset: 0x004F7BEF
		public static object Context { get; private set; }

		// Token: 0x06001ACA RID: 6858 RVA: 0x004F99F7 File Offset: 0x004F7BF7
		public static void Create(object context = null)
		{
			TileSnapshot.Context = context;
			TileSnapshot._worldFile = Main.ActiveWorldFileData;
			TileSnapshot.SaveTiles();
			TileSnapshot.SaveTileEntities(true);
			TileSnapshot.SaveChests(true);
		}

		// Token: 0x06001ACB RID: 6859 RVA: 0x004F9A1C File Offset: 0x004F7C1C
		private static void SaveTiles()
		{
			Array.Resize<TileSnapshot.TileStruct>(ref TileSnapshot._tiles, Main.maxTilesX * Main.maxTilesY);
			FastParallel.For(0, Main.maxTilesX, delegate(int x0, int x1, object _)
			{
				Tile[,] tile = Main.tile;
				TileSnapshot.TileStruct[] tiles = TileSnapshot._tiles;
				int maxTilesY = Main.maxTilesY;
				for (int i = x0; i < x1; i++)
				{
					for (int j = 0; j < maxTilesY; j++)
					{
						tiles[i * maxTilesY + j] = TileSnapshot.TileStruct.From(tile[i, j]);
					}
				}
			}, null);
		}

		// Token: 0x06001ACC RID: 6860 RVA: 0x004F9A6C File Offset: 0x004F7C6C
		private static void SaveTileEntities(bool clone)
		{
			if (TileSnapshot._tileEntities == null)
			{
				TileSnapshot._tileEntities = new List<TileEntity>(TileEntity.ByID.Count);
			}
			TileSnapshot._tileEntities.Clear();
			object entityCreationLock = TileEntity.EntityCreationLock;
			lock (entityCreationLock)
			{
				foreach (TileEntity tileEntity in TileEntity.ByID.Values)
				{
					TileSnapshot._tileEntities.Add(clone ? TileSnapshot.Clone(tileEntity) : tileEntity);
				}
			}
		}

		// Token: 0x06001ACD RID: 6861 RVA: 0x004F9B20 File Offset: 0x004F7D20
		private static void SaveChests(bool clone)
		{
			if (TileSnapshot._chests == null)
			{
				TileSnapshot._chests = new List<Chest>(8000);
			}
			TileSnapshot._chests.Clear();
			foreach (Chest chest2 in Main.chest)
			{
				if (chest2 != null)
				{
					TileSnapshot._chests.Add(clone ? chest2.CloneWithSeparateItems() : chest2);
				}
			}
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x06001ACE RID: 6862 RVA: 0x004F9B7E File Offset: 0x004F7D7E
		public static bool IsCreated
		{
			get
			{
				return TileSnapshot._tiles != null;
			}
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x06001ACF RID: 6863 RVA: 0x004F9B88 File Offset: 0x004F7D88
		public static bool SizeMatches
		{
			get
			{
				return TileSnapshot._worldFile.WorldSizeX == Main.ActiveWorldFileData.WorldSizeX && TileSnapshot._worldFile.WorldSizeY == Main.ActiveWorldFileData.WorldSizeY;
			}
		}

		// Token: 0x06001AD0 RID: 6864 RVA: 0x004F9BB8 File Offset: 0x004F7DB8
		public static IEnumerable<Point> Compare()
		{
			bool any = false;
			int num;
			for (int x = 0; x < Main.maxTilesX; x = num + 1)
			{
				for (int y = 0; y < Main.maxTilesY; y = num + 1)
				{
					TileSnapshot.TileStruct lhs = TileSnapshot.TileStruct.From(Main.tile[x, y]);
					TileSnapshot.TileStruct rhs = TileSnapshot._tiles[x * Main.maxTilesY + y];
					if (!(lhs == rhs))
					{
						any = true;
						Main.NewText(string.Concat(new object[]
						{
							"Mismatch at ",
							x,
							", ",
							y,
							" world vs snap"
						}), byte.MaxValue, byte.MaxValue, byte.MaxValue);
						Main.NewText(lhs.ToString(), byte.MaxValue, byte.MaxValue, byte.MaxValue);
						Main.NewText(rhs.ToString(), byte.MaxValue, byte.MaxValue, byte.MaxValue);
						yield return new Point(x, y);
					}
					num = y;
				}
				num = x;
			}
			Main.NewText(any ? "No more differences" : "Snapshot matches identically", byte.MaxValue, byte.MaxValue, byte.MaxValue);
			yield break;
		}

		// Token: 0x06001AD1 RID: 6865 RVA: 0x004F9BC1 File Offset: 0x004F7DC1
		private static TileEntity Clone(TileEntity ent)
		{
			TileSnapshot._tempStream.Position = 0L;
			TileEntity.Write(TileSnapshot._tempWriter, ent, false);
			TileSnapshot._tempStream.Position = 0L;
			return TileEntity.Read(TileSnapshot._tempReader, 329, false);
		}

		// Token: 0x06001AD2 RID: 6866 RVA: 0x004F9BF8 File Offset: 0x004F7DF8
		public static void Restore()
		{
			TileSnapshot.RestoreTiles();
			TileSnapshot.RestoreTileEntities(TileSnapshot._tileEntities, true);
			TileSnapshot.RestoreChests(TileSnapshot._chests, true);
			if (Main.dedServ)
			{
				NetMessage.ResyncTiles(new Rectangle(0, 0, Main.maxTilesX, Main.maxTilesY));
				return;
			}
			Main.sectionManager.SetAllSectionsLoaded();
		}

		// Token: 0x06001AD3 RID: 6867 RVA: 0x004F9C48 File Offset: 0x004F7E48
		private static void RestoreTiles()
		{
			FastParallel.For(0, Main.maxTilesX, delegate(int x0, int x1, object _)
			{
				TileSnapshot.TileStruct[] tiles = TileSnapshot._tiles;
				Tile[,] tile = Main.tile;
				int maxTilesY = Main.maxTilesY;
				for (int i = x0; i < x1; i++)
				{
					for (int j = 0; j < maxTilesY; j++)
					{
						tiles[i * maxTilesY + j].Apply(tile[i, j]);
					}
				}
				Liquid.numLiquid = 0;
				LiquidBuffer.numLiquidBuffer = 0;
			}, null);
		}

		// Token: 0x06001AD4 RID: 6868 RVA: 0x004F9C78 File Offset: 0x004F7E78
		private static void RestoreTileEntities(List<TileEntity> entities, bool clone)
		{
			object entityCreationLock = TileEntity.EntityCreationLock;
			lock (entityCreationLock)
			{
				LeashedEntity.Clear(true);
				TileEntity.Clear();
				foreach (TileEntity tileEntity in entities)
				{
					TileSnapshot.Restore(clone ? TileSnapshot.Clone(tileEntity) : tileEntity);
				}
			}
		}

		// Token: 0x06001AD5 RID: 6869 RVA: 0x004F9D04 File Offset: 0x004F7F04
		private static void Restore(TileEntity ent)
		{
			ent.ID = TileEntity.TileEntitiesNextID++;
			TileEntity.Add(ent);
			ent.OnWorldLoaded();
		}

		// Token: 0x06001AD6 RID: 6870 RVA: 0x004F9D28 File Offset: 0x004F7F28
		private static void RestoreChests(List<Chest> chests, bool clone)
		{
			Chest.Clear();
			foreach (Chest chest in chests)
			{
				Chest.Assign(clone ? chest.CloneWithSeparateItems() : chest);
			}
		}

		// Token: 0x06001AD7 RID: 6871 RVA: 0x004F9D88 File Offset: 0x004F7F88
		public static void Swap()
		{
			TileSnapshot._worldFile = Main.ActiveWorldFileData;
			TileSnapshot.SwapTiles();
			List<TileEntity> tileEntities = TileSnapshot._tileEntities;
			TileSnapshot._tileEntities = null;
			TileSnapshot.SaveTileEntities(false);
			TileSnapshot.RestoreTileEntities(tileEntities, false);
			List<Chest> chests = TileSnapshot._chests;
			TileSnapshot._chests = null;
			TileSnapshot.SaveChests(false);
			TileSnapshot.RestoreChests(chests, false);
			if (Main.dedServ)
			{
				NetMessage.ResyncTiles(new Rectangle(0, 0, Main.maxTilesX, Main.maxTilesY));
				return;
			}
			Main.sectionManager.SetAllSectionsLoaded();
		}

		// Token: 0x06001AD8 RID: 6872 RVA: 0x004F9DFC File Offset: 0x004F7FFC
		private static void SwapTiles()
		{
			Array.Resize<TileSnapshot.TileStruct>(ref TileSnapshot._tiles, Main.maxTilesX * Main.maxTilesY);
			FastParallel.For(0, Main.maxTilesX, delegate(int x0, int x1, object _)
			{
				Tile[,] tile = Main.tile;
				TileSnapshot.TileStruct[] tiles = TileSnapshot._tiles;
				int maxTilesY = Main.maxTilesY;
				for (int i = x0; i < x1; i++)
				{
					for (int j = 0; j < maxTilesY; j++)
					{
						Tile tile2 = tile[i, j];
						TileSnapshot.TileStruct tileStruct = TileSnapshot.TileStruct.From(tile2);
						Utils.Swap<TileSnapshot.TileStruct>(ref tiles[i * maxTilesY + j], ref tileStruct);
						tileStruct.Apply(tile2);
					}
				}
			}, null);
		}

		// Token: 0x06001AD9 RID: 6873 RVA: 0x004F9E49 File Offset: 0x004F8049
		public static void Clear()
		{
			TileSnapshot._tiles = null;
			TileSnapshot._tileEntities = null;
			TileSnapshot._chests = null;
			GC.Collect();
		}

		// Token: 0x06001ADA RID: 6874 RVA: 0x004F9E64 File Offset: 0x004F8064
		public static void Save(BinaryWriter writer)
		{
			writer.Write(Marshal.SizeOf(typeof(TileSnapshot.TileStruct)));
			foreach (TileSnapshot.TileStruct tileStruct in TileSnapshot._tiles)
			{
				tileStruct.Write(writer);
			}
			writer.Write(TileSnapshot._tileEntities.Count);
			foreach (TileEntity ent in TileSnapshot._tileEntities)
			{
				TileEntity.Write(writer, ent, false);
			}
			writer.Write(TileSnapshot._chests.Count);
			foreach (Chest chest in TileSnapshot._chests)
			{
				writer.Write(chest.index);
				writer.Write(chest.x);
				writer.Write(chest.y);
				writer.Write(chest.maxItems);
				writer.Write(chest.name);
				for (int j = 0; j < chest.maxItems; j++)
				{
					Item item = chest.item[j];
					if (item.IsAir)
					{
						writer.Write(0);
					}
					else
					{
						writer.Write((ushort)item.type);
						writer.Write((ushort)item.stack);
						writer.Write(item.prefix);
					}
				}
			}
		}

		// Token: 0x06001ADB RID: 6875 RVA: 0x004F9FF4 File Offset: 0x004F81F4
		public static void Load(BinaryReader reader, object context = null)
		{
			if (reader.ReadInt32() != Marshal.SizeOf(typeof(TileSnapshot.TileStruct)))
			{
				throw new Exception("TileSnapshot was saved with a different value of #define SNAPSHOT_RUNTIME_DATA");
			}
			TileSnapshot.Context = context;
			TileSnapshot._worldFile = Main.ActiveWorldFileData;
			Array.Resize<TileSnapshot.TileStruct>(ref TileSnapshot._tiles, Main.maxTilesX * Main.maxTilesY);
			for (int i = 0; i < TileSnapshot._tiles.Length; i++)
			{
				TileSnapshot._tiles[i] = TileSnapshot.TileStruct.Read(reader);
			}
			if (TileSnapshot._tileEntities == null)
			{
				TileSnapshot._tileEntities = new List<TileEntity>();
			}
			TileSnapshot._tileEntities.Clear();
			int num = reader.ReadInt32();
			for (int j = 0; j < num; j++)
			{
				TileSnapshot._tileEntities.Add(TileEntity.Read(reader, 329, false));
			}
			if (TileSnapshot._chests == null)
			{
				TileSnapshot._chests = new List<Chest>();
			}
			TileSnapshot._chests.Clear();
			num = reader.ReadInt32();
			for (int k = 0; k < num; k++)
			{
				Chest chest = Chest.CreateOutOfArray(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());
				chest.name = reader.ReadString();
				chest.FillWithEmptyInstances();
				for (int l = 0; l < chest.maxItems; l++)
				{
					int num2 = (int)reader.ReadUInt16();
					if (num2 != 0)
					{
						Item item = chest.item[l];
						item.SetDefaults(num2, null);
						item.stack = (int)reader.ReadUInt16();
						item.Prefix((int)reader.ReadByte());
					}
				}
				TileSnapshot._chests.Add(chest);
			}
		}

		// Token: 0x06001ADC RID: 6876 RVA: 0x004FA170 File Offset: 0x004F8370
		public static void Save(string path)
		{
			using (BinaryWriter binaryWriter = new BinaryWriter(File.Create(path)))
			{
				TileSnapshot.Save(binaryWriter);
			}
		}

		// Token: 0x06001ADD RID: 6877 RVA: 0x004FA1AC File Offset: 0x004F83AC
		public static void Load(string path, object context = null)
		{
			using (BinaryReader binaryReader = new BinaryReader(File.OpenRead(path)))
			{
				TileSnapshot.Load(binaryReader, context);
			}
		}

		// Token: 0x04001683 RID: 5763
		private static WorldFileData _worldFile;

		// Token: 0x04001684 RID: 5764
		private static TileSnapshot.TileStruct[] _tiles;

		// Token: 0x04001685 RID: 5765
		private static List<TileEntity> _tileEntities;

		// Token: 0x04001686 RID: 5766
		private static List<Chest> _chests;

		// Token: 0x04001687 RID: 5767
		private static MemoryStream _tempStream = new MemoryStream();

		// Token: 0x04001688 RID: 5768
		private static BinaryWriter _tempWriter = new BinaryWriter(TileSnapshot._tempStream);

		// Token: 0x04001689 RID: 5769
		private static BinaryReader _tempReader = new BinaryReader(TileSnapshot._tempStream);

		// Token: 0x020001B6 RID: 438
		[StructLayout(LayoutKind.Explicit)]
		public struct TileStruct
		{
			// Token: 0x06001ADF RID: 6879 RVA: 0x004FA214 File Offset: 0x004F8414
			public static TileSnapshot.TileStruct From(Tile tile)
			{
				TileSnapshot.TileStruct tileStruct = default(TileSnapshot.TileStruct);
				tileStruct._type = tile.type;
				ushort wall = tile.wall;
				tileStruct._sTileHeader = tile.sTileHeader;
				tileStruct._liquid = tile.liquid;
				tileStruct._bTileHeader = tile.bTileHeader;
				tileStruct._wall_bTileHeader3_packed = (ushort)((int)wall | (int)(tile.bTileHeader3 & 224) << 8);
				if ((tileStruct._sTileHeader & 32) == 0)
				{
					tileStruct._type = 0;
					tileStruct._sTileHeader &= 35808;
				}
				else
				{
					if (Main.tileFrameImportant[(int)tileStruct._type])
					{
						tileStruct._frameX = tile.frameX;
						tileStruct._frameY = tile.frameY;
					}
					if ((tileStruct._sTileHeader & 29696) != 0 && !TileID.Sets.SaveSlopes[(int)tileStruct._type])
					{
						tileStruct._sTileHeader &= 35839;
					}
				}
				if (wall == 0)
				{
					tileStruct._bTileHeader &= 224;
				}
				if (tileStruct._liquid == 0)
				{
					tileStruct._bTileHeader &= 159;
				}
				return tileStruct;
			}

			// Token: 0x06001AE0 RID: 6880 RVA: 0x004FA328 File Offset: 0x004F8528
			public void Apply(Tile tile)
			{
				tile.type = this._type;
				tile.wall = (this._wall_bTileHeader3_packed & 8191);
				tile.sTileHeader = this._sTileHeader;
				tile.frameX = this._frameX;
				tile.frameY = this._frameY;
				tile.liquid = this._liquid;
				tile.bTileHeader = this._bTileHeader;
				tile.bTileHeader2 = 0;
				tile.bTileHeader3 = (byte)(this._wall_bTileHeader3_packed >> 8 & 224);
			}

			// Token: 0x06001AE1 RID: 6881 RVA: 0x004FA3AC File Offset: 0x004F85AC
			public static bool operator ==(TileSnapshot.TileStruct lhs, TileSnapshot.TileStruct rhs)
			{
				return lhs._i0 == rhs._i0 && lhs._i1 == rhs._i1 && lhs._i2 == rhs._i2;
			}

			// Token: 0x06001AE2 RID: 6882 RVA: 0x004FA3DA File Offset: 0x004F85DA
			public static bool operator !=(TileSnapshot.TileStruct lhs, TileSnapshot.TileStruct rhs)
			{
				return !(lhs == rhs);
			}

			// Token: 0x06001AE3 RID: 6883 RVA: 0x004FA3E6 File Offset: 0x004F85E6
			public override bool Equals(object obj)
			{
				return obj is TileSnapshot.TileStruct && (TileSnapshot.TileStruct)obj == this;
			}

			// Token: 0x06001AE4 RID: 6884 RVA: 0x004FA403 File Offset: 0x004F8603
			public override int GetHashCode()
			{
				return this._i0 ^ this._i1 ^ this._i2;
			}

			// Token: 0x06001AE5 RID: 6885 RVA: 0x004FA41C File Offset: 0x004F861C
			public override string ToString()
			{
				bool flag = (this._sTileHeader & 32) > 0;
				int num = (int)(this._sTileHeader & 31);
				bool flag2 = (this._sTileHeader & 1024) > 0;
				int num2 = (this._sTileHeader & 28672) >> 12;
				int num3 = (int)(this._wall_bTileHeader3_packed & 8191);
				int num4 = (int)(this._bTileHeader & 31);
				int num5 = (this._bTileHeader & 96) >> 5;
				bool flag3 = (this._sTileHeader & 128) > 0;
				bool flag4 = (this._sTileHeader & 256) > 0;
				bool flag5 = (this._sTileHeader & 512) > 0;
				bool flag6 = (this._bTileHeader & 128) > 0;
				bool flag7 = (this._sTileHeader & 2048) > 0;
				bool flag8 = (this._sTileHeader & 64) > 0;
				bool flag9 = (this._wall_bTileHeader3_packed & 8192) > 0;
				bool flag10 = (this._wall_bTileHeader3_packed & 16384) > 0;
				bool flag11 = (this._sTileHeader & 32768) > 0;
				bool flag12 = (this._wall_bTileHeader3_packed & 32768) > 0;
				string text = "!tile";
				if (flag)
				{
					text = "tile:" + this._type;
					if (num > 0)
					{
						text = text + "c" + num;
					}
					if (flag2)
					{
						text += "h";
					}
					if (num2 != 0)
					{
						text = text + "s" + num2;
					}
					if (Main.tileFrameImportant[(int)this._type])
					{
						text = string.Concat(new object[]
						{
							text,
							" f",
							this._frameX,
							",",
							this._frameY
						});
					}
				}
				string text2 = "!wall";
				if (num3 > 0)
				{
					text2 = "wall:" + num3;
					if (num4 > 0)
					{
						text2 = text2 + "c" + num4;
					}
				}
				string text3 = "!liquid";
				if (this._liquid > 0)
				{
					text3 = TileSnapshot.TileStruct._liquidNames[num5] + ":" + this._liquid;
				}
				return string.Format("{0} {1} {2} flags:{3}{4} {5}{6} {7}{8} {9}{10}{11}{12}", new object[]
				{
					text,
					text2,
					text3,
					flag7 ? 'a' : '0',
					flag8 ? 'x' : '0',
					flag9 ? 'E' : '0',
					flag10 ? 'e' : '0',
					flag12 ? 'F' : '0',
					flag11 ? 'f' : '0',
					flag3 ? 'r' : '0',
					flag4 ? 'b' : '0',
					flag5 ? 'g' : '0',
					flag6 ? 'y' : '0'
				});
			}

			// Token: 0x06001AE6 RID: 6886 RVA: 0x004FA718 File Offset: 0x004F8918
			public void Write(BinaryWriter writer)
			{
				writer.Write(this._i0);
				writer.Write(this._i1);
				writer.Write(this._i2);
			}

			// Token: 0x06001AE7 RID: 6887 RVA: 0x004FA740 File Offset: 0x004F8940
			public static TileSnapshot.TileStruct Read(BinaryReader reader)
			{
				return new TileSnapshot.TileStruct
				{
					_i0 = reader.ReadInt32(),
					_i1 = reader.ReadInt32(),
					_i2 = reader.ReadInt32()
				};
			}

			// Token: 0x0400168A RID: 5770
			[FieldOffset(0)]
			private ushort _type;

			// Token: 0x0400168B RID: 5771
			[FieldOffset(2)]
			private ushort _wall_bTileHeader3_packed;

			// Token: 0x0400168C RID: 5772
			[FieldOffset(4)]
			private ushort _sTileHeader;

			// Token: 0x0400168D RID: 5773
			[FieldOffset(6)]
			private short _frameX;

			// Token: 0x0400168E RID: 5774
			[FieldOffset(8)]
			private short _frameY;

			// Token: 0x0400168F RID: 5775
			[FieldOffset(10)]
			private byte _liquid;

			// Token: 0x04001690 RID: 5776
			[FieldOffset(11)]
			private byte _bTileHeader;

			// Token: 0x04001691 RID: 5777
			[FieldOffset(0)]
			private int _i0;

			// Token: 0x04001692 RID: 5778
			[FieldOffset(4)]
			private int _i1;

			// Token: 0x04001693 RID: 5779
			[FieldOffset(8)]
			private int _i2;

			// Token: 0x04001694 RID: 5780
			private static string[] _liquidNames = new string[]
			{
				"water",
				"lava",
				"honey",
				"shimmer"
			};
		}
	}
}

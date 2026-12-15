using System;
using System.IO;
using Terraria.IO;
using Terraria.Social;
using Terraria.Testing;
using Terraria.Utilities;

namespace Terraria.Map
{
	// Token: 0x020003A2 RID: 930
	public class WorldMap
	{
		// Token: 0x17000391 RID: 913
		public MapTile this[int x, int y]
		{
			get
			{
				return this._tiles[x, y];
			}
		}

		// Token: 0x06002986 RID: 10630 RVA: 0x0056B49F File Offset: 0x0056969F
		public WorldMap(int maxWidth, int maxHeight)
		{
			this.MaxWidth = maxWidth;
			this.MaxHeight = maxHeight;
			this._tiles = new MapTile[this.MaxWidth, this.MaxHeight];
		}

		// Token: 0x06002987 RID: 10631 RVA: 0x0056B4CC File Offset: 0x005696CC
		public void ConsumeUpdate(int x, int y)
		{
			this._tiles[x, y].IsChanged = false;
		}

		// Token: 0x06002988 RID: 10632 RVA: 0x0056B4E1 File Offset: 0x005696E1
		public void Update(int x, int y, byte light)
		{
			this._tiles[x, y] = MapHelper.CreateMapTile(x, y, light, 0);
		}

		// Token: 0x06002989 RID: 10633 RVA: 0x0056B4F9 File Offset: 0x005696F9
		public void SetTile(int x, int y, ref MapTile tile)
		{
			this._tiles[x, y] = tile;
		}

		// Token: 0x0600298A RID: 10634 RVA: 0x0056B50E File Offset: 0x0056970E
		public bool IsRevealed(int x, int y)
		{
			return this._tiles[x, y].Light > 0;
		}

		// Token: 0x0600298B RID: 10635 RVA: 0x0056B528 File Offset: 0x00569728
		public bool UpdateLighting(int x, int y, byte light)
		{
			MapTile mapTile = this._tiles[x, y];
			if (light == 0 && mapTile.Light == 0)
			{
				return false;
			}
			MapTile mapTile2 = MapHelper.CreateMapTile(x, y, Math.Max(mapTile.Light, light), 0);
			if (mapTile2.Equals(mapTile))
			{
				return false;
			}
			this._tiles[x, y] = mapTile2;
			return true;
		}

		// Token: 0x0600298C RID: 10636 RVA: 0x0056B580 File Offset: 0x00569780
		public bool UpdateType(int x, int y)
		{
			return this.UpdateType(x, y, ref this._tiles[x, y]);
		}

		// Token: 0x0600298D RID: 10637 RVA: 0x0056B598 File Offset: 0x00569798
		private bool UpdateType(int x, int y, ref MapTile mapTile)
		{
			if (!mapTile.UpdateQueued)
			{
				return false;
			}
			mapTile.UpdateQueued = false;
			if (mapTile.Light == 0)
			{
				return false;
			}
			if (!Main.sectionManager.TileLoaded(x, y))
			{
				return false;
			}
			bool flag = MapHelper.IsBackground((int)mapTile.Type);
			MapTile mapTile2 = MapHelper.CreateMapTile(x, y, mapTile.Light, (int)(flag ? mapTile.Type : 0));
			if (mapTile2.Equals(mapTile))
			{
				return false;
			}
			mapTile = mapTile2;
			return true;
		}

		// Token: 0x0600298E RID: 10638 RVA: 0x0056B60F File Offset: 0x0056980F
		internal bool QueueUpdate(int x, int y)
		{
			return this.QueueUpdate(ref this._tiles[x, y]);
		}

		// Token: 0x0600298F RID: 10639 RVA: 0x0056B624 File Offset: 0x00569824
		private bool QueueUpdate(ref MapTile mapTile)
		{
			if (mapTile.Light == 0 || mapTile.UpdateQueued)
			{
				return false;
			}
			mapTile.UpdateQueued = true;
			return true;
		}

		// Token: 0x06002990 RID: 10640 RVA: 0x0056B640 File Offset: 0x00569840
		public void UnlockMapSection(int sectionX, int sectionY)
		{
			int num = sectionX * 200;
			int num2 = num + 200;
			int num3 = sectionY * 150;
			int num4 = num3 + 150;
			int num5 = 40;
			num = Utils.Clamp<int>(num, num5, Main.maxTilesX - num5);
			num2 = Utils.Clamp<int>(num2, num5, Main.maxTilesX - num5);
			num3 = Utils.Clamp<int>(num3, num5, Main.maxTilesY - num5);
			num4 = Utils.Clamp<int>(num4, num5, Main.maxTilesY - num5);
			if (DebugOptions.unlockMap == 2)
			{
				for (int i = num; i < num2; i++)
				{
					for (int j = num3; j < num4; j++)
					{
						this.UnlockMapTilePretty(i, j);
					}
				}
				return;
			}
			for (int k = num; k < num2; k++)
			{
				for (int l = num3; l < num4; l++)
				{
					this.UpdateLighting(k, l, byte.MaxValue);
				}
			}
		}

		// Token: 0x06002991 RID: 10641 RVA: 0x0056B718 File Offset: 0x00569918
		public void UnlockMapTilePretty(int x, int y)
		{
			if (!WorldGen.InWorld(x, y, 12))
			{
				return;
			}
			if (WorldGen.SolidTile(x, y, false))
			{
				return;
			}
			int num = 5;
			float num2 = 255f;
			Tile tileSafely = Framing.GetTileSafely(x, y);
			if (tileSafely.liquid > 0 && !tileSafely.lava())
			{
				return;
			}
			if (tileSafely.wall > 0)
			{
				num2 *= 0.8f;
			}
			if ((double)y >= Main.worldSurface)
			{
				num2 *= 0.7f;
			}
			for (int i = -num; i <= num; i++)
			{
				for (int j = -num; j <= num; j++)
				{
					int x2 = x + i;
					int y2 = y + j;
					float num3 = (float)(num - Math.Abs(i) - Math.Abs(j));
					if (num3 >= 0f)
					{
						this.UpdateLighting(x2, y2, (byte)(num2 * (num3 / (float)num)));
					}
				}
			}
		}

		// Token: 0x06002992 RID: 10642 RVA: 0x0056B7E0 File Offset: 0x005699E0
		public void Load()
		{
			Lighting.Clear();
			bool isCloudSave = Main.ActivePlayerFileData.IsCloudSave;
			if (isCloudSave && SocialAPI.Cloud == null)
			{
				return;
			}
			if (!Main.mapEnabled)
			{
				return;
			}
			string text;
			if (!WorldMap.TryGetMapPath(Main.ActivePlayerFileData, Main.ActiveWorldFileData, out text))
			{
				Main.MapFileMetadata = FileMetadata.FromCurrentSettings(FileType.Map);
				return;
			}
			using (MemoryStream memoryStream = new MemoryStream(FileUtilities.ReadAllBytes(text, isCloudSave)))
			{
				using (BinaryReader binaryReader = new BinaryReader(memoryStream))
				{
					try
					{
						int num = binaryReader.ReadInt32();
						bool flag = (num & 32768) == 32768;
						num &= -32769;
						if (num <= 329)
						{
							if (flag)
							{
								MapHelper.LoadMapVersionCompressed(binaryReader, num);
							}
							else if (num <= 91)
							{
								MapHelper.LoadMapVersion1(binaryReader, num);
							}
							else
							{
								MapHelper.LoadMapVersion2(binaryReader, num);
							}
							this.ClearEdges();
							Main.clearMap = true;
							Main.loadMap = true;
							Main.loadMapLock = true;
							Main.refreshMap = false;
						}
					}
					catch (Exception value)
					{
						using (StreamWriter streamWriter = new StreamWriter("client-crashlog.txt", true))
						{
							streamWriter.WriteLine(DateTime.Now);
							streamWriter.WriteLine(value);
							streamWriter.WriteLine("");
						}
						if (!isCloudSave)
						{
							File.Copy(text, text + ".bad", true);
						}
						this.Clear();
					}
				}
			}
		}

		// Token: 0x06002993 RID: 10643 RVA: 0x0056B964 File Offset: 0x00569B64
		public static bool TryGetMapPath(PlayerFileData playerFileData, WorldFileData worldFileData, out string mapPath)
		{
			string text = playerFileData.Path.Substring(0, playerFileData.Path.Length - 4);
			mapPath = text + Path.DirectorySeparatorChar.ToString() + worldFileData.MapFileName + ".map";
			if (worldFileData.UseGuidAsMapName && !FileUtilities.Exists(mapPath, playerFileData.IsCloudSave))
			{
				mapPath = string.Concat(new object[]
				{
					text,
					Path.DirectorySeparatorChar.ToString(),
					worldFileData.WorldId,
					".map"
				});
			}
			return FileUtilities.Exists(mapPath, playerFileData.IsCloudSave);
		}

		// Token: 0x06002994 RID: 10644 RVA: 0x0056BA06 File Offset: 0x00569C06
		public void Save()
		{
			MapHelper.SaveMap();
		}

		// Token: 0x06002995 RID: 10645 RVA: 0x0056BA10 File Offset: 0x00569C10
		public void Clear()
		{
			for (int i = 0; i < this.MaxWidth; i++)
			{
				for (int j = 0; j < this.MaxHeight; j++)
				{
					this._tiles[i, j].Clear();
				}
			}
		}

		// Token: 0x06002996 RID: 10646 RVA: 0x0056BA54 File Offset: 0x00569C54
		public void ClearEdges()
		{
			for (int i = 0; i < this.MaxWidth; i++)
			{
				for (int j = 0; j < 40; j++)
				{
					this._tiles[i, j].Clear();
				}
			}
			for (int k = 0; k < this.MaxWidth; k++)
			{
				for (int l = this.MaxHeight - 40; l < this.MaxHeight; l++)
				{
					this._tiles[k, l].Clear();
				}
			}
			for (int m = 0; m < 40; m++)
			{
				for (int n = 40; n < this.MaxHeight - 40; n++)
				{
					this._tiles[m, n].Clear();
				}
			}
			for (int num = this.MaxWidth - 40; num < this.MaxWidth; num++)
			{
				for (int num2 = 40; num2 < this.MaxHeight - 40; num2++)
				{
					this._tiles[num, num2].Clear();
				}
			}
		}

		// Token: 0x040020DD RID: 8413
		public readonly int MaxWidth;

		// Token: 0x040020DE RID: 8414
		public readonly int MaxHeight;

		// Token: 0x040020DF RID: 8415
		public const int BlackEdgeWidth = 40;

		// Token: 0x040020E0 RID: 8416
		private MapTile[,] _tiles;
	}
}

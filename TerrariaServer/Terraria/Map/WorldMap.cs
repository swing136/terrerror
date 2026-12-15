using System;
using System.IO;
using Terraria.IO;
using Terraria.Social;
using Terraria.Testing;
using Terraria.Utilities;

namespace Terraria.Map
{
	// Token: 0x02000383 RID: 899
	public class WorldMap
	{
		// Token: 0x17000338 RID: 824
		public MapTile this[int x, int y]
		{
			get
			{
				return this._tiles[x, y];
			}
		}

		// Token: 0x06002794 RID: 10132 RVA: 0x0054F22B File Offset: 0x0054D42B
		public WorldMap(int maxWidth, int maxHeight)
		{
			this.MaxWidth = maxWidth;
			this.MaxHeight = maxHeight;
			this._tiles = new MapTile[this.MaxWidth, this.MaxHeight];
		}

		// Token: 0x06002795 RID: 10133 RVA: 0x0054F258 File Offset: 0x0054D458
		public void ConsumeUpdate(int x, int y)
		{
			this._tiles[x, y].IsChanged = false;
		}

		// Token: 0x06002796 RID: 10134 RVA: 0x0054F26D File Offset: 0x0054D46D
		public void Update(int x, int y, byte light)
		{
			this._tiles[x, y] = MapHelper.CreateMapTile(x, y, light, 0);
		}

		// Token: 0x06002797 RID: 10135 RVA: 0x0054F285 File Offset: 0x0054D485
		public void SetTile(int x, int y, ref MapTile tile)
		{
			this._tiles[x, y] = tile;
		}

		// Token: 0x06002798 RID: 10136 RVA: 0x0054F29A File Offset: 0x0054D49A
		public bool IsRevealed(int x, int y)
		{
			return this._tiles[x, y].Light > 0;
		}

		// Token: 0x06002799 RID: 10137 RVA: 0x0054F2B4 File Offset: 0x0054D4B4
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

		// Token: 0x0600279A RID: 10138 RVA: 0x0054F30C File Offset: 0x0054D50C
		public bool UpdateType(int x, int y)
		{
			return this.UpdateType(x, y, ref this._tiles[x, y]);
		}

		// Token: 0x0600279B RID: 10139 RVA: 0x0054F324 File Offset: 0x0054D524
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

		// Token: 0x0600279C RID: 10140 RVA: 0x0054F39B File Offset: 0x0054D59B
		internal bool QueueUpdate(int x, int y)
		{
			return this.QueueUpdate(ref this._tiles[x, y]);
		}

		// Token: 0x0600279D RID: 10141 RVA: 0x0054F3B0 File Offset: 0x0054D5B0
		private bool QueueUpdate(ref MapTile mapTile)
		{
			if (mapTile.Light == 0 || mapTile.UpdateQueued)
			{
				return false;
			}
			mapTile.UpdateQueued = true;
			return true;
		}

		// Token: 0x0600279E RID: 10142 RVA: 0x0054F3CC File Offset: 0x0054D5CC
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

		// Token: 0x0600279F RID: 10143 RVA: 0x0054F4A4 File Offset: 0x0054D6A4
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

		// Token: 0x060027A0 RID: 10144 RVA: 0x0054F56C File Offset: 0x0054D76C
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

		// Token: 0x060027A1 RID: 10145 RVA: 0x0054F6F0 File Offset: 0x0054D8F0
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

		// Token: 0x060027A2 RID: 10146 RVA: 0x0054F792 File Offset: 0x0054D992
		public void Save()
		{
			MapHelper.SaveMap();
		}

		// Token: 0x060027A3 RID: 10147 RVA: 0x0054F79C File Offset: 0x0054D99C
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

		// Token: 0x060027A4 RID: 10148 RVA: 0x0054F7E0 File Offset: 0x0054D9E0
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

		// Token: 0x04001F84 RID: 8068
		public readonly int MaxWidth;

		// Token: 0x04001F85 RID: 8069
		public readonly int MaxHeight;

		// Token: 0x04001F86 RID: 8070
		public const int BlackEdgeWidth = 40;

		// Token: 0x04001F87 RID: 8071
		private MapTile[,] _tiles;
	}
}

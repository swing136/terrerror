using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.WorldBuilding;

namespace Terraria.GameContent
{
	// Token: 0x02000506 RID: 1286
	public class ExtraSpawnPointManager
	{
		// Token: 0x06002F58 RID: 12120 RVA: 0x005B61F4 File Offset: 0x005B43F4
		public static bool TryGetExtraSpawnPointForTeam(int team, out Point spawnPoint)
		{
			spawnPoint = Point.Zero;
			if (!Main.teamBasedSpawnsSeed)
			{
				return false;
			}
			if (team < 0 || team >= ExtraSpawnPointManager.extraSpawnPoints.Length)
			{
				return false;
			}
			try
			{
				spawnPoint = ExtraSpawnPointManager.extraSpawnPoints[team];
			}
			catch (IndexOutOfRangeException)
			{
				return false;
			}
			return true;
		}

		// Token: 0x06002F59 RID: 12121 RVA: 0x005B6254 File Offset: 0x005B4454
		public static void GenerateExtraSpawns_Setup()
		{
			if (ExtraSpawnPointManager.settings.skyblock)
			{
				ExtraSpawnPointManager._listOfLandmasses.Clear();
				for (int i = 0; i < GenVars.landmassData.Count; i++)
				{
					LandmassData landmassData = GenVars.landmassData[i];
					if (landmassData.DataType == LandmassDataType.SkyblockIsland && landmassData.Style == 13)
					{
						ExtraSpawnPointManager._listOfLandmasses.Add(landmassData);
					}
				}
				return;
			}
			if (ExtraSpawnPointManager.settings.roundLandmass)
			{
				ExtraSpawnPointManager._listOfLandmasses.Clear();
				for (int j = 0; j < GenVars.landmassData.Count; j++)
				{
					LandmassData landmassData2 = GenVars.landmassData[j];
					if (landmassData2.DataType == LandmassDataType.RoundLandmass && landmassData2.Position.Distance(new Vector2((float)Main.spawnTileX, (float)Main.spawnTileY)) >= 300f)
					{
						ExtraSpawnPointManager._listOfLandmasses.Add(landmassData2);
					}
				}
				return;
			}
			if (ExtraSpawnPointManager.settings.extraLiquid)
			{
				ExtraSpawnPointManager._listOfLandmasses.Clear();
				for (int k = 0; k < GenVars.landmassData.Count; k++)
				{
					LandmassData landmassData3 = GenVars.landmassData[k];
					if (landmassData3.DataType == LandmassDataType.ExtraLiquidBubbleSquare && landmassData3.Position.Distance(new Vector2((float)Main.spawnTileX, (float)Main.spawnTileY)) >= 300f)
					{
						ExtraSpawnPointManager._listOfLandmasses.Add(landmassData3);
					}
				}
			}
		}

		// Token: 0x06002F5A RID: 12122 RVA: 0x005B639C File Offset: 0x005B459C
		public static void ResetExtraSpawns()
		{
			ExtraSpawnPointManager._listOfLandmasses.Clear();
			ExtraSpawnPointManager.extraSpawnPoints = new Point[0];
			ExtraSpawnPointManager.settings = default(ExtraSpawnSettings);
		}

		// Token: 0x06002F5B RID: 12123 RVA: 0x005B63C0 File Offset: 0x005B45C0
		public static void GenerateExtraSpawns()
		{
			ExtraSpawnPointManager.GenerateExtraSpawns_Setup();
			ExtraSpawnType spawnType = ExtraSpawnPointManager.settings.spawnType;
			if (spawnType == ExtraSpawnType.None || spawnType != ExtraSpawnType.TeamBased)
			{
				ExtraSpawnPointManager.extraSpawnPoints = new Point[0];
				return;
			}
			ExtraSpawnPointManager.extraSpawnPoints = new Point[(int)PlayerTeamID.Count];
			ExtraSpawnPointManager.extraSpawnPoints[0] = new Point(Main.spawnTileX, Main.spawnTileY);
			List<Point> list = new List<Point>();
			for (int i = 1; i < (int)PlayerTeamID.Count; i++)
			{
				ExtraSpawnPointManager.GenerateExtraSpawns_TryFindSpawnRandomly(list, ExtraSpawnPointManager.GenerateExtraSpawns_GetFallbackSpawn(i, (int)PlayerTeamID.Count));
			}
			for (int j = 1; j < (int)PlayerTeamID.Count; j++)
			{
				Point point = list[WorldGen.genRand.Next(list.Count)];
				ExtraSpawnPointManager.extraSpawnPoints[j] = point;
				list.Remove(point);
			}
		}

		// Token: 0x06002F5C RID: 12124 RVA: 0x005B6480 File Offset: 0x005B4680
		private static bool GenerateExtraSpawns_TryFindSpawnRandomly(List<Point> spawnPoints, Point fallbackSpawn)
		{
			int num = 500;
			int num2 = 60;
			int num3 = 60;
			bool flag = true;
			LandmassData item = default(LandmassData);
			for (int i = 0; i < num; i++)
			{
				int x = 0;
				int num4 = num3;
				int num5 = Math.Max(num3 + 10, (int)Main.worldSurface);
				if (flag)
				{
					x = WorldGen.genRand.Next(num2, Main.maxTilesX / 2);
				}
				else
				{
					x = WorldGen.genRand.Next(Main.maxTilesX / 2, Main.maxTilesX - num2);
				}
				if (!ExtraSpawnPointManager.settings.surface)
				{
					num5 = Main.UnderworldLayer - 50;
					num4 = WorldGen.genRand.Next((int)Main.worldSurface + 200, num5);
				}
				if (ExtraSpawnPointManager.settings.remix)
				{
					num5 = GenVars.remixMushroomLayerHigh;
					num4 = GenVars.remixSurfaceLayerLow + 50;
				}
				if (ExtraSpawnPointManager.settings.skyblock)
				{
					LandmassData landmassData = default(LandmassData);
					int j = 500;
					while (j > 0)
					{
						j--;
						if (ExtraSpawnPointManager._listOfLandmasses.Count <= 0)
						{
							break;
						}
						landmassData = ExtraSpawnPointManager._listOfLandmasses[WorldGen.genRand.Next(ExtraSpawnPointManager._listOfLandmasses.Count)];
						if ((!ExtraSpawnPointManager.settings.surface || (double)landmassData.Position.Y <= Main.worldSurface) && (!ExtraSpawnPointManager.settings.remix || (landmassData.DataType == LandmassDataType.SkyblockIsland && landmassData.Style == 13)))
						{
							break;
						}
					}
					x = (int)MathHelper.Clamp(landmassData.Top.X, (float)num2, (float)(Main.maxTilesX - num2));
					num4 = (int)MathHelper.Clamp(landmassData.Top.Y, (float)num3, (float)(Main.maxTilesY - num3));
					num5 = (int)MathHelper.Clamp((float)(num4 + landmassData.RadiusOrHalfSize), (float)num3, (float)(Main.maxTilesY - num3));
					item = landmassData;
				}
				else if (ExtraSpawnPointManager.settings.roundLandmass || ExtraSpawnPointManager.settings.extraLiquid)
				{
					LandmassData landmassData2 = default(LandmassData);
					Vector2 vector = Vector2.Zero;
					int k = 500;
					while (k > 0)
					{
						k--;
						if (ExtraSpawnPointManager._listOfLandmasses.Count <= 0)
						{
							break;
						}
						landmassData2 = ExtraSpawnPointManager._listOfLandmasses[WorldGen.genRand.Next(ExtraSpawnPointManager._listOfLandmasses.Count)];
						vector = landmassData2.Position;
						if (ExtraSpawnPointManager.settings.roundLandmass)
						{
							vector = landmassData2.Top;
						}
						if ((!ExtraSpawnPointManager.settings.surface || (double)vector.Y <= Main.worldSurface) && (!ExtraSpawnPointManager.settings.remix || (vector.Y >= (float)GenVars.remixSurfaceLayerLow && vector.Y <= (float)GenVars.remixMushroomLayerHigh)) && (!ExtraSpawnPointManager.settings.roundLandmass || k <= 250 || landmassData2.RadiusOrHalfSize >= 40) && (!ExtraSpawnPointManager.settings.extraLiquid || k <= 250 || landmassData2.RadiusOrHalfSize >= 10))
						{
							break;
						}
					}
					x = (int)MathHelper.Clamp(vector.X, (float)num2, (float)(Main.maxTilesX - num2));
					num4 = (int)MathHelper.Clamp(vector.Y, (float)num3, (float)(Main.maxTilesY - num3));
					num5 = Main.maxTilesY - num3;
					item = landmassData2;
				}
				flag = !flag;
				if (ExtraSpawnPointManager.GenerateExtraSpawns_TryFindSpawnAt(spawnPoints, ref x, ref num4, num5))
				{
					spawnPoints.Add(new Point(x, num4));
					if (!item.Equals(default(LandmassData)))
					{
						ExtraSpawnPointManager._listOfLandmasses.Remove(item);
					}
					return true;
				}
			}
			spawnPoints.Add(fallbackSpawn);
			return false;
		}

		// Token: 0x06002F5D RID: 12125 RVA: 0x005B67F8 File Offset: 0x005B49F8
		private static bool GenerateExtraSpawns_TryFindSpawnAt(List<Point> spawnPoints, ref int spawnX, ref int spawnY, int maxY)
		{
			spawnY = ExtraSpawnPointManager.GenerateExtraSpawns_IterateDownToFloor(spawnX, spawnY, maxY);
			if (ExtraSpawnPointManager.settings.remix && ExtraSpawnPointManager.settings.skyblock)
			{
				spawnY -= 2;
				spawnX -= 10;
				spawnX += WorldGen.genRand.Next(21);
				return true;
			}
			int num = 50;
			if (ExtraSpawnPointManager.settings.skyblock)
			{
				num = 15;
			}
			if (ExtraSpawnPointManager.settings.extraLiquid)
			{
				num = 30;
			}
			bool flag = false;
			int teleportStartX = Math.Max(0, spawnX - num);
			int teleportRangeX = num;
			int teleportStartY = Math.Max(0, spawnY - num);
			int teleportRangeY = num;
			int[] tilesToAvoidForSpawn_TeamBasedSpawns = WorldGen.GetTilesToAvoidForSpawn_TeamBasedSpawns();
			int tilesToAvoidRange = 50;
			int maximumFallDistanceFromOrignalPoint = 100;
			Func<int, int, Tile, Tile, Tile, bool> specializedConditions = delegate(int x, int y, Tile tile, Tile leftTile, Tile rightTile)
			{
				if (tile.type == 135 || tile.type == 48 || tile.type == 232 || tile.type == 750 || TileID.Sets.Boulders[(int)tile.type])
				{
					return false;
				}
				if (leftTile.active() && (leftTile.type == 135 || leftTile.type == 48 || leftTile.type == 232 || leftTile.type == 750 || TileID.Sets.Boulders[(int)leftTile.type]))
				{
					return false;
				}
				if (rightTile.active() && (rightTile.type == 135 || rightTile.type == 48 || rightTile.type == 232 || rightTile.type == 750 || TileID.Sets.Boulders[(int)rightTile.type]))
				{
					return false;
				}
				if (Main.tileDungeon[(int)tile.type] || tile.type == 226)
				{
					return false;
				}
				if ((tile.halfBrick() || tile.topSlope()) && ((leftTile.liquid > 0 && leftTile.lava()) || (rightTile.liquid > 0 && rightTile.lava())))
				{
					return false;
				}
				Point point = new Point(x, y);
				int num2 = 250;
				if (ExtraSpawnPointManager.settings.extraLiquid && tile.type == 379)
				{
					return false;
				}
				if (ExtraSpawnPointManager.settings.skyblock && tile.type != 0)
				{
					return false;
				}
				if (ExtraSpawnPointManager.settings.remix)
				{
					if (WorldGen.GetWorldSize() == 0)
					{
						num2 = 150;
					}
					if (!ExtraSpawnPointManager.settings.skyblock && (y < GenVars.remixSurfaceLayerLow || y > GenVars.remixMushroomLayerHigh))
					{
						return false;
					}
					if (ExtraSpawnPointManager.settings.skyblock && y < Main.UnderworldLayer)
					{
						return false;
					}
				}
				if (ExtraSpawnPointManager.settings.roundLandmass && WorldGen.GetWorldSize() == 0)
				{
					num2 = 150;
				}
				for (int i = 0; i < spawnPoints.Count; i++)
				{
					Point point2 = spawnPoints[i];
					int num3 = Math.Abs(point2.X - point.X);
					int num4 = Math.Abs(point2.Y - point.Y);
					if (num3 < num2 && num4 < num2)
					{
						return false;
					}
				}
				return true;
			};
			Vector2 vector = Utils.CheckForGoodTeleportationSpot(ref flag, teleportStartX, teleportRangeX, teleportStartY, teleportRangeY, new Utils.RandomTeleportationAttemptSettings
			{
				teleporteeSize = new Vector2(20f, 42f),
				teleporteeVelocity = Vector2.Zero,
				teleporteeGravityDirection = 1f,
				avoidLava = true,
				avoidAnyLiquid = true,
				avoidHurtTiles = true,
				avoidWalls = true,
				mostlySolidFloor = true,
				strictRange = true,
				maximumFallDistanceFromOrignalPoint = maximumFallDistanceFromOrignalPoint,
				attemptsBeforeGivingUp = 250,
				tilesToAvoid = tilesToAvoidForSpawn_TeamBasedSpawns,
				tilesToAvoidRange = tilesToAvoidRange,
				specializedConditions = specializedConditions
			});
			if (flag)
			{
				spawnX = (int)(vector.X / 16f);
				spawnY = (int)(vector.Y / 16f);
				return true;
			}
			return false;
		}

		// Token: 0x06002F5E RID: 12126 RVA: 0x005B6970 File Offset: 0x005B4B70
		private static Point GenerateExtraSpawns_GetFallbackSpawn(int iteration, int iterationMax)
		{
			if (ExtraSpawnPointManager.settings.skyblock)
			{
				for (int i = 0; i < ExtraSpawnPointManager._listOfLandmasses.Count; i++)
				{
					LandmassData landmassData = ExtraSpawnPointManager._listOfLandmasses[i];
					if (landmassData.ExtraData == iteration)
					{
						return landmassData.Top.ToPoint();
					}
				}
			}
			float num = ExtraSpawnPointManager.GenerateExtraSpawns_WorldPercentileAvoidWorldSpawnIfNeeded((float)iteration / (float)iterationMax);
			int num2 = (int)((float)Main.maxTilesX * num);
			int num3 = 50;
			int maxY = (int)Main.worldSurface;
			if (!ExtraSpawnPointManager.settings.surface)
			{
				num3 = (int)((float)Main.maxTilesY * 0.5f);
				maxY = Main.UnderworldLayer - 50;
			}
			if (ExtraSpawnPointManager.settings.roundLandmass)
			{
				if (ExtraSpawnPointManager.settings.surface)
				{
					num3 = 50;
					maxY = (int)Main.worldSurface;
				}
				else
				{
					num3 = (int)Main.worldSurface + 100;
					maxY = Main.UnderworldLayer - 50;
				}
			}
			if (ExtraSpawnPointManager.settings.remix)
			{
				num3 = (int)MathHelper.Lerp((float)GenVars.remixSurfaceLayerLow, (float)GenVars.remixMushroomLayerHigh, 0.5f);
				maxY = GenVars.remixMushroomLayerHigh - 50;
			}
			int num4 = num3;
			Tile tile = Main.tile[num2, num4];
			bool flag = !tile.active() || (!Main.tileDungeon[(int)tile.type] && tile.type != 226);
			while (!flag)
			{
				num4--;
				tile = Main.tile[num2, num4];
				flag = (!tile.active() || (!Main.tileDungeon[(int)tile.type] && tile.type != 226));
				if (num4 <= 50)
				{
					break;
				}
			}
			num4 = ExtraSpawnPointManager.GenerateExtraSpawns_IterateDownToFloor(num2, num4, maxY);
			return new Point(num2, num4);
		}

		// Token: 0x06002F5F RID: 12127 RVA: 0x005B6B14 File Offset: 0x005B4D14
		private static float GenerateExtraSpawns_WorldPercentileAvoidWorldSpawnIfNeeded(float currentPercentile)
		{
			if (!ExtraSpawnPointManager.settings.surface && !ExtraSpawnPointManager.settings.remix)
			{
				return currentPercentile;
			}
			float num = 0.1f;
			if (currentPercentile < 0.5f)
			{
				return Utils.Remap(currentPercentile, 0f, 0.5f, 0f, 0.5f - num, true);
			}
			return Utils.Remap(currentPercentile, 0.5f, 1f, 0.5f + num, 1f, true);
		}

		// Token: 0x06002F60 RID: 12128 RVA: 0x005B6B84 File Offset: 0x005B4D84
		private static int GenerateExtraSpawns_IterateDownToFloor(int spawnX, int spawnY, int maxY)
		{
			if (spawnY > Main.maxTilesY - 5)
			{
				spawnY = Main.maxTilesY - 5;
			}
			else if (spawnY < 5)
			{
				spawnY = 5;
			}
			if (maxY <= spawnY)
			{
				return spawnY;
			}
			bool extraLiquid = ExtraSpawnPointManager.settings.extraLiquid;
			int num = spawnY;
			while (num < maxY && num < Main.maxTilesY)
			{
				Tile tile = Main.tile[spawnX, num];
				if (tile.active() && (extraLiquid || tile.liquid <= 0) && (tile.type < 0 || Main.tileSolid[(int)tile.type]) && (!ExtraSpawnPointManager.settings.remix || (tile.type != 195 && tile.type != 474)))
				{
					return num;
				}
				num++;
			}
			return spawnY;
		}

		// Token: 0x06002F61 RID: 12129 RVA: 0x005B6C34 File Offset: 0x005B4E34
		public static void PrepareExtraSpawns()
		{
			ExtraSpawnPointManager.GenerateExtraSpawns_Setup();
			for (int i = 1; i < ExtraSpawnPointManager.extraSpawnPoints.Length; i++)
			{
				Point point = ExtraSpawnPointManager.extraSpawnPoints[i];
				if ((double)point.Y >= Main.worldSurface && point.Y < Main.UnderworldLayer)
				{
					WorldGen.DoAdditionalChangesAroundSpawnIfNeeded(point.X, point.Y);
				}
			}
		}

		// Token: 0x06002F62 RID: 12130 RVA: 0x005B6C90 File Offset: 0x005B4E90
		public static void Clear()
		{
			ExtraSpawnPointManager.extraSpawnPoints = new Point[0];
			ExtraSpawnPointManager.settings = default(ExtraSpawnSettings);
			ExtraSpawnPointManager._listOfLandmasses.Clear();
		}

		// Token: 0x06002F63 RID: 12131 RVA: 0x005B6CB4 File Offset: 0x005B4EB4
		public static void Read(BinaryReader reader, bool networking = false)
		{
			byte b = reader.ReadByte();
			ExtraSpawnPointManager.extraSpawnPoints = new Point[(int)b];
			for (int i = 0; i < (int)b; i++)
			{
				int x = (int)reader.ReadInt16();
				int y = (int)reader.ReadInt16();
				ExtraSpawnPointManager.extraSpawnPoints[i] = new Point(x, y);
			}
		}

		// Token: 0x06002F64 RID: 12132 RVA: 0x005B6D00 File Offset: 0x005B4F00
		public static void Write(BinaryWriter writer, bool networking = false)
		{
			writer.Write((byte)ExtraSpawnPointManager.extraSpawnPoints.Length);
			for (int i = 0; i < ExtraSpawnPointManager.extraSpawnPoints.Length; i++)
			{
				writer.Write((short)ExtraSpawnPointManager.extraSpawnPoints[i].X);
				writer.Write((short)ExtraSpawnPointManager.extraSpawnPoints[i].Y);
			}
		}

		// Token: 0x04005FEF RID: 24559
		public static Point[] extraSpawnPoints = new Point[0];

		// Token: 0x04005FF0 RID: 24560
		public static ExtraSpawnSettings settings = default(ExtraSpawnSettings);

		// Token: 0x04005FF1 RID: 24561
		private static List<LandmassData> _listOfLandmasses = new List<LandmassData>();
	}
}

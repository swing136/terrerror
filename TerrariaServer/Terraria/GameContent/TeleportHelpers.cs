using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent
{
	// Token: 0x0200055A RID: 1370
	public class TeleportHelpers
	{
		// Token: 0x06003146 RID: 12614 RVA: 0x005C453C File Offset: 0x005C273C
		public static bool FindClosestTeleportSpotNoSpace(Player player, out Vector2 resultPosition)
		{
			bool result = false;
			resultPosition = player.position;
			player.velocity = Vector2.Zero;
			Vector2 value = new Vector2((float)player.width * 0.5f, (float)player.height);
			Vector2 bottom = player.Bottom;
			Point point = bottom.ToTileCoordinates();
			int num = point.X - 25;
			int num2 = point.X + 25;
			int num3 = point.Y - 25;
			int num4 = point.Y + 25;
			num = Utils.Clamp<int>(num, 40, Main.maxTilesX - 40);
			num2 = Utils.Clamp<int>(num2, 40, Main.maxTilesX - 40);
			num3 = Utils.Clamp<int>(num3, 40, Main.maxTilesY - 40);
			num4 = Utils.Clamp<int>(num4, 40, Main.maxTilesY - 40);
			float num5 = float.MaxValue;
			for (int i = num; i < num2; i++)
			{
				for (int j = num3; j < num4; j++)
				{
					Vector2 vector = new Vector2((float)(i * 16 + 8), (float)(j * 16 + 15)) - value;
					Tile tile = Main.tile[i, j];
					Tile tile2 = Main.tile[i, j + 1];
					bool flag = WorldGen.SolidOrSlopedTile(tile, false) || tile.liquid > 0;
					bool flag2 = WorldGen.SolidOrSlopedTile(tile2, false) && tile2.liquid == 0;
					if (!TeleportHelpers.TileIsDangerous(i, j, player) && !flag && flag2 && !Collision.LavaCollision(vector, player.width, player.height) && !Collision.AnyHurtingTiles(vector, player.width, player.height) && !Collision.SolidCollision(vector, player.width, player.height))
					{
						float num6 = (vector - bottom).Length();
						if (num6 < num5)
						{
							resultPosition = vector;
							num5 = num6;
							result = true;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06003147 RID: 12615 RVA: 0x005C4728 File Offset: 0x005C2928
		public static bool RequestMagicConchTeleportPosition(Player player, int crawlOffsetX, bool rightOcean, out Point landingPoint)
		{
			landingPoint = default(Point);
			int num = 40;
			int num2 = 50;
			int num3 = 0;
			int x = rightOcean ? (Main.maxTilesX - num) : num;
			int y = num2;
			int num4 = (int)Main.worldSurface - num3;
			Point point = new Point(x, y);
			int num5 = 1;
			int num6 = -1;
			int num7 = 1;
			int num8 = 0;
			int num9 = 5000;
			Vector2 value = new Vector2((float)player.width * 0.5f, (float)player.height);
			int num10 = 40;
			bool flag = WorldGen.SolidOrSlopedTile(Main.tile[point.X, point.Y], true);
			int num11 = 0;
			int num12 = 400;
			if (WorldGen.Skyblock.lowTiles)
			{
				num9 = num12 * ((int)Main.worldSurface - 10);
			}
			while (num8 < num9 && num11 < num12)
			{
				num8++;
				Tile tile = Main.tile[point.X, point.Y];
				Tile tile2 = Main.tile[point.X, point.Y + num7];
				bool flag2 = WorldGen.SolidOrSlopedTile(tile, true) || tile.liquid > 0;
				bool flag3 = WorldGen.SolidOrSlopedTile(tile2, true) || tile2.liquid > 0;
				if (!flag2 && !flag3)
				{
					Tile tile3 = Main.tile[point.X - 1, point.Y];
					Tile tile4 = Main.tile[point.X + 1, point.Y];
					Tile tile5 = Main.tile[point.X - 1, point.Y + num7];
					Tile tile6 = Main.tile[point.X + 1, point.Y + num7];
					bool flag4 = WorldGen.SolidOrSlopedTile(tile3, true) || tile3.liquid > 0;
					bool flag5 = WorldGen.SolidOrSlopedTile(tile4, true) || tile4.liquid > 0;
					bool flag6 = WorldGen.SolidOrSlopedTile(tile5, true) || tile5.liquid > 0;
					bool flag7 = WorldGen.SolidOrSlopedTile(tile6, true) || tile6.liquid > 0;
					if (!flag4 && !flag5 && !flag6 && !flag7)
					{
						point.Y += num5;
						if (WorldGen.Skyblock.lowTiles && point.Y >= num4)
						{
							point.Y = y;
							point.X += crawlOffsetX;
							num11++;
							continue;
						}
						continue;
					}
				}
				if (TeleportHelpers.IsInSolidTilesExtended(new Vector2((float)(point.X * 16 + 8), (float)(point.Y * 16 + 15)) - value, player.velocity, player.width, player.height, (int)player.gravDir))
				{
					if (flag)
					{
						point.Y += num5;
					}
					else
					{
						point.Y += num6;
					}
				}
				else if (flag2)
				{
					if (flag)
					{
						point.Y += num5;
					}
					else
					{
						point.Y += num6;
					}
				}
				else
				{
					flag = false;
					if (!TeleportHelpers.IsInSolidTilesExtended(new Vector2((float)(point.X * 16 + 8), (float)(point.Y * 16 + 15 + 16)) - value, player.velocity, player.width, player.height, (int)player.gravDir) && !flag3 && (double)point.Y < Main.worldSurface)
					{
						point.Y += num5;
						if (WorldGen.Skyblock.lowTiles && point.Y >= num4)
						{
							point.Y = y;
							point.X += crawlOffsetX;
							num11++;
						}
					}
					else if (tile2.liquid > 0 && !WorldGen.SolidOrSlopedTile(point.X, point.Y + num7, true))
					{
						point.X += crawlOffsetX;
						num11++;
					}
					else if (TeleportHelpers.TileIsDangerous(point.X - crawlOffsetX, point.Y, player) || TeleportHelpers.TileIsDangerous(point.X, point.Y, player))
					{
						point.X += crawlOffsetX;
						num11++;
					}
					else if (TeleportHelpers.TileIsDangerous(point.X - crawlOffsetX, point.Y + num7, player) || TeleportHelpers.TileIsDangerous(point.X, point.Y + num7, player))
					{
						point.X += crawlOffsetX;
						num11++;
					}
					else if (point.Y < num10)
					{
						point.Y += num5;
					}
					else
					{
						if (!WorldGen.Skyblock.lowTiles && !WorldGen.SolidOrSlopedTile(point.X, point.Y + num7, true))
						{
							point.X += crawlOffsetX;
							num11++;
							break;
						}
						break;
					}
				}
			}
			if (num8 == num9 || num11 >= num12)
			{
				return false;
			}
			if (!WorldGen.InWorld(point.X, point.Y, 40))
			{
				return false;
			}
			int num13 = 20;
			if (WorldGen.Skyblock.lowTiles)
			{
				num13 = 10;
			}
			bool flag8 = false;
			Tile tile7 = Main.tile[point.X, point.Y];
			if (WorldGen.SolidOrSlopedTile(tile7, true) || tile7.liquid > 0)
			{
				flag8 = true;
			}
			if (!flag8)
			{
				for (int i = 0; i < num13; i++)
				{
					int num14 = point.Y + i;
					Tile tile8 = Main.tile[point.X, num14];
					if (WorldGen.SolidOrSlopedTile(tile8, true) || tile8.liquid > 0)
					{
						flag8 = true;
						point.Y += Math.Max(0, i - 1);
						break;
					}
				}
			}
			if (WorldGen.Skyblock.lowTiles)
			{
				if (!flag8)
				{
					for (int j = 0; j < num13; j++)
					{
						int num15 = point.Y + j;
						Tile tile9 = Main.tile[point.X - 1, num15];
						if (WorldGen.SolidOrSlopedTile(tile9, true) || tile9.liquid > 0)
						{
							flag8 = true;
							point.X--;
							point.Y += Math.Max(0, j - 1);
							break;
						}
					}
				}
				if (!flag8)
				{
					for (int k = 0; k < num13; k++)
					{
						int num16 = point.Y + k;
						Tile tile10 = Main.tile[point.X + 1, num16];
						if (WorldGen.SolidOrSlopedTile(tile10, true) || tile10.liquid > 0)
						{
							flag8 = true;
							point.X++;
							point.Y += Math.Max(0, k - 1);
							break;
						}
					}
				}
			}
			if (!flag8)
			{
				return false;
			}
			landingPoint = point;
			return true;
		}

		// Token: 0x06003148 RID: 12616 RVA: 0x005C4DB4 File Offset: 0x005C2FB4
		private static bool TileIsDangerous(int x, int y, Player player)
		{
			Tile tile = Main.tile[x, y];
			return (tile.liquid > 0 && tile.lava()) || (tile.wall == 87 && (double)y > Main.worldSurface && !NPC.downedPlantBoss) || (Main.wallDungeon[(int)tile.wall] && (double)y > Main.worldSurface && !NPC.downedBoss3) || (tile.active() && Collision.CanTileHurt(tile.type, x, y, player));
		}

		// Token: 0x06003149 RID: 12617 RVA: 0x005C4E38 File Offset: 0x005C3038
		private static bool IsInSolidTilesExtended(Vector2 testPosition, Vector2 playerVelocity, int width, int height, int gravDir)
		{
			if (Collision.LavaCollision(testPosition, width, height))
			{
				return true;
			}
			if (Collision.AnyHurtingTiles(testPosition, width, height))
			{
				return true;
			}
			if (Collision.SolidCollision(testPosition, width, height))
			{
				return true;
			}
			Vector2 vector = Vector2.UnitX * 16f;
			if (Collision.TileCollision(testPosition - vector, vector, width, height, true, true, gravDir, false, false, true) != vector)
			{
				return true;
			}
			vector = -Vector2.UnitX * 16f;
			if (Collision.TileCollision(testPosition - vector, vector, width, height, true, true, gravDir, false, false, true) != vector)
			{
				return true;
			}
			vector = Vector2.UnitY * 16f;
			if (Collision.TileCollision(testPosition - vector, vector, width, height, true, true, gravDir, false, false, true) != vector)
			{
				return true;
			}
			vector = -Vector2.UnitY * 16f;
			return Collision.TileCollision(testPosition - vector, vector, width, height, true, true, gravDir, false, false, true) != vector;
		}
	}
}

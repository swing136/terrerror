using System;
using Microsoft.Xna.Framework;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.Graphics.Shaders;
using Terraria.ID;

namespace Terraria
{
	// Token: 0x0200002D RID: 45
	public static class DelegateMethods
	{
		// Token: 0x06000162 RID: 354 RVA: 0x00017F6D File Offset: 0x0001616D
		public static Color ColorLerp_BlackToWhite(float percent)
		{
			return Color.Lerp(Color.Black, Color.White, percent);
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00017F7F File Offset: 0x0001617F
		public static Color ColorLerp_HSL_H(float percent)
		{
			return Main.hslToRgb(percent, 1f, 0.5f, byte.MaxValue);
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00017F96 File Offset: 0x00016196
		public static Color ColorLerp_HSL_S(float percent)
		{
			return Main.hslToRgb(DelegateMethods.v3_1.X, percent, DelegateMethods.v3_1.Z, byte.MaxValue);
		}

		// Token: 0x06000165 RID: 357 RVA: 0x00017FB7 File Offset: 0x000161B7
		public static Color ColorLerp_HSL_L(float percent)
		{
			return Main.hslToRgb(DelegateMethods.v3_1.X, DelegateMethods.v3_1.Y, 0.15f + 0.85f * percent, byte.MaxValue);
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00017FE4 File Offset: 0x000161E4
		public static Color ColorLerp_HSL_O(float percent)
		{
			return Color.Lerp(Color.White, Main.hslToRgb(DelegateMethods.v3_1.X, DelegateMethods.v3_1.Y, DelegateMethods.v3_1.Z, byte.MaxValue), percent);
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00018019 File Offset: 0x00016219
		public static bool SpreadIceBlocksOverWater(int x, int y)
		{
			return DelegateMethods.SpreadTile(x, y, 161, 80, false, 0);
		}

		// Token: 0x06000168 RID: 360 RVA: 0x0001802B File Offset: 0x0001622B
		public static bool SpreadDirt(int x, int y)
		{
			return DelegateMethods.SpreadTile(x, y, 0, 0, false, -1);
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00018038 File Offset: 0x00016238
		public static bool SpreadPoopPyramid(int x, int y)
		{
			return DelegateMethods.SpreadTile(x, y, 666, 322, true, -1);
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00018050 File Offset: 0x00016250
		public static bool SpreadTile(int x, int y, int tileType, int dustType, bool pyramidShape = false, int overLiquidType = -1)
		{
			float num = Math.Max(0.1f, DelegateMethods.f_1);
			if (pyramidShape)
			{
				float num2 = num;
				float num3 = DelegateMethods.v2_1.Y + num / 2f;
				float num4 = Math.Abs((float)y - num3) / num;
				num2 *= 1f - num4;
				if (Math.Abs((float)x - DelegateMethods.v2_1.X) > num2 || Math.Abs((float)y - DelegateMethods.v2_1.Y) > num)
				{
					return false;
				}
			}
			else if (Vector2.Distance(DelegateMethods.v2_1, new Vector2((float)x, (float)y)) > num)
			{
				return false;
			}
			if (overLiquidType >= 0 && (Main.tile[x, y].liquid == 0 || (int)Main.tile[x, y].liquidType() != overLiquidType))
			{
				return !WorldGen.SolidTile(x, y, false) || (int)Main.tile[x, y].type == tileType;
			}
			WorldGen.TryKillingReplaceableTile(x, y, tileType);
			if (WorldGen.PlaceTile(x, y, tileType, false, false, -1, 0))
			{
				if (overLiquidType >= 0)
				{
					Main.tile[x, y].Clear(TileDataType.Liquid);
					WorldGen.SquareTileFrame(x, y, false);
					if (Main.netMode != 0)
					{
						NetMessage.sendWater(x, y);
					}
					else
					{
						Liquid.AddWater(x, y);
					}
				}
				if (Main.netMode != 0)
				{
					NetMessage.SendData(17, -1, -1, null, 1, (float)x, (float)y, (float)tileType, 0, 0, 0);
				}
				Vector2 position = new Vector2((float)(x * 16), (float)(y * 16));
				for (int i = 0; i < 3; i++)
				{
					Dust dust = Dust.NewDustDirect(position, 16, 16, dustType, 0f, 0f, 100, Color.Transparent, 2.2f);
					dust.noGravity = true;
					dust.velocity.Y = dust.velocity.Y - 1.2f;
					dust.velocity *= 4f;
					Dust dust2 = Dust.NewDustDirect(position, 16, 16, dustType, 0f, 0f, 100, Color.Transparent, 1.3f);
					dust2.velocity.Y = dust2.velocity.Y - 1.2f;
					dust2.velocity *= 2f;
				}
				int num5 = y + 1;
				if (Main.tile[x, num5] != null && !TileID.Sets.Platforms[(int)Main.tile[x, num5].type] && (Main.tile[x, num5].topSlope() || Main.tile[x, num5].halfBrick()))
				{
					WorldGen.SlopeTile(x, num5, 0, false, true);
					if (Main.netMode != 0)
					{
						NetMessage.SendData(17, -1, -1, null, 14, (float)x, (float)num5, 0f, 0, 0, 0);
					}
				}
				num5 = y - 1;
				if (Main.tile[x, num5] != null && !TileID.Sets.Platforms[(int)Main.tile[x, num5].type] && Main.tile[x, num5].bottomSlope())
				{
					WorldGen.SlopeTile(x, num5, 0, false, true);
					if (Main.netMode != 0)
					{
						NetMessage.SendData(17, -1, -1, null, 14, (float)x, (float)num5, 0f, 0, 0, 0);
					}
				}
				for (int j = x - 1; j <= x + 1; j++)
				{
					for (int k = y - 1; k <= y + 1; k++)
					{
						Tile tile = Main.tile[j, k];
						if (tile.active() && tileType != (int)tile.type && (tile.type == 2 || tile.type == 23 || tile.type == 60 || tile.type == 70 || tile.type == 109 || tile.type == 199 || tile.type == 477 || tile.type == 492))
						{
							bool flag = true;
							for (int l = j - 1; l <= j + 1; l++)
							{
								for (int m = k - 1; m <= k + 1; m++)
								{
									if (!WorldGen.SolidTile(l, m, false))
									{
										flag = false;
									}
								}
							}
							if (flag)
							{
								WorldGen.KillTile(j, k, true, false, false);
								if (Main.netMode != 0)
								{
									NetMessage.SendData(17, -1, -1, null, 0, (float)j, (float)k, 1f, 0, 0, 0);
								}
							}
						}
					}
				}
				return true;
			}
			if (overLiquidType >= 0 && !Collision.EmptyTile(x, y, true))
			{
				return true;
			}
			Tile tile2 = Main.tile[x, y];
			return tile2 != null && tile2.type >= 0 && tile2.type < TileID.Count && (!Main.tileSolid[(int)tile2.type] || TileID.Sets.Platforms[(int)tile2.type] || tile2.type == 380);
		}

		// Token: 0x0600016B RID: 363 RVA: 0x000184F4 File Offset: 0x000166F4
		public static bool SpreadWater(int x, int y)
		{
			if (Vector2.Distance(DelegateMethods.v2_1, new Vector2((float)x, (float)y)) > DelegateMethods.f_1)
			{
				return false;
			}
			if (WorldGen.PlaceLiquid(x, y, 0, 255))
			{
				Vector2 position = new Vector2((float)(x * 16), (float)(y * 16));
				int type = Dust.dustWater();
				for (int i = 0; i < 3; i++)
				{
					Dust dust = Dust.NewDustDirect(position, 16, 16, type, 0f, 0f, 100, Color.Transparent, 2.2f);
					dust.noGravity = true;
					dust.velocity.Y = dust.velocity.Y - 1.2f;
					dust.velocity *= 7f;
					Dust dust2 = Dust.NewDustDirect(position, 16, 16, type, 0f, 0f, 100, Color.Transparent, 1.3f);
					dust2.velocity.Y = dust2.velocity.Y - 1.2f;
					dust2.velocity *= 4f;
				}
				return true;
			}
			return false;
		}

		// Token: 0x0600016C RID: 364 RVA: 0x000185F8 File Offset: 0x000167F8
		public static bool SpreadHoney(int x, int y)
		{
			if (Vector2.Distance(DelegateMethods.v2_1, new Vector2((float)x, (float)y)) > DelegateMethods.f_1)
			{
				return false;
			}
			if (WorldGen.PlaceLiquid(x, y, 2, 255))
			{
				Vector2 position = new Vector2((float)(x * 16), (float)(y * 16));
				int type = 152;
				for (int i = 0; i < 3; i++)
				{
					Dust dust = Dust.NewDustDirect(position, 16, 16, type, 0f, 0f, 100, Color.Transparent, 2.2f);
					dust.velocity.Y = dust.velocity.Y - 1.2f;
					dust.velocity *= 7f;
					Dust dust2 = Dust.NewDustDirect(position, 16, 16, type, 0f, 0f, 100, Color.Transparent, 1.3f);
					dust2.velocity.Y = dust2.velocity.Y - 1.2f;
					dust2.velocity *= 4f;
				}
				return true;
			}
			return false;
		}

		// Token: 0x0600016D RID: 365 RVA: 0x000186F4 File Offset: 0x000168F4
		public static bool SpreadLava(int x, int y)
		{
			if (Vector2.Distance(DelegateMethods.v2_1, new Vector2((float)x, (float)y)) > DelegateMethods.f_1)
			{
				return false;
			}
			if (WorldGen.PlaceLiquid(x, y, 1, 255))
			{
				Vector2 position = new Vector2((float)(x * 16), (float)(y * 16));
				int type = 35;
				for (int i = 0; i < 3; i++)
				{
					Dust.NewDustDirect(position, 16, 16, type, 0f, 0f, 100, Color.Transparent, 1.2f).velocity *= 7f;
					Dust.NewDustDirect(position, 16, 16, type, 0f, 0f, 100, Color.Transparent, 0.8f).velocity *= 4f;
				}
				return true;
			}
			return false;
		}

		// Token: 0x0600016E RID: 366 RVA: 0x000187C0 File Offset: 0x000169C0
		public static bool SpreadDry(int x, int y)
		{
			if (Vector2.Distance(DelegateMethods.v2_1, new Vector2((float)x, (float)y)) > DelegateMethods.f_1)
			{
				return false;
			}
			if (WorldGen.EmptyLiquid(x, y))
			{
				Vector2 position = new Vector2((float)(x * 16), (float)(y * 16));
				int type = 31;
				for (int i = 0; i < 3; i++)
				{
					Dust dust = Dust.NewDustDirect(position, 16, 16, type, 0f, 0f, 100, Color.Transparent, 1.2f);
					dust.noGravity = true;
					dust.velocity *= 7f;
					Dust.NewDustDirect(position, 16, 16, type, 0f, 0f, 100, Color.Transparent, 0.8f).velocity *= 4f;
				}
				return true;
			}
			return false;
		}

		// Token: 0x0600016F RID: 367 RVA: 0x0001888C File Offset: 0x00016A8C
		public static bool SpreadTest(int x, int y)
		{
			Tile tile = Main.tile[x, y];
			if (WorldGen.SolidTile(x, y, false) || tile.wall != 0)
			{
				tile.active();
				return false;
			}
			return true;
		}

		// Token: 0x06000170 RID: 368 RVA: 0x000188C4 File Offset: 0x00016AC4
		public static bool TestDust(int x, int y)
		{
			if (x < 0 || x >= Main.maxTilesX || y < 0 || y >= Main.maxTilesY)
			{
				return false;
			}
			int num = Dust.NewDust(new Vector2((float)x, (float)y) * 16f + new Vector2(8f), 0, 0, 6, 0f, 0f, 0, default(Color), 1f);
			Main.dust[num].noGravity = true;
			Main.dust[num].noLight = true;
			return true;
		}

		// Token: 0x06000171 RID: 369 RVA: 0x0001894C File Offset: 0x00016B4C
		public static bool CastLight(int x, int y)
		{
			if (x < 0 || x >= Main.maxTilesX || y < 0 || y >= Main.maxTilesY)
			{
				return false;
			}
			if (Main.tile[x, y] == null)
			{
				return false;
			}
			Lighting.AddLight(x, y, DelegateMethods.v3_1.X, DelegateMethods.v3_1.Y, DelegateMethods.v3_1.Z);
			return true;
		}

		// Token: 0x06000172 RID: 370 RVA: 0x000189AC File Offset: 0x00016BAC
		public static bool CastLightOpen(int x, int y)
		{
			if (x < 0 || x >= Main.maxTilesX || y < 0 || y >= Main.maxTilesY)
			{
				return false;
			}
			if (Main.tile[x, y] == null)
			{
				return false;
			}
			if (!Main.tile[x, y].active() || Main.tile[x, y].inActive() || Main.tileSolidTop[(int)Main.tile[x, y].type] || !Main.tileSolid[(int)Main.tile[x, y].type])
			{
				Lighting.AddLight(x, y, DelegateMethods.v3_1.X, DelegateMethods.v3_1.Y, DelegateMethods.v3_1.Z);
			}
			return true;
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00018A64 File Offset: 0x00016C64
		public static bool CheckStopForSolids(int x, int y)
		{
			if (x < 0 || x >= Main.maxTilesX || y < 0 || y >= Main.maxTilesY)
			{
				return false;
			}
			if (Main.tile[x, y] == null)
			{
				return false;
			}
			if (Main.tile[x, y].active() && !Main.tile[x, y].inActive() && !Main.tileSolidTop[(int)Main.tile[x, y].type] && Main.tileSolid[(int)Main.tile[x, y].type])
			{
				DelegateMethods.CheckResultOut = true;
				return false;
			}
			return true;
		}

		// Token: 0x06000174 RID: 372 RVA: 0x00018AFC File Offset: 0x00016CFC
		public static bool CastLightOpen_StopForSolids_ScaleWithDistance(int x, int y)
		{
			if (x < 0 || x >= Main.maxTilesX || y < 0 || y >= Main.maxTilesY)
			{
				return false;
			}
			if (Main.tile[x, y] == null)
			{
				return false;
			}
			if (!Main.tile[x, y].active() || Main.tile[x, y].inActive() || Main.tileSolidTop[(int)Main.tile[x, y].type] || !Main.tileSolid[(int)Main.tile[x, y].type])
			{
				Vector3 vector = DelegateMethods.v3_1;
				Vector2 value = new Vector2((float)x, (float)y);
				float num = Vector2.Distance(DelegateMethods.v2_1, value);
				vector *= MathHelper.Lerp(0.65f, 1f, num / DelegateMethods.f_1);
				Lighting.AddLight(x, y, vector.X, vector.Y, vector.Z);
				return true;
			}
			return false;
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00018BE4 File Offset: 0x00016DE4
		public static bool CastLightOpen_StopForSolids(int x, int y)
		{
			if (x < 0 || x >= Main.maxTilesX || y < 0 || y >= Main.maxTilesY)
			{
				return false;
			}
			if (Main.tile[x, y] == null)
			{
				return false;
			}
			if (!Main.tile[x, y].active() || Main.tile[x, y].inActive() || Main.tileSolidTop[(int)Main.tile[x, y].type] || !Main.tileSolid[(int)Main.tile[x, y].type])
			{
				Vector3 vector = DelegateMethods.v3_1;
				new Vector2((float)x, (float)y);
				Lighting.AddLight(x, y, vector.X, vector.Y, vector.Z);
				return true;
			}
			return false;
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00018CA4 File Offset: 0x00016EA4
		public static bool SpreadLightOpen_StopForSolids(int x, int y)
		{
			if (Vector2.Distance(DelegateMethods.v2_1, new Vector2((float)x, (float)y)) > DelegateMethods.f_1)
			{
				return false;
			}
			Tile tile = Main.tile[x, y];
			if (tile == null || tile.active() || tile.inActive() || Main.tileSolidTop[(int)tile.type] || !Main.tileSolid[(int)tile.type])
			{
				Vector3 vector = DelegateMethods.v3_1;
				new Vector2((float)x, (float)y);
				Lighting.AddLight(x, y, vector.X, vector.Y, vector.Z);
				return true;
			}
			return false;
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00018D38 File Offset: 0x00016F38
		public static bool EmitGolfCartDust_StopForSolids(int x, int y)
		{
			if (x < 0 || x >= Main.maxTilesX || y < 0 || y >= Main.maxTilesY)
			{
				return false;
			}
			if (Main.tile[x, y] == null)
			{
				return false;
			}
			if (!Main.tile[x, y].active() || Main.tile[x, y].inActive() || Main.tileSolidTop[(int)Main.tile[x, y].type] || !Main.tileSolid[(int)Main.tile[x, y].type])
			{
				Dust.NewDustPerfect(new Vector2((float)(x * 16 + 8), (float)(y * 16 + 8)), 260, new Vector2?(Vector2.UnitY * -0.2f), 0, default(Color), 1f);
				return true;
			}
			return false;
		}

		// Token: 0x06000178 RID: 376 RVA: 0x00018E10 File Offset: 0x00017010
		public static bool NotSolidOrPlatforms(int x, int y)
		{
			Tile tile = Main.tile[x, y];
			return tile != null && (!tile.active() || (!Main.tileSolid[(int)tile.type] && !TileID.Sets.Platforms[(int)tile.type]));
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00018E58 File Offset: 0x00017058
		public static bool NotDoorStand(int x, int y)
		{
			return Main.tile[x, y] == null || !Main.tile[x, y].active() || Main.tile[x, y].type != 11 || (Main.tile[x, y].frameX >= 18 && Main.tile[x, y].frameX < 54);
		}

		// Token: 0x0600017A RID: 378 RVA: 0x00018ECC File Offset: 0x000170CC
		public static bool CutTiles(int x, int y)
		{
			if (!WorldGen.InWorld(x, y, 1))
			{
				return false;
			}
			if (Main.tile[x, y] == null)
			{
				return false;
			}
			if (!Main.tileCut[(int)Main.tile[x, y].type])
			{
				return true;
			}
			if (DelegateMethods.tileCutIgnore[(int)Main.tile[x, y].type])
			{
				return true;
			}
			if (WorldGen.CanCutTile(x, y, DelegateMethods.tilecut_0))
			{
				WorldGen.KillTile(x, y, false, false, false);
				if (Main.netMode != 0)
				{
					NetMessage.SendData(17, -1, -1, null, 0, (float)x, (float)y, 0f, 0, 0, 0);
				}
			}
			return true;
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00018F64 File Offset: 0x00017164
		public static bool SearchAvoidedByNPCs(int x, int y)
		{
			return WorldGen.InWorld(x, y, 1) && Main.tile[x, y] != null && (!Main.tile[x, y].active() || !TileID.Sets.AvoidedByNPCs[(int)Main.tile[x, y].type]);
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00018FBC File Offset: 0x000171BC
		public static void RainbowLaserDraw(int stage, Vector2 currentPosition, float distanceLeft, Rectangle lastFrame, out float distCovered, out Rectangle frame, out Vector2 origin, out Color color)
		{
			color = DelegateMethods.c_1;
			if (stage == 0)
			{
				distCovered = 33f;
				frame = new Rectangle(0, 0, 26, 22);
				origin = frame.Size() / 2f;
				return;
			}
			if (stage == 1)
			{
				frame = new Rectangle(0, 25, 26, 28);
				distCovered = (float)frame.Height;
				origin = new Vector2((float)(frame.Width / 2), 0f);
				return;
			}
			if (stage == 2)
			{
				distCovered = 22f;
				frame = new Rectangle(0, 56, 26, 22);
				origin = new Vector2((float)(frame.Width / 2), 1f);
				return;
			}
			distCovered = 9999f;
			frame = Rectangle.Empty;
			origin = Vector2.Zero;
			color = Color.Transparent;
		}

		// Token: 0x0600017D RID: 381 RVA: 0x000190B8 File Offset: 0x000172B8
		public static void TurretLaserDraw(int stage, Vector2 currentPosition, float distanceLeft, Rectangle lastFrame, out float distCovered, out Rectangle frame, out Vector2 origin, out Color color)
		{
			color = DelegateMethods.c_1;
			if (stage == 0)
			{
				distCovered = 32f;
				frame = new Rectangle(0, 0, 22, 20);
				origin = frame.Size() / 2f;
				return;
			}
			if (stage == 1)
			{
				DelegateMethods.i_1++;
				int num = DelegateMethods.i_1 % 5;
				frame = new Rectangle(0, 22 * (num + 1), 22, 20);
				distCovered = (float)(frame.Height - 1);
				origin = new Vector2((float)(frame.Width / 2), 0f);
				return;
			}
			if (stage == 2)
			{
				frame = new Rectangle(0, 154, 22, 30);
				distCovered = (float)frame.Height;
				origin = new Vector2((float)(frame.Width / 2), 1f);
				return;
			}
			distCovered = 9999f;
			frame = Rectangle.Empty;
			origin = Vector2.Zero;
			color = Color.Transparent;
		}

		// Token: 0x0600017E RID: 382 RVA: 0x000191D4 File Offset: 0x000173D4
		public static void LightningLaserDraw(int stage, Vector2 currentPosition, float distanceLeft, Rectangle lastFrame, out float distCovered, out Rectangle frame, out Vector2 origin, out Color color)
		{
			color = DelegateMethods.c_1 * DelegateMethods.f_1;
			if (stage == 0)
			{
				distCovered = 0f;
				frame = new Rectangle(0, 0, 21, 8);
				origin = frame.Size() / 2f;
				return;
			}
			if (stage == 1)
			{
				frame = new Rectangle(0, 8, 21, 6);
				distCovered = (float)frame.Height;
				origin = new Vector2((float)(frame.Width / 2), 0f);
				return;
			}
			if (stage == 2)
			{
				distCovered = 8f;
				frame = new Rectangle(0, 14, 21, 8);
				origin = new Vector2((float)(frame.Width / 2), 2f);
				return;
			}
			distCovered = 9999f;
			frame = Rectangle.Empty;
			origin = Vector2.Zero;
			color = Color.Transparent;
		}

		// Token: 0x0600017F RID: 383 RVA: 0x000192D3 File Offset: 0x000174D3
		public static int CompareYReverse(Point a, Point b)
		{
			return b.Y.CompareTo(a.Y);
		}

		// Token: 0x06000180 RID: 384 RVA: 0x000192E7 File Offset: 0x000174E7
		public static int CompareDrawSorterByYScale(DrawData a, DrawData b)
		{
			return a.scale.Y.CompareTo(b.scale.Y);
		}

		// Token: 0x04000105 RID: 261
		public static Vector3 v3_1 = Vector3.Zero;

		// Token: 0x04000106 RID: 262
		public static Vector2 v2_1 = Vector2.Zero;

		// Token: 0x04000107 RID: 263
		public static float f_1 = 0f;

		// Token: 0x04000108 RID: 264
		public static Color c_1 = Color.Transparent;

		// Token: 0x04000109 RID: 265
		public static int i_1;

		// Token: 0x0400010A RID: 266
		public static bool CheckResultOut;

		// Token: 0x0400010B RID: 267
		public static TileCuttingContext tilecut_0 = TileCuttingContext.Unknown;

		// Token: 0x0400010C RID: 268
		public static bool[] tileCutIgnore = null;

		// Token: 0x0200002E RID: 46
		public static class CharacterPreview
		{
			// Token: 0x06000182 RID: 386 RVA: 0x0001933C File Offset: 0x0001753C
			public static void EtsyPet(Projectile proj, bool walking)
			{
				DelegateMethods.CharacterPreview.Float(proj, walking);
				if (walking)
				{
					float num = (float)Main.timeForVisualEffects % 90f / 90f;
					proj.localAI[1] = 6.2831855f * num;
					return;
				}
				proj.localAI[1] = 0f;
			}

			// Token: 0x06000183 RID: 387 RVA: 0x00019384 File Offset: 0x00017584
			public static void CompanionCubePet(Projectile proj, bool walking)
			{
				if (walking)
				{
					float num = (float)Main.timeForVisualEffects % 120f;
					int num2 = (int)(num / 30f);
					float percent = num % 30f / 30f;
					float num3 = Utils.MultiLerp(percent, new float[]
					{
						0f,
						0f,
						16f,
						20f,
						20f,
						16f,
						0f,
						0f
					});
					float num4 = Utils.MultiLerp(percent, new float[]
					{
						0f,
						0f,
						0.2f,
						0.5f,
						0.75f,
						0.8f,
						1f,
						1f
					});
					proj.position.Y = proj.position.Y - num3;
					proj.rotation = (float)num2 * 1.5707964f + num4 * 1.5707964f;
					return;
				}
				proj.rotation = 0f;
			}

			// Token: 0x06000184 RID: 388 RVA: 0x00019418 File Offset: 0x00017618
			public static void BerniePet(Projectile proj, bool walking)
			{
				if (walking)
				{
					proj.position.X = proj.position.X + 6f;
				}
			}

			// Token: 0x06000185 RID: 389 RVA: 0x00019434 File Offset: 0x00017634
			public static void SlimePet(Projectile proj, bool walking)
			{
				if (walking)
				{
					float percent = (float)Main.timeForVisualEffects % 30f / 30f;
					proj.position.Y = proj.position.Y - Utils.MultiLerp(percent, new float[]
					{
						0f,
						0f,
						16f,
						20f,
						20f,
						16f,
						0f,
						0f
					});
				}
			}

			// Token: 0x06000186 RID: 390 RVA: 0x00019480 File Offset: 0x00017680
			public static void WormPet(Projectile proj, bool walking)
			{
				float num = -0.3985988f;
				Vector2 vector = (Vector2.UnitY * 2f).RotatedBy((double)num, default(Vector2));
				Vector2 vector2 = proj.position;
				int num2 = proj.oldPos.Length;
				if (proj.type == 893)
				{
					num2 = proj.oldPos.Length - 30;
				}
				for (int i = 0; i < proj.oldPos.Length; i++)
				{
					vector2 -= vector;
					if (i < num2)
					{
						proj.oldPos[i] = vector2;
					}
					else if (i > 0)
					{
						proj.oldPos[i] = proj.oldPos[i - 1];
					}
					vector = vector.RotatedBy(-0.05235987901687622, default(Vector2));
				}
				proj.rotation = vector.ToRotation() + 0.31415927f + 3.1415927f;
				if (proj.type == 887)
				{
					proj.rotation += 0.3926991f;
				}
				if (proj.type == 893)
				{
					proj.rotation += 1.5707964f;
				}
			}

			// Token: 0x06000187 RID: 391 RVA: 0x000195A2 File Offset: 0x000177A2
			public static void FloatAndSpinWhenWalking(Projectile proj, bool walking)
			{
				DelegateMethods.CharacterPreview.Float(proj, walking);
				if (walking)
				{
					proj.rotation = 6.2831855f * ((float)Main.timeForVisualEffects % 20f / 20f);
					return;
				}
				proj.rotation = 0f;
			}

			// Token: 0x06000188 RID: 392 RVA: 0x000195D8 File Offset: 0x000177D8
			public static void FloatAndRotateForwardWhenWalking(Projectile proj, bool walking)
			{
				DelegateMethods.CharacterPreview.Float(proj, walking);
				DelegateMethods.CharacterPreview.RotateForwardWhenWalking(proj, walking);
			}

			// Token: 0x06000189 RID: 393 RVA: 0x000195E8 File Offset: 0x000177E8
			public static void Float(Projectile proj, bool walking)
			{
				float num = 0.5f;
				float num2 = (float)Main.timeForVisualEffects % 60f / 60f;
				proj.position.Y = proj.position.Y + (-num + (float)(Math.Cos((double)(num2 * 6.2831855f * 2f)) * (double)(num * 2f)));
			}

			// Token: 0x0600018A RID: 394 RVA: 0x0001963D File Offset: 0x0001783D
			public static void RotateForwardWhenWalking(Projectile proj, bool walking)
			{
				if (walking)
				{
					proj.rotation = 0.5235988f;
					return;
				}
				proj.rotation = 0f;
			}

			// Token: 0x0600018B RID: 395 RVA: 0x00019659 File Offset: 0x00017859
			public static void SpinWhenWalking(Projectile proj, bool walking)
			{
				if (walking)
				{
					proj.rotation = 6.2831855f * ((float)Main.timeForVisualEffects % 20f / 20f);
					return;
				}
				proj.rotation = 0f;
			}
		}

		// Token: 0x0200002F RID: 47
		public static class Mount
		{
			// Token: 0x0600018C RID: 396 RVA: 0x00019688 File Offset: 0x00017888
			public static Dust BatDashDust(Player player, int currentDustCount, Dust dust)
			{
				if (currentDustCount % 2 == 0)
				{
					dust.active = false;
				}
				else
				{
					dust.position = Main.rand.NextVector2FromRectangle(player.Hitbox);
					dust.scale *= 0.75f;
				}
				return dust;
			}

			// Token: 0x0600018D RID: 397 RVA: 0x000196C1 File Offset: 0x000178C1
			public static bool BatPlayerSize(Player player, out Vector2? size)
			{
				size = new Vector2?(new Vector2(20f, 18f));
				return true;
			}

			// Token: 0x0600018E RID: 398 RVA: 0x000196DE File Offset: 0x000178DE
			public static bool PixiePlayerSize(Player player, out Vector2? size)
			{
				size = new Vector2?(new Vector2(8f, 14f));
				return true;
			}

			// Token: 0x0600018F RID: 399 RVA: 0x00019688 File Offset: 0x00017888
			public static Dust PixieDashDust(Player player, int currentDustCount, Dust dust)
			{
				if (currentDustCount % 2 == 0)
				{
					dust.active = false;
				}
				else
				{
					dust.position = Main.rand.NextVector2FromRectangle(player.Hitbox);
					dust.scale *= 0.75f;
				}
				return dust;
			}

			// Token: 0x06000190 RID: 400 RVA: 0x000196FB File Offset: 0x000178FB
			public static bool RatPlayerSize(Player player, out Vector2? size)
			{
				size = new Vector2?(new Vector2(14f, 14f));
				return true;
			}

			// Token: 0x06000191 RID: 401 RVA: 0x00019718 File Offset: 0x00017918
			public static bool NoPosition(Player player, out Vector2? position)
			{
				position = null;
				return true;
			}

			// Token: 0x06000192 RID: 402 RVA: 0x00019724 File Offset: 0x00017924
			public static bool WolfMouthPosition(Player player, out Vector2? position)
			{
				Vector2 spinningpoint = new Vector2((float)(player.direction * 22), player.gravDir * -6f);
				position = new Vector2?(player.RotatedRelativePoint(player.MountedCenter, false, false, 0) + spinningpoint.RotatedBy((double)player.fullRotation, default(Vector2)));
				return true;
			}

			// Token: 0x06000193 RID: 403 RVA: 0x00019784 File Offset: 0x00017984
			public static bool VelociraptorMouthPosition(Player player, out Vector2? position)
			{
				Vector2 spinningpoint = new Vector2((float)(player.direction * 24), player.gravDir * -12f);
				position = new Vector2?(player.RotatedRelativePoint(player.MountedCenter, false, false, 0) + spinningpoint.RotatedBy((double)player.fullRotation, default(Vector2)));
				return true;
			}
		}

		// Token: 0x02000030 RID: 48
		public static class Minecart
		{
			// Token: 0x06000194 RID: 404 RVA: 0x000197E4 File Offset: 0x000179E4
			public static void Sparks(Vector2 dustPosition)
			{
				dustPosition += new Vector2((float)((Main.rand.Next(2) == 0) ? 13 : -13), 0f).RotatedBy((double)DelegateMethods.Minecart.rotation, default(Vector2));
				int num = Dust.NewDust(dustPosition, 1, 1, 213, (float)Main.rand.Next(-2, 3), (float)Main.rand.Next(-2, 3), 0, default(Color), 1f);
				Main.dust[num].noGravity = true;
				Main.dust[num].fadeIn = Main.dust[num].scale + 1f + 0.01f * (float)Main.rand.Next(0, 51);
				Main.dust[num].noGravity = true;
				Main.dust[num].velocity *= (float)Main.rand.Next(15, 51) * 0.01f;
				Dust dust = Main.dust[num];
				dust.velocity.X = dust.velocity.X * ((float)Main.rand.Next(25, 101) * 0.01f);
				Dust dust2 = Main.dust[num];
				dust2.velocity.Y = dust2.velocity.Y - (float)Main.rand.Next(15, 31) * 0.1f;
				Dust dust3 = Main.dust[num];
				dust3.position.Y = dust3.position.Y - 4f;
				if (Main.rand.Next(3) != 0)
				{
					Main.dust[num].noGravity = false;
					return;
				}
				Main.dust[num].scale *= 0.6f;
			}

			// Token: 0x06000195 RID: 405 RVA: 0x0001997E File Offset: 0x00017B7E
			public static void JumpingSound(Player Player, Vector2 Position, int Width, int Height)
			{
			}

			// Token: 0x06000196 RID: 406 RVA: 0x00019980 File Offset: 0x00017B80
			public static void LandingSound(Player Player, Vector2 Position, int Width, int Height)
			{
				SoundEngine.PlaySound(SoundID.Item53, (int)Position.X + Width / 2, (int)Position.Y + Height / 2, 0f, 1f);
			}

			// Token: 0x06000197 RID: 407 RVA: 0x000199AD File Offset: 0x00017BAD
			public static void BumperSound(Player Player, Vector2 Position, int Width, int Height)
			{
				SoundEngine.PlaySound(SoundID.Item56, (int)Position.X + Width / 2, (int)Position.Y + Height / 2, 0f, 1f);
			}

			// Token: 0x06000198 RID: 408 RVA: 0x000199DC File Offset: 0x00017BDC
			public static void SpawnFartCloud(Player Player, Vector2 Position, int Width, int Height, bool useDelay = true)
			{
				if (useDelay)
				{
					if (Player.fartKartCloudDelay > 0)
					{
						return;
					}
					Player.fartKartCloudDelay = 20;
				}
				float num = 10f;
				float y = -4f;
				Vector2 value = Position + new Vector2((float)(Width / 2 - 18), (float)(Height - 16));
				Vector2 vector = Player.velocity * 0.1f;
				if (vector.Length() > 2f)
				{
					vector = vector.SafeNormalize(Vector2.Zero) * 2f;
				}
				int num2 = Gore.NewGore(value + new Vector2(0f, y), Vector2.Zero, Main.rand.Next(435, 438), 1f);
				Main.gore[num2].velocity *= 0.2f;
				Main.gore[num2].velocity += vector;
				Gore gore = Main.gore[num2];
				gore.velocity.Y = gore.velocity.Y * 0.75f;
				num2 = Gore.NewGore(value + new Vector2(-num, y), Vector2.Zero, Main.rand.Next(435, 438), 1f);
				Main.gore[num2].velocity *= 0.2f;
				Main.gore[num2].velocity += vector;
				Gore gore2 = Main.gore[num2];
				gore2.velocity.Y = gore2.velocity.Y * 0.75f;
				num2 = Gore.NewGore(value + new Vector2(num, y), Vector2.Zero, Main.rand.Next(435, 438), 1f);
				Main.gore[num2].velocity *= 0.2f;
				Main.gore[num2].velocity += vector;
				Gore gore3 = Main.gore[num2];
				gore3.velocity.Y = gore3.velocity.Y * 0.75f;
				if (Player.mount.Active && Player.mount.Type == 53)
				{
					Vector2 value2 = Position + new Vector2((float)(Width / 2), (float)(Height + 10));
					float num3 = 30f;
					float num4 = -16f;
					for (int i = 0; i < 15; i++)
					{
						Dust dust = Dust.NewDustPerfect(value2 + new Vector2(-num3 + num3 * 2f * Main.rand.NextFloat(), num4 * Main.rand.NextFloat()), 107, new Vector2?(Vector2.Zero), 100, Color.Lerp(new Color(64, 220, 96), Color.White, Main.rand.NextFloat() * 0.3f), 0.6f);
						dust.velocity *= (float)Main.rand.Next(15, 51) * 0.01f;
						dust.velocity.X = dust.velocity.X * ((float)Main.rand.Next(25, 101) * 0.01f);
						dust.velocity.Y = dust.velocity.Y - (float)Main.rand.Next(15, 31) * 0.1f;
						dust.velocity += vector;
						dust.velocity.Y = dust.velocity.Y * 0.75f;
						dust.fadeIn = 0.2f + Main.rand.NextFloat() * 0.1f;
						dust.noGravity = (Main.rand.Next(3) == 0);
						dust.noLightEmittance = true;
					}
				}
			}

			// Token: 0x06000199 RID: 409 RVA: 0x00019D6F File Offset: 0x00017F6F
			public static void JumpingSoundFart(Player Player, Vector2 Position, int Width, int Height)
			{
				SoundEngine.PlaySound(SoundID.Item16, (int)Position.X + Width / 2, (int)Position.Y + Height / 2, 0f, 1f);
				DelegateMethods.Minecart.SpawnFartCloud(Player, Position, Width, Height, false);
			}

			// Token: 0x0600019A RID: 410 RVA: 0x00019DA8 File Offset: 0x00017FA8
			public static void LandingSoundFart(Player Player, Vector2 Position, int Width, int Height)
			{
				SoundEngine.PlaySound(SoundID.Item16, (int)Position.X + Width / 2, (int)Position.Y + Height / 2, 0f, 1f);
				SoundEngine.PlaySound(SoundID.Item53, (int)Position.X + Width / 2, (int)Position.Y + Height / 2, 0f, 1f);
				DelegateMethods.Minecart.SpawnFartCloud(Player, Position, Width, Height, false);
			}

			// Token: 0x0600019B RID: 411 RVA: 0x00019E18 File Offset: 0x00018018
			public static void BumperSoundFart(Player Player, Vector2 Position, int Width, int Height)
			{
				SoundEngine.PlaySound(SoundID.Item16, (int)Position.X + Width / 2, (int)Position.Y + Height / 2, 0f, 1f);
				SoundEngine.PlaySound(SoundID.Item56, (int)Position.X + Width / 2, (int)Position.Y + Height / 2, 0f, 1f);
				DelegateMethods.Minecart.SpawnFartCloud(Player, Position, Width, Height, true);
			}

			// Token: 0x0600019C RID: 412 RVA: 0x00019E88 File Offset: 0x00018088
			public static void SparksFart(Vector2 dustPosition)
			{
				dustPosition += new Vector2((float)((Main.rand.Next(2) == 0) ? 13 : -13), 0f).RotatedBy((double)DelegateMethods.Minecart.rotation, default(Vector2));
				int num = Dust.NewDust(dustPosition, 1, 1, 211, (float)Main.rand.Next(-2, 3), (float)Main.rand.Next(-2, 3), 50, default(Color), 0.8f);
				if (Main.rand.Next(2) == 0)
				{
					Main.dust[num].alpha += 25;
				}
				if (Main.rand.Next(2) == 0)
				{
					Main.dust[num].alpha += 25;
				}
				Main.dust[num].noLight = true;
				Main.dust[num].noGravity = (Main.rand.Next(3) == 0);
				Main.dust[num].velocity *= (float)Main.rand.Next(15, 51) * 0.01f;
				Dust dust = Main.dust[num];
				dust.velocity.X = dust.velocity.X * ((float)Main.rand.Next(25, 101) * 0.01f);
				Dust dust2 = Main.dust[num];
				dust2.velocity.Y = dust2.velocity.Y - (float)Main.rand.Next(15, 31) * 0.1f;
				Dust dust3 = Main.dust[num];
				dust3.position.Y = dust3.position.Y - 4f;
			}

			// Token: 0x0600019D RID: 413 RVA: 0x0001A010 File Offset: 0x00018210
			public static void SparksTerraFart(Vector2 dustPosition)
			{
				if (Main.rand.Next(2) == 0)
				{
					DelegateMethods.Minecart.SparksFart(dustPosition);
					return;
				}
				dustPosition += new Vector2((float)((Main.rand.Next(2) == 0) ? 13 : -13), 0f).RotatedBy((double)DelegateMethods.Minecart.rotation, default(Vector2));
				int num = Dust.NewDust(dustPosition, 1, 1, 107, (float)Main.rand.Next(-2, 3), (float)Main.rand.Next(-2, 3), 100, Color.Lerp(new Color(64, 220, 96), Color.White, Main.rand.NextFloat() * 0.3f), 0.8f);
				if (Main.rand.Next(2) == 0)
				{
					Main.dust[num].alpha += 25;
				}
				if (Main.rand.Next(2) == 0)
				{
					Main.dust[num].alpha += 25;
				}
				Main.dust[num].noLightEmittance = true;
				Main.dust[num].noGravity = (Main.rand.Next(3) == 0);
				Main.dust[num].velocity *= (float)Main.rand.Next(15, 51) * 0.01f;
				Dust dust = Main.dust[num];
				dust.velocity.X = dust.velocity.X * ((float)Main.rand.Next(25, 101) * 0.01f);
				Dust dust2 = Main.dust[num];
				dust2.velocity.Y = dust2.velocity.Y - (float)Main.rand.Next(15, 31) * 0.1f;
				Dust dust3 = Main.dust[num];
				dust3.position.Y = dust3.position.Y - 4f;
			}

			// Token: 0x0600019E RID: 414 RVA: 0x0001A1C8 File Offset: 0x000183C8
			public static void SparksMech(Vector2 dustPosition)
			{
				dustPosition += new Vector2((float)((Main.rand.Next(2) == 0) ? 13 : -13), 0f).RotatedBy((double)DelegateMethods.Minecart.rotation, default(Vector2));
				int num = Dust.NewDust(dustPosition, 1, 1, 260, (float)Main.rand.Next(-2, 3), (float)Main.rand.Next(-2, 3), 0, default(Color), 1f);
				Main.dust[num].noGravity = true;
				Main.dust[num].fadeIn = Main.dust[num].scale + 0.5f + 0.01f * (float)Main.rand.Next(0, 51);
				Main.dust[num].noGravity = true;
				Main.dust[num].velocity *= (float)Main.rand.Next(15, 51) * 0.01f;
				Dust dust = Main.dust[num];
				dust.velocity.X = dust.velocity.X * ((float)Main.rand.Next(25, 101) * 0.01f);
				Dust dust2 = Main.dust[num];
				dust2.velocity.Y = dust2.velocity.Y - (float)Main.rand.Next(15, 31) * 0.1f;
				Dust dust3 = Main.dust[num];
				dust3.position.Y = dust3.position.Y - 4f;
				if (Main.rand.Next(3) != 0)
				{
					Main.dust[num].noGravity = false;
					return;
				}
				Main.dust[num].scale *= 0.6f;
			}

			// Token: 0x0600019F RID: 415 RVA: 0x0001A364 File Offset: 0x00018564
			public static void SparksMeow(Vector2 dustPosition)
			{
				dustPosition += new Vector2((float)((Main.rand.Next(2) == 0) ? 13 : -13), 0f).RotatedBy((double)DelegateMethods.Minecart.rotation, default(Vector2));
				int num = Dust.NewDust(dustPosition, 1, 1, 213, (float)Main.rand.Next(-2, 3), (float)Main.rand.Next(-2, 3), 0, default(Color), 1f);
				Main.dust[num].shader = GameShaders.Armor.GetShaderFromItemId(2870);
				Main.dust[num].noGravity = true;
				Main.dust[num].fadeIn = Main.dust[num].scale + 1f + 0.01f * (float)Main.rand.Next(0, 51);
				Main.dust[num].noGravity = true;
				Main.dust[num].velocity *= (float)Main.rand.Next(15, 51) * 0.01f;
				Dust dust = Main.dust[num];
				dust.velocity.X = dust.velocity.X * ((float)Main.rand.Next(25, 101) * 0.01f);
				Dust dust2 = Main.dust[num];
				dust2.velocity.Y = dust2.velocity.Y - (float)Main.rand.Next(15, 31) * 0.1f;
				Dust dust3 = Main.dust[num];
				dust3.position.Y = dust3.position.Y - 4f;
				if (Main.rand.Next(3) != 0)
				{
					Main.dust[num].noGravity = false;
					return;
				}
				Main.dust[num].scale *= 0.6f;
			}

			// Token: 0x0400010D RID: 269
			public static Vector2 rotationOrigin;

			// Token: 0x0400010E RID: 270
			public static float rotation;
		}
	}
}

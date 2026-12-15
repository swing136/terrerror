using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent;
using Terraria.Utilities;

namespace Terraria
{
	// Token: 0x0200003C RID: 60
	public class HitTile
	{
		// Token: 0x06000205 RID: 517 RVA: 0x00017650 File Offset: 0x00015850
		public static void ClearAllTilesAtThisLocation(int x, int y)
		{
			for (int i = 0; i < 255; i++)
			{
				if (Main.player[i].active)
				{
					Main.player[i].hitTile.ClearThisTile(x, y);
				}
			}
		}

		// Token: 0x06000206 RID: 518 RVA: 0x00017690 File Offset: 0x00015890
		public void ClearThisTile(int x, int y)
		{
			for (int i = 0; i <= 500; i++)
			{
				int num = this.order[i];
				HitTile.HitTileObject hitTileObject = this.data[num];
				if (hitTileObject.X == x && hitTileObject.Y == y)
				{
					this.Clear(i);
					this.Prune();
				}
			}
		}

		// Token: 0x06000207 RID: 519 RVA: 0x000176E4 File Offset: 0x000158E4
		public HitTile()
		{
			HitTile.rand = new UnifiedRandom();
			this.data = new HitTile.HitTileObject[501];
			this.order = new int[501];
			for (int i = 0; i <= 500; i++)
			{
				this.data[i].Clear();
				this.order[i] = i;
			}
			this.bufferLocation = 0;
		}

		// Token: 0x06000208 RID: 520 RVA: 0x00017754 File Offset: 0x00015954
		public int TryFinding(int x, int y, int hitType)
		{
			for (int i = 0; i <= 500; i++)
			{
				int num = this.order[i];
				HitTile.HitTileObject hitTileObject = this.data[num];
				if (hitTileObject.type == hitType)
				{
					if (hitTileObject.X == x && hitTileObject.Y == y)
					{
						return num;
					}
				}
				else if (i != 0 && hitTileObject.type == 0)
				{
					break;
				}
			}
			return -1;
		}

		// Token: 0x06000209 RID: 521 RVA: 0x000177B0 File Offset: 0x000159B0
		public void TryClearingAndPruning(int x, int y, int hitType)
		{
			int num = this.TryFinding(x, y, hitType);
			if (num != -1)
			{
				this.Clear(num);
				this.Prune();
			}
		}

		// Token: 0x0600020A RID: 522 RVA: 0x000177D8 File Offset: 0x000159D8
		public int HitObject(int x, int y, int hitType)
		{
			for (int i = 0; i <= 500; i++)
			{
				int num = this.order[i];
				HitTile.HitTileObject hitTileObject = this.data[num];
				if (hitTileObject.type == hitType)
				{
					if (hitTileObject.X == x && hitTileObject.Y == y)
					{
						return num;
					}
				}
				else if (i != 0 && hitTileObject.type == 0)
				{
					break;
				}
			}
			this.data[this.bufferLocation].Prepare(x, y, hitType);
			return this.bufferLocation;
		}

		// Token: 0x0600020B RID: 523 RVA: 0x00017852 File Offset: 0x00015A52
		public void UpdatePosition(int tileId, int x, int y)
		{
			if (tileId < 0 || tileId > 500)
			{
				return;
			}
			this.data[tileId].SetPosition(x, y);
		}

		// Token: 0x0600020C RID: 524 RVA: 0x00017874 File Offset: 0x00015A74
		public int AddDamage(int tileId, int damageAmount, bool updateAmount = true)
		{
			if (tileId < 0 || tileId > 500)
			{
				return 0;
			}
			if (tileId == this.bufferLocation && damageAmount == 0)
			{
				return 0;
			}
			if (!updateAmount)
			{
				return this.data[tileId].damage + damageAmount;
			}
			this.data[tileId].AddDamage(damageAmount);
			this.SortSlots(tileId);
			return this.data[tileId].damage;
		}

		// Token: 0x0600020D RID: 525 RVA: 0x000178E0 File Offset: 0x00015AE0
		private void SortSlots(int tileId)
		{
			if (tileId == this.bufferLocation)
			{
				this.bufferLocation = this.order[500];
				if (tileId != this.bufferLocation)
				{
					this.data[this.bufferLocation].Clear();
				}
				for (int i = 500; i > 0; i--)
				{
					this.order[i] = this.order[i - 1];
				}
				this.order[0] = this.bufferLocation;
				return;
			}
			for (int i = 0; i <= 500; i++)
			{
				if (this.order[i] == tileId)
				{
					IL_B2:
					while (i > 1)
					{
						int num = this.order[i - 1];
						this.order[i - 1] = this.order[i];
						this.order[i] = num;
						i--;
					}
					this.order[1] = tileId;
					return;
				}
			}
			goto IL_B2;
		}

		// Token: 0x0600020E RID: 526 RVA: 0x000179AC File Offset: 0x00015BAC
		public void Clear(int tileId)
		{
			if (tileId < 0 || tileId > 500)
			{
				return;
			}
			this.data[tileId].Clear();
			for (int i = 0; i < 500; i++)
			{
				if (this.order[i] == tileId)
				{
					IL_51:
					while (i < 500)
					{
						this.order[i] = this.order[i + 1];
						i++;
					}
					this.order[500] = tileId;
					return;
				}
			}
			goto IL_51;
		}

		// Token: 0x0600020F RID: 527 RVA: 0x00017A20 File Offset: 0x00015C20
		public void Prune()
		{
			bool flag = false;
			for (int i = 0; i <= 500; i++)
			{
				flag |= HitTile.Prune(ref this.data[i]);
			}
			if (!flag)
			{
				return;
			}
			int num = 1;
			while (flag)
			{
				flag = false;
				for (int j = num; j < 500; j++)
				{
					if (this.data[this.order[j]].type == 0 && this.data[this.order[j + 1]].type != 0)
					{
						int num2 = this.order[j];
						this.order[j] = this.order[j + 1];
						this.order[j + 1] = num2;
						flag = true;
					}
				}
			}
		}

		// Token: 0x06000210 RID: 528 RVA: 0x00017AD0 File Offset: 0x00015CD0
		private static bool Prune(ref HitTile.HitTileObject dataObject)
		{
			if (dataObject.type == 0)
			{
				return false;
			}
			Tile tile = Main.tile[dataObject.X, dataObject.Y];
			if (dataObject.timeToLive <= 1)
			{
				dataObject.Clear();
				return true;
			}
			dataObject.timeToLive--;
			if ((double)dataObject.timeToLive < 12.0)
			{
				dataObject.damage -= 10;
			}
			else if ((double)dataObject.timeToLive < 24.0)
			{
				dataObject.damage -= 7;
			}
			else if ((double)dataObject.timeToLive < 36.0)
			{
				dataObject.damage -= 5;
			}
			else if ((double)dataObject.timeToLive < 48.0)
			{
				dataObject.damage -= 2;
			}
			if (dataObject.damage < 0)
			{
				dataObject.Clear();
				return true;
			}
			if (dataObject.type == 1)
			{
				if (tile == null || !tile.active())
				{
					dataObject.Clear();
					return true;
				}
			}
			else if (tile == null || tile.wall == 0)
			{
				dataObject.Clear();
				return true;
			}
			return false;
		}

		// Token: 0x06000211 RID: 529 RVA: 0x00017BD8 File Offset: 0x00015DD8
		public void DrawFreshAnimations(SpriteBatch spriteBatch)
		{
			for (int i = 0; i < this.data.Length; i++)
			{
				HitTile.HitTileObject[] array = this.data;
				int num = i;
				array[num].animationTimeElapsed = array[num].animationTimeElapsed + 1;
			}
			if (!Main.SettingsEnabled_MinersWobble)
			{
				return;
			}
			int num2 = 1;
			Vector2 zero = new Vector2((float)Main.offScreenRange);
			if (Main.drawToScreen)
			{
				zero = Vector2.Zero;
			}
			zero = Vector2.Zero;
			bool flag = Main.ShouldShowInvisibleBlocksAndWalls();
			for (int j = 0; j < this.data.Length; j++)
			{
				if (this.data[j].type == num2)
				{
					int damage = this.data[j].damage;
					if (damage >= 20)
					{
						int x = this.data[j].X;
						int y = this.data[j].Y;
						if (WorldGen.InWorld(x, y, 0))
						{
							Tile tile = Main.tile[x, y];
							bool flag2 = tile != null;
							if (flag2 && num2 == 1)
							{
								flag2 = (flag2 && tile.active() && Main.tileSolid[(int)Main.tile[x, y].type] && (!tile.invisibleBlock() || flag));
							}
							if (flag2 && num2 == 2)
							{
								flag2 = (flag2 && tile.wall != 0 && (!tile.invisibleWall() || flag));
							}
							if (flag2)
							{
								bool flag3 = false;
								bool flag4 = false;
								if (tile.type == 10)
								{
									flag3 = false;
								}
								else if (Main.tileSolid[(int)tile.type] && !Main.tileSolidTop[(int)tile.type])
								{
									flag3 = true;
								}
								else if (WorldGen.IsTreeType((int)tile.type))
								{
									flag4 = true;
									int num3 = (int)(tile.frameX / 22);
									int num4 = (int)(tile.frameY / 22);
									if (num4 < 9)
									{
										flag3 = (((num3 != 1 && num3 != 2) || num4 < 6 || num4 > 8) && (num3 != 3 || num4 > 2) && (num3 != 4 || num4 < 3 || num4 > 5) && (num3 != 5 || num4 < 6 || num4 > 8));
									}
								}
								else if (tile.type == 72)
								{
									flag4 = true;
									if (tile.frameX <= 34)
									{
										flag3 = true;
									}
								}
								if (flag3 && tile.slope() == 0 && !tile.halfBrick())
								{
									int num5 = 0;
									if (damage >= 80)
									{
										num5 = 3;
									}
									else if (damage >= 60)
									{
										num5 = 2;
									}
									else if (damage >= 40)
									{
										num5 = 1;
									}
									else if (damage >= 20)
									{
										num5 = 0;
									}
									Rectangle value = new Rectangle(this.data[j].crackStyle * 18, num5 * 18, 16, 16);
									value.Inflate(-2, -2);
									if (flag4)
									{
										value.X = (4 + this.data[j].crackStyle / 2) * 18;
									}
									int animationTimeElapsed = this.data[j].animationTimeElapsed;
									if ((float)animationTimeElapsed < 10f)
									{
										float num6 = (float)animationTimeElapsed / 10f;
										Color color = Lighting.GetColor(x, y);
										float rotation = 0f;
										Vector2 zero2 = Vector2.Zero;
										float num7 = 0.5f;
										float num8 = num6 % num7;
										num8 *= 1f / num7;
										if ((int)(num6 / num7) % 2 == 1)
										{
											num8 = 1f - num8;
										}
										Tile tileSafely = Framing.GetTileSafely(x, y);
										Tile tile2 = tileSafely;
										Texture2D texture2D = Main.instance.TilePaintSystem.TryGetTileAndRequestIfNotReady((int)tileSafely.type, 0, (int)tileSafely.color());
										if (texture2D != null)
										{
											Vector2 vector = new Vector2(8f);
											Vector2 value2 = new Vector2(1f);
											float scaleFactor = num8 * 0.2f + 1f;
											float num9 = 1f - num8;
											num9 = 1f;
											color *= num9 * num9 * 0.8f;
											Vector2 scale = scaleFactor * value2;
											Vector2 position = (new Vector2((float)(x * 16 - (int)Main.screenPosition.X), (float)(y * 16 - (int)Main.screenPosition.Y)) + zero + vector + zero2).Floor();
											spriteBatch.Draw(texture2D, position, new Rectangle?(new Rectangle((int)tile2.frameX, (int)tile2.frameY, 16, 16)), color, rotation, vector, scale, SpriteEffects.None, 0f);
											color.A = 180;
											spriteBatch.Draw(TextureAssets.TileCrack.Value, position, new Rectangle?(value), color, rotation, vector, scale, SpriteEffects.None, 0f);
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x040001AE RID: 430
		internal const int UNUSED = 0;

		// Token: 0x040001AF RID: 431
		internal const int TILE = 1;

		// Token: 0x040001B0 RID: 432
		internal const int WALL = 2;

		// Token: 0x040001B1 RID: 433
		internal const int MAX_HITTILES = 500;

		// Token: 0x040001B2 RID: 434
		internal const int TIMETOLIVE = 60;

		// Token: 0x040001B3 RID: 435
		private static UnifiedRandom rand;

		// Token: 0x040001B4 RID: 436
		private static int lastCrack = -1;

		// Token: 0x040001B5 RID: 437
		public HitTile.HitTileObject[] data;

		// Token: 0x040001B6 RID: 438
		private int[] order;

		// Token: 0x040001B7 RID: 439
		private int bufferLocation;

		// Token: 0x0200003D RID: 61
		public struct HitTileObject
		{
			// Token: 0x06000213 RID: 531 RVA: 0x00018078 File Offset: 0x00016278
			public void Clear()
			{
				this.X = 0;
				this.Y = 0;
				this.damage = 0;
				this.type = 0;
				this.timeToLive = 0;
				if (HitTile.rand == null)
				{
					HitTile.rand = new UnifiedRandom((int)DateTime.Now.Ticks);
				}
				this.crackStyle = HitTile.rand.Next(4);
				while (this.crackStyle == HitTile.lastCrack)
				{
					this.crackStyle = HitTile.rand.Next(4);
				}
				HitTile.lastCrack = this.crackStyle;
			}

			// Token: 0x06000214 RID: 532 RVA: 0x00018103 File Offset: 0x00016303
			public void Prepare(int x, int y, int hitType)
			{
				this.X = x;
				this.Y = y;
				this.type = hitType;
			}

			// Token: 0x06000215 RID: 533 RVA: 0x0001811A File Offset: 0x0001631A
			public void SetPosition(int x, int y)
			{
				this.X = x;
				this.Y = y;
			}

			// Token: 0x06000216 RID: 534 RVA: 0x0001812C File Offset: 0x0001632C
			public void AddDamage(int damageAmount)
			{
				this.damage += damageAmount;
				this.timeToLive = 60;
				this.animationTimeElapsed = 0;
				this.animationDirection = (Main.rand.NextFloat() * 6.2831855f).ToRotationVector2() * 2f;
			}

			// Token: 0x040001B8 RID: 440
			public int X;

			// Token: 0x040001B9 RID: 441
			public int Y;

			// Token: 0x040001BA RID: 442
			public int damage;

			// Token: 0x040001BB RID: 443
			public int type;

			// Token: 0x040001BC RID: 444
			public int timeToLive;

			// Token: 0x040001BD RID: 445
			public int crackStyle;

			// Token: 0x040001BE RID: 446
			public int animationTimeElapsed;

			// Token: 0x040001BF RID: 447
			public Vector2 animationDirection;
		}
	}
}

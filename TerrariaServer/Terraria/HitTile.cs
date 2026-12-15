using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent;
using Terraria.Utilities;

namespace Terraria
{
	// Token: 0x02000044 RID: 68
	public class HitTile
	{
		// Token: 0x060002C4 RID: 708 RVA: 0x0002DB04 File Offset: 0x0002BD04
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

		// Token: 0x060002C5 RID: 709 RVA: 0x0002DB44 File Offset: 0x0002BD44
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

		// Token: 0x060002C6 RID: 710 RVA: 0x0002DB98 File Offset: 0x0002BD98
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

		// Token: 0x060002C7 RID: 711 RVA: 0x0002DC08 File Offset: 0x0002BE08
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

		// Token: 0x060002C8 RID: 712 RVA: 0x0002DC64 File Offset: 0x0002BE64
		public void TryClearingAndPruning(int x, int y, int hitType)
		{
			int num = this.TryFinding(x, y, hitType);
			if (num != -1)
			{
				this.Clear(num);
				this.Prune();
			}
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x0002DC8C File Offset: 0x0002BE8C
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

		// Token: 0x060002CA RID: 714 RVA: 0x0002DD06 File Offset: 0x0002BF06
		public void UpdatePosition(int tileId, int x, int y)
		{
			if (tileId < 0 || tileId > 500)
			{
				return;
			}
			this.data[tileId].SetPosition(x, y);
		}

		// Token: 0x060002CB RID: 715 RVA: 0x0002DD28 File Offset: 0x0002BF28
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

		// Token: 0x060002CC RID: 716 RVA: 0x0002DD94 File Offset: 0x0002BF94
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

		// Token: 0x060002CD RID: 717 RVA: 0x0002DE60 File Offset: 0x0002C060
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

		// Token: 0x060002CE RID: 718 RVA: 0x0002DED4 File Offset: 0x0002C0D4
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

		// Token: 0x060002CF RID: 719 RVA: 0x0002DF84 File Offset: 0x0002C184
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

		// Token: 0x060002D0 RID: 720 RVA: 0x0002E08C File Offset: 0x0002C28C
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

		// Token: 0x0400022A RID: 554
		internal const int UNUSED = 0;

		// Token: 0x0400022B RID: 555
		internal const int TILE = 1;

		// Token: 0x0400022C RID: 556
		internal const int WALL = 2;

		// Token: 0x0400022D RID: 557
		internal const int MAX_HITTILES = 500;

		// Token: 0x0400022E RID: 558
		internal const int TIMETOLIVE = 60;

		// Token: 0x0400022F RID: 559
		private static UnifiedRandom rand;

		// Token: 0x04000230 RID: 560
		private static int lastCrack = -1;

		// Token: 0x04000231 RID: 561
		public HitTile.HitTileObject[] data;

		// Token: 0x04000232 RID: 562
		private int[] order;

		// Token: 0x04000233 RID: 563
		private int bufferLocation;

		// Token: 0x02000045 RID: 69
		public struct HitTileObject
		{
			// Token: 0x060002D2 RID: 722 RVA: 0x0002E52C File Offset: 0x0002C72C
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

			// Token: 0x060002D3 RID: 723 RVA: 0x0002E5B7 File Offset: 0x0002C7B7
			public void Prepare(int x, int y, int hitType)
			{
				this.X = x;
				this.Y = y;
				this.type = hitType;
			}

			// Token: 0x060002D4 RID: 724 RVA: 0x0002E5CE File Offset: 0x0002C7CE
			public void SetPosition(int x, int y)
			{
				this.X = x;
				this.Y = y;
			}

			// Token: 0x060002D5 RID: 725 RVA: 0x0002E5E0 File Offset: 0x0002C7E0
			public void AddDamage(int damageAmount)
			{
				this.damage += damageAmount;
				this.timeToLive = 60;
				this.animationTimeElapsed = 0;
				this.animationDirection = (Main.rand.NextFloat() * 6.2831855f).ToRotationVector2() * 2f;
			}

			// Token: 0x04000234 RID: 564
			public int X;

			// Token: 0x04000235 RID: 565
			public int Y;

			// Token: 0x04000236 RID: 566
			public int damage;

			// Token: 0x04000237 RID: 567
			public int type;

			// Token: 0x04000238 RID: 568
			public int timeToLive;

			// Token: 0x04000239 RID: 569
			public int crackStyle;

			// Token: 0x0400023A RID: 570
			public int animationTimeElapsed;

			// Token: 0x0400023B RID: 571
			public Vector2 animationDirection;
		}
	}
}

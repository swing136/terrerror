using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Achievements;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.Drawing;
using Terraria.GameContent.Events;
using Terraria.Graphics.Renderers;
using Terraria.ID;
using Terraria.ObjectData;
using Terraria.Testing;

namespace Terraria
{
	// Token: 0x0200001E RID: 30
	public class Chest : IFixLoadedData
	{
		// Token: 0x0600009C RID: 156 RVA: 0x00004DBD File Offset: 0x00002FBD
		public static void Clear()
		{
			Array.Clear(Main.chest, 0, Main.chest.Length);
			Chest._chestsByCoords.Clear();
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00004DDB File Offset: 0x00002FDB
		public static Chest CreateWorldChest(int index, int x, int y)
		{
			Chest chest = new Chest(index, x, y, false, 40);
			chest.FillWithEmptyInstances();
			Chest.Assign(chest);
			return chest;
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00004DF4 File Offset: 0x00002FF4
		public static void Assign(Chest chest)
		{
			Main.chest[chest.index] = chest;
			Chest._chestsByCoords[new Point(chest.x, chest.y)] = chest;
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00004E20 File Offset: 0x00003020
		public void Resize(int newSize)
		{
			int num = this.maxItems;
			this.maxItems = newSize;
			Array.Resize<Item>(ref this.item, newSize);
			if (this._itemsGotSet)
			{
				for (int i = num; i < newSize; i++)
				{
					this.item[i] = new Item();
				}
			}
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00004E68 File Offset: 0x00003068
		public static void RemoveChest(int chestIndex)
		{
			Chest chest = Main.chest[chestIndex];
			if (chest != null)
			{
				Chest._chestsByCoords.Remove(new Point(chest.x, chest.y));
			}
			Main.chest[chestIndex] = null;
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00004EA4 File Offset: 0x000030A4
		public static Chest CreateBank(int index)
		{
			return new Chest(index, 0, 0, true, 40);
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00004EB1 File Offset: 0x000030B1
		public static Chest CreateShop()
		{
			return new Chest(0, 0, 0, false, 40);
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00004EBE File Offset: 0x000030BE
		public static Chest CreateOutOfArray(int index, int x, int y, int maxItems)
		{
			return new Chest(index, x, y, false, maxItems);
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00004ECC File Offset: 0x000030CC
		public void FillWithEmptyInstances()
		{
			for (int i = 0; i < this.maxItems; i++)
			{
				this.item[i] = new Item();
			}
			this._itemsGotSet = true;
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00004F00 File Offset: 0x00003100
		public bool IsEmpty()
		{
			for (int i = 0; i < this.maxItems; i++)
			{
				if (!this.item[i].IsAir)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00004F30 File Offset: 0x00003130
		public bool IsLockedOrInUse()
		{
			return !this.bankChest && (Chest.IsPlayerInChest(this.index) || Chest.IsLocked(this.x, this.y));
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00004F5C File Offset: 0x0000315C
		private Chest(int index = 0, int x = 0, int y = 0, bool bank = false, int maxItems = 40)
		{
			this.maxItems = maxItems;
			this.item = new Item[maxItems];
			this.index = index;
			this.x = x;
			this.y = y;
			this.bankChest = bank;
			this.name = string.Empty;
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00004FAC File Offset: 0x000031AC
		public override string ToString()
		{
			int num = 0;
			for (int i = 0; i < this.item.Length; i++)
			{
				if (this.item[i].stack > 0)
				{
					num++;
				}
			}
			return string.Format("{{X: {0}, Y: {1}, Count: {2}}}", this.x, this.y, num);
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00005008 File Offset: 0x00003208
		public Chest CloneWithSeparateItems()
		{
			Chest chest = new Chest(this.index, this.x, this.y, this.bankChest, this.maxItems)
			{
				name = this.name
			};
			for (int i = 0; i < this.maxItems; i++)
			{
				chest.item[i] = this.item[i].Clone();
				chest._itemsGotSet = true;
			}
			return chest;
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00005074 File Offset: 0x00003274
		public static void Initialize()
		{
			int[] array = Chest.chestTypeToIcon;
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = WorldGen.GetItemDrop_Chests(i, false);
			}
			array[2] = 327;
			array[4] = 329;
			array[23] = 1533;
			array[24] = 1534;
			array[25] = 1535;
			array[26] = 1536;
			array[27] = 1537;
			array[36] = 327;
			array[38] = 327;
			array[40] = 327;
			int[] array2 = Chest.chestTypeToIcon2;
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = WorldGen.GetItemDrop_Chests(j, true);
			}
			array2[13] = 4714;
			int[] array3 = Chest.dresserTypeToIcon;
			for (int k = 0; k < Chest.dresserTypeToIcon.Length; k++)
			{
				array3[k] = WorldGen.GetItemDrop_Dressers(k);
			}
		}

		// Token: 0x060000AB RID: 171 RVA: 0x0000514C File Offset: 0x0000334C
		internal static void AddGameplaySnapshotComponents()
		{
			StateSnapshot.Gameplay.AddRef<Dictionary<Point, Chest>>("Chest._chestsByCoords", () => Chest._chestsByCoords, delegate(Dictionary<Point, Chest> v)
			{
				Chest._chestsByCoords = v;
			});
			StateSnapshot.Gameplay.AddRef<List<int>>("Chest._animatingChests", () => Chest._animatingChests, delegate(List<int> v)
			{
				Chest._animatingChests = v;
			});
		}

		// Token: 0x060000AC RID: 172 RVA: 0x000051F4 File Offset: 0x000033F4
		public static bool IsPlayerInChest(int i)
		{
			for (int j = 0; j < 255; j++)
			{
				if (Main.player[j].chest == i)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00005224 File Offset: 0x00003424
		public static List<int> GetCurrentlyOpenChests()
		{
			List<int> list = new List<int>();
			for (int i = 0; i < 255; i++)
			{
				if (Main.player[i].chest > -1)
				{
					list.Add(Main.player[i].chest);
				}
			}
			return list;
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00005269 File Offset: 0x00003469
		public static bool IsLocked(int x, int y)
		{
			return Chest.IsLocked(Main.tile[x, y]);
		}

		// Token: 0x060000AF RID: 175 RVA: 0x0000527C File Offset: 0x0000347C
		public static bool IsLocked(Tile t)
		{
			return t == null || (t.type == 21 && ((t.frameX >= 72 && t.frameX <= 106) || (t.frameX >= 144 && t.frameX <= 178) || (t.frameX >= 828 && t.frameX <= 1006) || (t.frameX >= 1296 && t.frameX <= 1330) || (t.frameX >= 1368 && t.frameX <= 1402) || (t.frameX >= 1440 && t.frameX <= 1474))) || (t.type == 467 && t.frameX / 36 == 13);
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00005354 File Offset: 0x00003554
		public static void VisualizeChestTransfer(Vector2 position, Vector2 chestPosition, int itemType, Chest.ItemTransferVisualizationSettings settings)
		{
			BitsByte bb = new BitsByte(settings.RandomizeStartPosition, settings.RandomizeEndPosition, settings.TransitionIn, settings.Fullbright, false, false, false, false);
			ParticleOrchestrator.BroadcastOrRequestParticleSpawn(ParticleOrchestraType.ItemTransfer, new ParticleOrchestraSettings
			{
				PositionInWorld = position,
				MovementVector = chestPosition - position,
				UniqueInfoPiece = (itemType | (int)bb << 24)
			});
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x000053BC File Offset: 0x000035BC
		public static void VisualizeChestTransfer_CoinsBatch(Vector2 position, Vector2 chestPosition, long coinsMoved, Chest.ItemTransferVisualizationSettings settings)
		{
			int[] array = Utils.CoinsSplit(coinsMoved);
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] >= 1)
				{
					Chest.VisualizeChestTransfer(position, chestPosition, 71 + i, settings);
				}
			}
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x000053F0 File Offset: 0x000035F0
		public object Clone()
		{
			return base.MemberwiseClone();
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x000053F8 File Offset: 0x000035F8
		public static bool Unlock(int X, int Y)
		{
			if (Main.tile[X, Y] == null || Main.tile[X + 1, Y] == null || Main.tile[X, Y + 1] == null || Main.tile[X + 1, Y + 1] == null)
			{
				return false;
			}
			short num = 0;
			int type = 0;
			Tile tileSafely = Framing.GetTileSafely(X, Y);
			int type2 = (int)tileSafely.type;
			int num2 = (int)(tileSafely.frameX / 36);
			if (type2 == 21)
			{
				if (num2 <= 4)
				{
					if (num2 == 2)
					{
						num = 36;
						type = 11;
						AchievementsHelper.NotifyProgressionEvent(19);
						goto IL_F9;
					}
					if (num2 == 4)
					{
						num = 36;
						type = 11;
						goto IL_F9;
					}
				}
				else if (num2 - 23 > 4)
				{
					switch (num2)
					{
					case 36:
					case 38:
					case 40:
						num = 36;
						type = 11;
						goto IL_F9;
					}
				}
				else
				{
					if (!NPC.downedPlantBoss)
					{
						return false;
					}
					num = 180;
					type = 11;
					AchievementsHelper.NotifyProgressionEvent(20);
					goto IL_F9;
				}
				return false;
			}
			if (type2 == 467)
			{
				if (num2 != 13)
				{
					return false;
				}
				if (!NPC.downedPlantBoss)
				{
					return false;
				}
				num = 36;
				type = 11;
				AchievementsHelper.NotifyProgressionEvent(20);
			}
			IL_F9:
			SoundEngine.PlaySound(22, X * 16, Y * 16, 1, 1f, 0f);
			for (int i = X; i <= X + 1; i++)
			{
				for (int j = Y; j <= Y + 1; j++)
				{
					Tile tileSafely2 = Framing.GetTileSafely(i, j);
					if ((int)tileSafely2.type == type2)
					{
						Tile tile = tileSafely2;
						tile.frameX -= num;
						Main.tile[i, j] = tileSafely2;
						for (int k = 0; k < 4; k++)
						{
							Dust.NewDust(new Vector2((float)(i * 16), (float)(j * 16)), 16, 16, type, 0f, 0f, 0, default(Color), 1f);
						}
					}
				}
			}
			return true;
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x000055C8 File Offset: 0x000037C8
		public static bool Lock(int X, int Y)
		{
			if (Main.tile[X, Y] == null || Main.tile[X + 1, Y] == null || Main.tile[X, Y + 1] == null || Main.tile[X + 1, Y + 1] == null)
			{
				return false;
			}
			short num = 0;
			Tile tileSafely = Framing.GetTileSafely(X, Y);
			int type = (int)tileSafely.type;
			int num2 = (int)(tileSafely.frameX / 36);
			if (type == 21)
			{
				if (num2 <= 3)
				{
					if (num2 == 1)
					{
						num = 36;
						goto IL_DA;
					}
					if (num2 == 3)
					{
						num = 36;
						goto IL_DA;
					}
				}
				else if (num2 - 18 > 4)
				{
					switch (num2)
					{
					case 35:
					case 37:
					case 39:
						num = 36;
						goto IL_DA;
					}
				}
				else
				{
					if (!NPC.downedPlantBoss)
					{
						return false;
					}
					num = 180;
					goto IL_DA;
				}
				return false;
			}
			if (type == 467)
			{
				if (num2 != 12)
				{
					return false;
				}
				if (!NPC.downedPlantBoss)
				{
					return false;
				}
				num = 36;
				AchievementsHelper.NotifyProgressionEvent(20);
			}
			IL_DA:
			SoundEngine.PlaySound(22, X * 16, Y * 16, 1, 1f, 0f);
			for (int i = X; i <= X + 1; i++)
			{
				for (int j = Y; j <= Y + 1; j++)
				{
					Tile tileSafely2 = Framing.GetTileSafely(i, j);
					if ((int)tileSafely2.type == type)
					{
						Tile tile = tileSafely2;
						tile.frameX += num;
						Main.tile[i, j] = tileSafely2;
					}
				}
			}
			return true;
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00005720 File Offset: 0x00003920
		public static int UsingChest(int i)
		{
			if (Main.chest[i] != null)
			{
				for (int j = 0; j < 255; j++)
				{
					if (Main.player[j].active && Main.player[j].chest == i)
					{
						return j;
					}
				}
			}
			return -1;
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00005768 File Offset: 0x00003968
		public static int FindChest(int X, int Y)
		{
			Chest chest;
			if (Chest._chestsByCoords.TryGetValue(new Point(X, Y), out chest))
			{
				return chest.index;
			}
			return -1;
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00005794 File Offset: 0x00003994
		public static int FindEmptyChest(int x, int y, int type = 21, int style = 0, int direction = 1, int alternate = 0)
		{
			int num = -1;
			for (int i = 0; i < 8000; i++)
			{
				Chest chest = Main.chest[i];
				if (chest != null)
				{
					if (chest.x == x && chest.y == y)
					{
						return -1;
					}
				}
				else if (num == -1)
				{
					num = i;
				}
			}
			return num;
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x000057DC File Offset: 0x000039DC
		public static bool NearOtherChests(int x, int y)
		{
			for (int i = x - 25; i < x + 25; i++)
			{
				for (int j = y - 8; j < y + 8; j++)
				{
					Tile tileSafely = Framing.GetTileSafely(i, j);
					if (tileSafely.active() && TileID.Sets.BasicChest[(int)tileSafely.type])
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x0000582C File Offset: 0x00003A2C
		public static int AfterPlacement_Hook(int x, int y, int type = 21, int style = 0, int direction = 1, int alternate = 0)
		{
			Point16 point = new Point16(x, y);
			TileObjectData.OriginToTopLeft(type, style, ref point);
			int num = Chest.FindEmptyChest((int)point.X, (int)point.Y, 21, 0, 1, 0);
			if (num == -1)
			{
				return -1;
			}
			if (Main.netMode != 1)
			{
				Chest.CreateWorldChest(num, (int)point.X, (int)point.Y);
			}
			else if (type == 21)
			{
				NetMessage.SendData(34, -1, -1, null, 0, (float)x, (float)y, (float)style, 0, 0, 0);
			}
			else if (type == 467)
			{
				NetMessage.SendData(34, -1, -1, null, 4, (float)x, (float)y, (float)style, 0, 0, 0);
			}
			else
			{
				NetMessage.SendData(34, -1, -1, null, 2, (float)x, (float)y, (float)style, 0, 0, 0);
			}
			return num;
		}

		// Token: 0x060000BA RID: 186 RVA: 0x000058D4 File Offset: 0x00003AD4
		public static int CreateChest(int X, int Y, int id = -1)
		{
			int num = id;
			if (num == -1)
			{
				num = Chest.FindEmptyChest(X, Y, 21, 0, 1, 0);
				if (num == -1)
				{
					return -1;
				}
				if (Main.netMode == 1)
				{
					return num;
				}
			}
			Chest.CreateWorldChest(num, X, Y);
			return num;
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00005910 File Offset: 0x00003B10
		public static bool CanDestroyChest(int X, int Y)
		{
			Chest chest;
			if (!Chest._chestsByCoords.TryGetValue(new Point(X, Y), out chest))
			{
				return true;
			}
			for (int i = 0; i < chest.maxItems; i++)
			{
				if (chest.item[i] != null && chest.item[i].type > 0 && chest.item[i].stack > 0)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00005974 File Offset: 0x00003B74
		public static bool DestroyChest(int X, int Y)
		{
			Chest chest;
			if (!Chest._chestsByCoords.TryGetValue(new Point(X, Y), out chest))
			{
				return true;
			}
			for (int i = 0; i < chest.maxItems; i++)
			{
				if (chest.item[i] != null && chest.item[i].type > 0 && chest.item[i].stack > 0)
				{
					return false;
				}
			}
			int num = chest.index;
			Chest.RemoveChest(num);
			if (Main.player[Main.myPlayer].chest == num)
			{
				Main.player[Main.myPlayer].chest = -1;
			}
			return true;
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00005A08 File Offset: 0x00003C08
		public static void DestroyChestDirect(int X, int Y, int id)
		{
			if (id < 0 || id >= Main.chest.Length)
			{
				return;
			}
			try
			{
				Chest chest = Main.chest[id];
				if (chest != null)
				{
					if (chest.x == X && chest.y == Y)
					{
						Chest.RemoveChest(id);
						if (Main.player[Main.myPlayer].chest == id)
						{
							Main.player[Main.myPlayer].chest = -1;
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00005A88 File Offset: 0x00003C88
		public void AddItemToShop(Item newItem)
		{
			int num = Main.shopSellbackHelper.Remove(newItem);
			if (num >= newItem.stack)
			{
				return;
			}
			int num2 = newItem.stack - num;
			int num3 = 0;
			while (num3 < 39 && num2 > 0)
			{
				if (this.item[num3] != null && this.item[num3].buyOnce && Item.CanStack(this.item[num3], newItem))
				{
					int num4 = Math.Min(num2, this.item[num3].maxStack - this.item[num3].stack);
					this.item[num3].stack += num4;
					num2 -= num4;
				}
				num3++;
			}
			int num5 = 0;
			while (num5 < 39 && num2 > 0)
			{
				if (this.item[num5] == null || this.item[num5].IsAir)
				{
					this.item[num5] = newItem.Clone();
					this.item[num5].favorited = false;
					this.item[num5].buyOnce = true;
					this.item[num5].stack = num2;
					return;
				}
				num5++;
			}
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00005B98 File Offset: 0x00003D98
		public static void SetupTravelShop_AddToShop(int itemID, ref int added, ref int count)
		{
			if (itemID == 0)
			{
				return;
			}
			added++;
			Main.travelShop[count] = itemID;
			count++;
			if (itemID == 2260)
			{
				Main.travelShop[count] = 2261;
				count++;
				Main.travelShop[count] = 2262;
				count++;
			}
			if (itemID == 5680)
			{
				Main.travelShop[count] = 5681;
				count++;
				Main.travelShop[count] = 5682;
				count++;
			}
			if (itemID == 4555)
			{
				Main.travelShop[count] = 4556;
				count++;
				Main.travelShop[count] = 4557;
				count++;
			}
			if (itemID == 4321)
			{
				Main.travelShop[count] = 4322;
				count++;
			}
			if (itemID == 4323)
			{
				Main.travelShop[count] = 4324;
				count++;
				Main.travelShop[count] = 4365;
				count++;
			}
			if (itemID == 5390)
			{
				Main.travelShop[count] = 5386;
				count++;
				Main.travelShop[count] = 5387;
				count++;
			}
			if (itemID == 4666)
			{
				Main.travelShop[count] = 4664;
				count++;
				Main.travelShop[count] = 4665;
				count++;
			}
			if (itemID == 3637)
			{
				count--;
				switch (Main.rand.Next(6))
				{
				case 0:
				{
					int[] travelShop = Main.travelShop;
					int num = count;
					count = num + 1;
					travelShop[num] = 3637;
					int[] travelShop2 = Main.travelShop;
					num = count;
					count = num + 1;
					travelShop2[num] = 3642;
					return;
				}
				case 1:
				{
					int[] travelShop3 = Main.travelShop;
					int num = count;
					count = num + 1;
					travelShop3[num] = 3621;
					int[] travelShop4 = Main.travelShop;
					num = count;
					count = num + 1;
					travelShop4[num] = 3622;
					return;
				}
				case 2:
				{
					int[] travelShop5 = Main.travelShop;
					int num = count;
					count = num + 1;
					travelShop5[num] = 3634;
					int[] travelShop6 = Main.travelShop;
					num = count;
					count = num + 1;
					travelShop6[num] = 3639;
					return;
				}
				case 3:
				{
					int[] travelShop7 = Main.travelShop;
					int num = count;
					count = num + 1;
					travelShop7[num] = 3633;
					int[] travelShop8 = Main.travelShop;
					num = count;
					count = num + 1;
					travelShop8[num] = 3638;
					return;
				}
				case 4:
				{
					int[] travelShop9 = Main.travelShop;
					int num = count;
					count = num + 1;
					travelShop9[num] = 3635;
					int[] travelShop10 = Main.travelShop;
					num = count;
					count = num + 1;
					travelShop10[num] = 3640;
					return;
				}
				case 5:
				{
					int[] travelShop11 = Main.travelShop;
					int num = count;
					count = num + 1;
					travelShop11[num] = 3636;
					int[] travelShop12 = Main.travelShop;
					num = count;
					count = num + 1;
					travelShop12[num] = 3641;
					break;
				}
				default:
					return;
				}
			}
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00005E20 File Offset: 0x00004020
		public static bool SetupTravelShop_CanAddItemToShop(int it)
		{
			if (it == 0)
			{
				return false;
			}
			for (int i = 0; i < Main.travelShop.Length; i++)
			{
				if (Main.travelShop[i] == it)
				{
					return false;
				}
				if (it == 3637)
				{
					int num = Main.travelShop[i];
					if (num - 3621 <= 1 || num - 3633 <= 9)
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00005E78 File Offset: 0x00004078
		public static void SetupTravelShop_GetPainting(Player playerWithHighestLuck, int[] rarity, ref int it, int minimumRarity = 0)
		{
			if (playerWithHighestLuck.RollLuck(rarity[3]) == 0 && !Main.dontStarveWorld)
			{
				it = 5121;
			}
			if (playerWithHighestLuck.RollLuck(rarity[3]) == 0 && !Main.dontStarveWorld)
			{
				it = 5122;
			}
			if (playerWithHighestLuck.RollLuck(rarity[3]) == 0 && !Main.dontStarveWorld)
			{
				it = 5124;
			}
			if (playerWithHighestLuck.RollLuck(rarity[3]) == 0 && !Main.dontStarveWorld)
			{
				it = 5123;
			}
			if (minimumRarity > 2)
			{
				return;
			}
			if (playerWithHighestLuck.RollLuck(rarity[2]) == 0 && Main.hardMode && NPC.downedMoonlord)
			{
				it = 3596;
			}
			if (playerWithHighestLuck.RollLuck(rarity[2]) == 0 && Main.hardMode && NPC.downedMartians)
			{
				it = 2865;
			}
			if (playerWithHighestLuck.RollLuck(rarity[2]) == 0 && Main.hardMode && NPC.downedMartians)
			{
				it = 2866;
			}
			if (playerWithHighestLuck.RollLuck(rarity[2]) == 0 && Main.hardMode && NPC.downedMartians)
			{
				it = 2867;
			}
			if (playerWithHighestLuck.RollLuck(rarity[2]) == 0 && NPC.downedFrost)
			{
				it = 3055;
			}
			if (playerWithHighestLuck.RollLuck(rarity[2]) == 0 && NPC.downedFrost)
			{
				it = 3056;
			}
			if (playerWithHighestLuck.RollLuck(rarity[2]) == 0 && NPC.downedFrost)
			{
				it = 3057;
			}
			if (playerWithHighestLuck.RollLuck(rarity[2]) == 0 && NPC.downedFrost)
			{
				it = 3058;
			}
			if (playerWithHighestLuck.RollLuck(rarity[2]) == 0 && NPC.downedFrost)
			{
				it = 3059;
			}
			if (playerWithHighestLuck.RollLuck(rarity[2]) == 0 && Main.hardMode && NPC.downedMoonlord)
			{
				it = 5243;
			}
			if (playerWithHighestLuck.RollLuck(rarity[2]) == 0)
			{
				it = 5530;
			}
			if (playerWithHighestLuck.RollLuck(rarity[2]) == 0)
			{
				it = 5633;
			}
			if (playerWithHighestLuck.RollLuck(rarity[2]) == 0)
			{
				it = 5636;
			}
			if (minimumRarity > 1)
			{
				return;
			}
			if (playerWithHighestLuck.RollLuck(rarity[1]) == 0 && Main.dontStarveWorld)
			{
				it = 5121;
			}
			if (playerWithHighestLuck.RollLuck(rarity[1]) == 0 && Main.dontStarveWorld)
			{
				it = 5122;
			}
			if (playerWithHighestLuck.RollLuck(rarity[1]) == 0 && Main.dontStarveWorld)
			{
				it = 5124;
			}
			if (playerWithHighestLuck.RollLuck(rarity[1]) == 0 && Main.dontStarveWorld)
			{
				it = 5123;
			}
			if (playerWithHighestLuck.RollLuck(rarity[1]) == 0)
			{
				it = 5225;
			}
			if (playerWithHighestLuck.RollLuck(rarity[1]) == 0)
			{
				it = 5229;
			}
			if (playerWithHighestLuck.RollLuck(rarity[1]) == 0)
			{
				it = 5232;
			}
			if (playerWithHighestLuck.RollLuck(rarity[1]) == 0)
			{
				it = 5389;
			}
			if (playerWithHighestLuck.RollLuck(rarity[1]) == 0)
			{
				it = 5233;
			}
			if (playerWithHighestLuck.RollLuck(rarity[1]) == 0)
			{
				it = 5241;
			}
			if (playerWithHighestLuck.RollLuck(rarity[1]) == 0)
			{
				it = 5244;
			}
			if (playerWithHighestLuck.RollLuck(rarity[1]) == 0)
			{
				it = 5487;
			}
			if (playerWithHighestLuck.RollLuck(rarity[1]) == 0)
			{
				it = 5242;
			}
			if (playerWithHighestLuck.RollLuck(rarity[1]) == 0)
			{
				it = 5531;
			}
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00006160 File Offset: 0x00004360
		public static void SetupTravelShop_AdjustSlotRarities(int slotItemAttempts, ref int[] rarity)
		{
			if (rarity[5] > 1 && slotItemAttempts > 4700)
			{
				rarity[5] = 1;
			}
			if (rarity[4] > 1 && slotItemAttempts > 4600)
			{
				rarity[4] = 1;
			}
			if (rarity[3] > 1 && slotItemAttempts > 4500)
			{
				rarity[3] = 1;
			}
			if (rarity[2] > 1 && slotItemAttempts > 4400)
			{
				rarity[2] = 1;
			}
			if (rarity[1] > 1 && slotItemAttempts > 4300)
			{
				rarity[1] = 1;
			}
			if (rarity[0] > 1 && slotItemAttempts > 4200)
			{
				rarity[0] = 1;
			}
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x000061E8 File Offset: 0x000043E8
		public static void SetupTravelShop_GetItem(Player playerWithHighestLuck, int[] rarity, ref int it, int minimumRarity = 0)
		{
			if (minimumRarity <= 4 && playerWithHighestLuck.RollLuck(rarity[4]) == 0)
			{
				it = 3309;
			}
			if (minimumRarity <= 3 && playerWithHighestLuck.RollLuck(rarity[3]) == 0)
			{
				it = 3314;
			}
			if (playerWithHighestLuck.RollLuck(rarity[5]) == 0)
			{
				it = 1987;
			}
			if (minimumRarity > 4)
			{
				return;
			}
			if (playerWithHighestLuck.RollLuck(rarity[4]) == 0 && Main.hardMode)
			{
				it = 2270;
			}
			if (playerWithHighestLuck.RollLuck(rarity[4]) == 0 && Main.hardMode)
			{
				it = 4760;
			}
			if (playerWithHighestLuck.RollLuck(rarity[4]) == 0)
			{
				it = 2278;
			}
			if (playerWithHighestLuck.RollLuck(rarity[4]) == 0)
			{
				it = 2271;
			}
			if (minimumRarity > 3)
			{
				return;
			}
			if (playerWithHighestLuck.RollLuck(rarity[3]) == 0 && Main.hardMode && NPC.downedMechBoss1 && NPC.downedMechBoss2 && NPC.downedMechBoss3)
			{
				it = 2223;
			}
			if (playerWithHighestLuck.RollLuck(rarity[3]) == 0)
			{
				it = 2272;
			}
			if (playerWithHighestLuck.RollLuck(rarity[3]) == 0)
			{
				it = 2276;
			}
			if (playerWithHighestLuck.RollLuck(rarity[3]) == 0)
			{
				it = 2284;
			}
			if (playerWithHighestLuck.RollLuck(rarity[3]) == 0)
			{
				it = 2285;
			}
			if (playerWithHighestLuck.RollLuck(rarity[3]) == 0)
			{
				it = 2286;
			}
			if (playerWithHighestLuck.RollLuck(rarity[3]) == 0)
			{
				it = 2287;
			}
			if (playerWithHighestLuck.RollLuck(rarity[3]) == 0)
			{
				it = 4744;
			}
			if (playerWithHighestLuck.RollLuck(rarity[3]) == 0 && NPC.downedBoss3)
			{
				it = 2296;
			}
			if (playerWithHighestLuck.RollLuck(rarity[3]) == 0)
			{
				it = 3628;
			}
			if (playerWithHighestLuck.RollLuck(rarity[3]) == 0 && Main.hardMode)
			{
				it = 4091;
			}
			if (playerWithHighestLuck.RollLuck(rarity[3]) == 0)
			{
				it = 4603;
			}
			if (playerWithHighestLuck.RollLuck(rarity[3]) == 0)
			{
				it = 4604;
			}
			if (playerWithHighestLuck.RollLuck(rarity[3]) == 0)
			{
				it = 5297;
			}
			if (playerWithHighestLuck.RollLuck(rarity[3]) == 0)
			{
				it = 4605;
			}
			if (playerWithHighestLuck.RollLuck(rarity[3]) == 0)
			{
				it = 4550;
			}
			if (minimumRarity > 2)
			{
				return;
			}
			if (playerWithHighestLuck.RollLuck(rarity[2]) == 0)
			{
				it = 5680;
			}
			if (playerWithHighestLuck.RollLuck(rarity[2]) == 0)
			{
				it = 2268;
			}
			if (playerWithHighestLuck.RollLuck(rarity[2]) == 0 && WorldGen.shadowOrbSmashed)
			{
				it = 2269;
			}
			if (playerWithHighestLuck.RollLuck(rarity[2]) == 0)
			{
				it = 1988;
			}
			if (playerWithHighestLuck.RollLuck(rarity[2]) == 0)
			{
				it = 2275;
			}
			if (playerWithHighestLuck.RollLuck(rarity[2]) == 0)
			{
				it = 2279;
			}
			if (playerWithHighestLuck.RollLuck(rarity[2]) == 0)
			{
				it = 2277;
			}
			if (playerWithHighestLuck.RollLuck(rarity[2]) == 0)
			{
				it = 4555;
			}
			if (playerWithHighestLuck.RollLuck(rarity[2]) == 0)
			{
				it = 4321;
			}
			if (playerWithHighestLuck.RollLuck(rarity[2]) == 0)
			{
				it = 4323;
			}
			if (playerWithHighestLuck.RollLuck(rarity[2]) == 0)
			{
				it = 5390;
			}
			if (playerWithHighestLuck.RollLuck(rarity[2]) == 0)
			{
				it = 4549;
			}
			if (playerWithHighestLuck.RollLuck(rarity[2]) == 0)
			{
				it = 4561;
			}
			if (playerWithHighestLuck.RollLuck(rarity[2]) == 0)
			{
				it = 4774;
			}
			if (playerWithHighestLuck.RollLuck(rarity[2]) == 0)
			{
				it = 5136;
			}
			if (playerWithHighestLuck.RollLuck(rarity[2]) == 0)
			{
				it = 5305;
			}
			if (playerWithHighestLuck.RollLuck(rarity[2]) == 0)
			{
				it = 4562;
			}
			if (playerWithHighestLuck.RollLuck(rarity[2]) == 0)
			{
				it = 4558;
			}
			if (playerWithHighestLuck.RollLuck(rarity[2]) == 0)
			{
				it = 4559;
			}
			if (playerWithHighestLuck.RollLuck(rarity[2]) == 0)
			{
				it = 4563;
			}
			if (playerWithHighestLuck.RollLuck(rarity[2]) == 0)
			{
				it = 4666;
			}
			if (playerWithHighestLuck.RollLuck(rarity[2]) == 0 && (NPC.downedDeerclops || NPC.downedSlimeKing || NPC.downedBoss1 || NPC.downedBoss2 || NPC.downedBoss3 || NPC.downedQueenBee || Main.hardMode))
			{
				it = 4347;
				if (Main.hardMode)
				{
					it = 4348;
				}
			}
			if (playerWithHighestLuck.RollLuck(rarity[2]) == 0 && NPC.downedBoss1)
			{
				it = 3262;
			}
			if (playerWithHighestLuck.RollLuck(rarity[2]) == 0 && NPC.downedMechBossAny)
			{
				it = 3284;
			}
			if (minimumRarity > 1)
			{
				return;
			}
			if (playerWithHighestLuck.RollLuck(rarity[1]) == 0)
			{
				it = 5600;
			}
			if (playerWithHighestLuck.RollLuck(rarity[1]) == 0)
			{
				it = 2267;
			}
			if (playerWithHighestLuck.RollLuck(rarity[1]) == 0)
			{
				it = 2214;
			}
			if (playerWithHighestLuck.RollLuck(rarity[1]) == 0)
			{
				it = 2215;
			}
			if (playerWithHighestLuck.RollLuck(rarity[1]) == 0)
			{
				it = 2216;
			}
			if (playerWithHighestLuck.RollLuck(rarity[1]) == 0)
			{
				it = 2217;
			}
			if (playerWithHighestLuck.RollLuck(rarity[1]) == 0)
			{
				it = 3624;
			}
			if (playerWithHighestLuck.RollLuck(rarity[1]) == 0)
			{
				it = 2273;
			}
			if (playerWithHighestLuck.RollLuck(rarity[1]) == 0)
			{
				it = 2274;
			}
			if (minimumRarity > 0)
			{
				return;
			}
			if (playerWithHighestLuck.RollLuck(rarity[0]) == 0)
			{
				it = 2266;
			}
			if (playerWithHighestLuck.RollLuck(rarity[0]) == 0)
			{
				it = 2281 + Main.rand.Next(3);
			}
			if (playerWithHighestLuck.RollLuck(rarity[0]) == 0)
			{
				it = 2258;
			}
			if (playerWithHighestLuck.RollLuck(rarity[0]) == 0)
			{
				it = 2242;
			}
			if (playerWithHighestLuck.RollLuck(rarity[0]) == 0)
			{
				it = 2260;
			}
			if (playerWithHighestLuck.RollLuck(rarity[0]) == 0)
			{
				it = 3637;
			}
			if (playerWithHighestLuck.RollLuck(rarity[0]) == 0)
			{
				it = 4420;
			}
			if (playerWithHighestLuck.RollLuck(rarity[0]) == 0)
			{
				it = 3119;
			}
			if (playerWithHighestLuck.RollLuck(rarity[0]) == 0)
			{
				it = 3118;
			}
			if (playerWithHighestLuck.RollLuck(rarity[0]) == 0)
			{
				it = 3099;
			}
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00006754 File Offset: 0x00004954
		public static void SetupTravelShop()
		{
			for (int i = 0; i < Main.travelShop.Length; i++)
			{
				Main.travelShop[i] = 0;
			}
			Player playerWithHighestLuck = Player.GetPlayerWithHighestLuck();
			int num = Main.rand.Next(4, 7);
			if (playerWithHighestLuck.RollLuck(4) == 0)
			{
				num++;
			}
			if (playerWithHighestLuck.RollLuck(8) == 0)
			{
				num++;
			}
			if (playerWithHighestLuck.RollLuck(16) == 0)
			{
				num++;
			}
			if (playerWithHighestLuck.RollLuck(32) == 0)
			{
				num++;
			}
			if (Main.expertMode && playerWithHighestLuck.RollLuck(2) == 0)
			{
				num++;
			}
			if (NPC.peddlersSatchelWasUsed)
			{
				num++;
			}
			if (Main.tenthAnniversaryWorld)
			{
				if (!Main.getGoodWorld)
				{
					num++;
				}
				num++;
			}
			int num2 = 0;
			int j = 0;
			int[] array = new int[]
			{
				100,
				200,
				300,
				400,
				500,
				600
			};
			int[] rarity = array;
			int k = 0;
			if (Main.hardMode)
			{
				int num3 = 0;
				while (k < 5000)
				{
					k++;
					Chest.SetupTravelShop_AdjustSlotRarities(k, ref rarity);
					Chest.SetupTravelShop_GetItem(playerWithHighestLuck, rarity, ref num3, 2);
					if (Chest.SetupTravelShop_CanAddItemToShop(num3))
					{
						Chest.SetupTravelShop_AddToShop(num3, ref j, ref num2);
						break;
					}
				}
			}
			while (j < num)
			{
				int num4 = 0;
				Chest.SetupTravelShop_GetItem(playerWithHighestLuck, array, ref num4, 0);
				if (Chest.SetupTravelShop_CanAddItemToShop(num4))
				{
					Chest.SetupTravelShop_AddToShop(num4, ref j, ref num2);
				}
			}
			rarity = array;
			k = 0;
			int num5 = 0;
			while (k < 5000)
			{
				k++;
				Chest.SetupTravelShop_AdjustSlotRarities(k, ref rarity);
				Chest.SetupTravelShop_GetPainting(playerWithHighestLuck, rarity, ref num5, 0);
				if (Chest.SetupTravelShop_CanAddItemToShop(num5))
				{
					Chest.SetupTravelShop_AddToShop(num5, ref j, ref num2);
					return;
				}
			}
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x000068D0 File Offset: 0x00004AD0
		public void SetupShop(int type)
		{
			ShoppingSettings currentShoppingSettings = Main.LocalPlayer.currentShoppingSettings;
			Item[] array = this.item;
			for (int i = 0; i < this.maxItems; i++)
			{
				array[i] = new Item();
			}
			int num = 0;
			if (type == 1)
			{
				array[num].SetDefaults(88, null);
				num++;
				array[num].SetDefaults(87, null);
				num++;
				array[num].SetDefaults(35, null);
				num++;
				array[num].SetDefaults(1991, null);
				num++;
				array[num].SetDefaults(3509, null);
				num++;
				array[num].SetDefaults(3506, null);
				num++;
				array[num].SetDefaults(8, null);
				num++;
				if (Main.notTheBeesWorld && !Main.remixWorld)
				{
					array[num].SetDefaults(4388, null);
					num++;
				}
				array[num].SetDefaults(28, null);
				num++;
				if (Main.hardMode)
				{
					array[num].SetDefaults(188, null);
					num++;
				}
				array[num].SetDefaults(110, null);
				num++;
				if (Main.hardMode)
				{
					array[num].SetDefaults(189, null);
					num++;
				}
				array[num].SetDefaults(40, null);
				num++;
				array[num].SetDefaults(42, null);
				num++;
				array[num].SetDefaults(965, null);
				num++;
				if (Main.player[Main.myPlayer].ZoneSnow)
				{
					array[num].SetDefaults(967, null);
					num++;
				}
				if (Main.player[Main.myPlayer].ZoneJungle || (Main.tenthAnniversaryWorld && Main.notTheBeesWorld && !Main.remixWorld))
				{
					array[num].SetDefaults(33, null);
					num++;
				}
				if (Main.dayTime && Main.IsItAHappyWindyDay)
				{
					array[num++].SetDefaults(4074, null);
				}
				if (Main.bloodMoon)
				{
					array[num].SetDefaults(279, null);
					num++;
				}
				if (!Main.dayTime)
				{
					array[num++].SetDefaults(282, null);
				}
				if (BirthdayParty.PartyIsUp)
				{
					array[num++].SetDefaults(5643, null);
				}
				if (NPC.downedBoss3)
				{
					array[num].SetDefaults(346, null);
					num++;
				}
				if (Main.hardMode)
				{
					array[num].SetDefaults(488, null);
					num++;
				}
				for (int j = 0; j < 58; j++)
				{
					if (Main.player[Main.myPlayer].inventory[j].type == 930)
					{
						array[num].SetDefaults(931, null);
						num++;
						array[num].SetDefaults(1614, null);
						num++;
						break;
					}
				}
				array[num].SetDefaults(1786, null);
				num++;
				if (Main.hardMode)
				{
					array[num].SetDefaults(1348, null);
					num++;
				}
				if (Main.hardMode)
				{
					array[num].SetDefaults(3198, null);
					num++;
				}
				if (NPC.downedBoss2 || NPC.downedBoss3 || Main.hardMode)
				{
					array[num++].SetDefaults(4063, null);
					array[num++].SetDefaults(4673, null);
				}
				if (Main.player[Main.myPlayer].HasItem(3107))
				{
					array[num].SetDefaults(3108, null);
					num++;
				}
			}
			else if (type == 2)
			{
				array[num].SetDefaults(97, null);
				num++;
				if (Main.bloodMoon || Main.hardMode)
				{
					if (WorldGen.SavedOreTiers.Silver == 168)
					{
						array[num].SetDefaults(4915, null);
						num++;
					}
					else
					{
						array[num].SetDefaults(278, null);
						num++;
					}
				}
				if ((NPC.downedBoss2 && !Main.dayTime) || Main.hardMode)
				{
					array[num].SetDefaults(47, null);
					num++;
				}
				array[num].SetDefaults(95, null);
				num++;
				array[num].SetDefaults(98, null);
				num++;
				if (Main.player[Main.myPlayer].ZoneGraveyard && NPC.downedBoss3)
				{
					array[num++].SetDefaults(4703, null);
				}
				if (!Main.dayTime)
				{
					array[num].SetDefaults(324, null);
					num++;
				}
				if (Main.hardMode)
				{
					array[num].SetDefaults(534, null);
					num++;
				}
				if (Main.hardMode)
				{
					array[num].SetDefaults(1432, null);
					num++;
				}
				if (Main.hardMode)
				{
					array[num].SetDefaults(2177, null);
					num++;
				}
				if (Main.player[Main.myPlayer].HasItem(1258))
				{
					array[num].SetDefaults(1261, null);
					num++;
				}
				if (Main.player[Main.myPlayer].HasItem(1835))
				{
					array[num].SetDefaults(1836, null);
					num++;
				}
				if (Main.player[Main.myPlayer].HasItem(3107))
				{
					array[num].SetDefaults(3108, null);
					num++;
				}
				if (Main.player[Main.myPlayer].HasItem(1782))
				{
					array[num].SetDefaults(1783, null);
					num++;
				}
				if (Main.player[Main.myPlayer].HasItem(1784))
				{
					array[num].SetDefaults(1785, null);
					num++;
				}
				if (Main.halloween)
				{
					array[num].SetDefaults(1736, null);
					num++;
					array[num].SetDefaults(1737, null);
					num++;
					array[num].SetDefaults(1738, null);
					num++;
				}
			}
			else if (type == 3)
			{
				if (Main.bloodMoon)
				{
					if (WorldGen.crimson)
					{
						if (!Main.remixWorld || (Main.tenthAnniversaryWorld && !Main.getGoodWorld))
						{
							array[num].SetDefaults(2886, null);
							num++;
						}
						array[num].SetDefaults(2171, null);
						num++;
						array[num].SetDefaults(4508, null);
						num++;
					}
					else
					{
						if (!Main.remixWorld || (Main.tenthAnniversaryWorld && !Main.getGoodWorld))
						{
							array[num].SetDefaults(67, null);
							num++;
						}
						array[num].SetDefaults(59, null);
						num++;
						array[num].SetDefaults(4504, null);
						num++;
					}
				}
				else
				{
					if (!Main.remixWorld || Main.infectedSeed || (Main.tenthAnniversaryWorld && !Main.getGoodWorld))
					{
						array[num].SetDefaults(66, null);
						num++;
					}
					array[num].SetDefaults(62, null);
					num++;
					array[num].SetDefaults(63, null);
					num++;
					array[num].SetDefaults(745, null);
					num++;
				}
				if (Main.hardMode && Main.player[Main.myPlayer].ZoneGraveyard)
				{
					if (WorldGen.crimson)
					{
						array[num].SetDefaults(59, null);
					}
					else
					{
						array[num].SetDefaults(2171, null);
					}
					num++;
				}
				array[num].SetDefaults(27, null);
				num++;
				array[num].SetDefaults(5309, null);
				num++;
				array[num].SetDefaults(114, null);
				num++;
				array[num].SetDefaults(1828, null);
				num++;
				array[num].SetDefaults(747, null);
				num++;
				if (Main.hardMode)
				{
					array[num].SetDefaults(746, null);
					num++;
				}
				if (Main.hardMode)
				{
					array[num].SetDefaults(369, null);
					num++;
				}
				if (Main.hardMode)
				{
					array[num].SetDefaults(4505, null);
					num++;
				}
				if (Main.player[Main.myPlayer].ZoneUnderworldHeight)
				{
					array[num++].SetDefaults(5214, null);
				}
				else if (Main.player[Main.myPlayer].ZoneGlowshroom)
				{
					array[num++].SetDefaults(194, null);
				}
				if (Main.halloween)
				{
					array[num].SetDefaults(1853, null);
					num++;
					array[num].SetDefaults(1854, null);
					num++;
				}
				array[num++].SetDefaults(3215, null);
				array[num++].SetDefaults(3216, null);
				array[num++].SetDefaults(3219, null);
				if (WorldGen.crimson)
				{
					array[num++].SetDefaults(3218, null);
				}
				else
				{
					array[num++].SetDefaults(3217, null);
				}
				array[num++].SetDefaults(3220, null);
				array[num++].SetDefaults(3221, null);
				array[num++].SetDefaults(3222, null);
				array[num++].SetDefaults(4047, null);
				array[num++].SetDefaults(4045, null);
				array[num++].SetDefaults(4044, null);
				array[num++].SetDefaults(4043, null);
				array[num++].SetDefaults(4042, null);
				array[num++].SetDefaults(4046, null);
				array[num++].SetDefaults(4041, null);
				array[num++].SetDefaults(4241, null);
				array[num++].SetDefaults(4048, null);
				if (Main.hardMode)
				{
					switch (Main.moonPhase / 2)
					{
					case 0:
						array[num++].SetDefaults(4430, null);
						array[num++].SetDefaults(4431, null);
						array[num++].SetDefaults(4432, null);
						break;
					case 1:
						array[num++].SetDefaults(4433, null);
						array[num++].SetDefaults(4434, null);
						array[num++].SetDefaults(4435, null);
						break;
					case 2:
						array[num++].SetDefaults(4436, null);
						array[num++].SetDefaults(4437, null);
						array[num++].SetDefaults(4438, null);
						break;
					default:
						array[num++].SetDefaults(4439, null);
						array[num++].SetDefaults(4440, null);
						array[num++].SetDefaults(4441, null);
						break;
					}
				}
				else
				{
					switch (Main.moonPhase / 2)
					{
					case 0:
						array[num++].SetDefaults(4430, null);
						array[num++].SetDefaults(4431, null);
						break;
					case 1:
						array[num++].SetDefaults(4433, null);
						array[num++].SetDefaults(4434, null);
						break;
					case 2:
						array[num++].SetDefaults(4436, null);
						array[num++].SetDefaults(4437, null);
						break;
					default:
						array[num++].SetDefaults(4439, null);
						array[num++].SetDefaults(4440, null);
						break;
					}
				}
				if (!Main.hardMode && Main.vampireSeed && Main.infectedSeed)
				{
					array[num++].SetDefaults(8, null);
					if (WorldGen.crimson)
					{
						array[num++].SetDefaults(4386, null);
					}
					else
					{
						array[num++].SetDefaults(4385, null);
					}
				}
			}
			else if (type == 4)
			{
				array[num].SetDefaults(168, null);
				num++;
				array[num].SetDefaults(166, null);
				num++;
				if ((NPC.downedBoss1 || NPC.downedSlimeKing) && !Main.dayTime)
				{
					array[num].SetDefaults(5542, null);
					num++;
				}
				array[num].SetDefaults(167, null);
				num++;
				if (Main.hardMode)
				{
					array[num].SetDefaults(265, null);
					num++;
				}
				array[num++].SetDefaults(5481, null);
				array[num++].SetDefaults(5464, null);
				if (Main.hardMode && NPC.downedPlantBoss && NPC.downedPirates)
				{
					array[num].SetDefaults(937, null);
					num++;
				}
				if (Main.hardMode)
				{
					array[num].SetDefaults(1347, null);
					num++;
				}
				for (int k = 0; k < 58; k++)
				{
					if (Main.player[Main.myPlayer].inventory[k].type == 4827)
					{
						array[num].SetDefaults(4827, null);
						num++;
						break;
					}
				}
				for (int l = 0; l < 58; l++)
				{
					if (Main.player[Main.myPlayer].inventory[l].type == 4824)
					{
						array[num].SetDefaults(4824, null);
						num++;
						break;
					}
				}
				for (int m = 0; m < 58; m++)
				{
					if (Main.player[Main.myPlayer].inventory[m].type == 4825)
					{
						array[num].SetDefaults(4825, null);
						num++;
						break;
					}
				}
				for (int n = 0; n < 58; n++)
				{
					if (Main.player[Main.myPlayer].inventory[n].type == 4826)
					{
						array[num].SetDefaults(4826, null);
						num++;
						break;
					}
				}
			}
			else if (type == 5)
			{
				array[num].SetDefaults(254, null);
				num++;
				array[num].SetDefaults(981, null);
				num++;
				if (Main.dayTime)
				{
					array[num].SetDefaults(242, null);
					num++;
				}
				if (Main.moonPhase == 0)
				{
					array[num].SetDefaults(245, null);
					num++;
					array[num].SetDefaults(246, null);
					num++;
					if (!Main.dayTime)
					{
						array[num++].SetDefaults(1288, null);
						array[num++].SetDefaults(1289, null);
					}
				}
				else if (Main.moonPhase == 1)
				{
					array[num].SetDefaults(325, null);
					num++;
					array[num].SetDefaults(326, null);
					num++;
				}
				array[num].SetDefaults(269, null);
				num++;
				array[num].SetDefaults(270, null);
				num++;
				array[num].SetDefaults(271, null);
				num++;
				if (NPC.downedClown)
				{
					array[num].SetDefaults(503, null);
					num++;
					array[num].SetDefaults(504, null);
					num++;
					array[num].SetDefaults(505, null);
					num++;
				}
				if (Main.bloodMoon)
				{
					array[num].SetDefaults(322, null);
					num++;
					if (!Main.dayTime)
					{
						array[num++].SetDefaults(3362, null);
						array[num++].SetDefaults(3363, null);
					}
				}
				if (NPC.downedAncientCultist)
				{
					if (Main.dayTime)
					{
						array[num++].SetDefaults(2856, null);
						array[num++].SetDefaults(2858, null);
					}
					else
					{
						array[num++].SetDefaults(2857, null);
						array[num++].SetDefaults(2859, null);
					}
				}
				if (NPC.AnyNPCs(441))
				{
					array[num++].SetDefaults(3242, null);
					array[num++].SetDefaults(3243, null);
					array[num++].SetDefaults(3244, null);
				}
				if (Main.player[Main.myPlayer].ZoneGraveyard)
				{
					array[num++].SetDefaults(4685, null);
					array[num++].SetDefaults(4686, null);
					array[num++].SetDefaults(4704, null);
					array[num++].SetDefaults(4705, null);
					array[num++].SetDefaults(4706, null);
					array[num++].SetDefaults(4707, null);
					array[num++].SetDefaults(4708, null);
					array[num++].SetDefaults(4709, null);
				}
				if (Main.player[Main.myPlayer].ZoneSnow)
				{
					array[num].SetDefaults(1429, null);
					num++;
				}
				if (Main.halloween)
				{
					array[num].SetDefaults(1740, null);
					num++;
				}
				if (Main.hardMode)
				{
					if (Main.moonPhase == 2)
					{
						array[num].SetDefaults(869, null);
						num++;
					}
					if (Main.moonPhase == 3)
					{
						array[num].SetDefaults(4994, null);
						num++;
						array[num].SetDefaults(4997, null);
						num++;
					}
					if (Main.moonPhase == 4)
					{
						array[num].SetDefaults(864, null);
						num++;
						array[num].SetDefaults(865, null);
						num++;
					}
					if (Main.moonPhase == 5)
					{
						array[num].SetDefaults(4995, null);
						num++;
						array[num].SetDefaults(4998, null);
						num++;
					}
					if (Main.moonPhase == 6)
					{
						array[num].SetDefaults(873, null);
						num++;
						array[num].SetDefaults(874, null);
						num++;
						array[num].SetDefaults(875, null);
						num++;
					}
					if (Main.moonPhase == 7)
					{
						array[num].SetDefaults(4996, null);
						num++;
						array[num].SetDefaults(4999, null);
						num++;
					}
				}
				if (NPC.downedFrost)
				{
					if (Main.dayTime)
					{
						array[num].SetDefaults(1275, null);
						num++;
					}
					else
					{
						array[num].SetDefaults(1276, null);
						num++;
					}
				}
				if (Main.halloween)
				{
					array[num++].SetDefaults(3246, null);
					array[num++].SetDefaults(3247, null);
				}
				if (BirthdayParty.PartyIsUp)
				{
					array[num++].SetDefaults(3730, null);
					array[num++].SetDefaults(3731, null);
					array[num++].SetDefaults(3733, null);
					array[num++].SetDefaults(3734, null);
					array[num++].SetDefaults(3735, null);
				}
				if (num < 38 && Main.LocalPlayer.golferScoreAccumulated >= 2000)
				{
					array[num++].SetDefaults(4744, null);
				}
				array[num++].SetDefaults(5308, null);
				if (num < 38)
				{
					array[num++].SetDefaults(5630, null);
				}
			}
			else if (type == 6)
			{
				array[num].SetDefaults(128, null);
				num++;
				array[num].SetDefaults(486, null);
				num++;
				array[num].SetDefaults(398, null);
				num++;
				array[num].SetDefaults(84, null);
				num++;
				array[num].SetDefaults(407, null);
				num++;
				array[num].SetDefaults(161, null);
				num++;
				array[num++].SetDefaults(5324, null);
			}
			else if (type == 7)
			{
				array[num].SetDefaults(487, null);
				num++;
				array[num].SetDefaults(496, null);
				num++;
				array[num].SetDefaults(500, null);
				num++;
				array[num].SetDefaults(507, null);
				num++;
				array[num].SetDefaults(508, null);
				num++;
				array[num].SetDefaults(531, null);
				num++;
				array[num].SetDefaults(149, null);
				num++;
				array[num].SetDefaults(576, null);
				num++;
				array[num].SetDefaults(3186, null);
				num++;
				if (Main.hardMode && Main.bloodMoon)
				{
					array[num++].SetDefaults(5461, null);
				}
				if (Main.halloween)
				{
					array[num].SetDefaults(1739, null);
					num++;
				}
			}
			else if (type == 8)
			{
				array[num].SetDefaults(509, null);
				num++;
				array[num].SetDefaults(850, null);
				num++;
				array[num].SetDefaults(851, null);
				num++;
				array[num].SetDefaults(3612, null);
				num++;
				array[num].SetDefaults(510, null);
				num++;
				array[num].SetDefaults(530, null);
				num++;
				array[num].SetDefaults(513, null);
				num++;
				array[num].SetDefaults(538, null);
				num++;
				array[num].SetDefaults(529, null);
				num++;
				array[num].SetDefaults(541, null);
				num++;
				array[num].SetDefaults(542, null);
				num++;
				array[num].SetDefaults(543, null);
				num++;
				array[num].SetDefaults(852, null);
				num++;
				array[num].SetDefaults(853, null);
				num++;
				array[num++].SetDefaults(4261, null);
				array[num++].SetDefaults(3707, null);
				array[num].SetDefaults(2739, null);
				num++;
				array[num].SetDefaults(849, null);
				num++;
				array[num++].SetDefaults(1263, null);
				array[num++].SetDefaults(3616, null);
				array[num++].SetDefaults(3725, null);
				array[num++].SetDefaults(2799, null);
				array[num++].SetDefaults(3619, null);
				array[num++].SetDefaults(3627, null);
				array[num++].SetDefaults(3629, null);
				array[num++].SetDefaults(585, null);
				array[num++].SetDefaults(584, null);
				array[num++].SetDefaults(583, null);
				array[num++].SetDefaults(4484, null);
				array[num++].SetDefaults(4485, null);
				if (Main.player[Main.myPlayer].ZoneGraveyard)
				{
					array[num].SetDefaults(4409, null);
					num++;
				}
				if (NPC.AnyNPCs(369) && (Main.moonPhase == 1 || Main.moonPhase == 3 || Main.moonPhase == 5 || Main.moonPhase == 7))
				{
					array[num].SetDefaults(2295, null);
					num++;
				}
			}
			else if (type == 9)
			{
				array[num].SetDefaults(588, null);
				num++;
				array[num].SetDefaults(589, null);
				num++;
				array[num].SetDefaults(590, null);
				num++;
				array[num].SetDefaults(597, null);
				num++;
				array[num].SetDefaults(598, null);
				num++;
				array[num].SetDefaults(596, null);
				num++;
				for (int num2 = 1873; num2 < 1906; num2++)
				{
					array[num].SetDefaults(num2, null);
					num++;
				}
			}
			else if (type == 10)
			{
				if (NPC.downedMechBossAny)
				{
					array[num].SetDefaults(756, null);
					num++;
					array[num].SetDefaults(787, null);
					num++;
				}
				array[num].SetDefaults(868, null);
				num++;
				if (NPC.downedPlantBoss)
				{
					array[num].SetDefaults(1551, null);
					num++;
				}
				array[num].SetDefaults(1181, null);
				num++;
				array[num++].SetDefaults(5231, null);
				if (!Main.remixWorld || (Main.tenthAnniversaryWorld && !Main.getGoodWorld))
				{
					array[num++].SetDefaults(783, null);
				}
			}
			else if (type == 11)
			{
				if (!Main.remixWorld || (Main.tenthAnniversaryWorld && !Main.getGoodWorld))
				{
					array[num++].SetDefaults(779, null);
				}
				if (Main.moonPhase >= 4 && Main.hardMode)
				{
					array[num++].SetDefaults(748, null);
				}
				else
				{
					array[num++].SetDefaults(839, null);
					array[num++].SetDefaults(840, null);
					array[num++].SetDefaults(841, null);
				}
				if (NPC.downedGolemBoss)
				{
					array[num++].SetDefaults(948, null);
				}
				if (Main.hardMode)
				{
					array[num++].SetDefaults(3623, null);
				}
				array[num++].SetDefaults(3603, null);
				array[num++].SetDefaults(3604, null);
				array[num++].SetDefaults(3607, null);
				array[num++].SetDefaults(3605, null);
				array[num++].SetDefaults(3606, null);
				array[num++].SetDefaults(3608, null);
				array[num++].SetDefaults(3618, null);
				array[num++].SetDefaults(3602, null);
				array[num++].SetDefaults(3663, null);
				array[num++].SetDefaults(3609, null);
				array[num++].SetDefaults(3610, null);
				if (Main.hardMode || !Main.getGoodWorld)
				{
					array[num++].SetDefaults(995, null);
				}
				if (NPC.downedBoss1 && NPC.downedBoss2 && NPC.downedBoss3)
				{
					array[num++].SetDefaults(2203, null);
				}
				if (WorldGen.crimson)
				{
					array[num++].SetDefaults(2193, null);
				}
				else
				{
					array[num++].SetDefaults(4142, null);
				}
				if (Main.player[Main.myPlayer].ZoneGraveyard)
				{
					array[num++].SetDefaults(2192, null);
				}
				bool zoneJungle = Main.player[Main.myPlayer].ZoneJungle;
				if (zoneJungle)
				{
					array[num++].SetDefaults(2204, null);
				}
				if (zoneJungle && NPC.downedGolemBoss)
				{
					array[num++].SetDefaults(2195, null);
				}
				if (Main.player[Main.myPlayer].ZoneSnow)
				{
					array[num++].SetDefaults(2198, null);
				}
				if (Main.player[Main.myPlayer].ZoneSkyHeight)
				{
					array[num++].SetDefaults(2197, null);
				}
				if (!Main.remixWorld || (Main.tenthAnniversaryWorld && !Main.getGoodWorld))
				{
					if (Main.eclipse || Main.bloodMoon)
					{
						if (WorldGen.crimson)
						{
							array[num++].SetDefaults(784, null);
						}
						else
						{
							array[num++].SetDefaults(782, null);
						}
					}
					else if (Main.player[Main.myPlayer].ZoneHallow)
					{
						array[num++].SetDefaults(781, null);
					}
					else
					{
						array[num++].SetDefaults(780, null);
					}
					if (NPC.downedMoonlord)
					{
						array[num++].SetDefaults(5392, null);
						array[num++].SetDefaults(5393, null);
						array[num++].SetDefaults(5394, null);
					}
				}
				if (Main.hardMode)
				{
					array[num++].SetDefaults(1344, null);
					array[num++].SetDefaults(4472, null);
				}
				if (Main.halloween)
				{
					array[num++].SetDefaults(1742, null);
				}
			}
			else if (type == 12)
			{
				array[num++].SetDefaults(1120, null);
				array[num++].SetDefaults(5920, null);
				if (Main.halloween)
				{
					array[num++].SetDefaults(3248, null);
					array[num++].SetDefaults(1741, null);
				}
				array[num++].SetDefaults(1037, null);
				array[num++].SetDefaults(2874, null);
				if (Main.netMode == 1)
				{
					array[num++].SetDefaults(1969, null);
				}
				if (Main.moonPhase == 0)
				{
					array[num++].SetDefaults(2871, null);
					array[num++].SetDefaults(2872, null);
				}
				if (!Main.dayTime && Main.bloodMoon)
				{
					array[num++].SetDefaults(4663, null);
				}
				if (Main.player[Main.myPlayer].ZoneGraveyard)
				{
					array[num++].SetDefaults(4662, null);
				}
			}
			else if (type == 13)
			{
				array[num].SetDefaults(859, null);
				num++;
				if (Main.LocalPlayer.golferScoreAccumulated >= 500)
				{
					array[num++].SetDefaults(4743, null);
				}
				array[num].SetDefaults(1000, null);
				num++;
				array[num].SetDefaults(1168, null);
				num++;
				if (Main.dayTime)
				{
					array[num].SetDefaults(1449, null);
					num++;
				}
				else
				{
					array[num].SetDefaults(4552, null);
					num++;
				}
				array[num].SetDefaults(1345, null);
				num++;
				array[num].SetDefaults(1450, null);
				num++;
				array[num++].SetDefaults(3253, null);
				array[num++].SetDefaults(4553, null);
				array[num++].SetDefaults(2700, null);
				array[num++].SetDefaults(2738, null);
				array[num++].SetDefaults(4470, null);
				array[num++].SetDefaults(4681, null);
				if (Main.player[Main.myPlayer].ZoneGraveyard)
				{
					array[num++].SetDefaults(4682, null);
				}
				if (LanternNight.LanternsUp)
				{
					array[num++].SetDefaults(4702, null);
				}
				if (Main.player[Main.myPlayer].HasItem(3548))
				{
					array[num].SetDefaults(3548, null);
					num++;
				}
				if (NPC.AnyNPCs(229))
				{
					array[num++].SetDefaults(3369, null);
				}
				if (NPC.downedGolemBoss)
				{
					array[num++].SetDefaults(3546, null);
				}
				if (Main.hardMode)
				{
					array[num].SetDefaults(3214, null);
					num++;
					array[num].SetDefaults(2868, null);
					num++;
					array[num].SetDefaults(970, null);
					num++;
					array[num].SetDefaults(971, null);
					num++;
					array[num].SetDefaults(972, null);
					num++;
					array[num].SetDefaults(973, null);
					num++;
				}
				array[num++].SetDefaults(4791, null);
				array[num++].SetDefaults(3747, null);
				array[num++].SetDefaults(3732, null);
				array[num++].SetDefaults(3742, null);
				if (BirthdayParty.PartyIsUp)
				{
					array[num++].SetDefaults(3749, null);
					array[num++].SetDefaults(3746, null);
					array[num++].SetDefaults(3739, null);
					array[num++].SetDefaults(3740, null);
					array[num++].SetDefaults(3741, null);
					array[num++].SetDefaults(3737, null);
					array[num++].SetDefaults(3738, null);
					array[num++].SetDefaults(3736, null);
					array[num++].SetDefaults(3745, null);
					array[num++].SetDefaults(3744, null);
					array[num++].SetDefaults(3743, null);
				}
			}
			else if (type == 14)
			{
				array[num].SetDefaults(771, null);
				num++;
				if (Main.bloodMoon)
				{
					array[num].SetDefaults(772, null);
					num++;
				}
				if (!Main.dayTime || Main.eclipse)
				{
					array[num].SetDefaults(773, null);
					num++;
				}
				if (Main.eclipse)
				{
					array[num].SetDefaults(774, null);
					num++;
				}
				if (NPC.downedMartians)
				{
					array[num++].SetDefaults(4445, null);
					if (Main.bloodMoon || Main.eclipse)
					{
						array[num++].SetDefaults(4446, null);
					}
				}
				if (Main.hardMode)
				{
					array[num].SetDefaults(4459, null);
					num++;
				}
				if (Main.hardMode)
				{
					array[num].SetDefaults(760, null);
					num++;
				}
				if (Main.hardMode)
				{
					array[num].SetDefaults(1346, null);
					num++;
				}
				if (Main.hardMode)
				{
					array[num++].SetDefaults(5452, null);
					array[num++].SetDefaults(5451, null);
					array[num++].SetDefaults(5738, null);
				}
				array[num].SetDefaults(5598, null);
				num++;
				array[num].SetDefaults(5599, null);
				num++;
				if (Main.player[Main.myPlayer].ZoneGraveyard)
				{
					array[num].SetDefaults(4409, null);
					num++;
				}
				if (Main.player[Main.myPlayer].ZoneGraveyard)
				{
					array[num].SetDefaults(4392, null);
					num++;
				}
				if (Main.halloween)
				{
					array[num].SetDefaults(1743, null);
					num++;
					array[num].SetDefaults(1744, null);
					num++;
					array[num].SetDefaults(1745, null);
					num++;
				}
				if (NPC.downedMartians)
				{
					array[num++].SetDefaults(2862, null);
					array[num++].SetDefaults(3109, null);
				}
				if (Main.player[Main.myPlayer].HasItem(3384) || Main.player[Main.myPlayer].HasItem(3664))
				{
					array[num].SetDefaults(3664, null);
					num++;
				}
				array[num].SetDefaults(5928, null);
				num++;
			}
			else if (type == 15)
			{
				array[num].SetDefaults(1071, null);
				num++;
				array[num].SetDefaults(1072, null);
				num++;
				array[num].SetDefaults(1100, null);
				num++;
				for (int num3 = 1073; num3 <= 1084; num3++)
				{
					array[num].SetDefaults(num3, null);
					num++;
				}
				array[num].SetDefaults(1097, null);
				num++;
				array[num].SetDefaults(1099, null);
				num++;
				array[num].SetDefaults(1098, null);
				num++;
				array[num].SetDefaults(1966, null);
				num++;
				if (Main.hardMode)
				{
					array[num].SetDefaults(1967, null);
					num++;
					array[num].SetDefaults(1968, null);
					num++;
				}
				if (Main.player[Main.myPlayer].ZoneGraveyard)
				{
					array[num].SetDefaults(4668, null);
					num++;
					if (NPC.downedPlantBoss || NPC.AnyNPCs(124))
					{
						array[num].SetDefaults(5344, null);
						num++;
					}
				}
			}
			else if (type == 25)
			{
				if (Main.xMas)
				{
					int num4 = 1948;
					while (num4 <= 1957 && num < 39)
					{
						array[num].SetDefaults(num4, null);
						num4++;
						num++;
					}
				}
				int num5 = 2158;
				while (num5 <= 2160 && num < 39)
				{
					array[num].SetDefaults(num5, null);
					num5++;
					num++;
				}
				int num6 = 2008;
				while (num6 <= 2014 && num < 39)
				{
					array[num].SetDefaults(num6, null);
					num6++;
					num++;
				}
				if (!Main.player[Main.myPlayer].ZoneGraveyard)
				{
					array[num].SetDefaults(1490, null);
					num++;
					if (Main.moonPhase <= 1)
					{
						array[num].SetDefaults(1481, null);
						num++;
					}
					else if (Main.moonPhase <= 3)
					{
						array[num].SetDefaults(1482, null);
						num++;
					}
					else if (Main.moonPhase <= 5)
					{
						array[num].SetDefaults(1483, null);
						num++;
					}
					else
					{
						array[num].SetDefaults(1484, null);
						num++;
					}
				}
				if (Main.player[Main.myPlayer].ShoppingZone_Forest)
				{
					array[num].SetDefaults(5245, null);
					num++;
				}
				if (Main.player[Main.myPlayer].ZoneCrimson)
				{
					array[num].SetDefaults(1492, null);
					num++;
				}
				if (Main.player[Main.myPlayer].ZoneCorrupt)
				{
					array[num].SetDefaults(1488, null);
					num++;
				}
				if (Main.player[Main.myPlayer].ZoneHallow)
				{
					array[num].SetDefaults(1489, null);
					num++;
				}
				if (Main.player[Main.myPlayer].ZoneJungle)
				{
					array[num].SetDefaults(1486, null);
					num++;
				}
				if (Main.player[Main.myPlayer].ZoneSnow)
				{
					array[num].SetDefaults(5491, null);
					num++;
					array[num].SetDefaults(1487, null);
					num++;
				}
				if (Main.player[Main.myPlayer].ZoneDesert)
				{
					array[num].SetDefaults(1491, null);
					num++;
				}
				if (Main.bloodMoon)
				{
					array[num].SetDefaults(1493, null);
					num++;
				}
				if (!Main.player[Main.myPlayer].ZoneGraveyard)
				{
					if (Main.player[Main.myPlayer].ZoneSkyHeight)
					{
						array[num].SetDefaults(1485, null);
						num++;
					}
					if (Main.player[Main.myPlayer].ZoneSkyHeight && Main.hardMode)
					{
						array[num].SetDefaults(1494, null);
						num++;
					}
				}
				if (Main.IsItStorming)
				{
					array[num].SetDefaults(5251, null);
					num++;
				}
				if (Main.player[Main.myPlayer].ZoneGraveyard)
				{
					array[num].SetDefaults(4723, null);
					num++;
					array[num].SetDefaults(4724, null);
					num++;
					array[num].SetDefaults(4725, null);
					num++;
					array[num].SetDefaults(4726, null);
					num++;
					array[num].SetDefaults(4727, null);
					num++;
					array[num].SetDefaults(5257, null);
					num++;
					array[num].SetDefaults(4728, null);
					num++;
					array[num].SetDefaults(4729, null);
					num++;
				}
			}
			else if (type == 16)
			{
				array[num++].SetDefaults(1430, null);
				array[num++].SetDefaults(986, null);
				if (NPC.AnyNPCs(108))
				{
					array[num++].SetDefaults(2999, null);
				}
				if (Main.player[Main.myPlayer].ZoneJungle)
				{
					array[num++].SetDefaults(6147, null);
				}
				if (!Main.dayTime)
				{
					array[num++].SetDefaults(1158, null);
				}
				if (Main.hardMode && NPC.downedPlantBoss)
				{
					array[num++].SetDefaults(1159, null);
					array[num++].SetDefaults(1160, null);
					array[num++].SetDefaults(1161, null);
					if (Main.player[Main.myPlayer].ZoneJungle)
					{
						array[num++].SetDefaults(1167, null);
					}
					array[num++].SetDefaults(1339, null);
				}
				if (Main.hardMode && Main.player[Main.myPlayer].ZoneJungle)
				{
					array[num++].SetDefaults(1171, null);
					if (!Main.dayTime && NPC.downedPlantBoss)
					{
						array[num++].SetDefaults(1162, null);
					}
				}
				array[num++].SetDefaults(909, null);
				array[num++].SetDefaults(910, null);
				array[num++].SetDefaults(940, null);
				array[num++].SetDefaults(941, null);
				array[num++].SetDefaults(942, null);
				array[num++].SetDefaults(943, null);
				array[num++].SetDefaults(944, null);
				array[num++].SetDefaults(945, null);
				array[num++].SetDefaults(4922, null);
				array[num++].SetDefaults(4417, null);
				if (Main.player[Main.myPlayer].HasItem(1835))
				{
					array[num++].SetDefaults(1836, null);
				}
				if (Main.player[Main.myPlayer].HasItem(1258))
				{
					array[num++].SetDefaults(1261, null);
				}
				if (Main.halloween)
				{
					array[num++].SetDefaults(1791, null);
				}
			}
			else if (type == 17)
			{
				array[num].SetDefaults(928, null);
				num++;
				array[num].SetDefaults(929, null);
				num++;
				array[num].SetDefaults(876, null);
				num++;
				array[num].SetDefaults(877, null);
				num++;
				array[num].SetDefaults(878, null);
				num++;
				array[num++].SetDefaults(2434, null);
				if (Main.player[Main.myPlayer].ZoneGraveyard)
				{
					array[num++].SetDefaults(5926, null);
				}
				if (Main.player[Main.myPlayer].ZoneBeach)
				{
					array[num++].SetDefaults(1180, null);
				}
				if (Main.hardMode && NPC.downedMechBossAny && NPC.AnyNPCs(208))
				{
					array[num].SetDefaults(1337, null);
					num++;
				}
			}
			else if (type == 18)
			{
				array[num].SetDefaults(1990, null);
				num++;
				array[num].SetDefaults(1979, null);
				num++;
				if (Main.player[Main.myPlayer].statLifeMax >= 400)
				{
					array[num].SetDefaults(1977, null);
					num++;
				}
				if (Main.player[Main.myPlayer].statManaMax >= 200)
				{
					array[num].SetDefaults(1978, null);
					num++;
				}
				long num7 = 0L;
				for (int num8 = 0; num8 < 54; num8++)
				{
					if (Main.player[Main.myPlayer].inventory[num8].type == 71)
					{
						num7 += (long)Main.player[Main.myPlayer].inventory[num8].stack;
					}
					if (Main.player[Main.myPlayer].inventory[num8].type == 72)
					{
						num7 += (long)Main.player[Main.myPlayer].inventory[num8].stack * 100L;
					}
					if (Main.player[Main.myPlayer].inventory[num8].type == 73)
					{
						num7 += (long)Main.player[Main.myPlayer].inventory[num8].stack * 10000L;
					}
					if (Main.player[Main.myPlayer].inventory[num8].type == 74)
					{
						num7 += (long)Main.player[Main.myPlayer].inventory[num8].stack * 1000000L;
					}
					if (num7 < 0L || num7 > 9999999999L)
					{
						num7 = 9999999999L;
						break;
					}
				}
				if (num7 < 0L || num7 > 9999999999L)
				{
					num7 = 9999999999L;
				}
				if (num7 >= 1000000L)
				{
					array[num++].SetDefaults(1980, null);
				}
				if ((Main.moonPhase % 2 == 0 && Main.dayTime) || (Main.moonPhase % 2 == 1 && !Main.dayTime))
				{
					array[num].SetDefaults(1981, null);
					num++;
				}
				if (Main.player[Main.myPlayer].team != 0 && Main.netMode == 1)
				{
					array[num].SetDefaults(1982, null);
					num++;
				}
				if (Main.hardMode)
				{
					array[num].SetDefaults(1983, null);
					num++;
				}
				if (NPC.AnyNPCs(208))
				{
					array[num].SetDefaults(1984, null);
					num++;
				}
				if (Main.hardMode && NPC.downedMechBoss1 && NPC.downedMechBoss2 && NPC.downedMechBoss3)
				{
					array[num].SetDefaults(1985, null);
					num++;
				}
				if (Main.hardMode && NPC.downedMechBossAny)
				{
					array[num].SetDefaults(1986, null);
					num++;
				}
				if (Main.hardMode && NPC.downedMartians)
				{
					array[num].SetDefaults(2863, null);
					num++;
					array[num].SetDefaults(3259, null);
					num++;
				}
				array[num++].SetDefaults(5104, null);
				if (Main.player[Main.myPlayer].ZoneGraveyard)
				{
					array[num++].SetDefaults(5577, null);
				}
			}
			else if (type == 19)
			{
				Player localPlayer = Main.LocalPlayer;
				if (localPlayer.HasItemInAnyInventory(5667) || localPlayer.HasItemInAnyInventory(5663) || localPlayer.HasItemInAnyInventory(5664) || localPlayer.HasItemInAnyInventory(5665) || localPlayer.HasItemInAnyInventory(5666) || localPlayer.HasItemInAnyInventory(6174) || localPlayer.HasItemInAnyInventory(6148) || localPlayer.HasItemInAnyInventory(6149) || localPlayer.HasItemInAnyInventory(6150) || localPlayer.HasItemInAnyInventory(6151))
				{
					array[num].SetDefaults(5735, null);
					num++;
					array[num].SetDefaults(5736, null);
					num++;
				}
				for (int num9 = 0; num9 < this.maxItems; num9++)
				{
					if (Main.travelShop[num9] != 0)
					{
						array[num].SetDefaults(Main.travelShop[num9], null);
						num++;
					}
				}
			}
			else if (type == 20)
			{
				if (Main.moonPhase == 0)
				{
					array[num].SetDefaults(284, null);
					num++;
				}
				if (Main.moonPhase == 1)
				{
					array[num].SetDefaults(946, null);
					num++;
				}
				if (Main.moonPhase == 2 && !Main.remixWorld)
				{
					array[num].SetDefaults(3069, null);
					num++;
				}
				if (Main.moonPhase == 2 && Main.remixWorld)
				{
					array[num].SetDefaults(517, null);
					num++;
				}
				if (Main.moonPhase == 3)
				{
					array[num].SetDefaults(4341, null);
					num++;
				}
				if (Main.moonPhase == 4)
				{
					array[num].SetDefaults(285, null);
					num++;
				}
				if (Main.moonPhase == 5)
				{
					array[num].SetDefaults(953, null);
					num++;
				}
				if (Main.moonPhase == 6)
				{
					array[num].SetDefaults(3068, null);
					num++;
				}
				if (Main.moonPhase == 7)
				{
					array[num].SetDefaults(3084, null);
					num++;
				}
				if (Main.moonPhase % 2 == 0)
				{
					array[num].SetDefaults(3001, null);
					num++;
				}
				if (Main.moonPhase % 2 != 0)
				{
					array[num].SetDefaults(28, null);
					num++;
				}
				if (Main.moonPhase % 2 != 0 && Main.hardMode)
				{
					array[num].SetDefaults(188, null);
					num++;
				}
				if (!Main.dayTime || Main.moonPhase == 0)
				{
					array[num].SetDefaults(3002, null);
					num++;
					if (Main.player[Main.myPlayer].HasItem(930))
					{
						array[num].SetDefaults(5377, null);
						num++;
					}
				}
				else if (Main.dayTime && Main.moonPhase != 0)
				{
					array[num].SetDefaults(282, null);
					num++;
				}
				if (Main.time % 60.0 * 60.0 * 6.0 <= 10800.0)
				{
					array[num].SetDefaults(3004, null);
				}
				else
				{
					array[num].SetDefaults(8, null);
				}
				num++;
				if (Main.moonPhase == 0 || Main.moonPhase == 1 || Main.moonPhase == 4 || Main.moonPhase == 5)
				{
					array[num].SetDefaults(3003, null);
				}
				else
				{
					array[num].SetDefaults(40, null);
				}
				num++;
				if (Main.moonPhase % 4 == 0)
				{
					array[num++].SetDefaults(3310, null);
				}
				else if (Main.moonPhase % 4 == 1)
				{
					array[num++].SetDefaults(3313, null);
				}
				else if (Main.moonPhase % 4 == 2)
				{
					array[num++].SetDefaults(3312, null);
				}
				else
				{
					array[num++].SetDefaults(3311, null);
				}
				if (Main.moonPhase == 1 || Main.moonPhase == 2)
				{
					array[num++].SetDefaults(5640, null);
				}
				else if (Main.moonPhase == 3 || Main.moonPhase == 5)
				{
					array[num++].SetDefaults(5641, null);
				}
				else if (Main.moonPhase == 6 || Main.moonPhase == 7)
				{
					array[num++].SetDefaults(5642, null);
				}
				array[num].SetDefaults(166, null);
				num++;
				array[num].SetDefaults(965, null);
				num++;
				if (Main.hardMode)
				{
					array[num++].SetDefaults(3316, null);
					array[num].SetDefaults(3334, null);
					num++;
					if (NPC.downedMechBossAny)
					{
						array[num].SetDefaults(5540, null);
						num++;
					}
					if (Main.bloodMoon)
					{
						array[num].SetDefaults(3258, null);
						num++;
					}
				}
				if (Main.moonPhase == 0 && !Main.dayTime)
				{
					array[num].SetDefaults(3043, null);
					num++;
				}
				if (!Main.player[Main.myPlayer].ateArtisanBread && Main.moonPhase >= 3 && Main.moonPhase <= 5)
				{
					array[num++].SetDefaults(5326, null);
				}
			}
			else if (type == 21)
			{
				bool flag = Main.hardMode && NPC.downedMechBossAny;
				object obj = Main.hardMode && NPC.downedGolemBoss;
				array[num].SetDefaults(353, null);
				num++;
				array[num].SetDefaults(3828, null);
				object obj2 = obj;
				if (obj2 != null)
				{
					array[num].shopCustomPrice = new int?(Item.buyPrice(0, 4, 0, 0));
				}
				else if (flag)
				{
					array[num].shopCustomPrice = new int?(Item.buyPrice(0, 1, 0, 0));
				}
				else
				{
					array[num].shopCustomPrice = new int?(Item.buyPrice(0, 0, 25, 0));
				}
				num++;
				array[num].SetDefaults(3816, null);
				num++;
				array[num].SetDefaults(3813, null);
				array[num].shopCustomPrice = new int?(50);
				array[num].shopSpecialCurrency = CustomCurrencyID.DefenderMedals;
				num++;
				num = 10;
				array[num].SetDefaults(3818, null);
				array[num].shopCustomPrice = new int?(5);
				array[num].shopSpecialCurrency = CustomCurrencyID.DefenderMedals;
				num++;
				array[num].SetDefaults(3824, null);
				array[num].shopCustomPrice = new int?(5);
				array[num].shopSpecialCurrency = CustomCurrencyID.DefenderMedals;
				num++;
				array[num].SetDefaults(3832, null);
				array[num].shopCustomPrice = new int?(5);
				array[num].shopSpecialCurrency = CustomCurrencyID.DefenderMedals;
				num++;
				array[num].SetDefaults(3829, null);
				array[num].shopCustomPrice = new int?(5);
				array[num].shopSpecialCurrency = CustomCurrencyID.DefenderMedals;
				if (flag)
				{
					num = 20;
					array[num].SetDefaults(3819, null);
					array[num].shopCustomPrice = new int?(15);
					array[num].shopSpecialCurrency = CustomCurrencyID.DefenderMedals;
					num++;
					array[num].SetDefaults(3825, null);
					array[num].shopCustomPrice = new int?(15);
					array[num].shopSpecialCurrency = CustomCurrencyID.DefenderMedals;
					num++;
					array[num].SetDefaults(3833, null);
					array[num].shopCustomPrice = new int?(15);
					array[num].shopSpecialCurrency = CustomCurrencyID.DefenderMedals;
					num++;
					array[num].SetDefaults(3830, null);
					array[num].shopCustomPrice = new int?(15);
					array[num].shopSpecialCurrency = CustomCurrencyID.DefenderMedals;
				}
				if (obj2 != null)
				{
					num = 30;
					array[num].SetDefaults(3820, null);
					array[num].shopCustomPrice = new int?(60);
					array[num].shopSpecialCurrency = CustomCurrencyID.DefenderMedals;
					num++;
					array[num].SetDefaults(3826, null);
					array[num].shopCustomPrice = new int?(60);
					array[num].shopSpecialCurrency = CustomCurrencyID.DefenderMedals;
					num++;
					array[num].SetDefaults(3834, null);
					array[num].shopCustomPrice = new int?(60);
					array[num].shopSpecialCurrency = CustomCurrencyID.DefenderMedals;
					num++;
					array[num].SetDefaults(3831, null);
					array[num].shopCustomPrice = new int?(60);
					array[num].shopSpecialCurrency = CustomCurrencyID.DefenderMedals;
				}
				if (flag)
				{
					num = 4;
					array[num].SetDefaults(3800, null);
					array[num].shopCustomPrice = new int?(15);
					array[num].shopSpecialCurrency = CustomCurrencyID.DefenderMedals;
					num++;
					array[num].SetDefaults(3801, null);
					array[num].shopCustomPrice = new int?(15);
					array[num].shopSpecialCurrency = CustomCurrencyID.DefenderMedals;
					num++;
					array[num].SetDefaults(3802, null);
					array[num].shopCustomPrice = new int?(15);
					array[num].shopSpecialCurrency = CustomCurrencyID.DefenderMedals;
					num++;
					num = 14;
					array[num].SetDefaults(3797, null);
					array[num].shopCustomPrice = new int?(15);
					array[num].shopSpecialCurrency = CustomCurrencyID.DefenderMedals;
					num++;
					array[num].SetDefaults(3798, null);
					array[num].shopCustomPrice = new int?(15);
					array[num].shopSpecialCurrency = CustomCurrencyID.DefenderMedals;
					num++;
					array[num].SetDefaults(3799, null);
					array[num].shopCustomPrice = new int?(15);
					array[num].shopSpecialCurrency = CustomCurrencyID.DefenderMedals;
					num++;
					num = 24;
					array[num].SetDefaults(3803, null);
					array[num].shopCustomPrice = new int?(15);
					array[num].shopSpecialCurrency = CustomCurrencyID.DefenderMedals;
					num++;
					array[num].SetDefaults(3804, null);
					array[num].shopCustomPrice = new int?(15);
					array[num].shopSpecialCurrency = CustomCurrencyID.DefenderMedals;
					num++;
					array[num].SetDefaults(3805, null);
					array[num].shopCustomPrice = new int?(15);
					array[num].shopSpecialCurrency = CustomCurrencyID.DefenderMedals;
					num++;
					num = 34;
					array[num].SetDefaults(3806, null);
					array[num].shopCustomPrice = new int?(15);
					array[num].shopSpecialCurrency = CustomCurrencyID.DefenderMedals;
					num++;
					array[num].SetDefaults(3807, null);
					array[num].shopCustomPrice = new int?(15);
					array[num].shopSpecialCurrency = CustomCurrencyID.DefenderMedals;
					num++;
					array[num].SetDefaults(3808, null);
					array[num].shopCustomPrice = new int?(15);
					array[num].shopSpecialCurrency = CustomCurrencyID.DefenderMedals;
					num++;
				}
				if (obj2 != null)
				{
					num = 7;
					array[num].SetDefaults(3871, null);
					array[num].shopCustomPrice = new int?(50);
					array[num].shopSpecialCurrency = CustomCurrencyID.DefenderMedals;
					num++;
					array[num].SetDefaults(3872, null);
					array[num].shopCustomPrice = new int?(50);
					array[num].shopSpecialCurrency = CustomCurrencyID.DefenderMedals;
					num++;
					array[num].SetDefaults(3873, null);
					array[num].shopCustomPrice = new int?(50);
					array[num].shopSpecialCurrency = CustomCurrencyID.DefenderMedals;
					num++;
					num = 17;
					array[num].SetDefaults(3874, null);
					array[num].shopCustomPrice = new int?(50);
					array[num].shopSpecialCurrency = CustomCurrencyID.DefenderMedals;
					num++;
					array[num].SetDefaults(3875, null);
					array[num].shopCustomPrice = new int?(50);
					array[num].shopSpecialCurrency = CustomCurrencyID.DefenderMedals;
					num++;
					array[num].SetDefaults(3876, null);
					array[num].shopCustomPrice = new int?(50);
					array[num].shopSpecialCurrency = CustomCurrencyID.DefenderMedals;
					num++;
					num = 27;
					array[num].SetDefaults(3877, null);
					array[num].shopCustomPrice = new int?(50);
					array[num].shopSpecialCurrency = CustomCurrencyID.DefenderMedals;
					num++;
					array[num].SetDefaults(3878, null);
					array[num].shopCustomPrice = new int?(50);
					array[num].shopSpecialCurrency = CustomCurrencyID.DefenderMedals;
					num++;
					array[num].SetDefaults(3879, null);
					array[num].shopCustomPrice = new int?(50);
					array[num].shopSpecialCurrency = CustomCurrencyID.DefenderMedals;
					num++;
					num = 37;
					array[num].SetDefaults(3880, null);
					array[num].shopCustomPrice = new int?(50);
					array[num].shopSpecialCurrency = CustomCurrencyID.DefenderMedals;
					num++;
					array[num].SetDefaults(3881, null);
					array[num].shopCustomPrice = new int?(50);
					array[num].shopSpecialCurrency = CustomCurrencyID.DefenderMedals;
					num++;
					array[num].SetDefaults(3882, null);
					array[num].shopCustomPrice = new int?(50);
					array[num].shopSpecialCurrency = CustomCurrencyID.DefenderMedals;
					num++;
				}
				if (obj2 != null)
				{
					num = 40;
				}
				else if (flag)
				{
					num = 30;
				}
				else
				{
					num = 4;
				}
			}
			else if (type == 22)
			{
				int golferScoreAccumulated = Main.LocalPlayer.golferScoreAccumulated;
				array[num++].SetDefaults(4587, null);
				array[num++].SetDefaults(4590, null);
				array[num++].SetDefaults(4589, null);
				array[num++].SetDefaults(4588, null);
				array[num++].SetDefaults(4083, null);
				array[num++].SetDefaults(4084, null);
				array[num++].SetDefaults(4085, null);
				array[num++].SetDefaults(4086, null);
				array[num++].SetDefaults(4087, null);
				array[num++].SetDefaults(4088, null);
				if (golferScoreAccumulated >= 500)
				{
					array[num].SetDefaults(4039, null);
					num++;
					array[num].SetDefaults(4094, null);
					num++;
					array[num].SetDefaults(4093, null);
					num++;
					array[num].SetDefaults(4092, null);
					num++;
				}
				array[num++].SetDefaults(4089, null);
				array[num++].SetDefaults(3989, null);
				array[num++].SetDefaults(4095, null);
				array[num++].SetDefaults(4040, null);
				array[num++].SetDefaults(4319, null);
				array[num++].SetDefaults(4320, null);
				if (golferScoreAccumulated > 1000)
				{
					array[num].SetDefaults(4591, null);
					num++;
					array[num].SetDefaults(4594, null);
					num++;
					array[num].SetDefaults(4593, null);
					num++;
					array[num].SetDefaults(4592, null);
					num++;
				}
				array[num++].SetDefaults(4135, null);
				array[num++].SetDefaults(4138, null);
				array[num++].SetDefaults(4136, null);
				array[num++].SetDefaults(4137, null);
				array[num++].SetDefaults(4049, null);
				if (golferScoreAccumulated > 500)
				{
					array[num].SetDefaults(4265, null);
					num++;
				}
				if (golferScoreAccumulated > 2000)
				{
					array[num].SetDefaults(4595, null);
					num++;
					array[num].SetDefaults(4598, null);
					num++;
					array[num].SetDefaults(4597, null);
					num++;
					array[num].SetDefaults(4596, null);
					num++;
					if (NPC.downedBoss3)
					{
						array[num].SetDefaults(4264, null);
						num++;
					}
				}
				if (golferScoreAccumulated > 500)
				{
					array[num].SetDefaults(4599, null);
					num++;
				}
				if (golferScoreAccumulated >= 1000)
				{
					array[num].SetDefaults(4600, null);
					num++;
				}
				if (golferScoreAccumulated >= 2000)
				{
					array[num].SetDefaults(4601, null);
					num++;
				}
				if (golferScoreAccumulated >= 2000)
				{
					if (Main.moonPhase == 0 || Main.moonPhase == 1)
					{
						array[num].SetDefaults(4658, null);
						num++;
					}
					else if (Main.moonPhase == 2 || Main.moonPhase == 3)
					{
						array[num].SetDefaults(4659, null);
						num++;
					}
					else if (Main.moonPhase == 4 || Main.moonPhase == 5)
					{
						array[num].SetDefaults(4660, null);
						num++;
					}
					else if (Main.moonPhase == 6 || Main.moonPhase == 7)
					{
						array[num].SetDefaults(4661, null);
						num++;
					}
				}
			}
			else if (type == 23)
			{
				BestiaryUnlockProgressReport bestiaryProgressReport = Main.GetBestiaryProgressReport();
				if (Chest.BestiaryGirl_IsFairyTorchAvailable())
				{
					array[num++].SetDefaults(4776, null);
				}
				array[num++].SetDefaults(4767, null);
				if (Main.moonPhase == 0 && !Main.dayTime)
				{
					array[num++].SetDefaults(5253, null);
				}
				if (bestiaryProgressReport.CompletionPercent >= 0.45f)
				{
					array[num++].SetDefaults(5635, null);
				}
				if (bestiaryProgressReport.CompletionPercent >= 0.1f)
				{
					array[num++].SetDefaults(4759, null);
				}
				if (bestiaryProgressReport.CompletionPercent >= 0.03f)
				{
					array[num++].SetDefaults(4672, null);
				}
				array[num++].SetDefaults(4829, null);
				if (bestiaryProgressReport.CompletionPercent >= 0.25f)
				{
					array[num++].SetDefaults(4830, null);
				}
				if (bestiaryProgressReport.CompletionPercent >= 0.45f)
				{
					array[num++].SetDefaults(4910, null);
				}
				if (bestiaryProgressReport.CompletionPercent >= 0.3f)
				{
					array[num++].SetDefaults(4871, null);
				}
				if (bestiaryProgressReport.CompletionPercent >= 0.3f)
				{
					array[num++].SetDefaults(4907, null);
				}
				if (NPC.downedTowerSolar)
				{
					array[num++].SetDefaults(4677, null);
				}
				if (bestiaryProgressReport.CompletionPercent >= 0.1f)
				{
					array[num++].SetDefaults(4676, null);
				}
				if (bestiaryProgressReport.CompletionPercent >= 0.3f)
				{
					array[num++].SetDefaults(4762, null);
				}
				if (bestiaryProgressReport.CompletionPercent >= 0.25f)
				{
					array[num++].SetDefaults(4716, null);
				}
				if (bestiaryProgressReport.CompletionPercent >= 0.3f)
				{
					array[num++].SetDefaults(4785, null);
				}
				if (bestiaryProgressReport.CompletionPercent >= 0.3f)
				{
					array[num++].SetDefaults(4786, null);
				}
				if (bestiaryProgressReport.CompletionPercent >= 0.3f)
				{
					array[num++].SetDefaults(4787, null);
				}
				if (bestiaryProgressReport.CompletionPercent >= 0.3f && Main.hardMode)
				{
					array[num++].SetDefaults(4788, null);
				}
				if (bestiaryProgressReport.CompletionPercent >= 0.25f)
				{
					array[num++].SetDefaults(4763, null);
				}
				if (bestiaryProgressReport.CompletionPercent >= 0.4f)
				{
					array[num++].SetDefaults(4955, null);
				}
				if (Main.hardMode && Main.bloodMoon)
				{
					array[num++].SetDefaults(4736, null);
				}
				if (NPC.downedPlantBoss)
				{
					array[num++].SetDefaults(4701, null);
				}
				if (bestiaryProgressReport.CompletionPercent >= 0.5f)
				{
					array[num++].SetDefaults(4765, null);
				}
				if (bestiaryProgressReport.CompletionPercent >= 0.5f)
				{
					array[num++].SetDefaults(4766, null);
				}
				if (bestiaryProgressReport.CompletionPercent >= 0.5f)
				{
					array[num++].SetDefaults(5285, null);
				}
				if (bestiaryProgressReport.CompletionPercent >= 0.5f)
				{
					array[num++].SetDefaults(4777, null);
				}
				if (bestiaryProgressReport.CompletionPercent >= 0.7f)
				{
					array[num++].SetDefaults(4735, null);
				}
				if (bestiaryProgressReport.CompletionPercent >= 1f)
				{
					array[num++].SetDefaults(4951, null);
				}
				if (BirthdayParty.PartyIsUp)
				{
					array[num++].SetDefaults(5466, null);
				}
				switch (Main.moonPhase)
				{
				case 0:
				case 1:
					array[num++].SetDefaults(4768, null);
					array[num++].SetDefaults(4769, null);
					break;
				case 2:
				case 3:
					array[num++].SetDefaults(4770, null);
					array[num++].SetDefaults(4771, null);
					break;
				case 4:
				case 5:
					array[num++].SetDefaults(4772, null);
					array[num++].SetDefaults(4773, null);
					break;
				case 6:
				case 7:
					array[num++].SetDefaults(4560, null);
					array[num++].SetDefaults(4775, null);
					break;
				}
				if (Main.vampireSeed && !Main.infectedSeed)
				{
					array[num++].SetDefaults(8, null);
				}
			}
			else if (type == 24)
			{
				array[num++].SetDefaults(5071, null);
				array[num++].SetDefaults(5072, null);
				array[num++].SetDefaults(5073, null);
				array[num++].SetDefaults(5076, null);
				array[num++].SetDefaults(5077, null);
				array[num++].SetDefaults(5078, null);
				array[num++].SetDefaults(5079, null);
				array[num++].SetDefaults(5080, null);
				array[num++].SetDefaults(5081, null);
				array[num++].SetDefaults(5082, null);
				array[num++].SetDefaults(5083, null);
				array[num++].SetDefaults(5084, null);
				array[num++].SetDefaults(5085, null);
				array[num++].SetDefaults(5086, null);
				array[num++].SetDefaults(5087, null);
				array[num++].SetDefaults(5310, null);
				array[num++].SetDefaults(5222, null);
				array[num++].SetDefaults(5228, null);
				if (NPC.downedSlimeKing && NPC.downedQueenSlime)
				{
					array[num++].SetDefaults(5266, null);
				}
				if (Main.hardMode && NPC.downedMoonlord)
				{
					array[num++].SetDefaults(5044, null);
				}
				if (Main.tenthAnniversaryWorld)
				{
					array[num++].SetDefaults(1309, null);
					array[num++].SetDefaults(1859, null);
					array[num++].SetDefaults(1358, null);
					if (Main.player[Main.myPlayer].ZoneDesert)
					{
						array[num++].SetDefaults(857, null);
					}
					if (Main.bloodMoon)
					{
						array[num++].SetDefaults(4144, null);
					}
					if (Main.hardMode && NPC.downedPirates)
					{
						if (Main.moonPhase == 0 || Main.moonPhase == 1)
						{
							array[num++].SetDefaults(2584, null);
						}
						if (Main.moonPhase == 2 || Main.moonPhase == 3)
						{
							array[num++].SetDefaults(854, null);
						}
						if (Main.moonPhase == 4 || Main.moonPhase == 5)
						{
							array[num++].SetDefaults(855, null);
						}
						if (Main.moonPhase == 6 || Main.moonPhase == 7)
						{
							array[num++].SetDefaults(905, null);
						}
					}
				}
				array[num++].SetDefaults(5088, null);
			}
			bool flag2 = type != 19 && type != 20 && type != 21;
			bool flag3 = TeleportPylonsSystem.DoesPositionHaveEnoughNPCs(2, Main.LocalPlayer.Center.ToTileCoordinates16());
			if (flag2 && flag3 && !Main.player[Main.myPlayer].ZoneCorrupt && !Main.player[Main.myPlayer].ZoneCrimson)
			{
				if (!Main.player[Main.myPlayer].ZoneSnow && !Main.player[Main.myPlayer].ZoneDesert && !Main.player[Main.myPlayer].ZoneBeach && !Main.player[Main.myPlayer].ZoneJungle && !Main.player[Main.myPlayer].ZoneHallow && !Main.player[Main.myPlayer].ZoneGlowshroom)
				{
					if (Main.remixWorld)
					{
						if ((double)(Main.player[Main.myPlayer].Center.Y / 16f) > Main.rockLayer && Main.player[Main.myPlayer].Center.Y / 16f < (float)(Main.maxTilesY - 350) && num < 39)
						{
							array[num++].SetDefaults(4876, null);
						}
					}
					else if (!Main.player[Main.myPlayer].ShoppingZone_BelowSurface && num < 39)
					{
						array[num++].SetDefaults(4876, null);
					}
				}
				if (Main.player[Main.myPlayer].ZoneSnow && num < 39)
				{
					array[num++].SetDefaults(4920, null);
				}
				if (Main.player[Main.myPlayer].ZoneDesert && num < 39)
				{
					array[num++].SetDefaults(4919, null);
				}
				if (Main.player[Main.myPlayer].ZoneUnderworldHeight)
				{
					if (num < 39)
					{
						array[num++].SetDefaults(5652, null);
					}
				}
				else if (Main.remixWorld)
				{
					if (!Main.player[Main.myPlayer].ZoneSnow && !Main.player[Main.myPlayer].ZoneDesert && !Main.player[Main.myPlayer].ZoneBeach && !Main.player[Main.myPlayer].ZoneJungle && !Main.player[Main.myPlayer].ZoneHallow && Main.player[Main.myPlayer].ShoppingZone_BelowSurface && num < 39)
					{
						array[num++].SetDefaults(4917, null);
					}
				}
				else if (!Main.player[Main.myPlayer].ZoneSnow && !Main.player[Main.myPlayer].ZoneDesert && !Main.player[Main.myPlayer].ZoneBeach && !Main.player[Main.myPlayer].ZoneJungle && !Main.player[Main.myPlayer].ZoneHallow && !Main.player[Main.myPlayer].ZoneGlowshroom && Main.player[Main.myPlayer].ShoppingZone_BelowSurface && num < 39)
				{
					array[num++].SetDefaults(4917, null);
				}
				bool flag4 = Main.player[Main.myPlayer].ZoneBeach && (double)Main.player[Main.myPlayer].position.Y < Main.worldSurface * 16.0;
				if (Main.remixWorld)
				{
					float num10 = Main.player[Main.myPlayer].position.X / 16f;
					float num11 = Main.player[Main.myPlayer].position.Y / 16f;
					flag4 |= (((double)num10 < (double)Main.maxTilesX * 0.43 || (double)num10 > (double)Main.maxTilesX * 0.57) && (double)num11 > Main.rockLayer && num11 < (float)(Main.maxTilesY - 350));
				}
				if (flag4 && num < 39)
				{
					array[num++].SetDefaults(4918, null);
				}
				if (Main.player[Main.myPlayer].ZoneJungle && num < 39)
				{
					array[num++].SetDefaults(4875, null);
				}
				if (Main.player[Main.myPlayer].ZoneHallow && num < 39)
				{
					array[num++].SetDefaults(4916, null);
				}
				if (Main.player[Main.myPlayer].ZoneGlowshroom && (!Main.remixWorld || !Main.player[Main.myPlayer].ZoneUnderworldHeight) && num < 39)
				{
					array[num++].SetDefaults(4921, null);
				}
			}
			for (int num12 = 0; num12 < num; num12++)
			{
				array[num12].isAShopItem = true;
			}
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x0000B276 File Offset: 0x00009476
		private static bool BestiaryGirl_IsFairyTorchAvailable()
		{
			return Chest.DidDiscoverBestiaryEntry(585) && Chest.DidDiscoverBestiaryEntry(584) && Chest.DidDiscoverBestiaryEntry(583);
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x0000B2A3 File Offset: 0x000094A3
		private static bool DidDiscoverBestiaryEntry(int npcId)
		{
			return Main.BestiaryDB.FindEntryByNPCID(npcId).UIInfoProvider.GetEntryUICollectionInfo().UnlockState > BestiaryEntryUnlockState.NotKnownAtAll_0;
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x0000B2C4 File Offset: 0x000094C4
		public static void AskForChestToEatItem(Vector2 worldPosition, int duration)
		{
			Point point = worldPosition.ToTileCoordinates();
			int num = Chest.FindChest(point.X, point.Y);
			if (num == -1)
			{
				return;
			}
			Chest chest = Main.chest[num];
			chest.eatingAnimationTime = Math.Max(duration, chest.eatingAnimationTime);
			Chest.SetAnimating(num);
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x0000B30F File Offset: 0x0000950F
		private static RoomCheckParticle GetNewParticle()
		{
			return new RoomCheckParticle();
		}

		// Token: 0x060000CA RID: 202 RVA: 0x0000B318 File Offset: 0x00009518
		public static void IndicateBlockedChest(int chestIndex)
		{
			Chest chest = Main.chest[chestIndex];
			if (chest == null)
			{
				return;
			}
			RoomCheckParticle roomCheckParticle = Chest._particlePool.RequestParticle();
			roomCheckParticle.SetBasicInfo(TextureAssets.Cd, null, Vector2.Zero, new Vector2((float)(chest.x * 16 + 16), (float)(chest.y * 16 + 16)));
			float num = 60f;
			roomCheckParticle.Delay = 0;
			float num2 = num - (float)roomCheckParticle.Delay;
			roomCheckParticle.SetTypeInfo(num2, false);
			roomCheckParticle.FadeInNormalizedTime = Utils.Remap(num - 55f, (float)roomCheckParticle.Delay, num, 0f, 1f, true);
			roomCheckParticle.FadeOutNormalizedTime = Utils.Remap(num - 20f, (float)roomCheckParticle.Delay, num, 0f, 1f, true);
			roomCheckParticle.ColorTint = new Color(255, 40, 40, 255);
			roomCheckParticle.Scale = Vector2.One * 1f;
			roomCheckParticle.Velocity = Vector2.UnitY * 0.1f;
			roomCheckParticle.AccelerationPerFrame = Vector2.UnitY * -0.4f / num2;
			Main.ParticleSystem_World_OverPlayers.Add(roomCheckParticle);
		}

		// Token: 0x060000CB RID: 203 RVA: 0x0000B447 File Offset: 0x00009647
		public static void SetAnimating(int chest)
		{
			if (Main.chest[chest].frameCounter == 0 && !Chest._animatingChests.Contains(chest))
			{
				Chest._animatingChests.Add(chest);
			}
		}

		// Token: 0x060000CC RID: 204 RVA: 0x0000B470 File Offset: 0x00009670
		public static void UpdateChestFrames()
		{
			int num = 8000;
			for (int i = Chest._animatingChests.Count - 1; i >= 0; i--)
			{
				Chest chest = Main.chest[Chest._animatingChests[i]];
				if (chest == null || (!chest.inUseByPlayer && chest.frameCounter == 0 && chest.eatingAnimationTime == 0))
				{
					Chest._animatingChests.RemoveAt(i);
				}
				else
				{
					chest.inUseByPlayer = false;
				}
			}
			for (int j = 0; j < 255; j++)
			{
				Player player = Main.player[j];
				if (player.active && player.chest >= 0 && player.chest < num)
				{
					Chest chest2 = Main.chest[player.chest];
					if (chest2 != null)
					{
						chest2.inUseByPlayer = true;
						if (chest2.frameCounter == 0)
						{
							Chest.SetAnimating(player.chest);
						}
					}
				}
			}
			for (int k = 0; k < Chest._animatingChests.Count; k++)
			{
				Chest chest3 = Main.chest[Chest._animatingChests[k]];
				if (chest3 != null)
				{
					if (chest3.inUseByPlayer)
					{
						chest3.frameCounter++;
					}
					else
					{
						chest3.frameCounter--;
					}
					if (chest3.eatingAnimationTime == 9 && chest3.frame == 1)
					{
						SoundEngine.PlaySound(7, new Vector2((float)(chest3.x * 16 + 16), (float)(chest3.y * 16 + 16)), 1, 0f);
					}
					if (chest3.eatingAnimationTime > 0)
					{
						chest3.eatingAnimationTime--;
					}
					if (chest3.frameCounter < chest3.eatingAnimationTime)
					{
						chest3.frameCounter = chest3.eatingAnimationTime;
					}
					if (chest3.frameCounter < 0)
					{
						chest3.frameCounter = 0;
					}
					if (chest3.frameCounter > 10)
					{
						chest3.frameCounter = 10;
					}
					if (chest3.frameCounter == 0)
					{
						chest3.frame = 0;
					}
					else if (chest3.frameCounter == 10)
					{
						chest3.frame = 2;
					}
					else
					{
						chest3.frame = 1;
					}
				}
			}
		}

		// Token: 0x060000CD RID: 205 RVA: 0x0000B674 File Offset: 0x00009874
		public void FixLoadedData()
		{
			Item[] array = this.item;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].FixAgainstExploit();
			}
		}

		// Token: 0x04000083 RID: 131
		public const float chestStackRange = 600f;

		// Token: 0x04000084 RID: 132
		public const int maxChestTypes = 52;

		// Token: 0x04000085 RID: 133
		public static int[] chestTypeToIcon = new int[52];

		// Token: 0x04000086 RID: 134
		public const int maxChestTypes2 = 38;

		// Token: 0x04000087 RID: 135
		public static int[] chestTypeToIcon2 = new int[38];

		// Token: 0x04000088 RID: 136
		public const int maxDresserTypes = 65;

		// Token: 0x04000089 RID: 137
		public static int[] dresserTypeToIcon = new int[65];

		// Token: 0x0400008A RID: 138
		public const int DefaultMaxItems = 40;

		// Token: 0x0400008B RID: 139
		public const int AbsoluteMaxItemsWeCanEverReachInAChestForNow = 200;

		// Token: 0x0400008C RID: 140
		public int maxItems;

		// Token: 0x0400008D RID: 141
		public const int MaxNameLength = 20;

		// Token: 0x0400008E RID: 142
		public Item[] item;

		// Token: 0x0400008F RID: 143
		public readonly int x;

		// Token: 0x04000090 RID: 144
		public readonly int y;

		// Token: 0x04000091 RID: 145
		public readonly int index;

		// Token: 0x04000092 RID: 146
		public bool bankChest;

		// Token: 0x04000093 RID: 147
		public string name;

		// Token: 0x04000094 RID: 148
		public int frameCounter;

		// Token: 0x04000095 RID: 149
		public int frame;

		// Token: 0x04000096 RID: 150
		public int eatingAnimationTime;

		// Token: 0x04000097 RID: 151
		public bool inUseByPlayer;

		// Token: 0x04000098 RID: 152
		private bool _itemsGotSet;

		// Token: 0x04000099 RID: 153
		private static Dictionary<Point, Chest> _chestsByCoords = new Dictionary<Point, Chest>();

		// Token: 0x0400009A RID: 154
		private static ParticlePool<RoomCheckParticle> _particlePool = new ParticlePool<RoomCheckParticle>(100, new ParticlePool<RoomCheckParticle>.ParticleInstantiator(Chest.GetNewParticle));

		// Token: 0x0400009B RID: 155
		private static List<int> _animatingChests = new List<int>();

		// Token: 0x0200001F RID: 31
		public struct ItemTransferVisualizationSettings
		{
			// Token: 0x0400009C RID: 156
			public bool RandomizeStartPosition;

			// Token: 0x0400009D RID: 157
			public bool RandomizeEndPosition;

			// Token: 0x0400009E RID: 158
			public bool TransitionIn;

			// Token: 0x0400009F RID: 159
			public bool Fullbright;

			// Token: 0x040000A0 RID: 160
			public static Chest.ItemTransferVisualizationSettings PlayerToChest = new Chest.ItemTransferVisualizationSettings
			{
				RandomizeStartPosition = true,
				RandomizeEndPosition = true,
				TransitionIn = true,
				Fullbright = true
			};

			// Token: 0x040000A1 RID: 161
			public static Chest.ItemTransferVisualizationSettings Hopper = new Chest.ItemTransferVisualizationSettings
			{
				RandomizeEndPosition = true
			};
		}
	}
}

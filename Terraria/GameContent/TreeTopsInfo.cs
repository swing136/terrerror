using System;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria.Utilities;

namespace Terraria.GameContent
{
	// Token: 0x0200057F RID: 1407
	public class TreeTopsInfo
	{
		// Token: 0x060031D7 RID: 12759 RVA: 0x005CACAC File Offset: 0x005C8EAC
		public void Save(BinaryWriter writer)
		{
			writer.Write(this._variations.Length);
			for (int i = 0; i < this._variations.Length; i++)
			{
				writer.Write(this._variations[i]);
			}
		}

		// Token: 0x060031D8 RID: 12760 RVA: 0x005CACE8 File Offset: 0x005C8EE8
		public void Load(BinaryReader reader, int loadVersion)
		{
			if (loadVersion < 211)
			{
				this.CopyExistingWorldInfo();
				return;
			}
			int num = reader.ReadInt32();
			int num2 = 0;
			while (num2 < num && num2 < this._variations.Length)
			{
				this._variations[num2] = reader.ReadInt32();
				num2++;
			}
		}

		// Token: 0x060031D9 RID: 12761 RVA: 0x005CAD30 File Offset: 0x005C8F30
		public void SyncSend(BinaryWriter writer)
		{
			for (int i = 0; i < this._variations.Length; i++)
			{
				writer.Write((byte)this._variations[i]);
			}
		}

		// Token: 0x060031DA RID: 12762 RVA: 0x005CAD60 File Offset: 0x005C8F60
		public void SyncReceive(BinaryReader reader)
		{
			for (int i = 0; i < this._variations.Length; i++)
			{
				int num = this._variations[i];
				this._variations[i] = (int)reader.ReadByte();
				if (this._variations[i] != num)
				{
					this.DoTreeFX(i);
				}
			}
		}

		// Token: 0x060031DB RID: 12763 RVA: 0x005CADA9 File Offset: 0x005C8FA9
		public int GetTreeStyle(int areaId)
		{
			return this._variations[areaId];
		}

		// Token: 0x060031DC RID: 12764 RVA: 0x005CADB4 File Offset: 0x005C8FB4
		public void RandomizeTreeStyleBasedOnWorldPosition(UnifiedRandom rand, Vector2 worldPosition)
		{
			Point point = new Point((int)(worldPosition.X / 16f), (int)(worldPosition.Y / 16f) + 1);
			Tile tileSafely = Framing.GetTileSafely(point);
			if (!tileSafely.active())
			{
				return;
			}
			int num = -1;
			if (tileSafely.type == 70)
			{
				num = 11;
			}
			else if (tileSafely.type == 53 && WorldGen.oceanDepths(point.X, point.Y))
			{
				num = 10;
			}
			else if (tileSafely.type == 23)
			{
				num = 4;
			}
			else if (tileSafely.type == 199)
			{
				num = 8;
			}
			else if (tileSafely.type == 109 || tileSafely.type == 492)
			{
				num = 7;
			}
			else if (tileSafely.type == 53)
			{
				num = 9;
			}
			else if (tileSafely.type == 147)
			{
				num = 6;
			}
			else if (tileSafely.type == 60)
			{
				num = 5;
			}
			else if (tileSafely.type == 633)
			{
				num = 12;
			}
			else if (tileSafely.type == 2 || tileSafely.type == 477)
			{
				if (point.X < Main.treeX[0])
				{
					num = 0;
				}
				else if (point.X < Main.treeX[1])
				{
					num = 1;
				}
				else if (point.X < Main.treeX[2])
				{
					num = 2;
				}
				else
				{
					num = 3;
				}
			}
			if (num > -1)
			{
				this.RandomizeTreeStyle(rand, num);
			}
		}

		// Token: 0x060031DD RID: 12765 RVA: 0x005CAF10 File Offset: 0x005C9110
		public void RandomizeTreeStyle(UnifiedRandom rand, int areaId)
		{
			int num = this._variations[areaId];
			bool flag = false;
			while (this._variations[areaId] == num)
			{
				switch (areaId)
				{
				case 0:
				case 1:
				case 2:
				case 3:
					this._variations[areaId] = rand.Next(6);
					break;
				case 4:
					this._variations[areaId] = rand.Next(5);
					break;
				case 5:
					this._variations[areaId] = rand.Next(6);
					break;
				case 6:
					this._variations[areaId] = rand.NextFromList(new int[]
					{
						0,
						1,
						2,
						21,
						22,
						3,
						31,
						32,
						4,
						41,
						42,
						5,
						6,
						7
					});
					break;
				case 7:
					this._variations[areaId] = rand.Next(5);
					break;
				case 8:
					this._variations[areaId] = rand.Next(6);
					break;
				case 9:
					this._variations[areaId] = rand.Next(5);
					break;
				case 10:
					this._variations[areaId] = rand.Next(6);
					break;
				case 11:
					this._variations[areaId] = rand.Next(4);
					break;
				case 12:
					this._variations[areaId] = rand.Next(6);
					break;
				default:
					flag = true;
					break;
				}
				if (flag)
				{
					break;
				}
			}
			if (num != this._variations[areaId])
			{
				if (Main.netMode == 2)
				{
					NetMessage.SendData(7, -1, -1, null, 0, 0f, 0f, 0f, 0, 0, 0);
					return;
				}
				this.DoTreeFX(areaId);
			}
		}

		// Token: 0x060031DE RID: 12766 RVA: 0x0000B7AA File Offset: 0x000099AA
		private void DoTreeFX(int areaID)
		{
		}

		// Token: 0x060031DF RID: 12767 RVA: 0x005CB07A File Offset: 0x005C927A
		public void CopyExistingWorldInfoForWorldGeneration()
		{
			this.CopyExistingWorldInfo();
		}

		// Token: 0x060031E0 RID: 12768 RVA: 0x005CB084 File Offset: 0x005C9284
		private void CopyExistingWorldInfo()
		{
			this._variations[0] = Main.treeStyle[0];
			this._variations[1] = Main.treeStyle[1];
			this._variations[2] = Main.treeStyle[2];
			this._variations[3] = Main.treeStyle[3];
			this._variations[4] = WorldGen.corruptBG;
			this._variations[5] = WorldGen.jungleBG;
			this._variations[6] = WorldGen.snowBG;
			this._variations[7] = WorldGen.hallowBG;
			this._variations[8] = WorldGen.crimsonBG;
			this._variations[9] = WorldGen.desertBG;
			this._variations[10] = WorldGen.oceanBG;
			this._variations[11] = WorldGen.mushroomBG;
			this._variations[12] = WorldGen.underworldBG;
		}

		// Token: 0x04006166 RID: 24934
		private int[] _variations = new int[TreeTopsInfo.AreaId.Count];

		// Token: 0x02000580 RID: 1408
		public class AreaId
		{
			// Token: 0x04006167 RID: 24935
			public const int Forest1 = 0;

			// Token: 0x04006168 RID: 24936
			public const int Forest2 = 1;

			// Token: 0x04006169 RID: 24937
			public const int Forest3 = 2;

			// Token: 0x0400616A RID: 24938
			public const int Forest4 = 3;

			// Token: 0x0400616B RID: 24939
			public const int Corruption = 4;

			// Token: 0x0400616C RID: 24940
			public const int Jungle = 5;

			// Token: 0x0400616D RID: 24941
			public const int Snow = 6;

			// Token: 0x0400616E RID: 24942
			public const int Hallow = 7;

			// Token: 0x0400616F RID: 24943
			public const int Crimson = 8;

			// Token: 0x04006170 RID: 24944
			public const int Desert = 9;

			// Token: 0x04006171 RID: 24945
			public const int Ocean = 10;

			// Token: 0x04006172 RID: 24946
			public const int GlowingMushroom = 11;

			// Token: 0x04006173 RID: 24947
			public const int Underworld = 12;

			// Token: 0x04006174 RID: 24948
			public static readonly int Count = 13;
		}
	}
}

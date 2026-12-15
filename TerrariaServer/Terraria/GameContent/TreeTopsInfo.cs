using System;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria.Utilities;

namespace Terraria.GameContent
{
	// Token: 0x02000567 RID: 1383
	public class TreeTopsInfo
	{
		// Token: 0x06003183 RID: 12675 RVA: 0x005C6478 File Offset: 0x005C4678
		public void Save(BinaryWriter writer)
		{
			writer.Write(this._variations.Length);
			for (int i = 0; i < this._variations.Length; i++)
			{
				writer.Write(this._variations[i]);
			}
		}

		// Token: 0x06003184 RID: 12676 RVA: 0x005C64B4 File Offset: 0x005C46B4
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

		// Token: 0x06003185 RID: 12677 RVA: 0x005C64FC File Offset: 0x005C46FC
		public void SyncSend(BinaryWriter writer)
		{
			for (int i = 0; i < this._variations.Length; i++)
			{
				writer.Write((byte)this._variations[i]);
			}
		}

		// Token: 0x06003186 RID: 12678 RVA: 0x005C652C File Offset: 0x005C472C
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

		// Token: 0x06003187 RID: 12679 RVA: 0x005C6575 File Offset: 0x005C4775
		public int GetTreeStyle(int areaId)
		{
			return this._variations[areaId];
		}

		// Token: 0x06003188 RID: 12680 RVA: 0x005C6580 File Offset: 0x005C4780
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

		// Token: 0x06003189 RID: 12681 RVA: 0x005C66DC File Offset: 0x005C48DC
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

		// Token: 0x0600318A RID: 12682 RVA: 0x0001997E File Offset: 0x00017B7E
		private void DoTreeFX(int areaID)
		{
		}

		// Token: 0x0600318B RID: 12683 RVA: 0x005C6846 File Offset: 0x005C4A46
		public void CopyExistingWorldInfoForWorldGeneration()
		{
			this.CopyExistingWorldInfo();
		}

		// Token: 0x0600318C RID: 12684 RVA: 0x005C6850 File Offset: 0x005C4A50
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

		// Token: 0x040060E6 RID: 24806
		private int[] _variations = new int[TreeTopsInfo.AreaId.Count];

		// Token: 0x02000568 RID: 1384
		public class AreaId
		{
			// Token: 0x040060E7 RID: 24807
			public const int Forest1 = 0;

			// Token: 0x040060E8 RID: 24808
			public const int Forest2 = 1;

			// Token: 0x040060E9 RID: 24809
			public const int Forest3 = 2;

			// Token: 0x040060EA RID: 24810
			public const int Forest4 = 3;

			// Token: 0x040060EB RID: 24811
			public const int Corruption = 4;

			// Token: 0x040060EC RID: 24812
			public const int Jungle = 5;

			// Token: 0x040060ED RID: 24813
			public const int Snow = 6;

			// Token: 0x040060EE RID: 24814
			public const int Hallow = 7;

			// Token: 0x040060EF RID: 24815
			public const int Crimson = 8;

			// Token: 0x040060F0 RID: 24816
			public const int Desert = 9;

			// Token: 0x040060F1 RID: 24817
			public const int Ocean = 10;

			// Token: 0x040060F2 RID: 24818
			public const int GlowingMushroom = 11;

			// Token: 0x040060F3 RID: 24819
			public const int Underworld = 12;

			// Token: 0x040060F4 RID: 24820
			public static readonly int Count = 13;
		}
	}
}

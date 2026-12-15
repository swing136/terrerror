using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;
using Terraria.ID;

namespace Terraria.GameContent.Tile_Entities
{
	// Token: 0x020006EE RID: 1774
	public class TETrainingDummy : TileEntityType<TETrainingDummy>
	{
		// Token: 0x06003D82 RID: 15746 RVA: 0x00627E27 File Offset: 0x00626027
		public override void RegisterTileEntityID(int assignedID)
		{
			base.RegisterTileEntityID(assignedID);
			TileEntity._UpdateStart += TETrainingDummy.ClearBoxes;
		}

		// Token: 0x06003D83 RID: 15747 RVA: 0x00627E41 File Offset: 0x00626041
		public override void NetPlaceEntityAttempt(int x, int y)
		{
			TileEntityType<TETrainingDummy>.Place(x, y);
		}

		// Token: 0x06003D84 RID: 15748 RVA: 0x00627E4B File Offset: 0x0062604B
		public override bool IsTileValidForEntity(int x, int y)
		{
			return TETrainingDummy.ValidTile(x, y);
		}

		// Token: 0x06003D85 RID: 15749 RVA: 0x00627E54 File Offset: 0x00626054
		public static void ClearBoxes()
		{
			TETrainingDummy.playerBoxes.Clear();
			TETrainingDummy.playerBoxFilled = false;
			TETrainingDummy.npcSlotsFull = false;
		}

		// Token: 0x06003D86 RID: 15750 RVA: 0x00627E6C File Offset: 0x0062606C
		public override void Update()
		{
			if (this.npc != -1)
			{
				if (!Main.npc[this.npc].active || Main.npc[this.npc].type != 488 || Main.npc[this.npc].ai[0] != (float)this.Position.X || Main.npc[this.npc].ai[1] != (float)this.Position.Y)
				{
					this.Deactivate();
					return;
				}
			}
			else if (!TETrainingDummy.npcSlotsFull)
			{
				TETrainingDummy.FillPlayerHitboxes();
				Rectangle value = new Rectangle((int)(this.Position.X * 16), (int)(this.Position.Y * 16), 32, 48);
				value.Inflate(1600, 1600);
				bool flag = false;
				foreach (Rectangle rectangle in TETrainingDummy.playerBoxes)
				{
					if (rectangle.Intersects(value))
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					this.Activate();
				}
			}
		}

		// Token: 0x06003D87 RID: 15751 RVA: 0x00627F98 File Offset: 0x00626198
		private static void FillPlayerHitboxes()
		{
			if (!TETrainingDummy.playerBoxFilled)
			{
				for (int i = 0; i < 255; i++)
				{
					if (Main.player[i].active)
					{
						TETrainingDummy.playerBoxes.Add(Main.player[i].getRect());
					}
				}
				TETrainingDummy.playerBoxFilled = true;
			}
		}

		// Token: 0x06003D88 RID: 15752 RVA: 0x00627FE8 File Offset: 0x006261E8
		public static bool ValidTile(int x, int y)
		{
			return Main.tile[x, y].active() && Main.tile[x, y].type == 378 && Main.tile[x, y].frameY == 0 && Main.tile[x, y].frameX % 36 == 0;
		}

		// Token: 0x06003D89 RID: 15753 RVA: 0x0062804C File Offset: 0x0062624C
		public TETrainingDummy()
		{
			this.npc = -1;
			this.RequiresUpdates = true;
		}

		// Token: 0x06003D8A RID: 15754 RVA: 0x00628064 File Offset: 0x00626264
		public static int Hook_AfterPlacement(int x, int y, int type = 378, int style = 0, int direction = 1, int alternate = 0)
		{
			if (Main.netMode == 1)
			{
				NetMessage.SendTileSquare(Main.myPlayer, x - 1, y - 2, 2, 3, TileChangeType.None);
				NetMessage.SendData(87, -1, -1, null, x - 1, (float)(y - 2), (float)TileEntityType<TETrainingDummy>.EntityTypeID, 0f, 0, 0, 0);
				return -1;
			}
			return TileEntityType<TETrainingDummy>.Place(x - 1, y - 2);
		}

		// Token: 0x06003D8B RID: 15755 RVA: 0x006280B8 File Offset: 0x006262B8
		public override void WriteExtraData(BinaryWriter writer, bool networkSend)
		{
			writer.Write((short)this.npc);
		}

		// Token: 0x06003D8C RID: 15756 RVA: 0x006280C7 File Offset: 0x006262C7
		public override void ReadExtraData(BinaryReader reader, int gameVersion, bool networkSend)
		{
			this.npc = (int)reader.ReadInt16();
		}

		// Token: 0x06003D8D RID: 15757 RVA: 0x006280D8 File Offset: 0x006262D8
		private void Activate()
		{
			int num = NPC.NewNPC(new EntitySource_TileEntity(this), (int)(this.Position.X * 16 + 16), (int)(this.Position.Y * 16 + 48), 488, 100, 0f, 0f, 0f, 0f, 255);
			if (num == Main.maxNPCs)
			{
				TETrainingDummy.npcSlotsFull = true;
				return;
			}
			Main.npc[num].ai[0] = (float)this.Position.X;
			Main.npc[num].ai[1] = (float)this.Position.Y;
			Main.npc[num].netUpdate = true;
			this.npc = num;
			if (Main.netMode != 1)
			{
				NetMessage.SendData(86, -1, -1, null, this.ID, (float)this.Position.X, (float)this.Position.Y, 0f, 0, 0, 0);
			}
		}

		// Token: 0x06003D8E RID: 15758 RVA: 0x006281C4 File Offset: 0x006263C4
		public void Deactivate()
		{
			if (this.npc != -1)
			{
				Main.npc[this.npc].active = false;
			}
			this.npc = -1;
			if (Main.netMode != 1)
			{
				NetMessage.SendData(86, -1, -1, null, this.ID, (float)this.Position.X, (float)this.Position.Y, 0f, 0, 0, 0);
			}
		}

		// Token: 0x06003D8F RID: 15759 RVA: 0x0062822C File Offset: 0x0062642C
		public override string ToString()
		{
			return string.Concat(new object[]
			{
				this.Position.X,
				"x  ",
				this.Position.Y,
				"y npc: ",
				this.npc
			});
		}

		// Token: 0x04006B64 RID: 27492
		private static List<Rectangle> playerBoxes = new List<Rectangle>();

		// Token: 0x04006B65 RID: 27493
		private static bool playerBoxFilled;

		// Token: 0x04006B66 RID: 27494
		private static bool npcSlotsFull;

		// Token: 0x04006B67 RID: 27495
		public int npc;

		// Token: 0x04006B68 RID: 27496
		public int activationRetryCooldown;
	}
}

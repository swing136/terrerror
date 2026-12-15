using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;
using Terraria.ID;

namespace Terraria.GameContent.Tile_Entities
{
	// Token: 0x020008AA RID: 2218
	public class TETrainingDummy : TileEntityType<TETrainingDummy>
	{
		// Token: 0x06004535 RID: 17717 RVA: 0x00653677 File Offset: 0x00651877
		public override void RegisterTileEntityID(int assignedID)
		{
			base.RegisterTileEntityID(assignedID);
			TileEntity._UpdateStart += TETrainingDummy.ClearBoxes;
		}

		// Token: 0x06004536 RID: 17718 RVA: 0x00653691 File Offset: 0x00651891
		public override void NetPlaceEntityAttempt(int x, int y)
		{
			TileEntityType<TETrainingDummy>.Place(x, y);
		}

		// Token: 0x06004537 RID: 17719 RVA: 0x0065369B File Offset: 0x0065189B
		public override bool IsTileValidForEntity(int x, int y)
		{
			return TETrainingDummy.ValidTile(x, y);
		}

		// Token: 0x06004538 RID: 17720 RVA: 0x006536A4 File Offset: 0x006518A4
		public static void ClearBoxes()
		{
			TETrainingDummy.playerBoxes.Clear();
			TETrainingDummy.playerBoxFilled = false;
			TETrainingDummy.npcSlotsFull = false;
		}

		// Token: 0x06004539 RID: 17721 RVA: 0x006536BC File Offset: 0x006518BC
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

		// Token: 0x0600453A RID: 17722 RVA: 0x006537E8 File Offset: 0x006519E8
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

		// Token: 0x0600453B RID: 17723 RVA: 0x00653838 File Offset: 0x00651A38
		public static bool ValidTile(int x, int y)
		{
			return Main.tile[x, y].active() && Main.tile[x, y].type == 378 && Main.tile[x, y].frameY == 0 && Main.tile[x, y].frameX % 36 == 0;
		}

		// Token: 0x0600453C RID: 17724 RVA: 0x0065389C File Offset: 0x00651A9C
		public TETrainingDummy()
		{
			this.npc = -1;
			this.RequiresUpdates = true;
		}

		// Token: 0x0600453D RID: 17725 RVA: 0x006538B4 File Offset: 0x00651AB4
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

		// Token: 0x0600453E RID: 17726 RVA: 0x00653908 File Offset: 0x00651B08
		public override void WriteExtraData(BinaryWriter writer, bool networkSend)
		{
			writer.Write((short)this.npc);
		}

		// Token: 0x0600453F RID: 17727 RVA: 0x00653917 File Offset: 0x00651B17
		public override void ReadExtraData(BinaryReader reader, int gameVersion, bool networkSend)
		{
			this.npc = (int)reader.ReadInt16();
		}

		// Token: 0x06004540 RID: 17728 RVA: 0x00653928 File Offset: 0x00651B28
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

		// Token: 0x06004541 RID: 17729 RVA: 0x00653A14 File Offset: 0x00651C14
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

		// Token: 0x06004542 RID: 17730 RVA: 0x00653A7C File Offset: 0x00651C7C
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

		// Token: 0x04006FAB RID: 28587
		private static List<Rectangle> playerBoxes = new List<Rectangle>();

		// Token: 0x04006FAC RID: 28588
		private static bool playerBoxFilled;

		// Token: 0x04006FAD RID: 28589
		private static bool npcSlotsFull;

		// Token: 0x04006FAE RID: 28590
		public int npc;

		// Token: 0x04006FAF RID: 28591
		public int activationRetryCooldown;
	}
}

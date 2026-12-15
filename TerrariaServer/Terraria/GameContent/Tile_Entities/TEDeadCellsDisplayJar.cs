using System;
using System.IO;
using Terraria.DataStructures;
using Terraria.ID;

namespace Terraria.GameContent.Tile_Entities
{
	// Token: 0x020006DD RID: 1757
	public class TEDeadCellsDisplayJar : TileEntityType<TEDeadCellsDisplayJar>, IFixLoadedData
	{
		// Token: 0x06003CC6 RID: 15558 RVA: 0x00622B96 File Offset: 0x00620D96
		public TEDeadCellsDisplayJar()
		{
			this.item = new Item();
		}

		// Token: 0x06003CC7 RID: 15559 RVA: 0x00622BA9 File Offset: 0x00620DA9
		public override bool IsTileValidForEntity(int x, int y)
		{
			return TEDeadCellsDisplayJar.ValidTile(x, y);
		}

		// Token: 0x06003CC8 RID: 15560 RVA: 0x00622BB4 File Offset: 0x00620DB4
		public static int Hook_AfterPlacement(int x, int y, int type = 698, int style = 0, int direction = 1, int alternate = 0)
		{
			if (Main.netMode == 1)
			{
				NetMessage.SendTileSquare(Main.myPlayer, x, y, 2, 2, TileChangeType.None);
				NetMessage.SendData(87, -1, -1, null, x, (float)y, (float)TileEntityType<TEDeadCellsDisplayJar>.EntityTypeID, 0f, 0, 0, 0);
				return -1;
			}
			return TileEntityType<TEDeadCellsDisplayJar>.Place(x, y);
		}

		// Token: 0x06003CC9 RID: 15561 RVA: 0x00622BFC File Offset: 0x00620DFC
		public static bool ValidTile(int x, int y)
		{
			return Main.tile[x, y].active() && Main.tile[x, y].type == 698 && Main.tile[x, y].frameY == 0 && Main.tile[x, y].frameX % 18 == 0;
		}

		// Token: 0x06003CCA RID: 15562 RVA: 0x00622C60 File Offset: 0x00620E60
		public override void WriteExtraData(BinaryWriter writer, bool networkSend)
		{
			writer.Write((short)this.item.type);
			writer.Write(this.item.prefix);
			writer.Write((short)this.item.stack);
		}

		// Token: 0x06003CCB RID: 15563 RVA: 0x00622C98 File Offset: 0x00620E98
		public override void ReadExtraData(BinaryReader reader, int gameVersion, bool networkSend)
		{
			this.item = new Item();
			this.item.netDefaults((int)reader.ReadInt16());
			this.item.Prefix((int)reader.ReadByte());
			this.item.stack = (int)reader.ReadInt16();
		}

		// Token: 0x06003CCC RID: 15564 RVA: 0x00622CE4 File Offset: 0x00620EE4
		public override string ToString()
		{
			return string.Concat(new object[]
			{
				this.Position.X,
				"x  ",
				this.Position.Y,
				"y item: ",
				this.item
			});
		}

		// Token: 0x06003CCD RID: 15565 RVA: 0x00622D3C File Offset: 0x00620F3C
		public void DropItem()
		{
			if (Main.netMode != 1)
			{
				Item.NewItem(new EntitySource_TileBreak((int)this.Position.X, (int)this.Position.Y), (int)(this.Position.X * 16), (int)(this.Position.Y * 16), 32, 32, this.item.type, 1, false, (int)this.item.prefix, NewItemOwnership.None, null, null);
			}
			this.item = new Item();
		}

		// Token: 0x06003CCE RID: 15566 RVA: 0x00622DC0 File Offset: 0x00620FC0
		public static void TryPlacing(int x, int y, int type, int prefix, int stack)
		{
			WorldGen.RangeFrame(x, y, x + 1, y + 2);
			TEDeadCellsDisplayJar tedeadCellsDisplayJar;
			if (!TileEntity.TryGetAt<TEDeadCellsDisplayJar>(x, y, out tedeadCellsDisplayJar))
			{
				Item.NewItem(new EntitySource_TileBreak(x, y), x * 16, y * 16, 32, 32, type, stack, false, prefix, NewItemOwnership.None, null, null);
				return;
			}
			if (tedeadCellsDisplayJar.item.stack > 0)
			{
				tedeadCellsDisplayJar.DropItem();
			}
			tedeadCellsDisplayJar.item = new Item();
			tedeadCellsDisplayJar.item.SetDefaults(type, null);
			tedeadCellsDisplayJar.item.Prefix(prefix);
			tedeadCellsDisplayJar.item.stack = stack;
			NetMessage.SendData(86, -1, -1, null, tedeadCellsDisplayJar.ID, (float)x, (float)y, 0f, 0, 0, 0);
		}

		// Token: 0x06003CCF RID: 15567 RVA: 0x00622E74 File Offset: 0x00621074
		public static void OnPlayerInteraction(Player player, int clickX, int clickY)
		{
			if (TEDeadCellsDisplayJar.FitsJar(player.inventory[player.selectedItem]) && !player.inventory[player.selectedItem].favorited)
			{
				player.GamepadEnableGrappleCooldown();
				TEDeadCellsDisplayJar.PlaceItemInJar(player, clickX, clickY);
				return;
			}
			int num = clickX;
			int num2 = clickY;
			if (Main.tile[num, num2].frameX % 18 != 0)
			{
				num--;
			}
			if (Main.tile[num, num2].frameY % 36 != 0)
			{
				num2--;
			}
			TEDeadCellsDisplayJar tedeadCellsDisplayJar;
			if (TileEntity.TryGetAt<TEDeadCellsDisplayJar>(num, num2, out tedeadCellsDisplayJar) && tedeadCellsDisplayJar.item.stack > 0)
			{
				player.GamepadEnableGrappleCooldown();
				WorldGen.KillTile(clickX, clickY, true, false, false);
				if (Main.netMode == 1)
				{
					NetMessage.SendData(17, -1, -1, null, 0, (float)num, (float)num2, 1f, 0, 0, 0);
				}
			}
		}

		// Token: 0x06003CD0 RID: 15568 RVA: 0x00622F38 File Offset: 0x00621138
		public static bool FitsJar(Item i)
		{
			return i.stack > 0;
		}

		// Token: 0x06003CD1 RID: 15569 RVA: 0x00622F44 File Offset: 0x00621144
		public static void PlaceItemInJar(Player player, int x, int y)
		{
			if (!player.ItemTimeIsZero)
			{
				return;
			}
			if (Main.tile[x, y].frameX % 18 != 0)
			{
				x--;
			}
			if (Main.tile[x, y].frameY % 36 != 0)
			{
				y--;
			}
			TEDeadCellsDisplayJar tedeadCellsDisplayJar;
			if (!TileEntity.TryGetAt<TEDeadCellsDisplayJar>(x, y, out tedeadCellsDisplayJar))
			{
				return;
			}
			if (tedeadCellsDisplayJar.item.stack > 0)
			{
				WorldGen.KillTile(x, y, true, false, false);
				if (Main.netMode == 1)
				{
					NetMessage.SendData(17, -1, -1, null, 0, (float)Player.tileTargetX, (float)y, 1f, 0, 0, 0);
				}
			}
			if (Main.netMode == 1)
			{
				NetMessage.SendData(149, -1, -1, null, x, (float)y, (float)player.selectedItem, (float)player.whoAmI, 1, 0, 0);
			}
			else
			{
				TEDeadCellsDisplayJar.TryPlacing(x, y, player.inventory[player.selectedItem].type, (int)player.inventory[player.selectedItem].prefix, 1);
			}
			player.inventory[player.selectedItem].stack--;
			if (player.inventory[player.selectedItem].stack <= 0)
			{
				player.inventory[player.selectedItem].SetDefaults(0, null);
				Main.mouseItem.SetDefaults(0, null);
			}
			if (player.selectedItem == 58)
			{
				Main.mouseItem = player.inventory[player.selectedItem].Clone();
			}
			player.releaseUseItem = false;
			player.mouseInterface = true;
			player.PlayDroppedItemAnimation(20);
			WorldGen.RangeFrame(x, y, x + 1, y + 2);
		}

		// Token: 0x06003CD2 RID: 15570 RVA: 0x006230C1 File Offset: 0x006212C1
		public void FixLoadedData()
		{
			this.item.FixAgainstExploit();
		}

		// Token: 0x04006B16 RID: 27414
		public Item item;
	}
}

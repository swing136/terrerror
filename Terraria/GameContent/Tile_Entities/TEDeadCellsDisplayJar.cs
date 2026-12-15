using System;
using System.IO;
using Terraria.DataStructures;
using Terraria.ID;

namespace Terraria.GameContent.Tile_Entities
{
	// Token: 0x02000899 RID: 2201
	public class TEDeadCellsDisplayJar : TileEntityType<TEDeadCellsDisplayJar>, IFixLoadedData
	{
		// Token: 0x06004479 RID: 17529 RVA: 0x0064E3E5 File Offset: 0x0064C5E5
		public TEDeadCellsDisplayJar()
		{
			this.item = new Item();
		}

		// Token: 0x0600447A RID: 17530 RVA: 0x0064E3F8 File Offset: 0x0064C5F8
		public override bool IsTileValidForEntity(int x, int y)
		{
			return TEDeadCellsDisplayJar.ValidTile(x, y);
		}

		// Token: 0x0600447B RID: 17531 RVA: 0x0064E404 File Offset: 0x0064C604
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

		// Token: 0x0600447C RID: 17532 RVA: 0x0064E44C File Offset: 0x0064C64C
		public static bool ValidTile(int x, int y)
		{
			return Main.tile[x, y].active() && Main.tile[x, y].type == 698 && Main.tile[x, y].frameY == 0 && Main.tile[x, y].frameX % 18 == 0;
		}

		// Token: 0x0600447D RID: 17533 RVA: 0x0064E4B0 File Offset: 0x0064C6B0
		public override void WriteExtraData(BinaryWriter writer, bool networkSend)
		{
			writer.Write((short)this.item.type);
			writer.Write(this.item.prefix);
			writer.Write((short)this.item.stack);
		}

		// Token: 0x0600447E RID: 17534 RVA: 0x0064E4E8 File Offset: 0x0064C6E8
		public override void ReadExtraData(BinaryReader reader, int gameVersion, bool networkSend)
		{
			this.item = new Item();
			this.item.netDefaults((int)reader.ReadInt16());
			this.item.Prefix((int)reader.ReadByte());
			this.item.stack = (int)reader.ReadInt16();
		}

		// Token: 0x0600447F RID: 17535 RVA: 0x0064E534 File Offset: 0x0064C734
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

		// Token: 0x06004480 RID: 17536 RVA: 0x0064E58C File Offset: 0x0064C78C
		public void DropItem()
		{
			if (Main.netMode != 1)
			{
				Item.NewItem(new EntitySource_TileBreak((int)this.Position.X, (int)this.Position.Y), (int)(this.Position.X * 16), (int)(this.Position.Y * 16), 32, 32, this.item.type, 1, false, (int)this.item.prefix, NewItemOwnership.None, null, null);
			}
			this.item = new Item();
		}

		// Token: 0x06004481 RID: 17537 RVA: 0x0064E610 File Offset: 0x0064C810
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

		// Token: 0x06004482 RID: 17538 RVA: 0x0064E6C4 File Offset: 0x0064C8C4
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

		// Token: 0x06004483 RID: 17539 RVA: 0x0064E788 File Offset: 0x0064C988
		public static bool FitsJar(Item i)
		{
			return i.stack > 0;
		}

		// Token: 0x06004484 RID: 17540 RVA: 0x0064E794 File Offset: 0x0064C994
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

		// Token: 0x06004485 RID: 17541 RVA: 0x0064E911 File Offset: 0x0064CB11
		public void FixLoadedData()
		{
			this.item.FixAgainstExploit();
		}

		// Token: 0x04006F5D RID: 28509
		public Item item;
	}
}

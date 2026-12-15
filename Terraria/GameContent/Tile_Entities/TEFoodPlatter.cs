using System;
using System.IO;
using Terraria.DataStructures;
using Terraria.ID;

namespace Terraria.GameContent.Tile_Entities
{
	// Token: 0x0200089E RID: 2206
	public class TEFoodPlatter : TileEntityType<TEFoodPlatter>, IFixLoadedData
	{
		// Token: 0x060044AA RID: 17578 RVA: 0x0064EF69 File Offset: 0x0064D169
		public TEFoodPlatter()
		{
			this.item = new Item();
		}

		// Token: 0x060044AB RID: 17579 RVA: 0x0064EF7C File Offset: 0x0064D17C
		public override bool IsTileValidForEntity(int x, int y)
		{
			return TEFoodPlatter.ValidTile(x, y);
		}

		// Token: 0x060044AC RID: 17580 RVA: 0x0064EF88 File Offset: 0x0064D188
		public static int Hook_AfterPlacement(int x, int y, int type = 520, int style = 0, int direction = 1, int alternate = 0)
		{
			if (Main.netMode == 1)
			{
				NetMessage.SendTileSquare(Main.myPlayer, x, y, TileChangeType.None);
				NetMessage.SendData(87, -1, -1, null, x, (float)y, (float)TileEntityType<TEFoodPlatter>.EntityTypeID, 0f, 0, 0, 0);
				return -1;
			}
			return TileEntityType<TEFoodPlatter>.Place(x, y);
		}

		// Token: 0x060044AD RID: 17581 RVA: 0x0064EFD0 File Offset: 0x0064D1D0
		public static bool ValidTile(int x, int y)
		{
			return Main.tile[x, y].active() && Main.tile[x, y].type == 520 && Main.tile[x, y].frameY == 0;
		}

		// Token: 0x060044AE RID: 17582 RVA: 0x0064F01E File Offset: 0x0064D21E
		public override void WriteExtraData(BinaryWriter writer, bool networkSend)
		{
			writer.Write((short)this.item.type);
			writer.Write(this.item.prefix);
			writer.Write((short)this.item.stack);
		}

		// Token: 0x060044AF RID: 17583 RVA: 0x0064F058 File Offset: 0x0064D258
		public override void ReadExtraData(BinaryReader reader, int gameVersion, bool networkSend)
		{
			this.item = new Item();
			this.item.netDefaults((int)reader.ReadInt16());
			this.item.Prefix((int)reader.ReadByte());
			this.item.stack = (int)reader.ReadInt16();
		}

		// Token: 0x060044B0 RID: 17584 RVA: 0x0064F0A4 File Offset: 0x0064D2A4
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

		// Token: 0x060044B1 RID: 17585 RVA: 0x0064F0FC File Offset: 0x0064D2FC
		public void DropItem()
		{
			if (Main.netMode != 1)
			{
				Item.NewItem(new EntitySource_TileBreak((int)this.Position.X, (int)this.Position.Y), (int)(this.Position.X * 16), (int)(this.Position.Y * 16), 16, 16, this.item.type, 1, false, (int)this.item.prefix, NewItemOwnership.None, null, null);
			}
			this.item = new Item();
		}

		// Token: 0x060044B2 RID: 17586 RVA: 0x0064F180 File Offset: 0x0064D380
		public static void TryPlacing(int x, int y, int type, int prefix, int stack)
		{
			WorldGen.RangeFrame(x, y, x + 1, y + 1);
			TEFoodPlatter tefoodPlatter;
			if (!TileEntity.TryGetAt<TEFoodPlatter>(x, y, out tefoodPlatter))
			{
				Item.NewItem(new EntitySource_TileBreak(x, y), x * 16, y * 16, 16, 16, type, stack, false, prefix, NewItemOwnership.None, null, null);
				return;
			}
			if (tefoodPlatter.item.stack > 0)
			{
				tefoodPlatter.DropItem();
			}
			tefoodPlatter.item = new Item();
			tefoodPlatter.item.SetDefaults(type, null);
			tefoodPlatter.item.Prefix(prefix);
			tefoodPlatter.item.stack = stack;
			NetMessage.SendData(86, -1, -1, null, tefoodPlatter.ID, (float)x, (float)y, 0f, 0, 0, 0);
		}

		// Token: 0x060044B3 RID: 17587 RVA: 0x0064F234 File Offset: 0x0064D434
		public static void OnPlayerInteraction(Player player, int clickX, int clickY)
		{
			if (TEFoodPlatter.FitsFoodPlatter(player.inventory[player.selectedItem]) && !player.inventory[player.selectedItem].favorited)
			{
				player.GamepadEnableGrappleCooldown();
				TEFoodPlatter.PlaceItemInFrame(player, clickX, clickY);
				return;
			}
			TEFoodPlatter tefoodPlatter;
			if (TileEntity.TryGetAt<TEFoodPlatter>(clickX, clickY, out tefoodPlatter) && tefoodPlatter.item.stack > 0)
			{
				player.GamepadEnableGrappleCooldown();
				WorldGen.KillTile(clickX, clickY, true, false, false);
				if (Main.netMode == 1)
				{
					NetMessage.SendData(17, -1, -1, null, 0, (float)clickX, (float)clickY, 1f, 0, 0, 0);
				}
			}
		}

		// Token: 0x060044B4 RID: 17588 RVA: 0x0064F2C4 File Offset: 0x0064D4C4
		public static bool FitsFoodPlatter(Item i)
		{
			return i.stack > 0 && ItemID.Sets.IsFood[i.type];
		}

		// Token: 0x060044B5 RID: 17589 RVA: 0x0064F2E0 File Offset: 0x0064D4E0
		public static void PlaceItemInFrame(Player player, int x, int y)
		{
			if (!player.ItemTimeIsZero)
			{
				return;
			}
			TEFoodPlatter tefoodPlatter;
			if (!TileEntity.TryGetAt<TEFoodPlatter>(x, y, out tefoodPlatter))
			{
				return;
			}
			if (tefoodPlatter.item.stack > 0)
			{
				WorldGen.KillTile(x, y, true, false, false);
				if (Main.netMode == 1)
				{
					NetMessage.SendData(17, -1, -1, null, 0, (float)Player.tileTargetX, (float)y, 1f, 0, 0, 0);
				}
			}
			if (Main.netMode == 1)
			{
				NetMessage.SendData(133, -1, -1, null, x, (float)y, (float)player.selectedItem, (float)player.whoAmI, 1, 0, 0);
			}
			else
			{
				TEFoodPlatter.TryPlacing(x, y, player.inventory[player.selectedItem].type, (int)player.inventory[player.selectedItem].prefix, 1);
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
			WorldGen.RangeFrame(x, y, x + 1, y + 1);
		}

		// Token: 0x060044B6 RID: 17590 RVA: 0x0064F41F File Offset: 0x0064D61F
		public void FixLoadedData()
		{
			this.item.FixAgainstExploit();
		}

		// Token: 0x04006F63 RID: 28515
		public Item item;
	}
}

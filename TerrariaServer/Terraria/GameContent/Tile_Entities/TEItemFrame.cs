using System;
using System.IO;
using Terraria.DataStructures;
using Terraria.ID;

namespace Terraria.GameContent.Tile_Entities
{
	// Token: 0x020006ED RID: 1773
	public class TEItemFrame : TileEntityType<TEItemFrame>, IFixLoadedData
	{
		// Token: 0x06003D75 RID: 15733 RVA: 0x006278FF File Offset: 0x00625AFF
		public TEItemFrame()
		{
			this.item = new Item();
		}

		// Token: 0x06003D76 RID: 15734 RVA: 0x00627912 File Offset: 0x00625B12
		public override bool IsTileValidForEntity(int x, int y)
		{
			return TEItemFrame.ValidTile(x, y);
		}

		// Token: 0x06003D77 RID: 15735 RVA: 0x0062791C File Offset: 0x00625B1C
		public static int Hook_AfterPlacement(int x, int y, int type = 395, int style = 0, int direction = 1, int alternate = 0)
		{
			if (Main.netMode == 1)
			{
				NetMessage.SendTileSquare(Main.myPlayer, x, y, 2, 2, TileChangeType.None);
				NetMessage.SendData(87, -1, -1, null, x, (float)y, (float)TileEntityType<TEItemFrame>.EntityTypeID, 0f, 0, 0, 0);
				return -1;
			}
			return TileEntityType<TEItemFrame>.Place(x, y);
		}

		// Token: 0x06003D78 RID: 15736 RVA: 0x00627964 File Offset: 0x00625B64
		public static bool ValidTile(int x, int y)
		{
			return Main.tile[x, y].active() && Main.tile[x, y].type == 395 && Main.tile[x, y].frameY == 0 && Main.tile[x, y].frameX % 36 == 0;
		}

		// Token: 0x06003D79 RID: 15737 RVA: 0x006279C8 File Offset: 0x00625BC8
		public override void WriteExtraData(BinaryWriter writer, bool networkSend)
		{
			writer.Write((short)this.item.type);
			writer.Write(this.item.prefix);
			writer.Write((short)this.item.stack);
		}

		// Token: 0x06003D7A RID: 15738 RVA: 0x00627A00 File Offset: 0x00625C00
		public override void ReadExtraData(BinaryReader reader, int gameVersion, bool networkSend)
		{
			this.item = new Item();
			this.item.netDefaults((int)reader.ReadInt16());
			this.item.Prefix((int)reader.ReadByte());
			this.item.stack = (int)reader.ReadInt16();
		}

		// Token: 0x06003D7B RID: 15739 RVA: 0x00627A4C File Offset: 0x00625C4C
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

		// Token: 0x06003D7C RID: 15740 RVA: 0x00627AA4 File Offset: 0x00625CA4
		public void DropItem()
		{
			if (Main.netMode != 1)
			{
				Item.NewItem(new EntitySource_TileBreak((int)this.Position.X, (int)this.Position.Y), (int)(this.Position.X * 16), (int)(this.Position.Y * 16), 32, 32, this.item.type, 1, false, (int)this.item.prefix, NewItemOwnership.None, null, null);
			}
			this.item = new Item();
		}

		// Token: 0x06003D7D RID: 15741 RVA: 0x00627B28 File Offset: 0x00625D28
		public static void TryPlacing(int x, int y, int type, int prefix, int stack)
		{
			WorldGen.RangeFrame(x, y, x + 2, y + 2);
			TEItemFrame teitemFrame;
			if (!TileEntity.TryGetAt<TEItemFrame>(x, y, out teitemFrame))
			{
				Item.NewItem(new EntitySource_TileBreak(x, y), x * 16, y * 16, 16, 16, type, stack, false, prefix, NewItemOwnership.None, null, null);
				return;
			}
			if (teitemFrame.item.stack > 0)
			{
				teitemFrame.DropItem();
			}
			teitemFrame.item = new Item();
			teitemFrame.item.SetDefaults(type, null);
			teitemFrame.item.Prefix(prefix);
			teitemFrame.item.stack = stack;
			NetMessage.SendData(86, -1, -1, null, teitemFrame.ID, (float)x, (float)y, 0f, 0, 0, 0);
		}

		// Token: 0x06003D7E RID: 15742 RVA: 0x00627BDC File Offset: 0x00625DDC
		public static void OnPlayerInteraction(Player player, int clickX, int clickY)
		{
			if (TEItemFrame.FitsItemFrame(player.inventory[player.selectedItem]) && !player.inventory[player.selectedItem].favorited)
			{
				player.GamepadEnableGrappleCooldown();
				TEItemFrame.PlaceItemInFrame(player, clickX, clickY);
				return;
			}
			int num = clickX;
			int num2 = clickY;
			if (Main.tile[num, num2].frameX % 36 != 0)
			{
				num--;
			}
			if (Main.tile[num, num2].frameY % 36 != 0)
			{
				num2--;
			}
			TEItemFrame teitemFrame;
			if (TileEntity.TryGetAt<TEItemFrame>(num, num2, out teitemFrame) && teitemFrame.item.stack > 0)
			{
				player.GamepadEnableGrappleCooldown();
				WorldGen.KillTile(clickX, clickY, true, false, false);
				if (Main.netMode == 1)
				{
					NetMessage.SendData(17, -1, -1, null, 0, (float)num, (float)num2, 1f, 0, 0, 0);
				}
			}
		}

		// Token: 0x06003D7F RID: 15743 RVA: 0x00622F38 File Offset: 0x00621138
		public static bool FitsItemFrame(Item i)
		{
			return i.stack > 0;
		}

		// Token: 0x06003D80 RID: 15744 RVA: 0x00627CA0 File Offset: 0x00625EA0
		public static void PlaceItemInFrame(Player player, int x, int y)
		{
			if (!player.ItemTimeIsZero)
			{
				return;
			}
			if (Main.tile[x, y].frameX % 36 != 0)
			{
				x--;
			}
			if (Main.tile[x, y].frameY % 36 != 0)
			{
				y--;
			}
			TEItemFrame teitemFrame;
			if (!TileEntity.TryGetAt<TEItemFrame>(x, y, out teitemFrame))
			{
				return;
			}
			if (teitemFrame.item.stack > 0)
			{
				WorldGen.KillTile(x, y, true, false, false);
				if (Main.netMode == 1)
				{
					NetMessage.SendData(17, -1, -1, null, 0, (float)Player.tileTargetX, (float)y, 1f, 0, 0, 0);
				}
			}
			if (Main.netMode == 1)
			{
				NetMessage.SendData(89, -1, -1, null, x, (float)y, (float)player.selectedItem, (float)player.whoAmI, 1, 0, 0);
			}
			else
			{
				TEItemFrame.TryPlacing(x, y, player.inventory[player.selectedItem].type, (int)player.inventory[player.selectedItem].prefix, 1);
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
			WorldGen.RangeFrame(x, y, x + 2, y + 2);
		}

		// Token: 0x06003D81 RID: 15745 RVA: 0x00627E1A File Offset: 0x0062601A
		public void FixLoadedData()
		{
			this.item.FixAgainstExploit();
		}

		// Token: 0x04006B63 RID: 27491
		public Item item;
	}
}

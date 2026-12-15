using System;
using System.IO;
using Terraria.DataStructures;
using Terraria.ID;

namespace Terraria.GameContent.Tile_Entities
{
	// Token: 0x020008A6 RID: 2214
	public class TEWeaponsRack : TileEntityType<TEWeaponsRack>, IFixLoadedData
	{
		// Token: 0x06004503 RID: 17667 RVA: 0x0065211B File Offset: 0x0065031B
		public TEWeaponsRack()
		{
			this.item = new Item();
		}

		// Token: 0x06004504 RID: 17668 RVA: 0x0065212E File Offset: 0x0065032E
		public override void NetPlaceEntityAttempt(int x, int y)
		{
			TEWeaponsRack.NetPlaceEntity(x, y);
		}

		// Token: 0x06004505 RID: 17669 RVA: 0x00652138 File Offset: 0x00650338
		public static void NetPlaceEntity(int x, int y)
		{
			int number = TileEntityType<TEWeaponsRack>.Place(x, y);
			NetMessage.SendData(86, -1, -1, null, number, (float)x, (float)y, 0f, 0, 0, 0);
		}

		// Token: 0x06004506 RID: 17670 RVA: 0x00652164 File Offset: 0x00650364
		public override bool IsTileValidForEntity(int x, int y)
		{
			return TEWeaponsRack.ValidTile(x, y);
		}

		// Token: 0x06004507 RID: 17671 RVA: 0x00652170 File Offset: 0x00650370
		public static bool ValidTile(int x, int y)
		{
			return Main.tile[x, y].active() && Main.tile[x, y].type == 471 && Main.tile[x, y].frameY == 0 && Main.tile[x, y].frameX % 54 == 0;
		}

		// Token: 0x06004508 RID: 17672 RVA: 0x006521D4 File Offset: 0x006503D4
		public static int Hook_AfterPlacement(int x, int y, int type = 471, int style = 0, int direction = 1, int alternate = 0)
		{
			if (Main.netMode == 1)
			{
				NetMessage.SendTileSquare(Main.myPlayer, x, y, 3, 3, TileChangeType.None);
				NetMessage.SendData(87, -1, -1, null, x, (float)y, (float)TileEntityType<TEWeaponsRack>.EntityTypeID, 0f, 0, 0, 0);
				return -1;
			}
			return TileEntityType<TEWeaponsRack>.Place(x, y);
		}

		// Token: 0x06004509 RID: 17673 RVA: 0x0065221C File Offset: 0x0065041C
		public override void WriteExtraData(BinaryWriter writer, bool networkSend)
		{
			writer.Write((short)this.item.type);
			writer.Write(this.item.prefix);
			writer.Write((short)this.item.stack);
		}

		// Token: 0x0600450A RID: 17674 RVA: 0x00652254 File Offset: 0x00650454
		public override void ReadExtraData(BinaryReader reader, int gameVersion, bool networkSend)
		{
			this.item = new Item();
			this.item.netDefaults((int)reader.ReadInt16());
			this.item.Prefix((int)reader.ReadByte());
			this.item.stack = (int)reader.ReadInt16();
		}

		// Token: 0x0600450B RID: 17675 RVA: 0x006522A0 File Offset: 0x006504A0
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

		// Token: 0x0600450C RID: 17676 RVA: 0x006522F8 File Offset: 0x006504F8
		public static void Framing_CheckTile(int callX, int callY)
		{
			int num = 3;
			int num2 = 3;
			if (WorldGen.destroyObject)
			{
				return;
			}
			Tile tileSafely = Framing.GetTileSafely(callX, callY);
			int num3 = callX - (int)(tileSafely.frameX / 18) % num;
			int num4 = callY - (int)(tileSafely.frameY / 18) % num2;
			bool flag = false;
			for (int i = num3; i < num3 + num; i++)
			{
				for (int j = num4; j < num4 + num2; j++)
				{
					Tile tile = Main.tile[i, j];
					if (!tile.active() || tile.type != 471 || tile.wall == 0)
					{
						flag = true;
					}
				}
			}
			if (flag)
			{
				TEWeaponsRack teweaponsRack;
				if (TileEntity.TryGetAt<TEWeaponsRack>(num3, num4, out teweaponsRack) && teweaponsRack.item.stack > 0)
				{
					teweaponsRack.DropItem();
					if (Main.netMode != 2)
					{
						Main.LocalPlayer.InterruptItemUsageIfOverTile(471);
					}
				}
				WorldGen.destroyObject = true;
				for (int k = num3; k < num3 + num; k++)
				{
					for (int l = num4; l < num4 + num2; l++)
					{
						if (Main.tile[k, l].active() && Main.tile[k, l].type == 471)
						{
							WorldGen.KillTile(k, l, false, false, false);
						}
					}
				}
				Item.NewItem(new EntitySource_TileBreak(num3, num4), num3 * 16, num4 * 16, 48, 48, 2699, 1, false, 0, NewItemOwnership.None, null, null);
				TileEntityType<TEWeaponsRack>.Kill(num3, num4);
				WorldGen.destroyObject = false;
			}
		}

		// Token: 0x0600450D RID: 17677 RVA: 0x00652474 File Offset: 0x00650674
		public void DropItem()
		{
			if (Main.netMode != 1)
			{
				Item.NewItem(new EntitySource_TileBreak((int)this.Position.X, (int)this.Position.Y), (int)(this.Position.X * 16), (int)(this.Position.Y * 16), 32, 32, this.item.type, 1, false, (int)this.item.prefix, NewItemOwnership.None, null, null);
			}
			this.item = new Item();
		}

		// Token: 0x0600450E RID: 17678 RVA: 0x006524F8 File Offset: 0x006506F8
		public static void TryPlacing(int x, int y, int type, int prefix, int stack)
		{
			WorldGen.RangeFrame(x, y, x + 3, y + 3);
			TEWeaponsRack teweaponsRack;
			if (!TileEntity.TryGetAt<TEWeaponsRack>(x, y, out teweaponsRack))
			{
				Item.NewItem(new EntitySource_TileBreak(x, y), x * 16, y * 16, 16, 16, type, stack, false, prefix, NewItemOwnership.None, null, null);
				return;
			}
			if (teweaponsRack.item.stack > 0)
			{
				teweaponsRack.DropItem();
			}
			teweaponsRack.item = new Item();
			teweaponsRack.item.SetDefaults(type, null);
			teweaponsRack.item.Prefix(prefix);
			teweaponsRack.item.stack = stack;
			NetMessage.SendData(86, -1, -1, null, teweaponsRack.ID, (float)x, (float)y, 0f, 0, 0, 0);
		}

		// Token: 0x0600450F RID: 17679 RVA: 0x006525AC File Offset: 0x006507AC
		public static void OnPlayerInteraction(Player player, int clickX, int clickY)
		{
			if (TEWeaponsRack.FitsWeaponFrame(player.inventory[player.selectedItem]) && !player.inventory[player.selectedItem].favorited)
			{
				player.GamepadEnableGrappleCooldown();
				TEWeaponsRack.PlaceItemInFrame(player, clickX, clickY);
				return;
			}
			int num = clickX - (int)(Main.tile[clickX, clickY].frameX % 54 / 18);
			int num2 = clickY - (int)(Main.tile[num, clickY].frameY % 54 / 18);
			TEWeaponsRack teweaponsRack;
			if (TileEntity.TryGetAt<TEWeaponsRack>(num, num2, out teweaponsRack) && teweaponsRack.item.stack > 0)
			{
				player.GamepadEnableGrappleCooldown();
				WorldGen.KillTile(num, num2, true, false, false);
				if (Main.netMode == 1)
				{
					NetMessage.SendData(17, -1, -1, null, 0, (float)num, (float)num2, 1f, 0, 0, 0);
				}
			}
		}

		// Token: 0x06004510 RID: 17680 RVA: 0x00652670 File Offset: 0x00650870
		public static bool FitsWeaponFrame(Item i)
		{
			return (!i.IsAir && (i.fishingPole > 0 || ItemID.Sets.CanBePlacedOnWeaponRacks[i.type])) || (i.damage > 0 && i.useStyle != 0 && i.stack > 0);
		}

		// Token: 0x06004511 RID: 17681 RVA: 0x006526B0 File Offset: 0x006508B0
		private static void PlaceItemInFrame(Player player, int x, int y)
		{
			if (!player.ItemTimeIsZero)
			{
				return;
			}
			x -= (int)(Main.tile[x, y].frameX % 54 / 18);
			y -= (int)(Main.tile[x, y].frameY % 54 / 18);
			TEWeaponsRack teweaponsRack;
			if (!TileEntity.TryGetAt<TEWeaponsRack>(x, y, out teweaponsRack))
			{
				return;
			}
			if (teweaponsRack.item.stack > 0)
			{
				WorldGen.KillTile(x, y, true, false, false);
				if (Main.netMode == 1)
				{
					NetMessage.SendData(17, -1, -1, null, 0, (float)Player.tileTargetX, (float)y, 1f, 0, 0, 0);
				}
			}
			if (Main.netMode == 1)
			{
				NetMessage.SendData(123, -1, -1, null, x, (float)y, (float)player.selectedItem, (float)player.whoAmI, 1, 0, 0);
			}
			else
			{
				TEWeaponsRack.TryPlacing(x, y, player.inventory[player.selectedItem].type, (int)player.inventory[player.selectedItem].prefix, 1);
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
			WorldGen.RangeFrame(x, y, x + 3, y + 3);
		}

		// Token: 0x06004512 RID: 17682 RVA: 0x0065282A File Offset: 0x00650A2A
		public void FixLoadedData()
		{
			this.item.FixAgainstExploit();
		}

		// Token: 0x04006F97 RID: 28567
		public Item item;

		// Token: 0x04006F98 RID: 28568
		private const int MyTileID = 471;
	}
}

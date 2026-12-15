using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.UI;

namespace Terraria.GameContent.Tile_Entities
{
	// Token: 0x020006E8 RID: 1768
	public class TEHatRack : TileEntityType<TEHatRack>, IFixLoadedData
	{
		// Token: 0x06003D39 RID: 15673 RVA: 0x00625BCC File Offset: 0x00623DCC
		public TEHatRack()
		{
			this._items = new Item[2];
			for (int i = 0; i < this._items.Length; i++)
			{
				this._items[i] = new Item();
			}
			this._dyes = new Item[2];
			for (int j = 0; j < this._dyes.Length; j++)
			{
				this._dyes[j] = new Item();
			}
			this._dollPlayer = new Player();
			this._dollPlayer.hair = 15;
			this._dollPlayer.skinColor = Color.White;
			this._dollPlayer.skinVariant = 10;
		}

		// Token: 0x06003D3A RID: 15674 RVA: 0x00625C6C File Offset: 0x00623E6C
		public static int Hook_AfterPlacement(int x, int y, int type = 475, int style = 0, int direction = 1, int alternate = 0)
		{
			if (Main.netMode == 1)
			{
				NetMessage.SendTileSquare(Main.myPlayer, x - 1, y - 3, 3, 4, TileChangeType.None);
				NetMessage.SendData(87, -1, -1, null, x + -1, (float)(y + -3), (float)TileEntityType<TEHatRack>.EntityTypeID, 0f, 0, 0, 0);
				return -1;
			}
			return TileEntityType<TEHatRack>.Place(x + -1, y + -3);
		}

		// Token: 0x06003D3B RID: 15675 RVA: 0x00625CC4 File Offset: 0x00623EC4
		public override void WriteExtraData(BinaryWriter writer, bool networkSend)
		{
			BitsByte bb = 0;
			bb[0] = !this._items[0].IsAir;
			bb[1] = !this._items[1].IsAir;
			bb[2] = !this._dyes[0].IsAir;
			bb[3] = !this._dyes[1].IsAir;
			writer.Write(bb);
			for (int i = 0; i < 2; i++)
			{
				Item item = this._items[i];
				if (!item.IsAir)
				{
					writer.Write((short)item.type);
					writer.Write(item.prefix);
					writer.Write((short)item.stack);
				}
			}
			for (int j = 0; j < 2; j++)
			{
				Item item2 = this._dyes[j];
				if (!item2.IsAir)
				{
					writer.Write((short)item2.type);
					writer.Write(item2.prefix);
					writer.Write((short)item2.stack);
				}
			}
		}

		// Token: 0x06003D3C RID: 15676 RVA: 0x00625DD0 File Offset: 0x00623FD0
		public override void ReadExtraData(BinaryReader reader, int gameVersion, bool networkSend)
		{
			BitsByte bitsByte = reader.ReadByte();
			for (int i = 0; i < 2; i++)
			{
				this._items[i] = new Item();
				Item item = this._items[i];
				if (bitsByte[i])
				{
					item.netDefaults((int)reader.ReadInt16());
					item.Prefix((int)reader.ReadByte());
					item.stack = (int)reader.ReadInt16();
				}
			}
			for (int j = 0; j < 2; j++)
			{
				this._dyes[j] = new Item();
				Item item2 = this._dyes[j];
				if (bitsByte[j + 2])
				{
					item2.netDefaults((int)reader.ReadInt16());
					item2.Prefix((int)reader.ReadByte());
					item2.stack = (int)reader.ReadInt16();
				}
			}
		}

		// Token: 0x06003D3D RID: 15677 RVA: 0x00625E94 File Offset: 0x00624094
		public override string ToString()
		{
			return string.Concat(new object[]
			{
				this.Position.X,
				"x  ",
				this.Position.Y,
				"y item: ",
				this._items[0],
				" ",
				this._items[1]
			});
		}

		// Token: 0x06003D3E RID: 15678 RVA: 0x00625F00 File Offset: 0x00624100
		public static void Framing_CheckTile(int callX, int callY)
		{
			if (WorldGen.destroyObject)
			{
				return;
			}
			Tile tileSafely = Framing.GetTileSafely(callX, callY);
			int num = callX - (int)(tileSafely.frameX / 18 % 3);
			int num2 = callY - (int)(tileSafely.frameY / 18 % 4);
			bool flag = false;
			for (int i = num; i < num + 3; i++)
			{
				for (int j = num2; j < num2 + 4; j++)
				{
					Tile tile = Main.tile[i, j];
					if (!tile.active() || tile.type != 475)
					{
						flag = true;
					}
				}
			}
			if (!WorldGen.SolidTileAllowBottomSlope(num, num2 + 4) || !WorldGen.SolidTileAllowBottomSlope(num + 1, num2 + 4) || !WorldGen.SolidTileAllowBottomSlope(num + 2, num2 + 4))
			{
				flag = true;
			}
			if (flag)
			{
				TileEntityType<TEHatRack>.Kill(num, num2);
				Item.NewItem(new EntitySource_TileBreak(num, num2), num * 16, num2 * 16, 48, 64, 3977, 1, false, 0, NewItemOwnership.None, null, null);
				WorldGen.destroyObject = true;
				for (int k = num; k < num + 3; k++)
				{
					for (int l = num2; l < num2 + 4; l++)
					{
						if (Main.tile[k, l].active() && Main.tile[k, l].type == 475)
						{
							WorldGen.KillTile(k, l, false, false, false);
						}
					}
				}
				WorldGen.destroyObject = false;
			}
		}

		// Token: 0x06003D3F RID: 15679 RVA: 0x00626058 File Offset: 0x00624258
		public void Draw(int tileLeftX, int tileTopY)
		{
			Player dollPlayer = this._dollPlayer;
			dollPlayer.direction = -1;
			dollPlayer.Male = true;
			if (Framing.GetTileSafely(tileLeftX, tileTopY).frameX % 216 == 54)
			{
				dollPlayer.direction = 1;
			}
			dollPlayer.isDisplayDollOrInanimate = true;
			dollPlayer.isHatRackDoll = true;
			dollPlayer.armor[0] = this._items[0];
			dollPlayer.dye[0] = this._dyes[0];
			dollPlayer.ResetEffects();
			dollPlayer.ResetVisibleAccessories();
			dollPlayer.invis = true;
			dollPlayer.UpdateDyes();
			dollPlayer.DisplayDollUpdate();
			dollPlayer.PlayerFrame();
			Vector2 value = new Vector2((float)tileLeftX + 1.5f, (float)(tileTopY + 4)) * 16f;
			dollPlayer.direction *= -1;
			Vector2 value2 = new Vector2((float)(-(float)dollPlayer.width / 2), (float)(-(float)dollPlayer.height - 6)) + new Vector2((float)(dollPlayer.direction * 14), -2f);
			dollPlayer.position = value + value2;
			Main.PlayerRenderer.DrawPlayer(Main.Camera, dollPlayer, dollPlayer.position, 0f, dollPlayer.fullRotationOrigin, 0f, 1f);
			dollPlayer.armor[0] = this._items[1];
			dollPlayer.dye[0] = this._dyes[1];
			dollPlayer.ResetEffects();
			dollPlayer.ResetVisibleAccessories();
			dollPlayer.invis = true;
			dollPlayer.UpdateDyes();
			dollPlayer.DisplayDollUpdate();
			dollPlayer.skipAnimatingValuesInPlayerFrame = true;
			dollPlayer.PlayerFrame();
			dollPlayer.skipAnimatingValuesInPlayerFrame = false;
			dollPlayer.direction *= -1;
			value2 = new Vector2((float)(-(float)dollPlayer.width / 2), (float)(-(float)dollPlayer.height - 6)) + new Vector2((float)(dollPlayer.direction * 12), 16f);
			dollPlayer.position = value + value2;
			Main.PlayerRenderer.DrawPlayer(Main.Camera, dollPlayer, dollPlayer.position, 0f, dollPlayer.fullRotationOrigin, 0f, 1f);
		}

		// Token: 0x06003D40 RID: 15680 RVA: 0x0062624C File Offset: 0x0062444C
		public string GetItemGamepadInstructions(int slot = 0)
		{
			Item[] inv = this._items;
			int num = slot;
			int context = 26;
			if (slot >= 2)
			{
				num -= 2;
				inv = this._dyes;
				context = 27;
			}
			return ItemSlot.GetGamepadInstructions(inv, context, num);
		}

		// Token: 0x06003D41 RID: 15681 RVA: 0x00626280 File Offset: 0x00624480
		public override void OnPlayerUpdate(Player player)
		{
			if (!player.InTileEntityInteractionRange(player.tileEntityAnchor.X, player.tileEntityAnchor.Y, 3, 4, TileReachCheckSettings.Simple) || player.chest != -1 || player.talkNPC != -1)
			{
				if (player.chest == -1 && player.talkNPC == -1)
				{
					SoundEngine.PlaySound(11, -1, -1, 1, 1f, 0f);
				}
				player.tileEntityAnchor.Clear();
			}
		}

		// Token: 0x06003D42 RID: 15682 RVA: 0x006262F8 File Offset: 0x006244F8
		public static void OnPlayerInteraction(Player player, int clickX, int clickY)
		{
			int num = clickX - (int)(Main.tile[clickX, clickY].frameX % 54 / 18);
			int num2 = clickY - (int)(Main.tile[num, clickY].frameY / 18);
			int num3 = TileEntityType<TEHatRack>.Find(num, num2);
			if (num3 != -1)
			{
				num2++;
				num++;
				TEHatRack.hatTargetSlot = 0;
				TileEntity.BasicOpenCloseInteraction(player, num, num2, num3);
			}
		}

		// Token: 0x06003D43 RID: 15683 RVA: 0x00626360 File Offset: 0x00624560
		public override void OnInventoryDraw(Player player, SpriteBatch spriteBatch)
		{
			if (Main.tile[player.tileEntityAnchor.X, player.tileEntityAnchor.Y].type != 475)
			{
				player.tileEntityAnchor.Clear();
				return;
			}
			this.DrawInner(player, spriteBatch);
		}

		// Token: 0x06003D44 RID: 15684 RVA: 0x006263AD File Offset: 0x006245AD
		private void DrawInner(Player player, SpriteBatch spriteBatch)
		{
			Main.inventoryScale = 0.72f;
			this.DrawSlotPairSet(player, spriteBatch, 2, 0, 3.5f, 0.5f, 26);
		}

		// Token: 0x06003D45 RID: 15685 RVA: 0x006263D0 File Offset: 0x006245D0
		private void DrawSlotPairSet(Player player, SpriteBatch spriteBatch, int slotsToShowLine, int slotsArrayOffset, float offsetX, float offsetY, int inventoryContextTarget)
		{
			Item[] inv = this._items;
			for (int i = 0; i < slotsToShowLine; i++)
			{
				for (int j = 0; j < 2; j++)
				{
					int num = (int)(73f + ((float)i + offsetX) * 56f * Main.inventoryScale);
					int num2 = (int)((float)Main.instance.invBottom + ((float)j + offsetY) * 56f * Main.inventoryScale);
					int context;
					if (j == 0)
					{
						inv = this._items;
						context = inventoryContextTarget;
					}
					else
					{
						inv = this._dyes;
						context = 27;
					}
					if (Utils.FloatIntersect((float)Main.mouseX, (float)Main.mouseY, 0f, 0f, (float)num, (float)num2, (float)TextureAssets.InventoryBack.Width() * Main.inventoryScale, (float)TextureAssets.InventoryBack.Height() * Main.inventoryScale) && !PlayerInput.IgnoreMouseInterface)
					{
						player.mouseInterface = true;
						ItemSlot.Handle(inv, context, i + slotsArrayOffset, true);
					}
					ItemSlot.Draw(spriteBatch, inv, context, i + slotsArrayOffset, new Vector2((float)num, (float)num2), default(Color));
				}
			}
		}

		// Token: 0x06003D46 RID: 15686 RVA: 0x006264E0 File Offset: 0x006246E0
		public override ItemSlot.AlternateClickAction? GetShiftClickAction(Item[] inv, int context = 0, int slot = 0)
		{
			Item item = inv[slot];
			if (context == 0 && TEHatRack.CanQuickSwapIntoHatRack(item))
			{
				return new ItemSlot.AlternateClickAction?(ItemSlot.AlternateClickAction.TransferToChest);
			}
			if ((context == 26 || context == 27) && Main.LocalPlayer.ItemSpace(item).CanTakeItemToPersonalInventory)
			{
				return new ItemSlot.AlternateClickAction?(ItemSlot.AlternateClickAction.TransferFromChest);
			}
			return null;
		}

		// Token: 0x06003D47 RID: 15687 RVA: 0x0062653C File Offset: 0x0062473C
		public override bool PerformShiftClickAction(Item[] inv, int context = 0, int slot = 0)
		{
			Item item = inv[slot];
			if (Main.cursorOverride == 9 && context == 0)
			{
				if (Main.cursorOverride == 9 && !item.IsAir && !item.favorited && context == 0 && TEHatRack.CanQuickSwapIntoHatRack(item))
				{
					return this.TryFitting(inv, slot);
				}
			}
			else if (Main.cursorOverride == 8 && (context == 26 || context == 27))
			{
				inv[slot] = Main.LocalPlayer.GetItem(inv[slot], GetItemSettings.QuickTransferFromSlot);
				if (Main.netMode == 1)
				{
					NetMessage.SendData(124, -1, -1, null, Main.myPlayer, (float)this.ID, (float)slot, 0f, 0, 0, 0);
				}
				return true;
			}
			return false;
		}

		// Token: 0x06003D48 RID: 15688 RVA: 0x006265D8 File Offset: 0x006247D8
		public static bool CanQuickSwapIntoHatRack(Item item)
		{
			return item.headSlot > 0;
		}

		// Token: 0x06003D49 RID: 15689 RVA: 0x006265E4 File Offset: 0x006247E4
		private bool TryFitting(Item[] inv, int slot)
		{
			Item item = inv[slot];
			int num = -1;
			for (int i = 0; i < this._items.Length; i++)
			{
				if (this._items[i].IsAir)
				{
					num = i;
					TEHatRack.hatTargetSlot = i;
					break;
				}
			}
			if (num == -1)
			{
				num = TEHatRack.hatTargetSlot;
			}
			if (item.stack > 1 && !this._items[num].IsAir)
			{
				return true;
			}
			SoundEngine.PlaySound(7, -1, -1, 1, 1f, 0f);
			if (item.stack > 1)
			{
				this._items[num] = item.Clone();
				this._items[num].stack = 1;
				item.stack--;
			}
			else
			{
				Utils.Swap<Item>(ref this._items[num], ref inv[slot]);
			}
			if (Main.netMode == 1)
			{
				NetMessage.SendData(124, -1, -1, null, Main.myPlayer, (float)this.ID, (float)num, 0f, 0, 0, 0);
			}
			TEHatRack.hatTargetSlot++;
			if (TEHatRack.hatTargetSlot >= this._items.Length)
			{
				TEHatRack.hatTargetSlot = 0;
			}
			return true;
		}

		// Token: 0x06003D4A RID: 15690 RVA: 0x006266F4 File Offset: 0x006248F4
		public void WriteItem(int itemIndex, BinaryWriter writer, bool dye)
		{
			Item item = this._items[itemIndex];
			if (dye)
			{
				item = this._dyes[itemIndex];
			}
			writer.Write((ushort)item.type);
			writer.Write((ushort)item.stack);
			writer.Write(item.prefix);
		}

		// Token: 0x06003D4B RID: 15691 RVA: 0x0062673C File Offset: 0x0062493C
		public void ReadItem(int itemIndex, BinaryReader reader, bool dye)
		{
			int type = (int)reader.ReadUInt16();
			int stack = (int)reader.ReadUInt16();
			int prefixWeWant = (int)reader.ReadByte();
			Item item = this._items[itemIndex];
			if (dye)
			{
				item = this._dyes[itemIndex];
			}
			item.SetDefaults(type, null);
			item.stack = stack;
			item.Prefix(prefixWeWant);
		}

		// Token: 0x06003D4C RID: 15692 RVA: 0x0062678C File Offset: 0x0062498C
		public override bool IsTileValidForEntity(int x, int y)
		{
			return Main.tile[x, y].active() && Main.tile[x, y].type == 475 && Main.tile[x, y].frameY == 0 && Main.tile[x, y].frameX % 54 == 0;
		}

		// Token: 0x06003D4D RID: 15693 RVA: 0x006267F0 File Offset: 0x006249F0
		public static bool IsBreakable(int clickX, int clickY)
		{
			int num = clickX - (int)(Main.tile[clickX, clickY].frameX % 54 / 18);
			int y = clickY - (int)(Main.tile[num, clickY].frameY / 18);
			TEHatRack tehatRack;
			return !TileEntity.TryGetAt<TEHatRack>(num, y, out tehatRack) || !tehatRack.ContainsItems();
		}

		// Token: 0x06003D4E RID: 15694 RVA: 0x00626848 File Offset: 0x00624A48
		public bool ContainsItems()
		{
			for (int i = 0; i < 2; i++)
			{
				if (!this._items[i].IsAir || !this._dyes[i].IsAir)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06003D4F RID: 15695 RVA: 0x00626884 File Offset: 0x00624A84
		public void FixLoadedData()
		{
			Item[] array = this._items;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].FixAgainstExploit();
			}
			array = this._dyes;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].FixAgainstExploit();
			}
		}

		// Token: 0x04006B46 RID: 27462
		private const int MyTileID = 475;

		// Token: 0x04006B47 RID: 27463
		public const int entityTileWidth = 3;

		// Token: 0x04006B48 RID: 27464
		public const int entityTileHeight = 4;

		// Token: 0x04006B49 RID: 27465
		private Player _dollPlayer;

		// Token: 0x04006B4A RID: 27466
		private Item[] _items;

		// Token: 0x04006B4B RID: 27467
		private Item[] _dyes;

		// Token: 0x04006B4C RID: 27468
		private static int hatTargetSlot;
	}
}

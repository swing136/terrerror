using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics.PackedVector;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.GameContent.Achievements;
using Terraria.GameContent.Creative;
using Terraria.GameContent.Events;
using Terraria.GameContent.Golf;
using Terraria.GameContent.Tile_Entities;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.Localization;
using Terraria.Map;
using Terraria.Net;
using Terraria.Net.Sockets;
using Terraria.Social;
using Terraria.Social.Steam;
using Terraria.Testing;
using Terraria.UI;

namespace Terraria
{
	// Token: 0x02000070 RID: 112
	public class MessageBuffer
	{
		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000846 RID: 2118 RVA: 0x00141AAD File Offset: 0x0013FCAD
		public int RemainingReadBufferLength
		{
			get
			{
				return this.readBuffer.Length - this.totalData;
			}
		}

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x06000847 RID: 2119 RVA: 0x00141AC0 File Offset: 0x0013FCC0
		// (remove) Token: 0x06000848 RID: 2120 RVA: 0x00141AF4 File Offset: 0x0013FCF4
		public static event TileChangeReceivedEvent OnTileChangeReceived;

		// Token: 0x06000849 RID: 2121 RVA: 0x00141B28 File Offset: 0x0013FD28
		public void Reset()
		{
			Array.Clear(this.readBuffer, 0, this.readBuffer.Length);
			Array.Clear(this.writeBuffer, 0, this.writeBuffer.Length);
			this.writeLocked = false;
			this.messageLength = 0;
			this.totalData = 0;
			this.spamCount = 0;
			this.broadcast = false;
			this.checkBytes = false;
			this.ResetReader();
			this.ResetWriter();
		}

		// Token: 0x0600084A RID: 2122 RVA: 0x00141B93 File Offset: 0x0013FD93
		public void ResetReader()
		{
			if (this.readerStream != null)
			{
				this.readerStream.Close();
			}
			this.readerStream = new MemoryStream(this.readBuffer);
			this.reader = new BinaryReader(this.readerStream);
		}

		// Token: 0x0600084B RID: 2123 RVA: 0x00141BCA File Offset: 0x0013FDCA
		public void ResetWriter()
		{
			if (this.writerStream != null)
			{
				this.writerStream.Close();
			}
			this.writerStream = new MemoryStream(this.writeBuffer);
			this.writer = new BinaryWriter(this.writerStream);
		}

		// Token: 0x0600084C RID: 2124 RVA: 0x00141C04 File Offset: 0x0013FE04
		private float[] ReUseTemporaryProjectileAI()
		{
			for (int i = 0; i < this._temporaryProjectileAI.Length; i++)
			{
				this._temporaryProjectileAI[i] = 0f;
			}
			return this._temporaryProjectileAI;
		}

		// Token: 0x0600084D RID: 2125 RVA: 0x00141C38 File Offset: 0x0013FE38
		private float[] ReUseTemporaryNPCAI()
		{
			for (int i = 0; i < this._temporaryNPCAI.Length; i++)
			{
				this._temporaryNPCAI[i] = 0f;
			}
			return this._temporaryNPCAI;
		}

		// Token: 0x0600084E RID: 2126 RVA: 0x00141C6C File Offset: 0x0013FE6C
		public void GetData(int start, int length, out int messageType)
		{
			if (this.whoAmI < 256)
			{
				Netplay.Clients[this.whoAmI].TimeOutTimer = 0;
			}
			else
			{
				Netplay.Connection.TimeOutTimer = 0;
			}
			int num = start + 1;
			byte b = this.readBuffer[start];
			messageType = (int)b;
			if (b >= MessageID.Count)
			{
				return;
			}
			Main.ActiveNetDiagnosticsUI.CountReadMessage((int)b, length);
			if (Main.netMode == 1 && Netplay.Connection.StatusMax > 0)
			{
				Netplay.Connection.StatusCount++;
			}
			if (Main.verboseNetplay)
			{
				for (int i = start; i < start + length; i++)
				{
				}
				for (int j = start; j < start + length; j++)
				{
					byte b2 = this.readBuffer[j];
				}
			}
			if (Main.netMode == 2 && b != 38 && Netplay.Clients[this.whoAmI].State == -1)
			{
				NetMessage.TrySendData(2, this.whoAmI, -1, Lang.mp[1].ToNetworkText(), 0, 0f, 0f, 0f, 0, 0, 0);
				return;
			}
			if (Main.netMode == 2)
			{
				if (Netplay.Clients[this.whoAmI].State < 10 && b > 12 && b != 93 && b != 164 && b != 16 && b != 42 && b != 50 && b != 38 && b != 68 && b != 147 && b != 161)
				{
					NetMessage.BootPlayer(this.whoAmI, Lang.mp[2].ToNetworkText());
				}
				if (Netplay.Clients[this.whoAmI].State == 0 && b != 1)
				{
					NetMessage.BootPlayer(this.whoAmI, Lang.mp[2].ToNetworkText());
				}
			}
			if (this.reader == null)
			{
				this.ResetReader();
			}
			this.reader.BaseStream.Position = (long)num;
			switch (b)
			{
			case 1:
			{
				if (Main.netMode != 2)
				{
					return;
				}
				NetServerSocialModule netServerSocialModule = SocialAPI.Network as NetServerSocialModule;
				RemoteAddress remoteAddress = Netplay.Clients[this.whoAmI].Socket.GetRemoteAddress();
				if (netServerSocialModule != null && netServerSocialModule.ShouldBlockAsNotFriends(remoteAddress))
				{
					NetMessage.TrySendData(2, this.whoAmI, -1, NetworkText.FromKey("Net.SteamHostOnlyAllowsFriends", new object[0]), 0, 0f, 0f, 0f, 0, 0, 0);
					return;
				}
				if (Main.dedServ && Netplay.IsBanned(remoteAddress))
				{
					NetMessage.TrySendData(2, this.whoAmI, -1, Lang.mp[3].ToNetworkText(), 0, 0f, 0f, 0f, 0, 0, 0);
					return;
				}
				if (Netplay.Clients[this.whoAmI].State != 0)
				{
					return;
				}
				if (!(this.reader.ReadString() == "Terraria" + 329))
				{
					NetMessage.TrySendData(2, this.whoAmI, -1, Lang.mp[4].ToNetworkText(), 0, 0f, 0f, 0f, 0, 0, 0);
					return;
				}
				if (string.IsNullOrEmpty(Netplay.ServerPassword))
				{
					Netplay.Clients[this.whoAmI].State = 1;
					NetMessage.TrySendData(3, this.whoAmI, -1, null, 0, 0f, 0f, 0f, 0, 0, 0);
					return;
				}
				Netplay.Clients[this.whoAmI].State = -1;
				NetMessage.TrySendData(37, this.whoAmI, -1, null, 0, 0f, 0f, 0f, 0, 0, 0);
				return;
			}
			case 2:
			{
				if (Main.netMode != 1)
				{
					return;
				}
				NetworkText networkText = NetworkText.Deserialize(this.reader);
				if (Main.autoPass && networkText.IsFromKey("LegacyMultiplayer.1"))
				{
					Main.QueueMainThreadAction(delegate
					{
						NetMessage.buffer[256].Reset();
						Netplay.Connection = new RemoteServer
						{
							ReadBuffer = new byte[1024]
						};
						Netplay.Connection.Socket.Close();
						Main.autoPass = false;
						Main.LocalModeServer = false;
						Main.menuMode = 10;
						Netplay.StartTcpClient();
					});
					return;
				}
				Netplay.Disconnect = true;
				Main.statusText = networkText.ToString();
				return;
			}
			case 3:
			{
				if (Main.netMode != 1)
				{
					return;
				}
				if (Netplay.Connection.State == 1)
				{
					Netplay.Connection.State = 2;
				}
				int num2 = (int)this.reader.ReadByte();
				bool value = this.reader.ReadBoolean();
				Netplay.Connection.ServerSpecialFlags[2] = value;
				if (num2 != Main.myPlayer)
				{
					Main.player[num2] = Main.ActivePlayerFileData.Player;
					Main.player[Main.myPlayer] = new Player();
				}
				Main.player[num2].whoAmI = num2;
				Main.myPlayer = num2;
				Player player = Main.player[num2];
				NetMessage.TrySendData(4, -1, -1, null, num2, 0f, 0f, 0f, 0, 0, 0);
				NetMessage.TrySendData(68, -1, -1, null, num2, 0f, 0f, 0f, 0, 0, 0);
				NetMessage.TrySendData(16, -1, -1, null, num2, 0f, 0f, 0f, 0, 0, 0);
				NetMessage.TrySendData(42, -1, -1, null, num2, 0f, 0f, 0f, 0, 0, 0);
				NetMessage.TrySendData(50, -1, -1, null, num2, 0f, 0f, 0f, 0, 0, 0);
				NetMessage.TrySendData(147, -1, -1, null, num2, (float)player.CurrentLoadoutIndex, 0f, 0f, 0, 0, 0);
				NetMessage.TrySendData(164, -1, -1, null, num2, 0f, 0f, 0f, 0, 0, 0);
				for (int k = 0; k < 59; k++)
				{
					NetMessage.TrySendData(5, -1, -1, null, num2, (float)(PlayerItemSlotID.Inventory0 + k), 0f, 0f, 0, 0, 0);
				}
				MessageBuffer.TrySendingItemArray(num2, player.armor, PlayerItemSlotID.Armor0);
				MessageBuffer.TrySendingItemArray(num2, player.dye, PlayerItemSlotID.Dye0);
				MessageBuffer.TrySendingItemArray(num2, player.miscEquips, PlayerItemSlotID.Misc0);
				MessageBuffer.TrySendingItemArray(num2, player.miscDyes, PlayerItemSlotID.MiscDye0);
				MessageBuffer.TrySendingItemArray(num2, player.bank.item, PlayerItemSlotID.Bank1_0);
				MessageBuffer.TrySendingItemArray(num2, player.bank2.item, PlayerItemSlotID.Bank2_0);
				NetMessage.TrySendData(5, -1, -1, null, num2, (float)PlayerItemSlotID.TrashItem, 0f, 0f, 0, 0, 0);
				MessageBuffer.TrySendingItemArray(num2, player.bank3.item, PlayerItemSlotID.Bank3_0);
				MessageBuffer.TrySendingItemArray(num2, player.bank4.item, PlayerItemSlotID.Bank4_0);
				MessageBuffer.TrySendingItemArray(num2, player.Loadouts[0].Armor, PlayerItemSlotID.Loadout1_Armor_0);
				MessageBuffer.TrySendingItemArray(num2, player.Loadouts[0].Dye, PlayerItemSlotID.Loadout1_Dye_0);
				MessageBuffer.TrySendingItemArray(num2, player.Loadouts[1].Armor, PlayerItemSlotID.Loadout2_Armor_0);
				MessageBuffer.TrySendingItemArray(num2, player.Loadouts[1].Dye, PlayerItemSlotID.Loadout2_Dye_0);
				MessageBuffer.TrySendingItemArray(num2, player.Loadouts[2].Armor, PlayerItemSlotID.Loadout3_Armor_0);
				MessageBuffer.TrySendingItemArray(num2, player.Loadouts[2].Dye, PlayerItemSlotID.Loadout3_Dye_0);
				if (!string.IsNullOrWhiteSpace(Netplay.HostToken))
				{
					NetMessage.TrySendData(161, -1, -1, NetworkText.FromLiteral(Netplay.HostToken), 0, 0f, 0f, 0f, 0, 0, 0);
				}
				NetMessage.TrySendData(6, -1, -1, null, 0, 0f, 0f, 0f, 0, 0, 0);
				if (Netplay.Connection.State == 2)
				{
					Netplay.Connection.State = 3;
					return;
				}
				return;
			}
			case 4:
			{
				int num3 = (int)this.reader.ReadByte();
				if (Main.netMode == 2)
				{
					num3 = this.whoAmI;
				}
				if (num3 == Main.myPlayer && !Main.ServerSideCharacter)
				{
					return;
				}
				Player player2 = Main.player[num3];
				player2.whoAmI = num3;
				player2.skinVariant = (int)this.reader.ReadByte();
				player2.skinVariant = (int)MathHelper.Clamp((float)player2.skinVariant, 0f, (float)(PlayerVariantID.Count - 1));
				player2.voiceVariant = (int)this.reader.ReadByte();
				player2.voiceVariant = Utils.Clamp<int>(player2.voiceVariant, 1, 4);
				player2.voicePitchOffset = this.reader.ReadSingle();
				if (float.IsNaN(player2.voicePitchOffset))
				{
					player2.voicePitchOffset = 0f;
				}
				player2.voicePitchOffset = Utils.Clamp<float>(player2.voicePitchOffset, -1f, 1f);
				player2.hair = (int)this.reader.ReadByte();
				if (player2.hair >= 228)
				{
					player2.hair = 0;
				}
				player2.name = this.reader.ReadString().Trim().Trim();
				player2.hairDye = this.reader.ReadByte();
				MessageBuffer.ReadAccessoryVisibility(this.reader, player2.hideVisibleAccessory);
				player2.hideMisc = this.reader.ReadByte();
				player2.hairColor = this.reader.ReadRGB();
				player2.skinColor = this.reader.ReadRGB();
				player2.eyeColor = this.reader.ReadRGB();
				player2.shirtColor = this.reader.ReadRGB();
				player2.underShirtColor = this.reader.ReadRGB();
				player2.pantsColor = this.reader.ReadRGB();
				player2.shoeColor = this.reader.ReadRGB();
				BitsByte bitsByte = this.reader.ReadByte();
				player2.difficulty = 0;
				if (bitsByte[0])
				{
					player2.difficulty = 1;
				}
				if (bitsByte[1])
				{
					player2.difficulty = 2;
				}
				if (bitsByte[3])
				{
					player2.difficulty = 3;
				}
				if (player2.difficulty > 3)
				{
					player2.difficulty = 3;
				}
				player2.extraAccessory = bitsByte[2];
				BitsByte bitsByte2 = this.reader.ReadByte();
				player2.UsingBiomeTorches = bitsByte2[0];
				player2.happyFunTorchTime = bitsByte2[1];
				player2.unlockedBiomeTorches = bitsByte2[2];
				player2.unlockedSuperCart = bitsByte2[3];
				player2.enabledSuperCart = bitsByte2[4];
				BitsByte bitsByte3 = this.reader.ReadByte();
				player2.usedAegisCrystal = bitsByte3[0];
				player2.usedAegisFruit = bitsByte3[1];
				player2.usedArcaneCrystal = bitsByte3[2];
				player2.usedGalaxyPearl = bitsByte3[3];
				player2.usedGummyWorm = bitsByte3[4];
				player2.usedAmbrosia = bitsByte3[5];
				player2.ateArtisanBread = bitsByte3[6];
				if (Main.netMode != 2)
				{
					return;
				}
				bool flag = false;
				if (Netplay.Clients[this.whoAmI].State < 10)
				{
					for (int l = 0; l < 255; l++)
					{
						if (l != num3 && player2.name == Main.player[l].name && Netplay.Clients[l].IsActive)
						{
							flag = true;
						}
					}
				}
				if (flag)
				{
					NetMessage.TrySendData(2, this.whoAmI, -1, NetworkText.FromKey(Lang.mp[5].Key, new object[]
					{
						player2.name
					}), 0, 0f, 0f, 0f, 0, 0, 0);
					return;
				}
				if (player2.name.Length > Player.nameLen)
				{
					NetMessage.TrySendData(2, this.whoAmI, -1, NetworkText.FromKey("Net.NameTooLong", new object[0]), 0, 0f, 0f, 0f, 0, 0, 0);
					return;
				}
				if (player2.name == "")
				{
					NetMessage.TrySendData(2, this.whoAmI, -1, NetworkText.FromKey("Net.EmptyName", new object[0]), 0, 0f, 0f, 0f, 0, 0, 0);
					return;
				}
				if (player2.difficulty == 3 && !Main.IsJourneyMode)
				{
					NetMessage.TrySendData(2, this.whoAmI, -1, NetworkText.FromKey("Net.PlayerIsCreativeAndWorldIsNotCreative", new object[0]), 0, 0f, 0f, 0f, 0, 0, 0);
					return;
				}
				if (player2.difficulty != 3 && Main.IsJourneyMode)
				{
					NetMessage.TrySendData(2, this.whoAmI, -1, NetworkText.FromKey("Net.PlayerIsNotCreativeAndWorldIsCreative", new object[0]), 0, 0f, 0f, 0f, 0, 0, 0);
					return;
				}
				Netplay.Clients[this.whoAmI].Name = player2.name;
				Netplay.Clients[this.whoAmI].Name = player2.name;
				NetMessage.TrySendData(4, -1, this.whoAmI, null, num3, 0f, 0f, 0f, 0, 0, 0);
				return;
			}
			case 5:
			{
				int num4 = (int)this.reader.ReadByte();
				int num5 = (int)this.reader.ReadInt16();
				int stack = (int)this.reader.ReadInt16();
				int prefixWeWant = (int)this.reader.ReadByte();
				int type = (int)this.reader.ReadInt16();
				BitsByte bitsByte4 = this.reader.ReadByte();
				bool favorited = bitsByte4[0];
				bool flag2 = bitsByte4[1];
				if (Main.netMode == 2)
				{
					num4 = this.whoAmI;
				}
				if (num4 == Main.myPlayer && !Main.ServerSideCharacter && !Main.player[num4].HasLockedInventory())
				{
					return;
				}
				Player player3 = Main.player[num4];
				Player obj = player3;
				lock (obj)
				{
					PlayerItemSlotID.SlotReference slot = new PlayerItemSlotID.SlotReference(player3, num5);
					PlayerItemSlotID.SlotReference slotReference = new PlayerItemSlotID.SlotReference(Main.clientPlayer, num5);
					Item item = new Item();
					item.SetDefaults(type, null);
					item.stack = stack;
					item.Prefix(prefixWeWant);
					item.favorited = favorited;
					slot.Item = item;
					if (num4 == Main.myPlayer && !Main.ServerSideCharacter)
					{
						slotReference.Item = item.Clone();
					}
					if (num5 >= PlayerItemSlotID.Bank4_0 && num5 < PlayerItemSlotID.Loadout1_Armor_0)
					{
						if (Main.netMode == 1 && player3.disableVoidBag == num5 - PlayerItemSlotID.Bank4_0)
						{
							player3.disableVoidBag = -1;
						}
					}
					else if (num5 <= 58)
					{
						if (num4 == Main.myPlayer && num5 == 58)
						{
							Main.mouseItem = item.Clone();
						}
						if (num4 == Main.myPlayer && Main.netMode == 1)
						{
							Main.player[num4].inventoryChestStack[num5] = false;
						}
					}
					if (Main.netMode == 1 && num4 == Main.myPlayer && flag2)
					{
						ItemSlot.IndicateBlockedSlot(slot);
					}
					bool[] canRelay = PlayerItemSlotID.CanRelay;
					if (Main.netMode == 2 && num4 == this.whoAmI && canRelay.IndexInRange(num5) && canRelay[num5])
					{
						NetMessage.TrySendData(5, -1, this.whoAmI, null, num4, (float)num5, 0f, 0f, 0, 0, 0);
					}
					return;
				}
				break;
			}
			case 6:
				break;
			case 7:
			{
				if (Main.netMode != 1)
				{
					return;
				}
				Main.time = (double)this.reader.ReadInt32();
				BitsByte bitsByte5 = this.reader.ReadByte();
				Main.dayTime = bitsByte5[0];
				Main.bloodMoon = bitsByte5[1];
				Main.eclipse = bitsByte5[2];
				Main.moonPhase = (int)this.reader.ReadByte();
				Main.maxTilesX = (int)this.reader.ReadInt16();
				Main.maxTilesY = (int)this.reader.ReadInt16();
				Main.spawnTileX = (int)this.reader.ReadInt16();
				Main.spawnTileY = (int)this.reader.ReadInt16();
				Main.worldSurface = (double)this.reader.ReadInt16();
				Main.rockLayer = (double)this.reader.ReadInt16();
				Main.ActiveWorldFileData.WorldId = this.reader.ReadInt32();
				Main.worldName = this.reader.ReadString();
				Main.GameMode = (int)this.reader.ReadByte();
				Main.ActiveWorldFileData.UniqueId = new Guid(this.reader.ReadBytes(16));
				Main.ActiveWorldFileData.WorldGeneratorVersion = this.reader.ReadUInt64();
				Main.moonType = (int)this.reader.ReadByte();
				WorldGen.setBG(0, (int)this.reader.ReadByte());
				WorldGen.setBG(10, (int)this.reader.ReadByte());
				WorldGen.setBG(11, (int)this.reader.ReadByte());
				WorldGen.setBG(12, (int)this.reader.ReadByte());
				WorldGen.setBG(1, (int)this.reader.ReadByte());
				WorldGen.setBG(2, (int)this.reader.ReadByte());
				WorldGen.setBG(3, (int)this.reader.ReadByte());
				WorldGen.setBG(4, (int)this.reader.ReadByte());
				WorldGen.setBG(5, (int)this.reader.ReadByte());
				WorldGen.setBG(6, (int)this.reader.ReadByte());
				WorldGen.setBG(7, (int)this.reader.ReadByte());
				WorldGen.setBG(8, (int)this.reader.ReadByte());
				WorldGen.setBG(9, (int)this.reader.ReadByte());
				Main.iceBackStyle = (int)this.reader.ReadByte();
				Main.jungleBackStyle = (int)this.reader.ReadByte();
				Main.hellBackStyle = (int)this.reader.ReadByte();
				Main.windSpeedTarget = this.reader.ReadSingle();
				Main.numClouds = (int)this.reader.ReadByte();
				for (int m = 0; m < 3; m++)
				{
					Main.treeX[m] = this.reader.ReadInt32();
				}
				for (int n = 0; n < 4; n++)
				{
					Main.treeStyle[n] = (int)this.reader.ReadByte();
				}
				for (int num6 = 0; num6 < 3; num6++)
				{
					Main.caveBackX[num6] = this.reader.ReadInt32();
				}
				for (int num7 = 0; num7 < 4; num7++)
				{
					Main.caveBackStyle[num7] = (int)this.reader.ReadByte();
				}
				WorldGen.TreeTops.SyncReceive(this.reader);
				WorldGen.BackgroundsCache.UpdateCache();
				Main.maxRaining = this.reader.ReadSingle();
				Main.raining = (Main.maxRaining > 0f);
				BitsByte bitsByte6 = this.reader.ReadByte();
				WorldGen.shadowOrbSmashed = bitsByte6[0];
				NPC.downedBoss1 = bitsByte6[1];
				NPC.downedBoss2 = bitsByte6[2];
				NPC.downedBoss3 = bitsByte6[3];
				Main.hardMode = bitsByte6[4];
				NPC.downedClown = bitsByte6[5];
				Main.ServerSideCharacter = bitsByte6[6];
				NPC.downedPlantBoss = bitsByte6[7];
				if (Main.ServerSideCharacter)
				{
					Main.ActivePlayerFileData.MarkAsServerSide();
				}
				BitsByte bitsByte7 = this.reader.ReadByte();
				NPC.downedMechBoss1 = bitsByte7[0];
				NPC.downedMechBoss2 = bitsByte7[1];
				NPC.downedMechBoss3 = bitsByte7[2];
				NPC.downedMechBossAny = bitsByte7[3];
				Main.cloudBGActive = (float)(bitsByte7[4] ? 1 : 0);
				WorldGen.crimson = bitsByte7[5];
				Main.pumpkinMoon = bitsByte7[6];
				Main.snowMoon = bitsByte7[7];
				BitsByte bitsByte8 = this.reader.ReadByte();
				Main.fastForwardTimeToDawn = bitsByte8[1];
				Main.UpdateTimeRate();
				bool flag4 = bitsByte8[2];
				NPC.downedSlimeKing = bitsByte8[3];
				NPC.downedQueenBee = bitsByte8[4];
				NPC.downedFishron = bitsByte8[5];
				NPC.downedMartians = bitsByte8[6];
				NPC.downedAncientCultist = bitsByte8[7];
				BitsByte bitsByte9 = this.reader.ReadByte();
				NPC.downedMoonlord = bitsByte9[0];
				NPC.downedHalloweenKing = bitsByte9[1];
				NPC.downedHalloweenTree = bitsByte9[2];
				NPC.downedChristmasIceQueen = bitsByte9[3];
				NPC.downedChristmasSantank = bitsByte9[4];
				NPC.downedChristmasTree = bitsByte9[5];
				NPC.downedGolemBoss = bitsByte9[6];
				BirthdayParty.ManualParty = bitsByte9[7];
				BitsByte bitsByte10 = this.reader.ReadByte();
				NPC.downedPirates = bitsByte10[0];
				NPC.downedFrost = bitsByte10[1];
				NPC.downedGoblins = bitsByte10[2];
				Sandstorm.Happening = bitsByte10[3];
				DD2Event.Ongoing = bitsByte10[4];
				DD2Event.DownedInvasionT1 = bitsByte10[5];
				DD2Event.DownedInvasionT2 = bitsByte10[6];
				DD2Event.DownedInvasionT3 = bitsByte10[7];
				BitsByte bitsByte11 = this.reader.ReadByte();
				NPC.combatBookWasUsed = bitsByte11[0];
				LanternNight.ManualLanterns = bitsByte11[1];
				NPC.downedTowerSolar = bitsByte11[2];
				NPC.downedTowerVortex = bitsByte11[3];
				NPC.downedTowerNebula = bitsByte11[4];
				NPC.downedTowerStardust = bitsByte11[5];
				Main.forceHalloweenForToday = bitsByte11[6];
				Main.forceXMasForToday = bitsByte11[7];
				BitsByte bitsByte12 = this.reader.ReadByte();
				NPC.boughtCat = bitsByte12[0];
				NPC.boughtDog = bitsByte12[1];
				NPC.boughtBunny = bitsByte12[2];
				NPC.freeCake = bitsByte12[3];
				Main.drunkWorld = bitsByte12[4];
				NPC.downedEmpressOfLight = bitsByte12[5];
				NPC.downedQueenSlime = bitsByte12[6];
				Main.getGoodWorld = bitsByte12[7];
				BitsByte bitsByte13 = this.reader.ReadByte();
				Main.tenthAnniversaryWorld = bitsByte13[0];
				Main.dontStarveWorld = bitsByte13[1];
				NPC.downedDeerclops = bitsByte13[2];
				Main.notTheBeesWorld = bitsByte13[3];
				Main.remixWorld = bitsByte13[4];
				NPC.unlockedSlimeBlueSpawn = bitsByte13[5];
				NPC.combatBookVolumeTwoWasUsed = bitsByte13[6];
				NPC.peddlersSatchelWasUsed = bitsByte13[7];
				BitsByte bitsByte14 = this.reader.ReadByte();
				NPC.unlockedSlimeGreenSpawn = bitsByte14[0];
				NPC.unlockedSlimeOldSpawn = bitsByte14[1];
				NPC.unlockedSlimePurpleSpawn = bitsByte14[2];
				NPC.unlockedSlimeRainbowSpawn = bitsByte14[3];
				NPC.unlockedSlimeRedSpawn = bitsByte14[4];
				NPC.unlockedSlimeYellowSpawn = bitsByte14[5];
				NPC.unlockedSlimeCopperSpawn = bitsByte14[6];
				Main.fastForwardTimeToDusk = bitsByte14[7];
				BitsByte bitsByte15 = this.reader.ReadByte();
				Main.noTrapsWorld = bitsByte15[0];
				Main.zenithWorld = bitsByte15[1];
				NPC.unlockedTruffleSpawn = bitsByte15[2];
				Main.vampireSeed = bitsByte15[3];
				Main.infectedSeed = bitsByte15[4];
				Main.teamBasedSpawnsSeed = bitsByte15[5];
				Main.skyblockWorld = bitsByte15[6];
				Main.dualDungeonsSeed = bitsByte15[7];
				if (!(Netplay.Connection.Socket is SocialSocket) && !Main.LocalModeServer)
				{
					bool flag5 = false;
					if (Main.RecentServer[0].HardMode != Main.hardMode)
					{
						Main.RecentServer[0].HardMode = Main.hardMode;
						flag5 = true;
					}
					if (Main.RecentServer[0].SkyWorldSeed != Main.skyblockWorld)
					{
						Main.RecentServer[0].SkyWorldSeed = Main.skyblockWorld;
						flag5 = true;
					}
					if (flag5)
					{
						Main.SaveRecent();
					}
				}
				BitsByte bitsByte16 = this.reader.ReadByte();
				WorldGen.Skyblock.lowTiles = bitsByte16[0];
				Main.forceHalloweenForever = bitsByte16[1];
				Main.forceXMasForever = bitsByte16[2];
				Main.moreLightningSeed = bitsByte16[3];
				Main.noLightningSeed = bitsByte16[4];
				Main.noSpidersSeed = bitsByte16[5];
				Main.sundialCooldown = (int)this.reader.ReadByte();
				Main.moondialCooldown = (int)this.reader.ReadByte();
				WorldGen.SavedOreTiers.Copper = (int)this.reader.ReadInt16();
				WorldGen.SavedOreTiers.Iron = (int)this.reader.ReadInt16();
				WorldGen.SavedOreTiers.Silver = (int)this.reader.ReadInt16();
				WorldGen.SavedOreTiers.Gold = (int)this.reader.ReadInt16();
				WorldGen.SavedOreTiers.Cobalt = (int)this.reader.ReadInt16();
				WorldGen.SavedOreTiers.Mythril = (int)this.reader.ReadInt16();
				WorldGen.SavedOreTiers.Adamantite = (int)this.reader.ReadInt16();
				if (flag4)
				{
					Main.StartSlimeRain(false);
				}
				else
				{
					Main.StopSlimeRain(true);
				}
				Main.invasionType = (int)this.reader.ReadSByte();
				Main.LobbyId = this.reader.ReadUInt64();
				Sandstorm.IntendedSeverity = this.reader.ReadSingle();
				ExtraSpawnPointManager.Read(this.reader, true);
				Main.dungeonX = (int)this.reader.ReadInt16();
				Main.dungeonY = (int)this.reader.ReadInt16();
				if (Netplay.Connection.State == 3)
				{
					Main.windSpeedCurrent = Main.windSpeedTarget;
					Netplay.Connection.State = 4;
				}
				Main.checkHalloween();
				Main.checkXMas();
				return;
			}
			case 8:
			{
				if (Main.netMode != 2)
				{
					return;
				}
				NetMessage.TrySendData(7, this.whoAmI, -1, null, 0, 0f, 0f, 0f, 0, 0, 0);
				int num8 = this.reader.ReadInt32();
				int num9 = this.reader.ReadInt32();
				int num10 = (int)this.reader.ReadByte();
				bool flag6 = true;
				if (num8 == -1 || num9 == -1)
				{
					flag6 = false;
				}
				else if (num8 < 10 || num8 > Main.maxTilesX - 10)
				{
					flag6 = false;
				}
				else if (num9 < 10 || num9 > Main.maxTilesY - 10)
				{
					flag6 = false;
				}
				bool flag7 = false;
				if (Main.teamBasedSpawnsSeed && num10 != 0)
				{
					flag7 = true;
				}
				int num11 = Netplay.GetSectionX(Main.spawnTileX) - 2;
				int num12 = Netplay.GetSectionY(Main.spawnTileY) - 1;
				int num13 = num11 + 5;
				int num14 = num12 + 3;
				if (num11 < 0)
				{
					num11 = 0;
				}
				if (num13 >= Main.maxSectionsX)
				{
					num13 = Main.maxSectionsX;
				}
				if (num12 < 0)
				{
					num12 = 0;
				}
				if (num14 >= Main.maxSectionsY)
				{
					num14 = Main.maxSectionsY;
				}
				int num15 = (num13 - num11) * (num14 - num12);
				List<Point> list = new List<Point>();
				for (int num16 = num11; num16 < num13; num16++)
				{
					for (int num17 = num12; num17 < num14; num17++)
					{
						list.Add(new Point(num16, num17));
					}
				}
				int num18 = -1;
				int num19 = -1;
				if (flag6)
				{
					num8 = Netplay.GetSectionX(num8) - 2;
					num9 = Netplay.GetSectionY(num9) - 1;
					num18 = num8 + 5;
					num19 = num9 + 3;
					if (num8 < 0)
					{
						num8 = 0;
					}
					if (num18 >= Main.maxSectionsX)
					{
						num18 = Main.maxSectionsX - 1;
					}
					if (num9 < 0)
					{
						num9 = 0;
					}
					if (num19 >= Main.maxSectionsY)
					{
						num19 = Main.maxSectionsY - 1;
					}
					for (int num20 = num8; num20 <= num18; num20++)
					{
						for (int num21 = num9; num21 <= num19; num21++)
						{
							if (num20 < num11 || num20 >= num13 || num21 < num12 || num21 >= num14)
							{
								list.Add(new Point(num20, num21));
								num15++;
							}
						}
					}
				}
				int num22 = -1;
				int num23 = -1;
				int num24 = -1;
				int num25 = -1;
				if (flag7)
				{
					Point zero = Point.Zero;
					if (ExtraSpawnPointManager.TryGetExtraSpawnPointForTeam(num10, out zero))
					{
						num22 = zero.X;
						num23 = zero.Y;
						num22 = Netplay.GetSectionX(num22) - 2;
						num23 = Netplay.GetSectionY(num23) - 1;
						num24 = num22 + 5;
						num25 = num23 + 3;
						if (num22 < 0)
						{
							num22 = 0;
						}
						if (num24 >= Main.maxSectionsX)
						{
							num24 = Main.maxSectionsX - 1;
						}
						if (num23 < 0)
						{
							num23 = 0;
						}
						if (num25 >= Main.maxSectionsY)
						{
							num25 = Main.maxSectionsY - 1;
						}
						for (int num26 = num22; num26 <= num24; num26++)
						{
							for (int num27 = num23; num27 <= num25; num27++)
							{
								if ((num26 < num11 || num26 >= num13 || num27 < num12 || num27 >= num14) && (num26 < num8 || num26 >= num18 || num27 < num9 || num27 >= num19))
								{
									list.Add(new Point(num26, num27));
									num15++;
								}
							}
						}
					}
					else
					{
						flag7 = false;
					}
				}
				List<Point> list2;
				PortalHelper.SyncPortalsOnPlayerJoin(this.whoAmI, 1, list, out list2);
				num15 += list2.Count;
				if (Netplay.Clients[this.whoAmI].State == 2)
				{
					Netplay.Clients[this.whoAmI].State = 3;
				}
				NetMessage.TrySendData(9, this.whoAmI, -1, Lang.inter[44].ToNetworkText(), num15, 0f, 0f, 0f, 0, 0, 0);
				for (int num28 = num11; num28 < num13; num28++)
				{
					for (int num29 = num12; num29 < num14; num29++)
					{
						NetMessage.SendSection(this.whoAmI, num28, num29);
					}
				}
				if (flag6)
				{
					for (int num30 = num8; num30 <= num18; num30++)
					{
						for (int num31 = num9; num31 <= num19; num31++)
						{
							NetMessage.SendSection(this.whoAmI, num30, num31);
						}
					}
				}
				if (flag7)
				{
					for (int num32 = num22; num32 <= num24; num32++)
					{
						for (int num33 = num23; num33 <= num25; num33++)
						{
							NetMessage.SendSection(this.whoAmI, num32, num33);
						}
					}
				}
				for (int num34 = 0; num34 < list2.Count; num34++)
				{
					NetMessage.SendSection(this.whoAmI, list2[num34].X, list2[num34].Y);
				}
				for (int num35 = 0; num35 < 400; num35++)
				{
					if (Main.item[num35].active)
					{
						NetMessage.TrySendData(21, this.whoAmI, -1, null, num35, 0f, 0f, 0f, 0, 0, 0);
						NetMessage.TrySendData(22, this.whoAmI, -1, null, num35, 0f, 0f, 0f, 0, 0, 0);
					}
				}
				for (int num36 = 0; num36 < Main.maxNPCs; num36++)
				{
					if (Main.npc[num36].active)
					{
						NetMessage.TrySendData(23, this.whoAmI, -1, null, num36, 0f, 0f, 0f, 0, 0, 0);
						NetMessage.TrySendData(54, this.whoAmI, -1, null, num36, 0f, 0f, 0f, 0, 0, 0);
					}
				}
				for (int num37 = 0; num37 < 1000; num37++)
				{
					if (Main.projectile[num37].active && (Main.projPet[Main.projectile[num37].type] || Main.projectile[num37].netImportant))
					{
						NetMessage.TrySendData(27, this.whoAmI, -1, null, num37, 0f, 0f, 0f, 0, 0, 0);
					}
				}
				NetManager.Instance.SendToClient(BannerSystem.NetBannersModule.WriteFullState(), this.whoAmI);
				NetMessage.TrySendData(57, this.whoAmI, -1, null, 0, 0f, 0f, 0f, 0, 0, 0);
				NetMessage.TrySendData(103, -1, -1, null, 0, 0f, 0f, 0f, 0, 0, 0);
				NetMessage.TrySendData(101, this.whoAmI, -1, null, 0, 0f, 0f, 0f, 0, 0, 0);
				NetMessage.TrySendData(136, this.whoAmI, -1, null, 0, 0f, 0f, 0f, 0, 0, 0);
				Main.BestiaryTracker.OnPlayerJoining(this.whoAmI);
				CreativePowerManager.Instance.SyncThingsToJoiningPlayer(this.whoAmI);
				Main.PylonSystem.OnPlayerJoining(this.whoAmI);
				NetMessage.TrySendData(49, this.whoAmI, -1, null, 0, 0f, 0f, 0f, 0, 0, 0);
				return;
			}
			case 9:
			{
				if (Main.netMode != 1)
				{
					return;
				}
				Netplay.Connection.StatusMax += this.reader.ReadInt32();
				Netplay.Connection.StatusText = NetworkText.Deserialize(this.reader).ToString();
				BitsByte bitsByte17 = this.reader.ReadByte();
				BitsByte serverSpecialFlags = Netplay.Connection.ServerSpecialFlags;
				serverSpecialFlags[0] = bitsByte17[0];
				serverSpecialFlags[1] = bitsByte17[1];
				Netplay.Connection.ServerSpecialFlags = serverSpecialFlags;
				return;
			}
			case 10:
				if (Main.netMode != 1)
				{
					return;
				}
				NetMessage.DecompressTileBlock(this.reader.BaseStream);
				return;
			case 11:
				if (Main.netMode != 1)
				{
					return;
				}
				WorldGen.SectionTileFrame((int)this.reader.ReadInt16(), (int)this.reader.ReadInt16(), (int)this.reader.ReadInt16(), (int)this.reader.ReadInt16());
				return;
			case 12:
			{
				int num38 = (int)this.reader.ReadByte();
				if (Main.netMode == 2)
				{
					num38 = this.whoAmI;
				}
				Player player4 = Main.player[num38];
				player4.SpawnX = (int)this.reader.ReadInt16();
				player4.SpawnY = (int)this.reader.ReadInt16();
				player4.respawnTimer = this.reader.ReadInt32();
				player4.numberOfDeathsPVE = (int)this.reader.ReadInt16();
				player4.numberOfDeathsPVP = (int)this.reader.ReadInt16();
				player4.team = (int)this.reader.ReadByte();
				if (player4.respawnTimer > 0)
				{
					player4.dead = true;
				}
				PlayerSpawnContext playerSpawnContext = (PlayerSpawnContext)this.reader.ReadByte();
				if (Main.netMode == 2 && Netplay.Clients[this.whoAmI].State != 3 && Netplay.Clients[this.whoAmI].State != 10)
				{
					Invariant.Assert<int>(false, "MessageID.PlayerSpawn in client connection state {0}", Netplay.Clients[this.whoAmI].State);
					return;
				}
				player4.Spawn(playerSpawnContext);
				if (Main.netMode != 2)
				{
					return;
				}
				if (Netplay.Clients[this.whoAmI].State != 3)
				{
					NetMessage.TrySendData(12, -1, this.whoAmI, null, this.whoAmI, (float)((byte)playerSpawnContext), 0f, 0f, 0, 0, 0);
					return;
				}
				Netplay.Clients[this.whoAmI].State = 10;
				NetMessage.buffer[this.whoAmI].broadcast = true;
				NetMessage.SyncConnectedPlayer(this.whoAmI);
				bool flag8 = Netplay.DoesPlayerSlotCountAsAHost(this.whoAmI);
				Main.countsAsHostForGameplay[this.whoAmI] = flag8;
				if (flag8)
				{
					NetMessage.TrySendData(139, this.whoAmI, -1, null, this.whoAmI, (float)flag8.ToInt(), 0f, 0f, 0, 0, 0);
				}
				NetMessage.TrySendData(12, -1, this.whoAmI, null, this.whoAmI, (float)((byte)playerSpawnContext), 0f, 0f, 0, 0, 0);
				NetMessage.TrySendData(129, this.whoAmI, -1, null, 0, 0f, 0f, 0f, 0, 0, 0);
				NetMessage.greetPlayer(this.whoAmI);
				if (Main.player[num38].unlockedBiomeTorches)
				{
					NPC npc = new NPC();
					npc.SetDefaults(664, default(NPCSpawnParams));
					Main.BestiaryTracker.Kills.RegisterKill(npc);
					return;
				}
				return;
			}
			case 13:
			{
				int num39 = (int)this.reader.ReadByte();
				if (num39 == Main.myPlayer && !Main.ServerSideCharacter)
				{
					return;
				}
				if (Main.netMode == 2)
				{
					num39 = this.whoAmI;
				}
				Player player5 = Main.player[num39];
				BitsByte bitsByte18 = this.reader.ReadByte();
				BitsByte bitsByte19 = this.reader.ReadByte();
				BitsByte bitsByte20 = this.reader.ReadByte();
				BitsByte bitsByte21 = this.reader.ReadByte();
				player5.releaseDash |= !player5.controlDash;
				player5.controlUp = bitsByte18[0];
				player5.controlDown = bitsByte18[1];
				player5.controlLeft = bitsByte18[2];
				player5.controlRight = bitsByte18[3];
				player5.controlJump = bitsByte18[4];
				player5.controlUseItem = bitsByte18[5];
				player5.direction = (bitsByte18[6] ? 1 : -1);
				player5.controlDash = bitsByte18[7];
				if (bitsByte19[0])
				{
					player5.pulley = true;
					player5.pulleyDir = (bitsByte19[1] ? 2 : 1);
				}
				else
				{
					player5.pulley = false;
				}
				player5.vortexStealthActive = bitsByte19[3];
				player5.gravDir = (float)(bitsByte19[4] ? 1 : -1);
				player5.TryTogglingShield(bitsByte19[5]);
				player5.ghost = bitsByte19[6];
				player5.accSnappingStoneLightUp = bitsByte21[7];
				player5.selectedItemState.Select((int)this.reader.ReadByte());
				Vector2 vector = this.reader.ReadVector2();
				Vector2 velocity = Vector2.Zero;
				if (bitsByte19[2])
				{
					velocity = this.reader.ReadVector2();
				}
				if (player5.unacknowledgedTeleports > 0)
				{
					vector = player5.position;
					velocity = player5.velocity;
				}
				if (Main.netMode == 1 && player5.position != Vector2.Zero)
				{
					player5.netOffset += player5.position - vector;
					if (player5.netOffset.Length() > (float)Main.multiplayerNPCSmoothingRange)
					{
						player5.netOffset = Vector2.Zero;
					}
					if (player5.netOffset != Vector2.Zero && DebugOptions.ShowNetOffset)
					{
						using (DebugVisualizer.InPhase(DebugVisualizer.UpdatePhase.UpdateInWorld))
						{
							DebugVisualizer.World.AddLine(vector + player5.Size / 2f, player5.Center, Color.Red, default(Color), 20, 2f);
						}
					}
				}
				player5.position = vector;
				player5.velocity = velocity;
				Vector2 position = player5.position;
				if (bitsByte19[7])
				{
					player5.mount.SetMount((int)this.reader.ReadUInt16(), player5);
				}
				else
				{
					player5.mount.Dismount(player5, false);
				}
				if (bitsByte20[6])
				{
					player5.PotionOfReturnOriginalUsePosition = new Vector2?(this.reader.ReadVector2());
					player5.PotionOfReturnHomePosition = new Vector2?(this.reader.ReadVector2());
				}
				else
				{
					player5.PotionOfReturnOriginalUsePosition = null;
					player5.PotionOfReturnHomePosition = null;
				}
				player5.tryKeepingHoveringUp = bitsByte20[0];
				player5.IsVoidVaultEnabled = bitsByte20[1];
				player5.sitting.isSitting = bitsByte20[2];
				player5.downedDD2EventAnyDifficulty = bitsByte20[3];
				player5.petting.isPetting = bitsByte20[4];
				player5.petting.isPetSmall = bitsByte20[5];
				player5.tryKeepingHoveringDown = bitsByte20[7];
				player5.sleeping.SetIsSleepingAndAdjustPlayerRotation(player5, bitsByte21[0]);
				player5.autoReuseAllWeapons = bitsByte21[1];
				player5.controlDownHold = bitsByte21[2];
				player5.isOperatingAnotherEntity = bitsByte21[3];
				player5.controlUseTile = bitsByte21[4];
				player5.netCameraTarget = (bitsByte21[5] ? new Vector2?(this.reader.ReadVector2()) : null);
				player5.lastItemUseAttemptSuccess = bitsByte21[6];
				Utils.Swap<Vector2>(ref position, ref player5.position);
				if (Main.netMode == 2 && Netplay.Clients[this.whoAmI].State == 10)
				{
					NetMessage.TrySendData(13, -1, this.whoAmI, null, num39, 0f, 0f, 0f, 0, 0, 0);
				}
				Utils.Swap<Vector2>(ref position, ref player5.position);
				return;
			}
			case 14:
			{
				int num40 = (int)this.reader.ReadByte();
				int num41 = (int)this.reader.ReadByte();
				if (Main.netMode != 1)
				{
					return;
				}
				bool active = Main.player[num40].active;
				if (num41 == 1)
				{
					if (!Main.player[num40].active)
					{
						Main.player[num40] = new Player();
					}
					Main.player[num40].active = true;
				}
				else
				{
					Main.player[num40].active = false;
				}
				if (active == Main.player[num40].active)
				{
					return;
				}
				if (Main.player[num40].active)
				{
					Player.Hooks.PlayerConnect(num40);
					return;
				}
				Player.Hooks.PlayerDisconnect(num40);
				return;
			}
			case 15:
			case 25:
			case 26:
			case 44:
			case 67:
			case 83:
			case 93:
				return;
			case 16:
			{
				int num42 = (int)this.reader.ReadByte();
				if (num42 == Main.myPlayer && !Main.ServerSideCharacter)
				{
					return;
				}
				if (Main.netMode == 2)
				{
					num42 = this.whoAmI;
				}
				Player player6 = Main.player[num42];
				player6.statLife = (int)this.reader.ReadInt16();
				player6.statLifeMax = (int)this.reader.ReadInt16();
				if (player6.statLifeMax < 20)
				{
					player6.statLifeMax = 20;
				}
				player6.dead = (player6.statLife <= 0);
				if (Main.netMode == 2)
				{
					NetMessage.TrySendData(16, -1, this.whoAmI, null, num42, 0f, 0f, 0f, 0, 0, 0);
					return;
				}
				return;
			}
			case 17:
			{
				byte b3 = this.reader.ReadByte();
				int num43 = (int)this.reader.ReadInt16();
				int num44 = (int)this.reader.ReadInt16();
				short num45 = this.reader.ReadInt16();
				int num46 = (int)this.reader.ReadByte();
				bool flag9 = num45 == 1;
				if (!WorldGen.InWorld(num43, num44, 3))
				{
					return;
				}
				if (Main.tile[num43, num44] == null)
				{
					Main.tile[num43, num44] = new Tile();
				}
				if (Main.netMode == 2)
				{
					if (!flag9)
					{
						if (b3 == 0 || b3 == 2 || b3 == 4)
						{
							Netplay.Clients[this.whoAmI].SpamDeleteBlock += 1f;
						}
						if (b3 == 1 || b3 == 3)
						{
							Netplay.Clients[this.whoAmI].SpamAddBlock += 1f;
						}
					}
					if (!Netplay.Clients[this.whoAmI].TileSections[Netplay.GetSectionX(num43), Netplay.GetSectionY(num44)])
					{
						flag9 = true;
					}
				}
				MapUpdateQueue.Add(num43, num44);
				bool flag10 = false;
				using (Item.DefaultAssignNewItemsToPlayer(this.whoAmI))
				{
					if (b3 == 0)
					{
						WorldGen.KillTile(num43, num44, flag9, false, false);
						if (Main.netMode == 1 && !flag9)
						{
							HitTile.ClearAllTilesAtThisLocation(num43, num44);
						}
					}
					if (b3 == 1)
					{
						bool forced = true;
						if (WorldGen.CheckTileBreakability2_ShouldTileSurvive(num43, num44))
						{
							flag10 = true;
							forced = false;
						}
						WorldGen.PlaceTile(num43, num44, (int)num45, false, forced, -1, num46);
					}
					if (b3 == 2)
					{
						WorldGen.KillWall(num43, num44, flag9);
					}
					if (b3 == 3)
					{
						WorldGen.PlaceWall(num43, num44, (int)num45, false);
					}
					if (b3 == 4)
					{
						WorldGen.KillTile(num43, num44, flag9, false, true);
					}
					if (b3 == 5)
					{
						WorldGen.PlaceWire(num43, num44);
					}
					if (b3 == 6)
					{
						WorldGen.KillWire(num43, num44);
					}
					if (b3 == 7)
					{
						WorldGen.PoundTile(num43, num44);
					}
					if (b3 == 8)
					{
						WorldGen.PlaceActuator(num43, num44);
					}
					if (b3 == 9)
					{
						WorldGen.KillActuator(num43, num44);
					}
					if (b3 == 10)
					{
						WorldGen.PlaceWire2(num43, num44);
					}
					if (b3 == 11)
					{
						WorldGen.KillWire2(num43, num44);
					}
					if (b3 == 12)
					{
						WorldGen.PlaceWire3(num43, num44);
					}
					if (b3 == 13)
					{
						WorldGen.KillWire3(num43, num44);
					}
					if (b3 == 14)
					{
						WorldGen.SlopeTile(num43, num44, (int)num45, false, true);
					}
					if (b3 == 15)
					{
						Minecart.FrameTrack(num43, num44, true, false);
					}
					if (b3 == 16)
					{
						WorldGen.PlaceWire4(num43, num44);
					}
					if (b3 == 17)
					{
						WorldGen.KillWire4(num43, num44);
					}
					if (b3 == 18)
					{
						Wiring.SetCurrentUser(this.whoAmI);
						Wiring.PokeLogicGate(num43, num44);
						Wiring.SetCurrentUser(-1);
						return;
					}
					if (b3 == 19)
					{
						Wiring.SetCurrentUser(this.whoAmI);
						Wiring.Actuate(num43, num44);
						Wiring.SetCurrentUser(-1);
						return;
					}
					if (b3 == 20)
					{
						if (!WorldGen.InWorld(num43, num44, 2))
						{
							return;
						}
						int type2 = (int)Main.tile[num43, num44].type;
						WorldGen.KillTile(num43, num44, flag9, false, false);
						num45 = ((Main.tile[num43, num44].active() && (int)Main.tile[num43, num44].type == type2) ? 1 : 0);
						if (Main.netMode == 2)
						{
							NetMessage.TrySendData(17, -1, -1, null, (int)b3, (float)num43, (float)num44, (float)num45, num46, 0, 0);
						}
						return;
					}
					else
					{
						if (b3 == 21)
						{
							WorldGen.ReplaceTile(num43, num44, (int)((ushort)num45), num46);
						}
						if (b3 == 22)
						{
							WorldGen.ReplaceWall(num43, num44, (ushort)num45);
						}
						if (b3 == 23 && WorldGen.CanPoundTile(num43, num44))
						{
							Main.tile[num43, num44].slope((byte)num45);
							WorldGen.PoundTile(num43, num44);
						}
					}
				}
				if (Main.netMode != 2)
				{
					return;
				}
				if (flag10)
				{
					NetMessage.SendTileSquare(-1, num43, num44, 5, TileChangeType.None);
					return;
				}
				if ((b3 != 1 && b3 != 21) || !TileID.Sets.Falling[(int)num45] || Main.tile[num43, num44].active())
				{
					NetMessage.TrySendData(17, -1, this.whoAmI, null, (int)b3, (float)num43, (float)num44, (float)num45, num46, 0, 0);
					return;
				}
				return;
			}
			case 18:
				if (Main.netMode != 1)
				{
					return;
				}
				Main.dayTime = (this.reader.ReadByte() == 1);
				Main.time = (double)this.reader.ReadInt32();
				Main.sunModY = this.reader.ReadInt16();
				Main.moonModY = this.reader.ReadInt16();
				return;
			case 19:
			{
				byte b4 = this.reader.ReadByte();
				int num47 = (int)this.reader.ReadInt16();
				int num48 = (int)this.reader.ReadInt16();
				if (!WorldGen.InWorld(num47, num48, 3))
				{
					return;
				}
				int num49 = (this.reader.ReadByte() == 0) ? -1 : 1;
				if (b4 == 0)
				{
					WorldGen.OpenDoor(num47, num48, num49);
				}
				else if (b4 == 1)
				{
					WorldGen.CloseDoor(num47, num48, true);
				}
				else if (b4 == 2)
				{
					WorldGen.ShiftTrapdoor(num47, num48, num49 == 1, 1);
				}
				else if (b4 == 3)
				{
					WorldGen.ShiftTrapdoor(num47, num48, num49 == 1, 0);
				}
				else if (b4 == 4)
				{
					WorldGen.ShiftTallGate(num47, num48, false, true);
				}
				else if (b4 == 5)
				{
					WorldGen.ShiftTallGate(num47, num48, true, true);
				}
				if (Main.netMode == 2)
				{
					NetMessage.TrySendData(19, -1, this.whoAmI, null, (int)b4, (float)num47, (float)num48, (float)((num49 == 1) ? 1 : 0), 0, 0, 0);
					return;
				}
				return;
			}
			case 20:
			{
				int num50 = (int)this.reader.ReadInt16();
				int num51 = (int)this.reader.ReadInt16();
				ushort num52 = (ushort)this.reader.ReadByte();
				ushort num53 = (ushort)this.reader.ReadByte();
				byte b5 = this.reader.ReadByte();
				if (!WorldGen.InWorld(num50, num51, 3))
				{
					return;
				}
				TileChangeType type3 = TileChangeType.None;
				if (Enum.IsDefined(typeof(TileChangeType), b5))
				{
					type3 = (TileChangeType)b5;
				}
				if (MessageBuffer.OnTileChangeReceived != null)
				{
					MessageBuffer.OnTileChangeReceived(num50, num51, (int)Math.Max(num52, num53), type3);
				}
				BitsByte bitsByte22 = 0;
				BitsByte bitsByte23 = 0;
				BitsByte bitsByte24 = 0;
				for (int num54 = num50; num54 < num50 + (int)num52; num54++)
				{
					for (int num55 = num51; num55 < num51 + (int)num53; num55++)
					{
						if (Main.tile[num54, num55] == null)
						{
							Main.tile[num54, num55] = new Tile();
						}
						Tile tile = Main.tile[num54, num55];
						bool flag11 = tile.active();
						bitsByte22 = this.reader.ReadByte();
						bitsByte23 = this.reader.ReadByte();
						bitsByte24 = this.reader.ReadByte();
						tile.active(bitsByte22[0]);
						tile.wall = (ushort)(bitsByte22[2] ? 1 : 0);
						bool flag12 = bitsByte22[3];
						if (Main.netMode != 2)
						{
							tile.liquid = (flag12 ? 1 : 0);
						}
						tile.wire(bitsByte22[4]);
						tile.halfBrick(bitsByte22[5]);
						tile.actuator(bitsByte22[6]);
						tile.inActive(bitsByte22[7]);
						tile.wire2(bitsByte23[0]);
						tile.wire3(bitsByte23[1]);
						if (bitsByte23[2])
						{
							tile.color(this.reader.ReadByte());
						}
						if (bitsByte23[3])
						{
							tile.wallColor(this.reader.ReadByte());
						}
						if (tile.active())
						{
							int type4 = (int)tile.type;
							tile.type = this.reader.ReadUInt16();
							if (Main.tileFrameImportant[(int)tile.type])
							{
								tile.frameX = this.reader.ReadInt16();
								tile.frameY = this.reader.ReadInt16();
							}
							else if (!flag11 || (int)tile.type != type4)
							{
								tile.frameX = -1;
								tile.frameY = -1;
							}
							byte b6 = 0;
							if (bitsByte23[4])
							{
								b6 += 1;
							}
							if (bitsByte23[5])
							{
								b6 += 2;
							}
							if (bitsByte23[6])
							{
								b6 += 4;
							}
							tile.slope(b6);
						}
						tile.wire4(bitsByte23[7]);
						tile.fullbrightBlock(bitsByte24[0]);
						tile.fullbrightWall(bitsByte24[1]);
						tile.invisibleBlock(bitsByte24[2]);
						tile.invisibleWall(bitsByte24[3]);
						if (tile.wall > 0)
						{
							tile.wall = this.reader.ReadUInt16();
						}
						if (flag12)
						{
							tile.liquid = this.reader.ReadByte();
							tile.liquidType((int)this.reader.ReadByte());
						}
					}
				}
				WorldGen.RangeFrame(num50, num51, num50 + (int)num52, num51 + (int)num53);
				if (Main.netMode == 2)
				{
					NetMessage.TrySendData((int)b, -1, this.whoAmI, null, num50, (float)num51, (float)num52, (float)num53, (int)b5, 0, 0);
					return;
				}
				return;
			}
			case 21:
			case 90:
			{
				int num56 = (int)this.reader.ReadInt16();
				Vector2 vector2 = this.reader.ReadVector2();
				Vector2 velocity2 = this.reader.ReadVector2();
				int stack2 = (int)this.reader.ReadInt16();
				int num57 = (int)this.reader.ReadByte();
				BitsByte bb = this.reader.ReadByte();
				bool flag13 = bb[2];
				bool flag14 = bb[3];
				int num58 = (int)this.reader.ReadInt16();
				bool shimmered = flag13 && this.reader.ReadBoolean();
				float shimmerTime = flag13 ? this.reader.ReadSingle() : 0f;
				int enemyGrabDelayTime = (int)(flag14 ? this.reader.ReadByte() : 0);
				WorldItem worldItem = Main.item[num56];
				if (Main.netMode == 1)
				{
					if (worldItem.IsAir)
					{
						WorldItem[] item2 = Main.item;
						int num59 = num56;
						WorldItem worldItem2 = new WorldItem(new Item(num58, null));
						worldItem2.whoAmI = num56;
						worldItem = worldItem2;
						item2[num59] = worldItem2;
					}
					else if (worldItem.type != num58 || (int)worldItem.prefix != num57)
					{
						worldItem.inner.SetDefaults(num58, null);
					}
					if ((int)worldItem.prefix != num57)
					{
						worldItem.Prefix(num57);
					}
					worldItem.stack = stack2;
					worldItem.position = vector2;
					worldItem.velocity = velocity2;
					worldItem.shimmered = shimmered;
					worldItem.shimmerTime = shimmerTime;
					worldItem.enemyGrabDelayTime = enemyGrabDelayTime;
					worldItem.wet = Collision.WetCollision(worldItem.position, worldItem.width, worldItem.height);
					if (b == 90)
					{
						worldItem.instanced = true;
						worldItem.playerIndexTheItemIsReservedFor = Main.myPlayer;
						return;
					}
					return;
				}
				else
				{
					if (Main.timeItemSlotCannotBeReusedFor[num56] > 0)
					{
						return;
					}
					NewItemOwnership owner = (NewItemOwnership)(bb & 3);
					bool flag15 = num56 == 400;
					if (flag15)
					{
						num56 = Item.NewItem(new EntitySource_Sync(), vector2 + new Vector2(8f, 8f), num58, stack2, 0, NewItemOwnership.None, null, null, true);
						worldItem = Main.item[num56];
					}
					else
					{
						if (worldItem.IsAir)
						{
							return;
						}
						if (worldItem.playerIndexTheItemIsReservedFor != this.whoAmI)
						{
							return;
						}
						if (worldItem.type != num58 || (int)worldItem.prefix != num57)
						{
							worldItem.inner.SetDefaults(num58, null);
						}
					}
					if (num57 != (int)worldItem.prefix)
					{
						worldItem.Prefix(num57);
					}
					worldItem.stack = stack2;
					worldItem.position = vector2;
					worldItem.velocity = velocity2;
					worldItem.shimmered = shimmered;
					worldItem.shimmerTime = shimmerTime;
					worldItem.enemyGrabDelayTime = enemyGrabDelayTime;
					NetMessage.TrySendData((int)b, -1, flag15 ? -1 : this.whoAmI, null, num56, 0f, 0f, 0f, 0, 0, 0);
					if (flag15)
					{
						worldItem.ApplySpawnOwnership(owner, this.whoAmI);
						return;
					}
					return;
				}
				break;
			}
			case 22:
			{
				if (Main.netMode == 2)
				{
					return;
				}
				WorldItem worldItem3 = Main.item[(int)this.reader.ReadInt16()];
				worldItem3.playerIndexTheItemIsReservedFor = (int)this.reader.ReadByte();
				worldItem3.timeToKeepReservation = this.reader.Read7BitEncodedInt();
				worldItem3.grabDelayPlayer = (int)this.reader.ReadByte();
				worldItem3.grabDelayTime = this.reader.Read7BitEncodedInt();
				worldItem3.position = this.reader.ReadVector2();
				return;
			}
			case 23:
			{
				if (Main.netMode != 1)
				{
					return;
				}
				byte b7 = this.reader.ReadByte();
				byte b8 = this.reader.ReadByte();
				Vector2 vector3 = this.reader.ReadVector2();
				Vector2 velocity3 = this.reader.ReadVector2();
				int num60 = (int)this.reader.ReadUInt16();
				BitsByte bitsByte25 = this.reader.ReadByte();
				BitsByte bitsByte26 = this.reader.ReadByte();
				float[] array = this.ReUseTemporaryNPCAI();
				for (int num61 = 0; num61 < NPC.maxAI; num61++)
				{
					if (bitsByte25[num61 + 2])
					{
						array[num61] = this.reader.ReadSingle();
					}
					else
					{
						array[num61] = 0f;
					}
				}
				int num62 = (int)this.reader.ReadInt16();
				int? playerCountForMultiplayerDifficultyOverride = new int?(1);
				if (bitsByte26[0])
				{
					playerCountForMultiplayerDifficultyOverride = new int?((int)this.reader.ReadByte());
				}
				float value2 = 1f;
				if (bitsByte26[2])
				{
					value2 = this.reader.ReadSingle();
				}
				int num63 = 0;
				if (!bitsByte25[7])
				{
					byte b9 = this.reader.ReadByte();
					if (b9 == 2)
					{
						num63 = (int)this.reader.ReadInt16();
					}
					else if (b9 == 4)
					{
						num63 = this.reader.ReadInt32();
					}
					else
					{
						num63 = (int)this.reader.ReadSByte();
					}
				}
				NPC npc2 = Main.npc[(int)b7];
				bool flag16 = bitsByte26[3] || npc2.generation != b8;
				int num64 = -1;
				if (flag16)
				{
					npc2 = NPC.NewNPCInstanceInSlot((int)b7, b8);
					npc2.SetDefaults(num62, new NPCSpawnParams
					{
						playerCountForMultiplayerDifficultyOverride = playerCountForMultiplayerDifficultyOverride,
						difficultyOverride = new float?(value2)
					});
				}
				else if (npc2.netID != num62)
				{
					num64 = npc2.type;
					npc2.active = true;
					npc2.SetDefaults(num62, new NPCSpawnParams
					{
						playerCountForMultiplayerDifficultyOverride = playerCountForMultiplayerDifficultyOverride,
						difficultyOverride = new float?(value2)
					});
				}
				else if (!npc2.active)
				{
					npc2.active = true;
				}
				Vector2 value3 = NPCID.Sets.SyncAnchor[npc2.type] * npc2.Size;
				if (!flag16 && Vector2.DistanceSquared(npc2.position + value3, vector3) <= (float)(Main.multiplayerNPCSmoothingRange * Main.multiplayerNPCSmoothingRange))
				{
					npc2.netOffset += npc2.position + value3 - vector3;
					if (npc2.netOffset != Vector2.Zero && DebugOptions.ShowNetOffset)
					{
						using (DebugVisualizer.InPhase(DebugVisualizer.UpdatePhase.UpdateInWorld))
						{
							DebugVisualizer.World.AddLine(vector3 + npc2.Size / 2f, npc2.Center, Color.Red, default(Color), 20, 2f);
						}
					}
				}
				npc2.position = vector3 - value3;
				npc2.velocity = velocity3;
				if (npc2.target != num60)
				{
					npc2.targetSetFrame = Main.EverLastingTicker;
				}
				npc2.target = num60;
				npc2.direction = (bitsByte25[0] ? 1 : -1);
				npc2.directionY = (bitsByte25[1] ? 1 : -1);
				npc2.spriteDirection = (bitsByte25[6] ? 1 : -1);
				if (bitsByte25[7])
				{
					num63 = npc2.lifeMax;
				}
				if (num63 <= 0)
				{
					npc2.life = num63;
					npc2.active = false;
				}
				else
				{
					int num65;
					bool flag17;
					NPC.GetPendingDamage(npc2, out num65, out flag17);
					if (!flag17)
					{
						npc2.life = num63 - num65;
						for (int num66 = 0; num66 < NPC.maxAI; num66++)
						{
							npc2.ai[num66] = array[num66];
						}
					}
				}
				if (num60 == 65535 && npc2.active)
				{
					npc2.target = 0;
					Invariant.Assert<NPC>(false, "npc ({0}) had invalid target -1", npc2);
				}
				npc2.SpawnedFromStatue = bitsByte26[1];
				if (npc2.SpawnedFromStatue)
				{
					npc2.value = 0f;
				}
				if (bitsByte26[4])
				{
					npc2.shimmerTransparency = 1f;
				}
				if (num64 > -1)
				{
					npc2.TransformVisuals(num64, npc2.type);
				}
				if (npc2.type >= 0 && npc2.type < (int)NPCID.Count && Main.npcCatchable[npc2.type])
				{
					npc2.releaseOwner = (short)this.reader.ReadByte();
				}
				if (flag16)
				{
					npc2.OnSpawn(new EntitySource_Sync());
					return;
				}
				return;
			}
			case 24:
				Invariant.Assert(false, "UnusedMeleeStrike");
				return;
			case 27:
			{
				ProjectileKey projectileKey = (ProjectileKey)this.reader.ReadInt32();
				Vector2 position2 = this.reader.ReadVector2();
				Vector2 velocity4 = this.reader.ReadVector2();
				int num67 = (int)this.reader.ReadInt16();
				BitsByte bitsByte27 = this.reader.ReadByte();
				BitsByte bitsByte28 = bitsByte27[2] ? this.reader.ReadByte() : 0;
				float[] array2 = this.ReUseTemporaryProjectileAI();
				array2[0] = (bitsByte27[0] ? this.reader.ReadSingle() : 0f);
				array2[1] = (bitsByte27[1] ? this.reader.ReadSingle() : 0f);
				int bannerIdToRespondTo = (int)(bitsByte27[3] ? this.reader.ReadUInt16() : 0);
				int damage = (int)(bitsByte27[4] ? this.reader.ReadInt16() : 0);
				float knockBack = bitsByte27[5] ? this.reader.ReadSingle() : 0f;
				int originalDamage = (int)(bitsByte27[6] ? this.reader.ReadInt16() : 0);
				array2[2] = (bitsByte28[0] ? this.reader.ReadSingle() : 0f);
				bool flag18 = bitsByte28[1];
				bool flag19 = bitsByte28[2];
				if (projectileKey.Index == 1000)
				{
					return;
				}
				if (Main.netMode == 2)
				{
					if (Main.projHostile[num67])
					{
						return;
					}
					if (projectileKey.Spawner != this.whoAmI)
					{
						return;
					}
					flag19 = false;
				}
				else if (projectileKey.Spawner == Main.myPlayer && !flag18 && !flag19)
				{
					Invariant.Assert<ProjectileKey, int>(false, "SyncProjectile for own key {0} type {1}", projectileKey, num67);
					return;
				}
				bool flag20 = false;
				Projectile projectile;
				if (flag18 && !projectileKey.TryGetActive(out projectile))
				{
					return;
				}
				if (flag19 || !projectileKey.TryGet(out projectile))
				{
					flag20 = true;
					projectile = Projectile.NewProjectileSetup(flag19 ? default(ProjectileKey) : projectileKey);
					projectile.SetDefaults(num67);
					if (Main.netMode == 2)
					{
						Netplay.Clients[this.whoAmI].SpamProjectile += 1f;
					}
				}
				else if (num67 != projectile.type || !projectile.active)
				{
					projectile.SetDefaults(num67);
				}
				projectile.owner = projectile.key.Spawner;
				projectile.position = position2;
				projectile.velocity = velocity4;
				projectile.type = num67;
				projectile.damage = damage;
				projectile.bannerIdToRespondTo = bannerIdToRespondTo;
				projectile.originalDamage = originalDamage;
				projectile.knockBack = knockBack;
				for (int num68 = 0; num68 < Projectile.maxAI; num68++)
				{
					projectile.ai[num68] = array2[num68];
				}
				if (flag20)
				{
					projectile.SetDefaultsFromSpawnValues();
				}
				if (Main.netMode == 2)
				{
					NetMessage.TrySendData(27, -1, this.whoAmI, null, projectile.whoAmI, 0f, 0f, 0f, 0, 0, 0);
					return;
				}
				if (Main.netMode == 1 && flag19)
				{
					NetMessage.TrySendData(27, -1, this.whoAmI, null, projectile.whoAmI, 0f, 0f, 0f, 2, 0, 0);
					return;
				}
				return;
			}
			case 28:
			{
				if (Main.netMode == 2)
				{
					NetMessage.TrySendData(162, this.whoAmI, -1, null, 0, 0f, 0f, 0f, 0, 0, 0);
				}
				int num69 = (int)this.reader.ReadByte();
				int num70 = (int)this.reader.ReadByte();
				int num71 = (int)this.reader.ReadInt16();
				float num72 = this.reader.ReadSingle();
				int num73 = (int)(this.reader.ReadByte() - 1);
				byte b10 = this.reader.ReadByte();
				NPC npc3 = Main.npc[num69];
				if (Main.netMode == 2)
				{
					if ((int)npc3.generation != num70)
					{
						return;
					}
					if (num71 < 0)
					{
						num71 = 0;
					}
					npc3.PlayerInteraction(this.whoAmI);
				}
				else
				{
					Invariant.Assert<int, int>((int)npc3.generation == num70, "NPC Generation desync slot: {0} type: {1}", num69, num70);
				}
				if (num71 >= 0)
				{
					npc3.StrikeNPC(num71, num72, num73, b10 == 1, true, (Main.netMode == 2) ? this.whoAmI : 255);
				}
				else
				{
					npc3.life = 0;
					npc3.HitEffect(0, 10.0);
					npc3.active = false;
				}
				if (Main.netMode != 2)
				{
					return;
				}
				NetMessage.TrySendData(28, -1, this.whoAmI, null, num69, (float)num71, num72, (float)num73, (int)b10, 0, 0);
				if (npc3.life <= 0)
				{
					NetMessage.TrySendData(23, -1, -1, null, num69, 0f, 0f, 0f, 0, 0, 0);
				}
				if (npc3.realLife >= 0 && Main.npc[npc3.realLife].life <= 0)
				{
					NetMessage.TrySendData(23, -1, -1, null, npc3.realLife, 0f, 0f, 0f, 0, 0, 0);
					return;
				}
				return;
			}
			case 29:
			{
				ProjectileKey p = (ProjectileKey)this.reader.ReadInt32();
				Vector2 vector4 = this.reader.ReadVector2();
				if (Main.netMode == 2 && p.Spawner != this.whoAmI)
				{
					return;
				}
				Projectile projectile2;
				if (p.TryGet(out projectile2) && projectile2.active)
				{
					if (!float.IsInfinity(vector4.X) && !float.IsNaN(vector4.X) && !float.IsInfinity(vector4.Y) && !float.IsNaN(vector4.Y))
					{
						projectile2.position = vector4;
						projectile2.Kill();
					}
					else
					{
						projectile2.active = false;
					}
				}
				if (Main.netMode == 2)
				{
					NetMessage.TrySendData(29, -1, this.whoAmI, null, p, vector4.X, vector4.Y, 0f, 0, 0, 0);
					return;
				}
				return;
			}
			case 30:
			{
				int num74 = (int)this.reader.ReadByte();
				if (Main.netMode == 2)
				{
					num74 = this.whoAmI;
				}
				bool flag21 = this.reader.ReadBoolean();
				Main.player[num74].hostile = flag21;
				if (Main.netMode == 2)
				{
					NetMessage.TrySendData(30, -1, this.whoAmI, null, num74, 0f, 0f, 0f, 0, 0, 0);
					LocalizedText localizedText = flag21 ? Lang.mp[11] : Lang.mp[12];
					Color color = Main.teamColor[Main.player[num74].team];
					ChatHelper.BroadcastChatMessage(NetworkText.FromKey(localizedText.Key, new object[]
					{
						Main.player[num74].name
					}), color, -1);
					return;
				}
				return;
			}
			case 31:
			{
				if (Main.netMode != 2)
				{
					return;
				}
				int num75 = (int)this.reader.ReadInt16();
				int num76 = (int)this.reader.ReadInt16();
				int num77 = Chest.FindChest(num75, num76);
				if (num77 <= -1 || Chest.UsingChest(num77) != -1)
				{
					return;
				}
				NetMessage.SendChestContentsTo(num77, this.whoAmI);
				NetMessage.TrySendData(33, this.whoAmI, -1, null, num77, 0f, 0f, 0f, 0, 0, 0);
				Main.player[this.whoAmI].chest = num77;
				if (Main.myPlayer == this.whoAmI)
				{
					Main.PipsUseGrid = false;
				}
				NetMessage.TrySendData(80, -1, this.whoAmI, null, this.whoAmI, (float)num77, 0f, 0f, 0, 0, 0);
				if (Main.netMode == 2 && WorldGen.IsChestRigged(num75, num76))
				{
					Wiring.SetCurrentUser(this.whoAmI);
					Wiring.HitSwitch(num75, num76);
					Wiring.SetCurrentUser(-1);
					NetMessage.TrySendData(59, -1, this.whoAmI, null, num75, (float)num76, 0f, 0f, 0, 0, 0);
					return;
				}
				return;
			}
			case 32:
			{
				int num78 = (int)this.reader.ReadInt16();
				int num79 = (int)this.reader.ReadByte();
				int stack3 = (int)this.reader.ReadInt16();
				int prefixWeWant2 = (int)this.reader.ReadByte();
				int type5 = (int)this.reader.ReadInt16();
				if (num78 < 0 || num78 >= 8000 || Main.chest[num78] == null)
				{
					return;
				}
				if (Main.chest[num78].item[num79] == null)
				{
					Main.chest[num78].item[num79] = new Item();
				}
				Main.chest[num78].item[num79].SetDefaults(type5, null);
				Main.chest[num78].item[num79].Prefix(prefixWeWant2);
				Main.chest[num78].item[num79].stack = stack3;
				if (Main.netMode == 2)
				{
					NetMessage.TrySendData(32, -1, this.whoAmI, null, num78, (float)num79, 0f, 0f, 0, 0, 0);
					return;
				}
				return;
			}
			case 33:
			{
				int num80 = (int)this.reader.ReadInt16();
				int num81 = (int)this.reader.ReadInt16();
				int num82 = (int)this.reader.ReadInt16();
				int num83 = (int)this.reader.ReadByte();
				string name = string.Empty;
				if (num83 != 0)
				{
					if (num83 <= 20)
					{
						name = this.reader.ReadString();
					}
					else if (num83 != 255)
					{
						num83 = 0;
					}
				}
				if (Main.netMode != 1)
				{
					if (num83 != 0)
					{
						int chest = Main.player[this.whoAmI].chest;
						Chest chest2 = Main.chest[chest];
						chest2.name = name;
						NetMessage.TrySendData(69, -1, this.whoAmI, null, chest, (float)chest2.x, (float)chest2.y, 0f, 0, 0, 0);
					}
					Main.player[this.whoAmI].chest = num80;
					NetMessage.TrySendData(80, -1, this.whoAmI, null, this.whoAmI, (float)num80, 0f, 0f, 0, 0, 0);
					return;
				}
				Player player7 = Main.player[Main.myPlayer];
				if (player7.chest == -1)
				{
					Main.playerInventory = true;
					SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
					if (num80 != -1)
					{
						ItemSlot.SetGlowForChest(Main.chest[num80]);
					}
				}
				else if (player7.chest != num80 && num80 != -1)
				{
					Main.playerInventory = true;
					SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
					Main.PipsUseGrid = false;
					ItemSlot.SetGlowForChest(Main.chest[num80]);
				}
				else if (player7.chest != -1 && num80 == -1)
				{
					SoundEngine.PlaySound(11, -1, -1, 1, 1f, 0f);
					Main.PipsUseGrid = false;
				}
				player7.chest = num80;
				player7.chestX = num81;
				player7.chestY = num82;
				if (Main.tile[num81, num82].frameX >= 36 && Main.tile[num81, num82].frameX < 72)
				{
					AchievementsHelper.HandleSpecialEvent(Main.player[Main.myPlayer], 16);
					return;
				}
				return;
			}
			case 34:
			{
				byte b11 = this.reader.ReadByte();
				int num84 = (int)this.reader.ReadInt16();
				int num85 = (int)this.reader.ReadInt16();
				int num86 = (int)this.reader.ReadInt16();
				int num87 = (int)this.reader.ReadInt16();
				if (Main.netMode == 2)
				{
					num87 = 0;
				}
				if (Main.netMode == 2)
				{
					using (Item.DefaultAssignNewItemsToPlayer(this.whoAmI))
					{
						if (b11 == 0)
						{
							int num88 = WorldGen.PlaceChest(num84, num85, 21, false, num86);
							if (num88 == -1)
							{
								NetMessage.TrySendData(34, this.whoAmI, -1, null, (int)b11, (float)num84, (float)num85, (float)num86, num88, 0, 0);
								int itemDrop_Chests = WorldGen.GetItemDrop_Chests(num86, false);
								if (itemDrop_Chests > 0)
								{
									Item.NewItem(new EntitySource_TileBreak(num84, num85), num84 * 16, num85 * 16, 32, 32, itemDrop_Chests, 1, true, 0, NewItemOwnership.None, null, null);
								}
							}
							else
							{
								NetMessage.TrySendData(34, -1, -1, null, (int)b11, (float)num84, (float)num85, (float)num86, num88, 0, 0);
							}
						}
						else if (b11 == 1 && Main.tile[num84, num85].type == 21)
						{
							Tile tile2 = Main.tile[num84, num85];
							if (tile2.frameX % 36 != 0)
							{
								num84--;
							}
							if (tile2.frameY % 36 != 0)
							{
								num85--;
							}
							int number = Chest.FindChest(num84, num85);
							WorldGen.KillTile(num84, num85, false, false, false);
							if (!tile2.active())
							{
								NetMessage.TrySendData(34, -1, -1, null, (int)b11, (float)num84, (float)num85, 0f, number, 0, 0);
							}
						}
						else if (b11 == 2)
						{
							int num89 = WorldGen.PlaceChest(num84, num85, 88, false, num86);
							if (num89 == -1)
							{
								NetMessage.TrySendData(34, this.whoAmI, -1, null, (int)b11, (float)num84, (float)num85, (float)num86, num89, 0, 0);
								Item.NewItem(new EntitySource_TileBreak(num84, num85), num84 * 16, num85 * 16, 32, 32, WorldGen.GetItemDrop_Dressers(num86), 1, true, 0, NewItemOwnership.None, null, null);
							}
							else
							{
								NetMessage.TrySendData(34, -1, -1, null, (int)b11, (float)num84, (float)num85, (float)num86, num89, 0, 0);
							}
						}
						else if (b11 == 3 && Main.tile[num84, num85].type == 88)
						{
							Tile tile3 = Main.tile[num84, num85];
							num84 -= (int)(tile3.frameX % 54 / 18);
							if (tile3.frameY % 36 != 0)
							{
								num85--;
							}
							int number2 = Chest.FindChest(num84, num85);
							WorldGen.KillTile(num84, num85, false, false, false);
							if (!tile3.active())
							{
								NetMessage.TrySendData(34, -1, -1, null, (int)b11, (float)num84, (float)num85, 0f, number2, 0, 0);
							}
						}
						else if (b11 == 4)
						{
							int num90 = WorldGen.PlaceChest(num84, num85, 467, false, num86);
							if (num90 == -1)
							{
								NetMessage.TrySendData(34, this.whoAmI, -1, null, (int)b11, (float)num84, (float)num85, (float)num86, num90, 0, 0);
								int itemDrop_Chests2 = WorldGen.GetItemDrop_Chests(num86, true);
								if (itemDrop_Chests2 > 0)
								{
									Item.NewItem(new EntitySource_TileBreak(num84, num85), num84 * 16, num85 * 16, 32, 32, itemDrop_Chests2, 1, true, 0, NewItemOwnership.None, null, null);
								}
							}
							else
							{
								NetMessage.TrySendData(34, -1, -1, null, (int)b11, (float)num84, (float)num85, (float)num86, num90, 0, 0);
							}
						}
						else if (b11 == 5 && Main.tile[num84, num85].type == 467)
						{
							Tile tile4 = Main.tile[num84, num85];
							if (tile4.frameX % 36 != 0)
							{
								num84--;
							}
							if (tile4.frameY % 36 != 0)
							{
								num85--;
							}
							int number3 = Chest.FindChest(num84, num85);
							WorldGen.KillTile(num84, num85, false, false, false);
							if (!tile4.active())
							{
								NetMessage.TrySendData(34, -1, -1, null, (int)b11, (float)num84, (float)num85, 0f, number3, 0, 0);
							}
						}
						return;
					}
				}
				if (b11 == 0)
				{
					if (num87 == -1)
					{
						WorldGen.KillTile(num84, num85, false, false, false);
						return;
					}
					SoundEngine.PlaySound(0, num84 * 16, num85 * 16, 1, 1f, 0f);
					WorldGen.PlaceChestDirect(num84, num85, 21, num86, num87);
					return;
				}
				else if (b11 == 2)
				{
					if (num87 == -1)
					{
						WorldGen.KillTile(num84, num85, false, false, false);
						return;
					}
					SoundEngine.PlaySound(0, num84 * 16, num85 * 16, 1, 1f, 0f);
					WorldGen.PlaceDresserDirect(num84, num85, 88, num86, num87);
					return;
				}
				else
				{
					if (b11 != 4)
					{
						Chest.DestroyChestDirect(num84, num85, num87);
						WorldGen.KillTile(num84, num85, false, false, false);
						return;
					}
					if (num87 == -1)
					{
						WorldGen.KillTile(num84, num85, false, false, false);
						return;
					}
					SoundEngine.PlaySound(0, num84 * 16, num85 * 16, 1, 1f, 0f);
					WorldGen.PlaceChestDirect(num84, num85, 467, num86, num87);
					return;
				}
				break;
			}
			case 35:
			{
				int num91 = (int)this.reader.ReadByte();
				if (Main.netMode == 2)
				{
					num91 = this.whoAmI;
				}
				int num92 = (int)this.reader.ReadInt16();
				if (num91 != Main.myPlayer || Main.ServerSideCharacter)
				{
					Main.player[num91].HealEffect(num92, true);
				}
				if (Main.netMode == 2)
				{
					NetMessage.TrySendData(35, -1, this.whoAmI, null, num91, (float)num92, 0f, 0f, 0, 0, 0);
					return;
				}
				return;
			}
			case 36:
			{
				int num93 = (int)this.reader.ReadByte();
				if (Main.netMode == 2)
				{
					num93 = this.whoAmI;
				}
				Player player8 = Main.player[num93];
				bool flag22 = player8.zone5[0];
				player8.zone1 = this.reader.ReadByte();
				player8.zone2 = this.reader.ReadByte();
				player8.zone3 = this.reader.ReadByte();
				player8.zone4 = this.reader.ReadByte();
				player8.zone5 = this.reader.ReadByte();
				player8.townNPCs = (int)this.reader.ReadByte();
				if (Main.netMode == 2)
				{
					if (!flag22 && player8.zone5[0])
					{
						NPC.Spawner.SpawnFaelings(player8);
					}
					NetMessage.TrySendData(36, -1, this.whoAmI, null, num93, 0f, 0f, 0f, 0, 0, 0);
					return;
				}
				return;
			}
			case 37:
				Main.ServerHasPassword = true;
				if (Main.netMode != 1)
				{
					return;
				}
				if (Main.autoPass)
				{
					NetMessage.TrySendData(38, -1, -1, null, 0, 0f, 0f, 0f, 0, 0, 0);
					return;
				}
				Netplay.ServerPassword = "";
				Main.menuMode = 31;
				return;
			case 38:
				if (Main.netMode != 2)
				{
					return;
				}
				if (this.reader.ReadString() == Netplay.ServerPassword)
				{
					Netplay.Clients[this.whoAmI].State = 1;
					NetMessage.TrySendData(3, this.whoAmI, -1, null, 0, 0f, 0f, 0f, 0, 0, 0);
					return;
				}
				NetMessage.TrySendData(2, this.whoAmI, -1, Lang.mp[1].ToNetworkText(), 0, 0f, 0f, 0f, 0, 0, 0);
				return;
			case 39:
			{
				int num94 = (int)this.reader.ReadInt16();
				WorldItem worldItem4 = Main.item[num94];
				bool forceAssignToServer = this.reader.ReadBoolean();
				if (Main.netMode == 1)
				{
					if (worldItem4.playerIndexTheItemIsReservedFor != Main.myPlayer)
					{
						return;
					}
					worldItem4.FindOwner(true);
					return;
				}
				else
				{
					if (worldItem4.playerIndexTheItemIsReservedFor != this.whoAmI)
					{
						return;
					}
					worldItem4.timeSinceTheItemHasBeenReservedForSomeone = 0;
					worldItem4.playerIndexTheItemIsReservedFor = 255;
					worldItem4.FindOwner(forceAssignToServer);
					if (worldItem4.playerIndexTheItemIsReservedFor == 255)
					{
						NetMessage.TrySendData(22, -1, this.whoAmI, null, num94, 0f, 0f, 0f, 0, 0, 0);
						return;
					}
					return;
				}
				break;
			}
			case 40:
			{
				int num95 = (int)this.reader.ReadByte();
				if (Main.netMode == 2)
				{
					num95 = this.whoAmI;
				}
				int talkNPC = (int)this.reader.ReadInt16();
				Main.player[num95].SetTalkNPC(talkNPC);
				if (Main.netMode == 2)
				{
					NetMessage.TrySendData(40, -1, this.whoAmI, null, num95, 0f, 0f, 0f, 0, 0, 0);
					return;
				}
				return;
			}
			case 41:
			{
				int num96 = (int)this.reader.ReadByte();
				if (Main.netMode == 2)
				{
					num96 = this.whoAmI;
				}
				Player player9 = Main.player[num96];
				player9.itemRotation = this.reader.ReadSingle();
				player9.itemAnimation = (int)this.reader.ReadInt16();
				player9.itemAnimationMax = (int)this.reader.ReadInt16();
				player9.channel = player9.inventory[player9.selectedItem].channel;
				player9.reuseDelay = player9.inventory[player9.selectedItem].reuseDelay;
				if (Main.netMode == 2)
				{
					NetMessage.TrySendData(41, -1, this.whoAmI, null, num96, 0f, 0f, 0f, 0, 0, 0);
					return;
				}
				return;
			}
			case 42:
			{
				int num97 = (int)this.reader.ReadByte();
				if (Main.netMode == 2)
				{
					num97 = this.whoAmI;
				}
				else if (Main.myPlayer == num97 && !Main.ServerSideCharacter)
				{
					return;
				}
				int statMana = (int)this.reader.ReadInt16();
				int statManaMax = (int)this.reader.ReadInt16();
				Main.player[num97].statMana = statMana;
				Main.player[num97].statManaMax = statManaMax;
				return;
			}
			case 43:
			{
				int num98 = (int)this.reader.ReadByte();
				if (Main.netMode == 2)
				{
					num98 = this.whoAmI;
				}
				int num99 = (int)this.reader.ReadInt16();
				if (num98 != Main.myPlayer)
				{
					Main.player[num98].ManaEffect(num99);
				}
				if (Main.netMode == 2)
				{
					NetMessage.TrySendData(43, -1, this.whoAmI, null, num98, (float)num99, 0f, 0f, 0, 0, 0);
					return;
				}
				return;
			}
			case 45:
			case 157:
			{
				int num100 = (int)this.reader.ReadByte();
				if (Main.netMode == 2)
				{
					num100 = this.whoAmI;
				}
				int num101 = (int)this.reader.ReadByte();
				Player player10 = Main.player[num100];
				int team = player10.team;
				player10.team = num101;
				Color color2 = Main.teamColor[num101];
				if (Main.netMode != 2)
				{
					return;
				}
				NetMessage.TrySendData(45, -1, this.whoAmI, null, num100, 0f, 0f, 0f, 0, 0, 0);
				LocalizedText localizedText2 = Lang.mp[13 + num101];
				if (num101 == 5)
				{
					localizedText2 = Lang.mp[22];
				}
				for (int num102 = 0; num102 < 255; num102++)
				{
					if (num102 == this.whoAmI || (team > 0 && Main.player[num102].team == team) || (num101 > 0 && Main.player[num102].team == num101))
					{
						ChatHelper.SendChatMessageToClient(NetworkText.FromKey(localizedText2.Key, new object[]
						{
							player10.name
						}), color2, num102);
					}
				}
				if (b != 157 || !Main.teamBasedSpawnsSeed)
				{
					return;
				}
				Point zero2 = Point.Zero;
				if (ExtraSpawnPointManager.TryGetExtraSpawnPointForTeam(num101, out zero2))
				{
					RemoteClient.CheckSection(this.whoAmI, zero2.ToWorldCoordinates(8f, 8f), 1);
					NetMessage.SendData(158, num100, -1, null, num100, 0f, 0f, 0f, 0, 0, 0);
					return;
				}
				return;
			}
			case 46:
			{
				if (Main.netMode != 2)
				{
					return;
				}
				int i2 = (int)this.reader.ReadInt16();
				int j2 = (int)this.reader.ReadInt16();
				int num103 = Sign.ReadSign(i2, j2, true);
				if (num103 >= 0)
				{
					NetMessage.TrySendData(47, this.whoAmI, -1, null, num103, (float)this.whoAmI, 0f, 0f, 0, 0, 0);
					return;
				}
				return;
			}
			case 47:
			{
				int num104 = (int)this.reader.ReadInt16();
				int x = (int)this.reader.ReadInt16();
				int y = (int)this.reader.ReadInt16();
				string text = this.reader.ReadString();
				int num105 = (int)this.reader.ReadByte();
				BitsByte bitsByte29 = this.reader.ReadByte();
				if (num104 < 0 || num104 >= 32000)
				{
					return;
				}
				string a = null;
				if (Main.sign[num104] != null)
				{
					a = Main.sign[num104].text;
				}
				Main.sign[num104] = new Sign();
				Main.sign[num104].x = x;
				Main.sign[num104].y = y;
				Sign.TextSign(num104, text);
				if (Main.netMode == 2 && a != text)
				{
					num105 = this.whoAmI;
					NetMessage.TrySendData(47, -1, this.whoAmI, null, num104, (float)num105, 0f, 0f, 0, 0, 0);
				}
				if (Main.netMode == 1 && num105 == Main.myPlayer && Main.sign[num104] != null && !bitsByte29[0])
				{
					Main.LocalPlayer.OpenSign(num104);
					return;
				}
				return;
			}
			case 48:
			{
				int num106 = (int)this.reader.ReadInt16();
				int num107 = (int)this.reader.ReadInt16();
				byte b12 = this.reader.ReadByte();
				byte liquidType = this.reader.ReadByte();
				if (Main.netMode == 2 && Netplay.SpamCheck)
				{
					int num108 = this.whoAmI;
					int num109 = (int)(Main.player[num108].position.X + (float)(Main.player[num108].width / 2));
					int num110 = (int)(Main.player[num108].position.Y + (float)(Main.player[num108].height / 2));
					int num111 = 10;
					int num112 = num109 - num111;
					int num113 = num109 + num111;
					int num114 = num110 - num111;
					int num115 = num110 + num111;
					if (num106 < num112 || num106 > num113 || num107 < num114 || num107 > num115)
					{
						Netplay.Clients[this.whoAmI].SpamWater += 1f;
					}
				}
				if (Main.tile[num106, num107] == null)
				{
					Main.tile[num106, num107] = new Tile();
				}
				Tile obj2 = Main.tile[num106, num107];
				lock (obj2)
				{
					Main.tile[num106, num107].liquid = b12;
					Main.tile[num106, num107].liquidType((int)liquidType);
					if (Main.netMode == 2)
					{
						WorldGen.SquareTileFrame(num106, num107, true);
						if (b12 == 0)
						{
							NetMessage.SendData(48, -1, this.whoAmI, null, num106, (float)num107, 0f, 0f, 0, 0, 0);
						}
					}
					return;
				}
				goto IL_57DD;
			}
			case 49:
				goto IL_57DD;
			case 50:
			{
				int num116 = (int)this.reader.ReadByte();
				if (Main.netMode == 2)
				{
					num116 = this.whoAmI;
				}
				else if (num116 == Main.myPlayer && !Main.ServerSideCharacter)
				{
					return;
				}
				Player player11 = Main.player[num116];
				int num117 = 0;
				int num118;
				while ((num118 = (int)this.reader.ReadUInt16()) > 0)
				{
					player11.buffType[num117] = num118;
					player11.buffTime[num117] = 60;
					num117++;
				}
				Array.Clear(player11.buffType, num117, player11.buffType.Length - num117);
				Array.Clear(player11.buffTime, num117, player11.buffTime.Length - num117);
				if (Main.netMode == 2)
				{
					NetMessage.TrySendData(50, -1, this.whoAmI, null, num116, 0f, 0f, 0f, 0, 0, 0);
					return;
				}
				return;
			}
			case 51:
			{
				byte b13 = this.reader.ReadByte();
				if (Main.netMode == 2)
				{
					b13 = (byte)this.whoAmI;
				}
				byte b14 = this.reader.ReadByte();
				if (b14 == 1)
				{
					NPC.SpawnSkeletron((int)b13, false);
					return;
				}
				if (b14 == 2)
				{
					if (Main.netMode == 2)
					{
						NetMessage.TrySendData(51, -1, this.whoAmI, null, (int)b13, (float)b14, 0f, 0f, 0, 0, 0);
						return;
					}
					SoundEngine.PlaySound(SoundID.Item1, (int)Main.player[(int)b13].position.X, (int)Main.player[(int)b13].position.Y, 0f, 1f);
					return;
				}
				else if (b14 == 3)
				{
					if (Main.netMode == 2)
					{
						Main.Sundialing();
						return;
					}
					return;
				}
				else
				{
					if (b14 == 4)
					{
						Main.npc[(int)b13].BigMimicSpawnSmoke();
						return;
					}
					if (b14 == 5)
					{
						if (Main.netMode == 2)
						{
							NPC npc4 = new NPC();
							npc4.SetDefaults(664, default(NPCSpawnParams));
							Main.BestiaryTracker.Kills.RegisterKill(npc4);
							return;
						}
						return;
					}
					else if (b14 == 6)
					{
						if (Main.netMode == 2)
						{
							Main.Moondialing();
							return;
						}
						return;
					}
					else
					{
						if (b14 != 10)
						{
							return;
						}
						NPC.freeCake = false;
						if (Main.netMode == 2)
						{
							NetMessage.TrySendData(51, -1, this.whoAmI, null, 0, (float)b14, 0f, 0f, 0, 0, 0);
							return;
						}
						return;
					}
				}
				break;
			}
			case 52:
			{
				int num119 = (int)this.reader.ReadByte();
				int num120 = (int)this.reader.ReadInt16();
				int num121 = (int)this.reader.ReadInt16();
				if (num119 == 1)
				{
					Chest.Unlock(num120, num121);
					if (Main.netMode == 2)
					{
						NetMessage.TrySendData(52, -1, this.whoAmI, null, 0, (float)num119, (float)num120, (float)num121, 0, 0, 0);
						NetMessage.SendTileSquare(-1, num120, num121, 2, TileChangeType.None);
					}
				}
				if (num119 == 2)
				{
					WorldGen.UnlockDoor(num120, num121);
					if (Main.netMode == 2)
					{
						NetMessage.TrySendData(52, -1, this.whoAmI, null, 0, (float)num119, (float)num120, (float)num121, 0, 0, 0);
						NetMessage.SendTileSquare(-1, num120, num121, 2, TileChangeType.None);
					}
				}
				if (num119 != 3)
				{
					return;
				}
				Chest.Lock(num120, num121);
				if (Main.netMode == 2)
				{
					NetMessage.TrySendData(52, -1, this.whoAmI, null, 0, (float)num119, (float)num120, (float)num121, 0, 0, 0);
					NetMessage.SendTileSquare(-1, num120, num121, 2, TileChangeType.None);
					return;
				}
				return;
			}
			case 53:
			{
				int num122 = (int)this.reader.ReadInt16();
				int type6 = (int)this.reader.ReadUInt16();
				int time = (int)this.reader.ReadInt16();
				Main.npc[num122].AddBuff(type6, time, true);
				if (Main.netMode == 2)
				{
					NetMessage.TrySendData(54, -1, -1, null, num122, 0f, 0f, 0f, 0, 0, 0);
					return;
				}
				return;
			}
			case 54:
			{
				if (Main.netMode != 1)
				{
					return;
				}
				int num123 = (int)this.reader.ReadInt16();
				NPC npc5 = Main.npc[num123];
				int num124 = 0;
				int num125;
				while ((num125 = (int)this.reader.ReadUInt16()) > 0)
				{
					npc5.buffType[num124] = num125;
					npc5.buffTime[num124] = (int)this.reader.ReadUInt16();
					num124++;
				}
				Array.Clear(npc5.buffType, num124, npc5.buffType.Length - num124);
				Array.Clear(npc5.buffTime, num124, npc5.buffTime.Length - num124);
				return;
			}
			case 55:
			{
				int num126 = (int)this.reader.ReadByte();
				int num127 = (int)this.reader.ReadUInt16();
				int num128 = this.reader.ReadInt32();
				if (Main.netMode == 2 && (!Main.player[num126].hostile || !Main.player[this.whoAmI].hostile || !Main.pvpBuff[num127]))
				{
					return;
				}
				if (Main.netMode == 1 && num126 != Main.myPlayer)
				{
					return;
				}
				if (Main.netMode == 2)
				{
					NetMessage.TrySendData(55, num126, -1, null, num126, (float)num127, (float)num128, 0f, 0, 0, 0);
					return;
				}
				Main.player[num126].AddBuff(num127, num128, true);
				return;
			}
			case 56:
			{
				int num129 = (int)this.reader.ReadInt16();
				if (num129 < 0 || num129 >= Main.maxNPCs)
				{
					return;
				}
				if (Main.netMode == 1)
				{
					string givenName = this.reader.ReadString();
					Main.npc[num129].GivenName = givenName;
					int townNpcVariationIndex = this.reader.ReadInt32();
					Main.npc[num129].townNpcVariationIndex = townNpcVariationIndex;
					return;
				}
				if (Main.netMode == 2)
				{
					NetMessage.TrySendData(56, this.whoAmI, -1, null, num129, 0f, 0f, 0f, 0, 0, 0);
					return;
				}
				return;
			}
			case 57:
				if (Main.netMode != 1)
				{
					return;
				}
				WorldGen.tGood = this.reader.ReadByte();
				WorldGen.tEvil = this.reader.ReadByte();
				WorldGen.tBlood = this.reader.ReadByte();
				return;
			case 58:
			{
				int num130 = (int)this.reader.ReadByte();
				if (Main.netMode == 2)
				{
					num130 = this.whoAmI;
				}
				float num131 = this.reader.ReadSingle();
				if (Main.netMode == 2)
				{
					NetMessage.TrySendData(58, -1, this.whoAmI, null, this.whoAmI, num131, 0f, 0f, 0, 0, 0);
					return;
				}
				Player player12 = Main.player[num130];
				int type7 = player12.inventory[player12.selectedItem].type;
				if (type7 == 4372 || type7 == 4057 || type7 == 4715)
				{
					player12.PlayGuitarChord(num131);
					return;
				}
				if (type7 == 4673)
				{
					player12.PlayDrums(num131);
					return;
				}
				Main.musicPitch = num131;
				LegacySoundStyle type8 = SoundID.Item26;
				if (type7 == 507)
				{
					type8 = SoundID.Item35;
				}
				if (type7 == 1305)
				{
					type8 = SoundID.Item47;
				}
				SoundEngine.PlaySound(type8, player12.position, 0f, 1f);
				return;
			}
			case 59:
			{
				int num132 = (int)this.reader.ReadInt16();
				int num133 = (int)this.reader.ReadInt16();
				Wiring.SetCurrentUser(this.whoAmI);
				Wiring.HitSwitch(num132, num133);
				Wiring.SetCurrentUser(-1);
				if (Main.netMode == 2)
				{
					NetMessage.TrySendData(59, -1, this.whoAmI, null, num132, (float)num133, 0f, 0f, 0, 0, 0);
					return;
				}
				return;
			}
			case 60:
			{
				int num134 = (int)this.reader.ReadInt16();
				int num135 = (int)this.reader.ReadInt16();
				int num136 = (int)this.reader.ReadInt16();
				byte b15 = this.reader.ReadByte();
				if (num134 >= Main.maxNPCs)
				{
					NetMessage.BootPlayer(this.whoAmI, NetworkText.FromKey("Net.CheatingInvalid", new object[0]));
					return;
				}
				NPC npc6 = Main.npc[num134];
				bool isLikeATownNPC = npc6.isLikeATownNPC;
				if (Main.netMode == 1)
				{
					npc6.homeless = (b15 == 1);
					npc6.homeTileX = num135;
					npc6.homeTileY = num136;
				}
				if (!isLikeATownNPC)
				{
					return;
				}
				if (Main.netMode == 1)
				{
					if (b15 == 1)
					{
						WorldGen.TownManager.KickOut(npc6.type);
						return;
					}
					if (b15 == 2)
					{
						WorldGen.TownManager.SetRoom(npc6.type, num135, num136);
						return;
					}
					return;
				}
				else
				{
					if (b15 == 1)
					{
						WorldGen.kickOut(num134);
						return;
					}
					WorldGen.moveRoom(num135, num136, num134);
					return;
				}
				break;
			}
			case 61:
			{
				int num137 = (int)this.reader.ReadInt16();
				int num138 = (int)this.reader.ReadInt16();
				if (Main.netMode != 2)
				{
					return;
				}
				if (num138 >= 0 && num138 < (int)NPCID.Count && NPCID.Sets.MPAllowedEnemies[num138])
				{
					if (!NPC.AnyNPCs(num138))
					{
						NPC.SpawnOnPlayer(num137, num138, 0f, 0f, 0f, 0f);
						return;
					}
					return;
				}
				else if (num138 == -4)
				{
					if (!Main.dayTime && !DD2Event.Ongoing)
					{
						ChatHelper.BroadcastChatMessage(NetworkText.FromKey(Lang.misc[31].Key, new object[0]), ChatColors.World, -1);
						Main.startPumpkinMoon();
						NetMessage.TrySendData(7, -1, -1, null, 0, 0f, 0f, 0f, 0, 0, 0);
						NetMessage.TrySendData(78, -1, -1, null, 0, 1f, 2f, 1f, 0, 0, 0);
						return;
					}
					return;
				}
				else if (num138 == -5)
				{
					if (!Main.dayTime && !DD2Event.Ongoing)
					{
						ChatHelper.BroadcastChatMessage(NetworkText.FromKey(Lang.misc[34].Key, new object[0]), ChatColors.World, -1);
						Main.startSnowMoon();
						NetMessage.TrySendData(7, -1, -1, null, 0, 0f, 0f, 0f, 0, 0, 0);
						NetMessage.TrySendData(78, -1, -1, null, 0, 1f, 1f, 1f, 0, 0, 0);
						return;
					}
					return;
				}
				else if (num138 == -6)
				{
					if (Main.dayTime && !Main.eclipse)
					{
						if (Main.remixWorld)
						{
							ChatHelper.BroadcastChatMessage(NetworkText.FromKey(Lang.misc[106].Key, new object[0]), ChatColors.World, -1);
						}
						else
						{
							ChatHelper.BroadcastChatMessage(NetworkText.FromKey(Lang.misc[20].Key, new object[0]), ChatColors.World, -1);
						}
						Main.eclipse = true;
						NetMessage.TrySendData(7, -1, -1, null, 0, 0f, 0f, 0f, 0, 0, 0);
						return;
					}
					return;
				}
				else
				{
					if (num138 == -7)
					{
						Main.invasionDelay = 0;
						Main.StartInvasion(4);
						NetMessage.TrySendData(7, -1, -1, null, 0, 0f, 0f, 0f, 0, 0, 0);
						NetMessage.TrySendData(78, -1, -1, null, 0, 1f, (float)(Main.invasionType + 3), 0f, 0, 0, 0);
						return;
					}
					if (num138 == -8)
					{
						if (NPC.downedGolemBoss && Main.hardMode && !NPC.AnyDanger(false, false, false) && !NPC.AnyoneNearCultists())
						{
							WorldGen.StartImpendingDoom(720);
							NetMessage.TrySendData(7, -1, -1, null, 0, 0f, 0f, 0f, 0, 0, 0);
							return;
						}
						return;
					}
					else if (num138 == -10)
					{
						if (!Main.dayTime && !Main.bloodMoon)
						{
							ChatHelper.BroadcastChatMessage(NetworkText.FromKey(Lang.misc[8].Key, new object[0]), ChatColors.World, -1);
							Main.bloodMoon = true;
							if (Main.GetMoonPhase() == MoonPhase.Empty)
							{
								Main.moonPhase = 5;
							}
							AchievementsHelper.NotifyProgressionEvent(4);
							NetMessage.TrySendData(7, -1, -1, null, 0, 0f, 0f, 0f, 0, 0, 0);
							return;
						}
						return;
					}
					else
					{
						if (num138 == -11)
						{
							ChatHelper.BroadcastChatMessage(NetworkText.FromKey("Misc.CombatBookUsed", new object[0]), ChatColors.World, -1);
							NPC.combatBookWasUsed = true;
							NetMessage.TrySendData(7, -1, -1, null, 0, 0f, 0f, 0f, 0, 0, 0);
							return;
						}
						if (num138 == -12)
						{
							NPC.UnlockOrExchangePet(ref NPC.boughtCat, 637, "Misc.LicenseCatUsed", num138);
							return;
						}
						if (num138 == -13)
						{
							NPC.UnlockOrExchangePet(ref NPC.boughtDog, 638, "Misc.LicenseDogUsed", num138);
							return;
						}
						if (num138 == -14)
						{
							NPC.UnlockOrExchangePet(ref NPC.boughtBunny, 656, "Misc.LicenseBunnyUsed", num138);
							return;
						}
						if (num138 == -15)
						{
							NPC.UnlockOrExchangePet(ref NPC.unlockedSlimeBlueSpawn, 670, "Misc.LicenseSlimeUsed", num138);
							return;
						}
						if (num138 == -16)
						{
							NPC.SpawnMechQueen(num137);
							return;
						}
						if (num138 == -17)
						{
							ChatHelper.BroadcastChatMessage(NetworkText.FromKey("Misc.CombatBookVolumeTwoUsed", new object[0]), ChatColors.World, -1);
							NPC.combatBookVolumeTwoWasUsed = true;
							NetMessage.TrySendData(7, -1, -1, null, 0, 0f, 0f, 0f, 0, 0, 0);
							return;
						}
						if (num138 == -18)
						{
							ChatHelper.BroadcastChatMessage(NetworkText.FromKey("Misc.PeddlersSatchelUsed", new object[0]), ChatColors.World, -1);
							NPC.peddlersSatchelWasUsed = true;
							NetMessage.TrySendData(7, -1, -1, null, 0, 0f, 0f, 0f, 0, 0, 0);
							return;
						}
						if (num138 == -19)
						{
							Main.StartSlimeRain(true);
							return;
						}
						if (num138 < 0)
						{
							int num139 = 1;
							if (num138 > (int)(-(int)InvasionID.Count))
							{
								num139 = -num138;
							}
							if (num139 > 0 && Main.invasionType == 0)
							{
								Main.invasionDelay = 0;
								Main.StartInvasion(num139);
							}
							NetMessage.TrySendData(7, -1, -1, null, 0, 0f, 0f, 0f, 0, 0, 0);
							NetMessage.TrySendData(78, -1, -1, null, 0, 1f, (float)(Main.invasionType + 3), 0f, 0, 0, 0);
							return;
						}
						return;
					}
				}
				break;
			}
			case 62:
			{
				int num140 = (int)this.reader.ReadByte();
				int num141 = (int)this.reader.ReadByte();
				if (Main.netMode == 2)
				{
					num140 = this.whoAmI;
				}
				if (num141 == 1)
				{
					Main.player[num140].NinjaDodge();
				}
				if (num141 == 2)
				{
					Main.player[num140].ShadowDodge();
				}
				if (num141 == 4)
				{
					Main.player[num140].BrainOfConfusionDodge();
				}
				if (num141 == 5)
				{
					Main.player[num140].DoMysticSashDodge();
				}
				if (Main.netMode == 2)
				{
					NetMessage.TrySendData(62, -1, this.whoAmI, null, num140, (float)num141, 0f, 0f, 0, 0, 0);
					return;
				}
				return;
			}
			case 63:
			{
				int num142 = (int)this.reader.ReadInt16();
				int num143 = (int)this.reader.ReadInt16();
				byte b16 = this.reader.ReadByte();
				byte b17 = this.reader.ReadByte();
				if (b17 == 0)
				{
					WorldGen.paintTile(num142, num143, b16, false, true);
				}
				else
				{
					WorldGen.paintCoatTile(num142, num143, b16, false, true);
				}
				if (Main.netMode == 2)
				{
					NetMessage.TrySendData(63, -1, this.whoAmI, null, num142, (float)num143, (float)b16, (float)b17, 0, 0, 0);
					return;
				}
				return;
			}
			case 64:
			{
				int num144 = (int)this.reader.ReadInt16();
				int num145 = (int)this.reader.ReadInt16();
				byte b18 = this.reader.ReadByte();
				byte b19 = this.reader.ReadByte();
				if (b19 == 0)
				{
					WorldGen.paintWall(num144, num145, b18, false, true);
				}
				else
				{
					WorldGen.paintCoatWall(num144, num145, b18, false, true);
				}
				if (Main.netMode == 2)
				{
					NetMessage.TrySendData(64, -1, this.whoAmI, null, num144, (float)num145, (float)b18, (float)b19, 0, 0, 0);
					return;
				}
				return;
			}
			case 65:
			{
				BitsByte bitsByte30 = this.reader.ReadByte();
				int num146 = (int)this.reader.ReadInt16();
				if (Main.netMode == 2)
				{
					num146 = this.whoAmI;
				}
				Vector2 vector5 = this.reader.ReadVector2();
				int num147 = (int)this.reader.ReadByte();
				int num148 = 0;
				if (bitsByte30[0])
				{
					num148++;
				}
				if (bitsByte30[1])
				{
					num148 += 2;
				}
				bool flag23 = false;
				if (bitsByte30[2])
				{
					flag23 = true;
				}
				int num149 = 0;
				if (bitsByte30[3])
				{
					num149 = this.reader.ReadInt32();
				}
				if (flag23)
				{
					vector5 = Main.player[num146].position;
				}
				if (num148 == 0)
				{
					Main.player[num146].Teleport(vector5, num147, num149);
					if (Main.netMode == 2)
					{
						NetMessage.TrySendData(65, -1, this.whoAmI, null, 0, (float)num146, vector5.X, vector5.Y, num147, flag23.ToInt(), num149);
					}
					if (Main.netMode == 1 && num146 == Main.myPlayer)
					{
						NetMessage.TrySendData(65, -1, -1, null, 3, (float)num146, 0f, 0f, 0, 0, 0);
						return;
					}
					return;
				}
				else
				{
					if (num148 == 1)
					{
						Main.npc[num146].Teleport(vector5, num147, num149);
						Main.npc[num146].netOffset *= 0f;
						return;
					}
					if (num148 == 2)
					{
						Main.player[num146].Teleport(vector5, num147, num149);
						if (Main.netMode != 2)
						{
							return;
						}
						RemoteClient.CheckSection(this.whoAmI, vector5, 1);
						NetMessage.TrySendData(65, -1, -1, null, 0, (float)num146, vector5.X, vector5.Y, num147, flag23.ToInt(), num149);
						int num150 = -1;
						float num151 = 9999f;
						for (int num152 = 0; num152 < 255; num152++)
						{
							if (Main.player[num152].active && num152 != this.whoAmI)
							{
								Vector2 vector6 = Main.player[num152].position - Main.player[this.whoAmI].position;
								if (vector6.Length() < num151)
								{
									num151 = vector6.Length();
									num150 = num152;
								}
							}
						}
						if (num150 >= 0)
						{
							ChatHelper.BroadcastChatMessage(NetworkText.FromKey("Game.HasTeleportedTo", new object[]
							{
								Main.player[this.whoAmI].name,
								Main.player[num150].name
							}), new Color(250, 250, 0), -1);
							return;
						}
						return;
					}
					else
					{
						if (num148 == 3)
						{
							Invariant.Assert(Main.netMode == 2, "TeleportEntity player ack on client");
							Player player13 = Main.player[num146];
							int unacknowledgedTeleports = player13.unacknowledgedTeleports;
							player13.unacknowledgedTeleports = unacknowledgedTeleports - 1;
							Invariant.Assert(unacknowledgedTeleports >= 0, "TeleportEntity player acks > teleports");
							return;
						}
						return;
					}
				}
				break;
			}
			case 66:
			{
				int num153 = (int)this.reader.ReadByte();
				int num154 = (int)this.reader.ReadInt16();
				if (num154 <= 0)
				{
					return;
				}
				Player player14 = Main.player[num153];
				player14.statLife += num154;
				if (player14.statLife > player14.statLifeMax2)
				{
					player14.statLife = player14.statLifeMax2;
				}
				player14.HealEffect(num154, false);
				if (Main.netMode == 2)
				{
					NetMessage.TrySendData(66, -1, this.whoAmI, null, num153, (float)num154, 0f, 0f, 0, 0, 0);
					return;
				}
				return;
			}
			case 68:
				this.reader.ReadString();
				return;
			case 69:
			{
				int num155 = (int)this.reader.ReadInt16();
				int num156 = (int)this.reader.ReadInt16();
				int num157 = (int)this.reader.ReadInt16();
				if (Main.netMode == 1)
				{
					if (num155 < 0 || num155 >= 8000)
					{
						return;
					}
					Chest chest3 = Main.chest[num155];
					if (chest3 == null)
					{
						chest3 = Chest.CreateWorldChest(num155, num156, num157);
					}
					else if (chest3.x != num156 || chest3.y != num157)
					{
						return;
					}
					chest3.name = this.reader.ReadString();
					return;
				}
				else
				{
					if (num155 < -1 || num155 >= 8000)
					{
						return;
					}
					if (num155 == -1)
					{
						num155 = Chest.FindChest(num156, num157);
						if (num155 == -1)
						{
							return;
						}
					}
					Chest chest4 = Main.chest[num155];
					if (chest4.x != num156 || chest4.y != num157)
					{
						return;
					}
					NetMessage.TrySendData(69, this.whoAmI, -1, null, num155, (float)num156, (float)num157, 0f, 0, 0, 0);
					return;
				}
				break;
			}
			case 70:
			{
				if (Main.netMode != 2)
				{
					return;
				}
				int num158 = (int)this.reader.ReadInt16();
				if (num158 >= 0 && num158 < Main.maxNPCs)
				{
					NPC.CatchNPC(num158, this.whoAmI);
					return;
				}
				return;
			}
			case 71:
			{
				if (Main.netMode != 2)
				{
					return;
				}
				int x2 = this.reader.ReadInt32();
				int y2 = this.reader.ReadInt32();
				int type9 = (int)this.reader.ReadInt16();
				byte style = this.reader.ReadByte();
				NPC.ReleaseNPC(x2, y2, type9, (int)style, this.whoAmI);
				return;
			}
			case 72:
				if (Main.netMode != 1)
				{
					return;
				}
				for (int num159 = 0; num159 < Main.TravelShopMaxSlots; num159++)
				{
					Main.travelShop[num159] = (int)this.reader.ReadInt16();
				}
				return;
			case 73:
				switch (this.reader.ReadByte())
				{
				case 0:
					Main.player[this.whoAmI].TeleportationPotion();
					return;
				case 1:
					Main.player[this.whoAmI].MagicConch();
					return;
				case 2:
					Main.player[this.whoAmI].DemonConch();
					return;
				case 3:
					Main.player[this.whoAmI].Shellphone_Spawn();
					return;
				case 4:
					Main.player[this.whoAmI].PlayerNoSpaceTeleport();
					return;
				default:
					return;
				}
				break;
			case 74:
				if (Main.netMode != 1)
				{
					return;
				}
				Main.anglerQuest = (int)this.reader.ReadByte();
				Main.anglerQuestFinished = this.reader.ReadBoolean();
				return;
			case 75:
			{
				if (Main.netMode != 2)
				{
					return;
				}
				string name2 = Main.player[this.whoAmI].name;
				if (!Main.anglerWhoFinishedToday.Contains(name2))
				{
					Main.anglerWhoFinishedToday.Add(name2);
					return;
				}
				return;
			}
			case 76:
			{
				int num160 = (int)this.reader.ReadByte();
				if (num160 == Main.myPlayer && !Main.ServerSideCharacter)
				{
					return;
				}
				if (Main.netMode == 2)
				{
					num160 = this.whoAmI;
				}
				Player player15 = Main.player[num160];
				player15.anglerQuestsFinished = this.reader.ReadInt32();
				player15.golferScoreAccumulated = this.reader.ReadInt32();
				if (Main.netMode == 2)
				{
					NetMessage.TrySendData(76, -1, this.whoAmI, null, num160, 0f, 0f, 0f, 0, 0, 0);
					return;
				}
				return;
			}
			case 77:
			{
				int type10 = (int)this.reader.ReadInt16();
				ushort tileType = this.reader.ReadUInt16();
				short x3 = this.reader.ReadInt16();
				short y3 = this.reader.ReadInt16();
				Animation.NewTemporaryAnimation(type10, tileType, (int)x3, (int)y3);
				return;
			}
			case 78:
				if (Main.netMode != 1)
				{
					return;
				}
				Main.ReportInvasionProgress(this.reader.ReadInt32(), this.reader.ReadInt32(), (int)this.reader.ReadSByte(), (int)this.reader.ReadSByte());
				return;
			case 79:
			{
				int x4 = (int)this.reader.ReadInt16();
				int y4 = (int)this.reader.ReadInt16();
				short type11 = this.reader.ReadInt16();
				int style2 = (int)this.reader.ReadInt16();
				int num161 = (int)this.reader.ReadByte();
				int random = (int)this.reader.ReadSByte();
				int direction;
				if (this.reader.ReadBoolean())
				{
					direction = 1;
				}
				else
				{
					direction = -1;
				}
				if (Main.netMode == 2)
				{
					Netplay.Clients[this.whoAmI].SpamAddBlock += 1f;
					if (!WorldGen.InWorld(x4, y4, 10) || !Netplay.Clients[this.whoAmI].TileSections[Netplay.GetSectionX(x4), Netplay.GetSectionY(y4)])
					{
						return;
					}
				}
				WorldGen.PlaceObject(x4, y4, (int)type11, false, style2, num161, random, direction);
				if (Main.netMode == 2)
				{
					NetMessage.SendObjectPlacement(this.whoAmI, x4, y4, (int)type11, style2, num161, random, direction);
					return;
				}
				return;
			}
			case 80:
			{
				if (Main.netMode != 1)
				{
					return;
				}
				int num162 = (int)this.reader.ReadByte();
				int num163 = (int)this.reader.ReadInt16();
				if (num163 >= -3 && num163 < 8000)
				{
					Main.player[num162].chest = num163;
					return;
				}
				return;
			}
			case 81:
			{
				if (Main.netMode != 1)
				{
					return;
				}
				int x5 = (int)this.reader.ReadSingle();
				int y5 = (int)this.reader.ReadSingle();
				Color color3 = this.reader.ReadRGB();
				int amount = this.reader.ReadInt32();
				CombatText.NewText(new Rectangle(x5, y5, 0, 0), color3, amount, false, false);
				return;
			}
			case 82:
				NetManager.Instance.Read(this.reader, this.whoAmI, length);
				return;
			case 84:
			{
				int num164 = (int)this.reader.ReadByte();
				if (Main.netMode == 2)
				{
					num164 = this.whoAmI;
				}
				float stealth = this.reader.ReadSingle();
				Main.player[num164].stealth = stealth;
				if (Main.netMode == 2)
				{
					NetMessage.TrySendData(84, -1, this.whoAmI, null, num164, 0f, 0f, 0f, 0, 0, 0);
					return;
				}
				return;
			}
			case 85:
				if (Main.netMode == 2 && this.whoAmI < 255)
				{
					Player player16 = Main.player[this.whoAmI];
					QuickStacking.SourceInventory inventory = QuickStacking.ReadNetInventory(player16, this.reader);
					bool smartStack = this.reader.ReadBoolean();
					QuickStacking.QuickStackToNearbyChests(player16, inventory, smartStack);
					return;
				}
				if (Main.netMode == 1)
				{
					QuickStacking.IndicateBlockedChests(Main.LocalPlayer, QuickStacking.ReadBlockedChestList(this.reader));
					return;
				}
				return;
			case 86:
			{
				if (Main.netMode != 1)
				{
					return;
				}
				int id = this.reader.ReadInt32();
				if (this.reader.ReadBoolean())
				{
					TileEntity tileEntity = TileEntity.Read(this.reader, 329, true);
					tileEntity.ID = id;
					TileEntity.Add(tileEntity);
					return;
				}
				TileEntity entity;
				if (TileEntity.TryGet<TileEntity>(id, out entity))
				{
					TileEntity.Remove(entity, false);
					return;
				}
				return;
			}
			case 87:
			{
				if (Main.netMode != 2)
				{
					return;
				}
				int x6 = (int)this.reader.ReadInt16();
				int y6 = (int)this.reader.ReadInt16();
				int type12 = (int)this.reader.ReadByte();
				if (!WorldGen.InWorld(x6, y6, 0))
				{
					return;
				}
				TileEntity tileEntity2;
				if (TileEntity.TryGetAt<TileEntity>(x6, y6, out tileEntity2))
				{
					return;
				}
				TileEntity.PlaceEntityNet(x6, y6, type12);
				return;
			}
			case 88:
			{
				if (Main.netMode != 1)
				{
					return;
				}
				int num165 = (int)this.reader.ReadInt16();
				if (num165 < 0 || num165 > 400)
				{
					return;
				}
				Item inner = Main.item[num165].inner;
				BitsByte bitsByte31 = this.reader.ReadByte();
				if (bitsByte31[0])
				{
					inner.color.PackedValue = this.reader.ReadUInt32();
				}
				if (bitsByte31[1])
				{
					inner.damage = (int)this.reader.ReadUInt16();
				}
				if (bitsByte31[2])
				{
					inner.knockBack = this.reader.ReadSingle();
				}
				if (bitsByte31[3])
				{
					inner.useAnimation = (int)this.reader.ReadUInt16();
				}
				if (bitsByte31[4])
				{
					inner.useTime = (int)this.reader.ReadUInt16();
				}
				if (bitsByte31[5])
				{
					inner.shoot = (int)this.reader.ReadInt16();
				}
				if (bitsByte31[6])
				{
					inner.shootSpeed = this.reader.ReadSingle();
				}
				if (!bitsByte31[7])
				{
					return;
				}
				bitsByte31 = this.reader.ReadByte();
				if (bitsByte31[2])
				{
					inner.scale = this.reader.ReadSingle();
				}
				if (bitsByte31[3])
				{
					inner.ammo = (int)this.reader.ReadInt16();
				}
				if (bitsByte31[4])
				{
					inner.useAmmo = (int)this.reader.ReadInt16();
				}
				if (bitsByte31[5])
				{
					inner.notAmmo = this.reader.ReadBoolean();
					return;
				}
				return;
			}
			case 89:
			{
				if (Main.netMode != 2)
				{
					return;
				}
				int x7 = (int)this.reader.ReadInt16();
				int y7 = (int)this.reader.ReadInt16();
				int type13 = (int)this.reader.ReadInt16();
				int prefix = (int)this.reader.ReadByte();
				int stack4 = (int)this.reader.ReadInt16();
				using (Item.DefaultAssignNewItemsToPlayer(this.whoAmI))
				{
					TEItemFrame.TryPlacing(x7, y7, type13, prefix, stack4);
					return;
				}
				goto IL_7B20;
			}
			case 91:
				goto IL_7B20;
			case 92:
				goto IL_7D56;
			case 94:
			{
				string text2 = this.reader.ReadString();
				int num166 = this.reader.ReadInt32();
				int num167 = (int)this.reader.ReadSingle();
				this.reader.ReadSingle();
				if (!DebugOptions.enableDebugCommands)
				{
					return;
				}
				if (text2 == "/showdebug")
				{
					DebugOptions.Shared_ReportCommandUsage = (num167 == 1);
					return;
				}
				if (text2 == "/randomizeprojslots")
				{
					DebugOptions.Shared_RandomizeProjectileSlots = (num167 == 1);
					return;
				}
				if (text2 == "/setserverping")
				{
					DebugOptions.Shared_ServerPing = num167;
					DebugNetworkStream.Latency = (uint)(num167 / 2);
					return;
				}
				if (text2 == "/quickload-clientprobe")
				{
					if (Main.netMode == 2)
					{
						NetMessage.SendData(94, -1, this.whoAmI, NetworkText.FromLiteral(text2), this.whoAmI, 0f, 0f, 0f, 0, 0, 0);
						return;
					}
					if (Netplay.ServerIPText == "127.0.0.1")
					{
						NetMessage.SendData(94, -1, -1, NetworkText.FromLiteral("/quickload-clientresp " + QuickLoad.Serialize(new QuickLoad.JoinWorld().WithCurrentState())), num166, 0f, 0f, 0f, 0, 0, 0);
						return;
					}
					return;
				}
				else
				{
					if (!text2.StartsWith("/quickload-clientresp "))
					{
						return;
					}
					if (Main.netMode == 2)
					{
						NetMessage.SendData(94, num166, -1, NetworkText.FromLiteral(text2), 0, 0f, 0f, 0f, 0, 0, 0);
						return;
					}
					QuickLoad.JoinWorld joinWorld = (QuickLoad.JoinWorld)QuickLoad.Deserialize(text2.Substring("/quickload-clientresp ".Length));
					QuickLoad quickLoad;
					if (QuickLoad.TryRead(out quickLoad) && quickLoad is QuickLoad.JoinWorld)
					{
						QuickLoad.JoinWorld joinWorld2 = (QuickLoad.JoinWorld)quickLoad;
						joinWorld2.ExtraClients.Add(joinWorld);
						QuickLoad.Set(joinWorld2);
						ChatHelper.DisplayMessage(NetworkText.FromLiteral("/quickload added " + Path.GetFileName(joinWorld.PlayerPath)), new Color(250, 250, 0), byte.MaxValue);
						return;
					}
					return;
				}
				break;
			}
			case 95:
			{
				ushort num168 = this.reader.ReadUInt16();
				int num169 = (int)this.reader.ReadByte();
				if (Main.netMode != 2)
				{
					return;
				}
				for (int num170 = 0; num170 < 1000; num170++)
				{
					if (Main.projectile[num170].owner == (int)num168 && Main.projectile[num170].active && Main.projectile[num170].type == 602 && Main.projectile[num170].ai[1] == (float)num169)
					{
						Main.projectile[num170].Kill();
						NetMessage.TrySendData(29, -1, -1, null, Main.projectile[num170].key, 0f, 0f, 0f, 0, 0, 0);
						return;
					}
				}
				return;
			}
			case 96:
			{
				int num171 = (int)this.reader.ReadByte();
				if (Main.netMode == 2)
				{
					num171 = this.whoAmI;
				}
				Player player17 = Main.player[num171];
				int num172 = (int)this.reader.ReadInt16();
				Vector2 vector7 = this.reader.ReadVector2();
				Vector2 velocity5 = this.reader.ReadVector2();
				int lastPortalColorIndex = num172 + ((num172 % 2 == 0) ? 1 : -1);
				player17.lastPortalColorIndex = lastPortalColorIndex;
				player17.Teleport(vector7, 4, num172);
				player17.velocity = velocity5;
				if (Main.netMode == 2)
				{
					NetMessage.SendData(96, -1, num171, null, num171, vector7.X, vector7.Y, (float)num172, 0, 0, 0);
					return;
				}
				return;
			}
			case 97:
				if (Main.netMode != 1)
				{
					return;
				}
				AchievementsHelper.NotifyNPCKilledDirect(Main.player[Main.myPlayer], (int)this.reader.ReadInt16());
				return;
			case 98:
				if (Main.netMode != 1)
				{
					return;
				}
				AchievementsHelper.NotifyProgressionEvent((int)this.reader.ReadInt16());
				return;
			case 99:
			{
				int num173 = (int)this.reader.ReadByte();
				if (Main.netMode == 2)
				{
					num173 = this.whoAmI;
				}
				Main.player[num173].MinionRestTargetPoint = this.reader.ReadVector2();
				if (Main.netMode == 2)
				{
					NetMessage.TrySendData(99, -1, this.whoAmI, null, num173, 0f, 0f, 0f, 0, 0, 0);
					return;
				}
				return;
			}
			case 100:
			{
				int num174 = (int)this.reader.ReadUInt16();
				NPC npc7 = Main.npc[num174];
				int num175 = (int)this.reader.ReadInt16();
				Vector2 newPos = this.reader.ReadVector2();
				Vector2 velocity6 = this.reader.ReadVector2();
				int lastPortalColorIndex2 = num175 + ((num175 % 2 == 0) ? 1 : -1);
				npc7.lastPortalColorIndex = lastPortalColorIndex2;
				npc7.Teleport(newPos, 4, num175);
				npc7.velocity = velocity6;
				npc7.netOffset *= 0f;
				return;
			}
			case 101:
				if (Main.netMode == 2)
				{
					return;
				}
				NPC.ShieldStrengthTowerSolar = (int)this.reader.ReadUInt16();
				NPC.ShieldStrengthTowerVortex = (int)this.reader.ReadUInt16();
				NPC.ShieldStrengthTowerNebula = (int)this.reader.ReadUInt16();
				NPC.ShieldStrengthTowerStardust = (int)this.reader.ReadUInt16();
				if (NPC.ShieldStrengthTowerSolar < 0)
				{
					NPC.ShieldStrengthTowerSolar = 0;
				}
				if (NPC.ShieldStrengthTowerVortex < 0)
				{
					NPC.ShieldStrengthTowerVortex = 0;
				}
				if (NPC.ShieldStrengthTowerNebula < 0)
				{
					NPC.ShieldStrengthTowerNebula = 0;
				}
				if (NPC.ShieldStrengthTowerStardust < 0)
				{
					NPC.ShieldStrengthTowerStardust = 0;
				}
				if (NPC.ShieldStrengthTowerSolar > NPC.LunarShieldPowerMax)
				{
					NPC.ShieldStrengthTowerSolar = NPC.LunarShieldPowerMax;
				}
				if (NPC.ShieldStrengthTowerVortex > NPC.LunarShieldPowerMax)
				{
					NPC.ShieldStrengthTowerVortex = NPC.LunarShieldPowerMax;
				}
				if (NPC.ShieldStrengthTowerNebula > NPC.LunarShieldPowerMax)
				{
					NPC.ShieldStrengthTowerNebula = NPC.LunarShieldPowerMax;
				}
				if (NPC.ShieldStrengthTowerStardust > NPC.LunarShieldPowerMax)
				{
					NPC.ShieldStrengthTowerStardust = NPC.LunarShieldPowerMax;
					return;
				}
				return;
			case 102:
			{
				int num176 = (int)this.reader.ReadByte();
				ushort num177 = this.reader.ReadUInt16();
				Vector2 vector8 = this.reader.ReadVector2();
				if (Main.netMode == 2)
				{
					num176 = this.whoAmI;
					NetMessage.TrySendData(102, -1, -1, null, num176, (float)num177, vector8.X, vector8.Y, 0, 0, 0);
					return;
				}
				Player player18 = Main.player[num176];
				for (int num178 = 0; num178 < 255; num178++)
				{
					Player player19 = Main.player[num178];
					if (player19.active && !player19.dead && (player18.team == 0 || player18.team == player19.team) && player19.Distance(vector8) < 700f)
					{
						Vector2 value4 = player18.Center - player19.Center;
						Vector2 vector9 = Vector2.Normalize(value4);
						if (!vector9.HasNaNs())
						{
							int type14 = 90;
							float num179 = 0f;
							float num180 = 0.20943952f;
							Vector2 spinningpoint = new Vector2(0f, -8f);
							Vector2 value5 = new Vector2(-3f);
							float num181 = 0f;
							float num182 = 0.005f;
							if (num177 != 173)
							{
								if (num177 != 176)
								{
									if (num177 == 179)
									{
										type14 = 86;
									}
								}
								else
								{
									type14 = 88;
								}
							}
							else
							{
								type14 = 90;
							}
							int num183 = 0;
							while ((float)num183 < value4.Length() / 6f)
							{
								Vector2 position3 = player19.Center + 6f * (float)num183 * vector9 + spinningpoint.RotatedBy((double)num179, default(Vector2)) + value5;
								num179 += num180;
								int num184 = Dust.NewDust(position3, 6, 6, type14, 0f, 0f, 100, default(Color), 1.5f);
								Main.dust[num184].noGravity = true;
								Main.dust[num184].velocity = Vector2.Zero;
								num181 = (Main.dust[num184].fadeIn = num181 + num182);
								Main.dust[num184].velocity += vector9 * 1.5f;
								num183++;
							}
						}
						player19.NebulaLevelup((int)num177);
					}
				}
				return;
			}
			case 103:
				if (Main.netMode == 1)
				{
					NPC.MaxMoonLordCountdown = this.reader.ReadInt32();
					NPC.MoonLordCountdown = this.reader.ReadInt32();
					return;
				}
				return;
			case 104:
			{
				if (Main.netMode != 1 || Main.npcShop <= 0)
				{
					return;
				}
				Item[] item3 = Main.instance.shop[Main.npcShop].item;
				int num185 = (int)this.reader.ReadByte();
				int type15 = (int)this.reader.ReadInt16();
				int stack5 = (int)this.reader.ReadInt16();
				int prefixWeWant3 = (int)this.reader.ReadByte();
				int value6 = this.reader.ReadInt32();
				BitsByte bitsByte32 = this.reader.ReadByte();
				if (num185 < item3.Length)
				{
					item3[num185] = new Item();
					item3[num185].SetDefaults(type15, null);
					item3[num185].stack = stack5;
					item3[num185].Prefix(prefixWeWant3);
					item3[num185].value = value6;
					item3[num185].buyOnce = bitsByte32[0];
					return;
				}
				return;
			}
			case 105:
			{
				if (Main.netMode == 1)
				{
					return;
				}
				int i3 = (int)this.reader.ReadInt16();
				int j3 = (int)this.reader.ReadInt16();
				bool on = this.reader.ReadBoolean();
				WorldGen.ToggleGemLock(i3, j3, on);
				return;
			}
			case 106:
			{
				if (Main.netMode != 1)
				{
					return;
				}
				HalfVector2 halfVector = default(HalfVector2);
				halfVector.PackedValue = this.reader.ReadUInt32();
				Utils.PoofOfSmoke(halfVector.ToVector2());
				return;
			}
			case 107:
			{
				if (Main.netMode != 1)
				{
					return;
				}
				Color c = this.reader.ReadRGB();
				string text3 = NetworkText.Deserialize(this.reader).ToString();
				int widthLimit = (int)this.reader.ReadInt16();
				Main.NewTextMultiline(text3, false, c, widthLimit);
				return;
			}
			case 108:
			{
				if (Main.netMode != 1)
				{
					return;
				}
				int damage2 = (int)this.reader.ReadInt16();
				float knockBack2 = this.reader.ReadSingle();
				int x8 = (int)this.reader.ReadInt16();
				int y8 = (int)this.reader.ReadInt16();
				int angle = (int)this.reader.ReadInt16();
				int ammo = (int)this.reader.ReadInt16();
				int num186 = (int)this.reader.ReadByte();
				if (num186 != Main.myPlayer)
				{
					return;
				}
				WorldGen.ShootFromCannon(x8, y8, angle, ammo, damage2, knockBack2, num186, true);
				return;
			}
			case 109:
			{
				if (Main.netMode != 2)
				{
					return;
				}
				int x9 = (int)this.reader.ReadInt16();
				int y9 = (int)this.reader.ReadInt16();
				int x10 = (int)this.reader.ReadInt16();
				int y10 = (int)this.reader.ReadInt16();
				WiresUI.Settings.MultiToolMode toolMode = (WiresUI.Settings.MultiToolMode)this.reader.ReadByte();
				int num187 = this.whoAmI;
				WiresUI.Settings.MultiToolMode toolMode2 = WiresUI.Settings.ToolMode;
				WiresUI.Settings.ToolMode = toolMode;
				Wiring.MassWireOperation(new Point(x9, y9), new Point(x10, y10), Main.player[num187]);
				WiresUI.Settings.ToolMode = toolMode2;
				return;
			}
			case 110:
			{
				if (Main.netMode != 1)
				{
					return;
				}
				int type16 = (int)this.reader.ReadInt16();
				int num188 = (int)this.reader.ReadInt16();
				int num189 = (int)this.reader.ReadByte();
				if (num189 != Main.myPlayer)
				{
					return;
				}
				Player player20 = Main.player[num189];
				for (int num190 = 0; num190 < num188; num190++)
				{
					player20.ConsumeItem(type16, false, false);
				}
				player20.wireOperationsCooldown = 0;
				return;
			}
			case 111:
				if (Main.netMode != 2)
				{
					return;
				}
				BirthdayParty.ToggleManualParty();
				return;
			case 112:
			{
				int num191 = (int)this.reader.ReadByte();
				int num192 = this.reader.ReadInt32();
				int num193 = this.reader.ReadInt32();
				int num194 = (int)this.reader.ReadByte();
				int num195 = (int)this.reader.ReadInt16();
				bool flag24 = this.reader.ReadByte() == 1;
				if (num191 == 1)
				{
					if (Main.netMode == 1)
					{
						WorldGen.TreeGrowFX(num192, num193, num194, num195, flag24);
					}
					if (Main.netMode == 2)
					{
						NetMessage.TrySendData((int)b, -1, -1, null, num191, (float)num192, (float)num193, (float)num194, num195, flag24 ? 1 : 0, 0);
						return;
					}
					return;
				}
				else
				{
					if (num191 == 2)
					{
						NPC.FairyEffects(new Vector2((float)num192, (float)num193), num195);
						return;
					}
					return;
				}
				break;
			}
			case 113:
			{
				int x11 = (int)this.reader.ReadInt16();
				int y11 = (int)this.reader.ReadInt16();
				if (Main.netMode == 2 && !Main.snowMoon && !Main.pumpkinMoon)
				{
					if (DD2Event.WouldFailSpawningHere(x11, y11))
					{
						DD2Event.FailureMessage(this.whoAmI);
					}
					DD2Event.SummonCrystal(x11, y11, this.whoAmI);
					return;
				}
				return;
			}
			case 114:
				if (Main.netMode != 1)
				{
					return;
				}
				DD2Event.WipeEntities();
				return;
			case 115:
			{
				int num196 = (int)this.reader.ReadByte();
				if (Main.netMode == 2)
				{
					num196 = this.whoAmI;
				}
				Main.player[num196].MinionAttackTargetNPC = (int)this.reader.ReadInt16();
				if (Main.netMode == 2)
				{
					NetMessage.TrySendData(115, -1, this.whoAmI, null, num196, 0f, 0f, 0f, 0, 0, 0);
					return;
				}
				return;
			}
			case 116:
				if (Main.netMode != 1)
				{
					return;
				}
				DD2Event.TimeLeftBetweenWaves = this.reader.ReadInt32();
				return;
			case 117:
			{
				int num197 = (int)this.reader.ReadByte();
				if (Main.netMode == 2 && this.whoAmI != num197 && (!Main.player[num197].hostile || !Main.player[this.whoAmI].hostile))
				{
					return;
				}
				PlayerDeathReason playerDeathReason = PlayerDeathReason.FromReader(this.reader);
				int damage3 = (int)this.reader.ReadInt16();
				int num198 = (int)(this.reader.ReadByte() - 1);
				BitsByte bitsByte33 = this.reader.ReadByte();
				bool flag25 = bitsByte33[0];
				bool pvp = bitsByte33[1];
				bool dodgeable = bitsByte33[2];
				int num199 = (int)this.reader.ReadSByte();
				Main.player[num197].Hurt(playerDeathReason, damage3, num198, pvp, true, flag25, num199, dodgeable);
				if (Main.netMode == 2)
				{
					NetMessage.SendPlayerHurt(num197, playerDeathReason, damage3, num198, flag25, pvp, num199, dodgeable, -1, this.whoAmI);
					return;
				}
				return;
			}
			case 118:
			{
				int num200 = (int)this.reader.ReadByte();
				if (Main.netMode == 2)
				{
					num200 = this.whoAmI;
				}
				PlayerDeathReason playerDeathReason2 = PlayerDeathReason.FromReader(this.reader);
				int num201 = (int)this.reader.ReadInt16();
				int num202 = (int)(this.reader.ReadByte() - 1);
				bool pvp2 = this.reader.ReadByte()[0];
				Main.player[num200].KillMe(playerDeathReason2, (double)num201, num202, pvp2);
				if (Main.netMode == 2)
				{
					NetMessage.SendPlayerDeath(num200, playerDeathReason2, num201, num202, pvp2, -1, this.whoAmI);
					return;
				}
				return;
			}
			case 119:
			{
				if (Main.netMode != 1)
				{
					return;
				}
				int x12 = (int)this.reader.ReadSingle();
				int y12 = (int)this.reader.ReadSingle();
				Color color4 = this.reader.ReadRGB();
				NetworkText networkText2 = NetworkText.Deserialize(this.reader);
				CombatText.NewText(new Rectangle(x12, y12, 0, 0), color4, networkText2.ToString(), false, false);
				return;
			}
			case 120:
			{
				int num203 = (int)this.reader.ReadByte();
				if (Main.netMode == 2)
				{
					num203 = this.whoAmI;
				}
				int num204 = (int)this.reader.ReadByte();
				if (num204 >= 0 && num204 < EmoteID.Count && Main.netMode == 2)
				{
					EmoteBubble.NewBubble(num204, new WorldUIAnchor(Main.player[num203]), 360);
					EmoteBubble.CheckForNPCsToReactToEmoteBubble(num204, Main.player[num203]);
					return;
				}
				return;
			}
			case 121:
			{
				int num205 = (int)this.reader.ReadByte();
				if (Main.netMode == 2)
				{
					num205 = this.whoAmI;
				}
				int num206 = this.reader.ReadInt32();
				int num207 = (int)this.reader.ReadByte();
				int num208 = (int)this.reader.ReadByte();
				TEDisplayDoll tedisplayDoll;
				if (!TileEntity.TryGet<TEDisplayDoll>(num206, out tedisplayDoll))
				{
					TEDisplayDoll.ReadDummySync(num207, num208, this.reader);
					return;
				}
				tedisplayDoll.ReadData(num207, num208, this.reader);
				if (Main.netMode == 2)
				{
					NetMessage.TrySendData((int)b, -1, num205, null, num205, (float)num206, (float)num207, (float)num208, 0, 0, 0);
					return;
				}
				return;
			}
			case 122:
			{
				int num209 = this.reader.ReadInt32();
				int num210 = (int)this.reader.ReadByte();
				if (Main.netMode == 2)
				{
					num210 = this.whoAmI;
				}
				if (Main.netMode == 2)
				{
					if (num209 == -1)
					{
						Main.player[num210].tileEntityAnchor.Clear();
						NetMessage.TrySendData((int)b, -1, -1, null, num209, (float)num210, 0f, 0f, 0, 0, 0);
						return;
					}
					int num211;
					TileEntity tileEntity3;
					if (!TileEntity.IsOccupied(num209, out num211) && TileEntity.TryGet<TileEntity>(num209, out tileEntity3))
					{
						Main.player[num210].tileEntityAnchor.Set(num209, (int)tileEntity3.Position.X, (int)tileEntity3.Position.Y);
						NetMessage.TrySendData((int)b, -1, -1, null, num209, (float)num210, 0f, 0f, 0, 0, 0);
					}
				}
				if (Main.netMode != 1)
				{
					return;
				}
				if (num209 == -1)
				{
					Main.player[num210].tileEntityAnchor.Clear();
					return;
				}
				TileEntity tileEntity4;
				if (TileEntity.TryGet<TileEntity>(num209, out tileEntity4))
				{
					TileEntity.SetInteractionAnchor(Main.player[num210], (int)tileEntity4.Position.X, (int)tileEntity4.Position.Y, num209);
					return;
				}
				return;
			}
			case 123:
			{
				if (Main.netMode != 2)
				{
					return;
				}
				int x13 = (int)this.reader.ReadInt16();
				int y13 = (int)this.reader.ReadInt16();
				int type17 = (int)this.reader.ReadInt16();
				int prefix2 = (int)this.reader.ReadByte();
				int stack6 = (int)this.reader.ReadInt16();
				using (Item.DefaultAssignNewItemsToPlayer(this.whoAmI))
				{
					TEWeaponsRack.TryPlacing(x13, y13, type17, prefix2, stack6);
					return;
				}
				goto IL_9475;
			}
			case 124:
				goto IL_9475;
			case 125:
			{
				int num212 = (int)this.reader.ReadByte();
				int num213 = (int)this.reader.ReadInt16();
				int num214 = (int)this.reader.ReadInt16();
				int num215 = (int)this.reader.ReadByte();
				if (Main.netMode == 2)
				{
					num212 = this.whoAmI;
				}
				if (Main.netMode == 1)
				{
					Main.player[Main.myPlayer].GetOtherPlayersPickTile(num213, num214, num215);
				}
				if (Main.netMode == 2)
				{
					NetMessage.TrySendData(125, -1, num212, null, num212, (float)num213, (float)num214, (float)num215, 0, 0, 0);
					return;
				}
				return;
			}
			case 126:
				if (Main.netMode != 1)
				{
					return;
				}
				NPC.RevengeManager.AddMarkerFromReader(this.reader);
				return;
			case 127:
			{
				int markerUniqueID = this.reader.ReadInt32();
				if (Main.netMode != 1)
				{
					return;
				}
				NPC.RevengeManager.DestroyMarker(markerUniqueID);
				return;
			}
			case 128:
			{
				int num216 = (int)this.reader.ReadByte();
				int num217 = (int)this.reader.ReadUInt16();
				int num218 = (int)this.reader.ReadUInt16();
				int num219 = (int)this.reader.ReadUInt16();
				int num220 = (int)this.reader.ReadUInt16();
				if (Main.netMode == 2)
				{
					NetMessage.SendData(128, -1, num216, null, num216, (float)num219, (float)num220, 0f, num217, num218, 0);
					return;
				}
				GolfHelper.ContactListener.PutBallInCup_TextAndEffects(new Point(num217, num218), num216, num219, num220);
				return;
			}
			case 129:
				if (Main.netMode != 1)
				{
					return;
				}
				if (Main.LocalPlayer.team > 0)
				{
					NetMessage.SendData(45, -1, -1, null, Main.myPlayer, 0f, 0f, 0f, 0, 0, 0);
				}
				Main.FixUIScale();
				Main.TrySetPreparationState(Main.WorldPreparationState.ProcessingData);
				return;
			case 130:
			{
				if (Main.netMode != 2)
				{
					return;
				}
				int num221 = (int)this.reader.ReadUInt16();
				int num222 = (int)this.reader.ReadUInt16();
				int num223 = (int)this.reader.ReadInt16();
				if (num223 == 682)
				{
					if (NPC.unlockedSlimeRedSpawn)
					{
						return;
					}
					NPC.unlockedSlimeRedSpawn = true;
					NetMessage.TrySendData(7, -1, -1, null, 0, 0f, 0f, 0f, 0, 0, 0);
				}
				num221 *= 16;
				num222 *= 16;
				NPC npc8 = new NPC();
				npc8.SetDefaults(num223, default(NPCSpawnParams));
				int type18 = npc8.type;
				int netID = npc8.netID;
				int num224 = NPC.NewNPC(new EntitySource_FishedOut(Main.player[this.whoAmI]), num221, num222, num223, 0, 0f, 0f, 0f, 0f, 255);
				if (netID != type18)
				{
					Main.npc[num224].SetDefaults(netID, default(NPCSpawnParams));
					NetMessage.TrySendData(23, -1, -1, null, num224, 0f, 0f, 0f, 0, 0, 0);
				}
				if (num223 == 682)
				{
					WorldGen.CheckAchievement_RealEstateAndTownSlimes();
					return;
				}
				return;
			}
			case 131:
			{
				if (Main.netMode != 1)
				{
					return;
				}
				int num225 = (int)this.reader.ReadUInt16();
				NPC npc9;
				if (num225 < Main.maxNPCs)
				{
					npc9 = Main.npc[num225];
				}
				else
				{
					npc9 = new NPC();
				}
				int num226 = (int)this.reader.ReadByte();
				if (num226 == 1)
				{
					int time2 = this.reader.ReadInt32();
					int fromWho = (int)this.reader.ReadInt16();
					npc9.GetImmuneTime(fromWho, time2);
					return;
				}
				return;
			}
			case 132:
			{
				if (Main.netMode != 1)
				{
					return;
				}
				Point point = this.reader.ReadVector2().ToPoint();
				ushort key = this.reader.ReadUInt16();
				LegacySoundStyle legacySoundStyle = SoundID.SoundByIndex[key];
				BitsByte bitsByte34 = this.reader.ReadByte();
				int style3;
				if (bitsByte34[0])
				{
					style3 = this.reader.ReadInt32();
				}
				else
				{
					style3 = legacySoundStyle.Style;
				}
				float volumeScale;
				if (bitsByte34[1])
				{
					volumeScale = MathHelper.Clamp(this.reader.ReadSingle(), 0f, 1f);
				}
				else
				{
					volumeScale = legacySoundStyle.Volume;
				}
				float pitchOffset;
				if (bitsByte34[2])
				{
					pitchOffset = MathHelper.Clamp(this.reader.ReadSingle(), -1f, 1f);
				}
				else
				{
					pitchOffset = legacySoundStyle.GetRandomPitch();
				}
				SoundEngine.PlaySound(legacySoundStyle.SoundId, point.X, point.Y, style3, volumeScale, pitchOffset);
				return;
			}
			case 133:
			{
				if (Main.netMode != 2)
				{
					return;
				}
				int x14 = (int)this.reader.ReadInt16();
				int y14 = (int)this.reader.ReadInt16();
				int type19 = (int)this.reader.ReadInt16();
				int prefix3 = (int)this.reader.ReadByte();
				int stack7 = (int)this.reader.ReadInt16();
				using (Item.DefaultAssignNewItemsToPlayer(this.whoAmI))
				{
					TEFoodPlatter.TryPlacing(x14, y14, type19, prefix3, stack7);
					return;
				}
				goto IL_9B9E;
			}
			case 134:
				goto IL_9B9E;
			case 135:
			{
				int num227 = (int)this.reader.ReadByte();
				if (Main.netMode == 1)
				{
					Main.player[num227].immuneAlpha = 255;
					return;
				}
				return;
			}
			case 136:
				if (Main.netMode == 2)
				{
					return;
				}
				for (int num228 = 0; num228 < 2; num228++)
				{
					for (int num229 = 0; num229 < 3; num229++)
					{
						NPC.cavernMonsterType[num228, num229] = (int)this.reader.ReadUInt16();
					}
				}
				return;
			case 137:
			{
				if (Main.netMode != 2)
				{
					return;
				}
				int num230 = (int)this.reader.ReadInt16();
				int buffTypeToRemove = (int)this.reader.ReadUInt16();
				if (num230 >= 0 && num230 < Main.maxNPCs)
				{
					Main.npc[num230].RequestBuffRemoval(buffTypeToRemove);
					return;
				}
				return;
			}
			case 138:
			case 145:
			case 148:
				goto IL_A7DE;
			case 139:
				if (Main.netMode != 2)
				{
					int num231 = (int)this.reader.ReadByte();
					bool flag26 = this.reader.ReadBoolean();
					Main.countsAsHostForGameplay[num231] = flag26;
					return;
				}
				return;
			case 140:
			{
				int num232 = (int)this.reader.ReadByte();
				int num233 = this.reader.ReadInt32();
				switch (num232)
				{
				case 0:
					if (Main.netMode != 1)
					{
						return;
					}
					CreditsRollEvent.SetRemainingTimeDirect(num233);
					return;
				case 1:
					if (Main.netMode != 2)
					{
						return;
					}
					NPC.TransformCopperSlime(num233);
					return;
				case 2:
					if (Main.netMode != 2)
					{
						return;
					}
					NPC.TransformElderSlime(num233);
					return;
				default:
					return;
				}
				break;
			}
			case 141:
			{
				LucyAxeMessage.MessageSource messageSource = (LucyAxeMessage.MessageSource)this.reader.ReadByte();
				byte b20 = this.reader.ReadByte();
				Vector2 vector10 = this.reader.ReadVector2();
				int num234 = this.reader.ReadInt32();
				int num235 = this.reader.ReadInt32();
				if (Main.netMode == 2)
				{
					NetMessage.SendData(141, -1, this.whoAmI, null, (int)messageSource, (float)b20, vector10.X, vector10.Y, num234, num235, 0);
					return;
				}
				LucyAxeMessage.CreateFromNet(messageSource, b20, new Vector2((float)num234, (float)num235), vector10);
				return;
			}
			case 142:
			{
				int num236 = (int)this.reader.ReadByte();
				if (Main.netMode == 2)
				{
					num236 = this.whoAmI;
				}
				Player player21 = Main.player[num236];
				player21.piggyBankProjTracker.Read(this.reader);
				player21.voidLensChest.Read(this.reader);
				if (Main.netMode == 2)
				{
					NetMessage.TrySendData(142, -1, this.whoAmI, null, num236, 0f, 0f, 0f, 0, 0, 0);
					return;
				}
				return;
			}
			case 143:
				if (Main.netMode != 2)
				{
					return;
				}
				DD2Event.AttemptToSkipWaitTime();
				return;
			case 144:
				if (Main.netMode != 2)
				{
					return;
				}
				NPC.HaveDryadDoStardewAnimation();
				return;
			case 146:
			{
				if (Main.netMode != 1)
				{
					return;
				}
				int num237 = (int)this.reader.ReadByte();
				if (num237 == 0)
				{
					WorldItem.ShimmerEffect(this.reader.ReadVector2());
					return;
				}
				if (num237 == 1)
				{
					Vector2 coinPosition = this.reader.ReadVector2();
					int coinAmount = this.reader.ReadInt32();
					Main.player[Main.myPlayer].AddCoinLuck(coinPosition, coinAmount);
					return;
				}
				return;
			}
			case 147:
			{
				int num238 = (int)this.reader.ReadByte();
				if (Main.netMode == 2)
				{
					num238 = this.whoAmI;
				}
				int num239 = (int)this.reader.ReadByte();
				Main.player[num238].TrySwitchingLoadout(num239);
				MessageBuffer.ReadAccessoryVisibility(this.reader, Main.player[num238].hideVisibleAccessory);
				if (Main.netMode == 2)
				{
					NetMessage.TrySendData((int)b, -1, num238, null, num238, (float)num239, 0f, 0f, 0, 0, 0);
					return;
				}
				return;
			}
			case 149:
			{
				if (Main.netMode != 2)
				{
					return;
				}
				int x15 = (int)this.reader.ReadInt16();
				int y15 = (int)this.reader.ReadInt16();
				int type20 = (int)this.reader.ReadInt16();
				int prefix4 = (int)this.reader.ReadByte();
				int stack8 = (int)this.reader.ReadInt16();
				using (Item.DefaultAssignNewItemsToPlayer(this.whoAmI))
				{
					TEDeadCellsDisplayJar.TryPlacing(x15, y15, type20, prefix4, stack8);
					return;
				}
				goto IL_A1E3;
			}
			case 150:
				goto IL_A1E3;
			case 151:
			{
				int num240 = (int)this.reader.ReadInt16();
				WorldItem worldItem5 = Main.item[num240];
				if (Main.netMode == 2 && Main.timeItemSlotCannotBeReusedFor[num240] > 0)
				{
					return;
				}
				if (Main.netMode == 2 && worldItem5.playerIndexTheItemIsReservedFor != this.whoAmI)
				{
					return;
				}
				worldItem5.playerIndexTheItemIsReservedFor = 255;
				worldItem5.TurnToAir();
				if (Main.netMode == 2)
				{
					NetMessage.TrySendData(151, -1, this.whoAmI, null, num240, 0f, 0f, 0f, 0, 0, 0);
					return;
				}
				return;
			}
			case 152:
			{
				int num241 = (int)this.reader.ReadByte();
				if (Main.netMode == 2)
				{
					num241 = this.whoAmI;
				}
				if (Main.netMode == 2)
				{
					NetMessage.TrySendData(152, -1, this.whoAmI, null, num241, 0f, 0f, 0f, 0, 0, 0);
				}
				if (Main.netMode != 1)
				{
					return;
				}
				Player player22 = Main.player[num241];
				Item item4 = player22.inventory[player22.selectedItem];
				if (item4.UseSound != null)
				{
					SoundEngine.PlaySound(item4.UseSound, player22.Center, item4.useSoundPitch, 1f);
					return;
				}
				return;
			}
			case 153:
			{
				int num242 = (int)this.reader.ReadByte();
				int num243 = (int)this.reader.ReadInt16();
				Main.npc[num242].GetHurtByDebuff(num243);
				if (Main.netMode == 2)
				{
					NetMessage.TrySendData(153, -1, this.whoAmI, null, num242, (float)num243, 0f, 0f, 0, 0, 0);
					return;
				}
				return;
			}
			case 154:
				if (Main.netMode == 2)
				{
					NetMessage.TrySendData(154, this.whoAmI, -1, null, 0, 0f, 0f, 0f, 0, 0, 0);
					return;
				}
				Ping.PingRecieved();
				return;
			case 155:
			{
				short num244 = this.reader.ReadInt16();
				short newSize = this.reader.ReadInt16();
				if (num244 < 0 || num244 >= 8000)
				{
					return;
				}
				Main.chest[(int)num244].Resize((int)newSize);
				return;
			}
			case 156:
			{
				if (Main.netMode != 2)
				{
					return;
				}
				Point16 point2 = new Point16(this.reader.ReadInt16(), this.reader.ReadInt16());
				int itemType = (int)this.reader.ReadInt16();
				TELeashedEntityAnchorWithItem teleashedEntityAnchorWithItem;
				if (TileEntity.TryGetAt<TELeashedEntityAnchorWithItem>((int)point2.X, (int)point2.Y, out teleashedEntityAnchorWithItem))
				{
					teleashedEntityAnchorWithItem.InsertItem(itemType);
					return;
				}
				return;
			}
			case 158:
			{
				if (Main.netMode == 2)
				{
					return;
				}
				byte b21 = this.reader.ReadByte();
				Main.player[(int)b21].Spawn(PlayerSpawnContext.TeamSwap);
				return;
			}
			case 159:
			{
				if (Main.netMode != 2)
				{
					return;
				}
				int sectionX = (int)this.reader.ReadUInt16();
				int sectionY = (int)this.reader.ReadUInt16();
				NetMessage.SendSection(this.whoAmI, sectionX, sectionY);
				return;
			}
			case 160:
			{
				if (Main.netMode == 2)
				{
					return;
				}
				int num245 = (int)this.reader.ReadInt16();
				Vector2 position4 = this.reader.ReadVector2();
				Main.item[num245].position = position4;
				return;
			}
			case 161:
			{
				string b22 = this.reader.ReadString();
				Main.player[this.whoAmI].host = (!string.IsNullOrWhiteSpace(Netplay.HostToken) && Netplay.HostToken == b22);
				return;
			}
			case 162:
				if (Main.netMode == 1)
				{
					NPC.AckDamage();
					return;
				}
				return;
			case 163:
				if (Main.netMode == 1)
				{
					this.reader.ReadInt32();
					this.reader.ReadString();
					this.reader.ReadString();
					this.reader.ReadUInt16();
					this.reader.ReadBoolean();
					this.reader.ReadInt32();
					int maxNetPlayers = (int)this.reader.ReadByte();
					this.reader.ReadByte();
					Main.maxNetPlayers = maxNetPlayers;
					this.reader.ReadString();
					Main.ServerHasRemoteIP = this.reader.ReadBoolean();
					Console.WriteLine(string.Format("Has Remote IP:{0}", Main.ServerHasRemoteIP));
					if (Main.ServerHasRemoteIP)
					{
						IPAddress.TryParse(this.reader.ReadString(), out Main.ServerRemoteIP);
						Main.ServerRemotePort = this.reader.ReadInt32();
						return;
					}
					return;
				}
				else
				{
					if (Main.netMode == 2)
					{
						NetMessage.SendData(163, this.whoAmI, -1, null, -1, -1f, -1f, -1f, 0, 0, 0);
						return;
					}
					return;
				}
				break;
			case 164:
			{
				int num246 = (int)this.reader.ReadByte();
				PlatformUser.Platform platform = (PlatformUser.Platform)this.reader.ReadByte();
				string id2 = this.reader.ReadString();
				string platformName = string.Empty;
				if (platform == PlatformUser.Platform.Nintendo)
				{
					platformName = this.reader.ReadString();
				}
				bool host = this.reader.ReadBoolean();
				if (Main.netMode == 2 && num246 != this.whoAmI)
				{
					return;
				}
				Main.player[num246].UserData = new PlatformUser(id2, platform, platformName, host);
				return;
			}
			case 165:
			{
				int number4 = this.reader.Read7BitEncodedInt();
				if (Main.netMode == 1)
				{
					NetMessage.TrySendData(165, -1, -1, null, number4, 0f, 0f, 0f, 0, 0, 0);
					return;
				}
				return;
			}
			default:
				goto IL_A7DE;
			}
			if (Main.netMode != 2)
			{
				return;
			}
			if (Netplay.Clients[this.whoAmI].State == 1)
			{
				Netplay.Clients[this.whoAmI].State = 2;
			}
			NetMessage.TrySendData(7, this.whoAmI, -1, null, 0, 0f, 0f, 0f, 0, 0, 0);
			Main.SyncAnInvasion(this.whoAmI);
			return;
			IL_57DD:
			if (Netplay.Connection.State == 6)
			{
				Netplay.Connection.State = 10;
				Main.player[Main.myPlayer].Spawn(PlayerSpawnContext.SpawningIntoWorld);
				return;
			}
			return;
			IL_7B20:
			if (Main.netMode != 1)
			{
				return;
			}
			int num247 = this.reader.ReadInt32();
			int num248 = (int)this.reader.ReadByte();
			if (num248 == 255)
			{
				if (EmoteBubble.byID.ContainsKey(num247))
				{
					EmoteBubble.byID.Remove(num247);
					return;
				}
				return;
			}
			else
			{
				WorldUIAnchor worldUIAnchor;
				if (num248 == 0)
				{
					worldUIAnchor = new WorldUIAnchor(Main.npc[(int)this.reader.ReadUInt16()]);
				}
				else if (num248 == 1)
				{
					Player player23 = Main.player[(int)this.reader.ReadByte()];
					worldUIAnchor = new WorldUIAnchor(player23);
					player23.emoteTime = 360;
				}
				else if (num248 == 2)
				{
					Projectile projectile3;
					worldUIAnchor = new WorldUIAnchor(((ProjectileKey)this.reader.ReadInt32()).TryGetActive(out projectile3) ? projectile3 : Main.projectile[1000]);
				}
				else
				{
					worldUIAnchor = new WorldUIAnchor();
				}
				int num249 = (int)this.reader.ReadUInt16();
				int num250 = (int)this.reader.ReadByte();
				Dictionary<int, EmoteBubble> byID = EmoteBubble.byID;
				lock (byID)
				{
					if (!EmoteBubble.byID.ContainsKey(num247))
					{
						EmoteBubble.byID[num247] = new EmoteBubble(num250, worldUIAnchor, num249);
					}
					else
					{
						EmoteBubble.byID[num247].lifeTime = num249;
						EmoteBubble.byID[num247].lifeTimeStart = num249;
						EmoteBubble.byID[num247].emote = num250;
						EmoteBubble.byID[num247].anchor = worldUIAnchor;
					}
					EmoteBubble.byID[num247].ID = num247;
					EmoteBubble.OnBubbleChange(num247);
					return;
				}
			}
			IL_7D56:
			int num251 = (int)this.reader.ReadInt16();
			int num252 = this.reader.ReadInt32();
			float num253 = this.reader.ReadSingle();
			float num254 = this.reader.ReadSingle();
			if (num251 < 0 || num251 > Main.maxNPCs)
			{
				return;
			}
			if (Main.netMode == 1)
			{
				Main.npc[num251].moneyPing(new Vector2(num253, num254));
				Main.npc[num251].extraValue = num252;
				return;
			}
			Main.npc[num251].extraValue += num252;
			NetMessage.TrySendData(92, -1, -1, null, num251, (float)Main.npc[num251].extraValue, num253, num254, 0, 0, 0);
			return;
			IL_9475:
			int num255 = (int)this.reader.ReadByte();
			if (Main.netMode == 2)
			{
				num255 = this.whoAmI;
			}
			int num256 = this.reader.ReadInt32();
			int num257 = (int)this.reader.ReadByte();
			bool flag27 = false;
			if (num257 >= 2)
			{
				flag27 = true;
				num257 -= 2;
			}
			TEHatRack tehatRack;
			if (!TileEntity.TryGet<TEHatRack>(num256, out tehatRack) || num257 >= 2)
			{
				this.reader.ReadInt32();
				this.reader.ReadByte();
				return;
			}
			tehatRack.ReadItem(num257, this.reader, flag27);
			if (Main.netMode == 2)
			{
				NetMessage.TrySendData((int)b, -1, num255, null, num255, (float)num256, (float)num257, (float)flag27.ToInt(), 0, 0, 0);
				return;
			}
			return;
			IL_9B9E:
			int num258 = (int)this.reader.ReadByte();
			int ladyBugLuckTimeLeft = this.reader.ReadInt32();
			float torchLuck = this.reader.ReadSingle();
			byte luckPotion = this.reader.ReadByte();
			bool hasGardenGnomeNearby = this.reader.ReadBoolean();
			bool brokenMirrorBadLuck = this.reader.ReadBoolean();
			float equipmentBasedLuckBonus = this.reader.ReadSingle();
			float coinLuck = this.reader.ReadSingle();
			byte kiteLuckLevel = this.reader.ReadByte();
			if (Main.netMode == 2)
			{
				num258 = this.whoAmI;
			}
			Player player24 = Main.player[num258];
			player24.ladyBugLuckTimeLeft = ladyBugLuckTimeLeft;
			player24.torchLuck = torchLuck;
			player24.luckPotion = luckPotion;
			player24.HasGardenGnomeNearby = hasGardenGnomeNearby;
			player24.brokenMirrorBadLuck = brokenMirrorBadLuck;
			player24.equipmentBasedLuckBonus = equipmentBasedLuckBonus;
			player24.coinLuck = coinLuck;
			player24.kiteLuckLevel = kiteLuckLevel;
			player24.RecalculateLuck();
			if (Main.netMode == 2)
			{
				NetMessage.SendData(134, -1, num258, null, num258, 0f, 0f, 0f, 0, 0, 0);
				return;
			}
			return;
			IL_A1E3:
			int num259 = (int)this.reader.ReadByte();
			if (Main.netMode == 2)
			{
				num259 = this.whoAmI;
			}
			int num260 = (int)this.reader.ReadInt16();
			Player player25 = Main.player[num259];
			if (Main.netMode == 2)
			{
				if (num260 >= 0)
				{
					player25.SetOrRequestSpectating(num260);
					return;
				}
				player25.spectating = -1;
				NetMessage.SendData(150, -1, this.whoAmI, null, this.whoAmI, (float)num260, 0f, 0f, 0, 0, 0);
				return;
			}
			else
			{
				if (player25 != Main.LocalPlayer || player25.spectating >= 0)
				{
					player25.spectating = num260;
					return;
				}
				return;
			}
			IL_A7DE:
			if (Main.netMode == 2 && Netplay.Clients[this.whoAmI].State == 0)
			{
				NetMessage.BootPlayer(this.whoAmI, Lang.mp[2].ToNetworkText());
			}
		}

		// Token: 0x0600084F RID: 2127 RVA: 0x0014C598 File Offset: 0x0014A798
		private static void ReadAccessoryVisibility(BinaryReader reader, bool[] hideVisibleAccessory)
		{
			ushort num = reader.ReadUInt16();
			for (int i = 0; i < hideVisibleAccessory.Length; i++)
			{
				hideVisibleAccessory[i] = (((int)num & 1 << i) != 0);
			}
		}

		// Token: 0x06000850 RID: 2128 RVA: 0x0014C5C8 File Offset: 0x0014A7C8
		private static void TrySendingItemArray(int plr, Item[] array, int slotStartIndex)
		{
			for (int i = 0; i < array.Length; i++)
			{
				NetMessage.TrySendData(5, -1, -1, null, plr, (float)(slotStartIndex + i), 0f, 0f, 0, 0, 0);
			}
		}

		// Token: 0x040008CF RID: 2255
		public const int readBufferMax = 131070;

		// Token: 0x040008D0 RID: 2256
		public const int writeBufferMax = 131070;

		// Token: 0x040008D1 RID: 2257
		public bool broadcast;

		// Token: 0x040008D2 RID: 2258
		public byte[] readBuffer = new byte[131070];

		// Token: 0x040008D3 RID: 2259
		public byte[] writeBuffer = new byte[131070];

		// Token: 0x040008D4 RID: 2260
		public bool writeLocked;

		// Token: 0x040008D5 RID: 2261
		public int messageLength;

		// Token: 0x040008D6 RID: 2262
		public int totalData;

		// Token: 0x040008D7 RID: 2263
		public int whoAmI;

		// Token: 0x040008D8 RID: 2264
		public int spamCount;

		// Token: 0x040008D9 RID: 2265
		public int maxSpam;

		// Token: 0x040008DA RID: 2266
		public bool checkBytes;

		// Token: 0x040008DB RID: 2267
		public MemoryStream readerStream;

		// Token: 0x040008DC RID: 2268
		public MemoryStream writerStream;

		// Token: 0x040008DD RID: 2269
		public BinaryReader reader;

		// Token: 0x040008DE RID: 2270
		public BinaryWriter writer;

		// Token: 0x040008DF RID: 2271
		public PacketHistory History = new PacketHistory(100, 65535);

		// Token: 0x040008E1 RID: 2273
		private float[] _temporaryProjectileAI = new float[Projectile.maxAI];

		// Token: 0x040008E2 RID: 2274
		private float[] _temporaryNPCAI = new float[NPC.maxAI];
	}
}

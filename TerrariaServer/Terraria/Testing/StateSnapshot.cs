using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using ReLogic.Content;
using ReLogic.Threading;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameInput;
using Terraria.Graphics.Renderers;
using Terraria.Graphics.Shaders;
using Terraria.IO;
using Terraria.Localization;
using Terraria.Testing.Cloning;
using Terraria.UI;

namespace Terraria.Testing
{
	// Token: 0x0200027D RID: 637
	public class StateSnapshot
	{
		// Token: 0x06002007 RID: 8199 RVA: 0x00526E7C File Offset: 0x0052507C
		static StateSnapshot()
		{
			DeepCloning.AddImmutableType<LocalizedText>();
			DeepCloning.AddImmutableType<NetworkText>();
			DeepCloning.AddImmutableType<ItemTooltip>();
			DeepCloning.AddImmutableType<LegacySoundStyle>();
			DeepCloning.AddImmutableType<ShaderData>();
			DeepCloning.AddImmutableType(typeof(Asset));
			BackupRestoreHelper<Player>.Register(new ActiveCloneHelper<Player>((Player p) => p.active, delegate(Player p)
			{
				p.active = false;
			}));
			BackupRestoreHelper<NPC>.Register(new ActiveCloneHelper<NPC>((NPC p) => p.active, delegate(NPC p)
			{
				p.active = false;
			}));
			BackupRestoreHelper<Projectile>.Register(new ActiveCloneHelper<Projectile>((Projectile p) => p.active, delegate(Projectile p)
			{
				p.active = false;
			}));
			BackupRestoreHelper<WorldItem>.Register(new ActiveCloneHelper<WorldItem>((WorldItem p) => !p.IsAir, delegate(WorldItem p)
			{
				p.TurnToAir();
			}));
			BackupRestoreHelper<Dust>.Register(new ActiveCloneHelper<Dust>((Dust p) => p.active, delegate(Dust p)
			{
				p.active = false;
			}));
			BackupRestoreHelper<Gore>.Register(new ActiveCloneHelper<Gore>((Gore p) => p.active, delegate(Gore p)
			{
				p.active = false;
			}));
			BackupRestoreHelper<CombatText>.Register(new ActiveCloneHelper<CombatText>((CombatText p) => p.active, delegate(CombatText p)
			{
				p.active = false;
			}));
			BackupRestoreHelper<PopupText>.Register(new ActiveCloneHelper<PopupText>((PopupText p) => p.active, delegate(PopupText p)
			{
				p.active = false;
			}));
			BackupRestoreHelper<Chest>.Register(new ChestCloneHelper());
			StateSnapshot.AddGameplayComponents();
			StateSnapshot.AddInputComponents();
		}

		// Token: 0x06002008 RID: 8200 RVA: 0x0052702C File Offset: 0x0052522C
		private static void AddGameplayComponents()
		{
			StateSnapshot.Gameplay.Add(new StateSnapshot.WorldHeaderComponent());
			StateSnapshot.Gameplay.Add(new StateSnapshot.TilesComponent());
			StateSnapshot.Gameplay.AddRef<WorldSections>("Main.sectionManager", () => Main.sectionManager, delegate(WorldSections v)
			{
				Main.sectionManager = v;
			});
			Liquid.AddGameplaySnapshotComponents();
			StateSnapshot.Gameplay.AddCollection("Main.player", Main.player);
			StateSnapshot.Gameplay.AddCollection("Main.npc", Main.npc);
			StateSnapshot.Gameplay.AddCollection("Main.projectile", Main.projectile);
			StateSnapshot.Gameplay.AddCollection("Main.item", Main.item);
			StateSnapshot.Gameplay.AddCollection("Main.dust", Main.dust);
			StateSnapshot.Gameplay.AddCollection("Main.gore", Main.gore);
			StateSnapshot.Gameplay.AddCollection("Main.combatText", Main.combatText);
			StateSnapshot.Gameplay.AddCollection("PopupText.popupText", PopupText.popupText);
			StateSnapshot.Gameplay.AddCollection("Main.chest", Main.chest);
			StateSnapshot.Gameplay.AddRef<Item>("Main.MouseItem", () => Main.mouseItem, delegate(Item v)
			{
				Main.mouseItem = v;
			});
			Projectile.AddGameplaySnapshotComponents();
			Main.AddGameplaySnapshotComponents();
			Chest.AddGameplaySnapshotComponents();
			ActiveSections.AddGameplaySnapshotComponents();
			StateSnapshot.Gameplay.AddRef<int[]>("NPC.spawnSlotProtected", () => NPC.spawnSlotProtected, delegate(int[] v)
			{
				NPC.spawnSlotProtected = v;
			});
			StateSnapshot.Gameplay.AddRef<int[]>("NPC.lazyNPCOwnedProjectileSearchArray", () => NPC.lazyNPCOwnedProjectileSearchArray, delegate(int[] v)
			{
				NPC.lazyNPCOwnedProjectileSearchArray = v;
			});
			StateSnapshot.Gameplay.AddRef<bool[]>("NPC.ShimmeredTownNPCs", () => NPC.ShimmeredTownNPCs, delegate(bool[] v)
			{
				NPC.ShimmeredTownNPCs = v;
			});
			StateSnapshot.Gameplay.AddRef<bool[]>("NPC.npcsFoundForCheckActive", () => NPC.npcsFoundForCheckActive, delegate(bool[] v)
			{
				NPC.npcsFoundForCheckActive = v;
			});
			StateSnapshot.Gameplay.AddRef<Dictionary<int, TileEntity>>("TileEntity.ByID", () => TileEntity.ByID, delegate(Dictionary<int, TileEntity> v)
			{
				TileEntity.ByID = v;
			});
			StateSnapshot.Gameplay.AddRef<Dictionary<Point16, TileEntity>>("TileEntity.ByPosition", () => TileEntity.ByPosition, delegate(Dictionary<Point16, TileEntity> v)
			{
				TileEntity.ByPosition = v;
			});
			StateSnapshot.Gameplay.AddRef<List<TileEntity>>("TileEntity.UpdateEntities", () => TileEntity.UpdateEntities, delegate(List<TileEntity> v)
			{
				TileEntity.UpdateEntities = v;
			});
			StateSnapshot.Gameplay.AddVal<int>("TileEntity.TileEntitiesNextID", () => TileEntity.TileEntitiesNextID, delegate(int v)
			{
				TileEntity.TileEntitiesNextID = v;
			});
			LeashedEntity.AddGameplaySnapshotComponents();
			StateSnapshot.Gameplay.AddRef<CoinLossRevengeSystem>("NPC.RevengeManager", () => NPC.RevengeManager, delegate(CoinLossRevengeSystem v)
			{
				NPC.RevengeManager = v;
			});
			StateSnapshot.Gameplay.AddVal<bool>("NPC.taxCollector", () => NPC.taxCollector, delegate(bool v)
			{
				NPC.taxCollector = v;
			});
			StateSnapshot.Gameplay.AddVal<int>("NPC.offSetDelayTime", () => NPC.offSetDelayTime, delegate(int v)
			{
				NPC.offSetDelayTime = v;
			});
			StateSnapshot.Gameplay.AddVal<bool>("NPC.empressRageMode", () => NPC.empressRageMode, delegate(bool v)
			{
				NPC.empressRageMode = v;
			});
			StateSnapshot.Gameplay.AddVal<int>("NPC.brainOfGravity", () => NPC.brainOfGravity, delegate(int v)
			{
				NPC.brainOfGravity = v;
			});
			StateSnapshot.Gameplay.AddVal<int>("NPC.golemBoss", () => NPC.golemBoss, delegate(int v)
			{
				NPC.golemBoss = v;
			});
			StateSnapshot.Gameplay.AddVal<int>("NPC.plantBoss", () => NPC.plantBoss, delegate(int v)
			{
				NPC.plantBoss = v;
			});
			StateSnapshot.Gameplay.AddVal<int>("NPC.crimsonBoss", () => NPC.crimsonBoss, delegate(int v)
			{
				NPC.crimsonBoss = v;
			});
			StateSnapshot.Gameplay.AddVal<int>("NPC.deerclopsBoss", () => NPC.deerclopsBoss, delegate(int v)
			{
				NPC.deerclopsBoss = v;
			});
			StateSnapshot.Gameplay.AddVal<bool>("NPC.freeCake", () => NPC.freeCake, delegate(bool v)
			{
				NPC.freeCake = v;
			});
			StateSnapshot.Gameplay.AddVal<int>("NPC.mechQueen", () => NPC.mechQueen, delegate(int v)
			{
				NPC.mechQueen = v;
			});
			StateSnapshot.Gameplay.AddVal<int>("NPC.MoonLordCountdown", () => NPC.MoonLordCountdown, delegate(int v)
			{
				NPC.MoonLordCountdown = v;
			});
			StateSnapshot.Gameplay.AddVal<float>("NPC.waveKills", () => NPC.waveKills, delegate(float v)
			{
				NPC.waveKills = v;
			});
			StateSnapshot.Gameplay.AddVal<int>("NPC.waveNumber", () => NPC.waveNumber, delegate(int v)
			{
				NPC.waveNumber = v;
			});
			StateSnapshot.Gameplay.AddVal<float>("NPC.totalInvasionPoints", () => NPC.totalInvasionPoints, delegate(float v)
			{
				NPC.totalInvasionPoints = v;
			});
			StateSnapshot.Gameplay.AddVal<int>("NPC.fireFlyFriendly", () => NPC.fireFlyFriendly, delegate(int v)
			{
				NPC.fireFlyFriendly = v;
			});
			StateSnapshot.Gameplay.AddVal<int>("NPC.fireFlyChance", () => NPC.fireFlyChance, delegate(int v)
			{
				NPC.fireFlyChance = v;
			});
			StateSnapshot.Gameplay.AddVal<int>("NPC.fireFlyMultiple", () => NPC.fireFlyMultiple, delegate(int v)
			{
				NPC.fireFlyMultiple = v;
			});
			StateSnapshot.Gameplay.AddVal<int>("NPC.butterflyChance", () => NPC.butterflyChance, delegate(int v)
			{
				NPC.butterflyChance = v;
			});
			StateSnapshot.Gameplay.AddVal<int>("NPC.stinkBugChance", () => NPC.stinkBugChance, delegate(int v)
			{
				NPC.stinkBugChance = v;
			});
			StateSnapshot.Gameplay.AddVal<int>("CurrentFrameFlags.ActivePlayersCount", () => Main.CurrentFrameFlags.ActivePlayersCount, delegate(int v)
			{
				Main.CurrentFrameFlags.ActivePlayersCount = v;
			});
			StateSnapshot.Gameplay.AddVal<int>("CurrentFrameFlags.SleepingPlayersCount", () => Main.CurrentFrameFlags.SleepingPlayersCount, delegate(int v)
			{
				Main.CurrentFrameFlags.SleepingPlayersCount = v;
			});
			StateSnapshot.Gameplay.AddVal<bool>("CurrentFrameFlags.AnyActiveBossNPC", () => Main.CurrentFrameFlags.AnyActiveBossNPC, delegate(bool v)
			{
				Main.CurrentFrameFlags.AnyActiveBossNPC = v;
			});
			StateSnapshot.Gameplay.AddVal<bool>("CurrentFrameFlags.HadAnActiveInteractableProjectile", () => Main.CurrentFrameFlags.HadAnActiveInteractableProjectile, delegate(bool v)
			{
				Main.CurrentFrameFlags.HadAnActiveInteractableProjectile = v;
			});
			StateSnapshot.Gameplay.AddVal<int>("WorldGen.meteorShowerCount", () => WorldGen.meteorShowerCount, delegate(int v)
			{
				WorldGen.meteorShowerCount = v;
			});
			StateSnapshot.Gameplay.AddVal<bool>("WorldGen.spawnEye", () => WorldGen.spawnEye, delegate(bool v)
			{
				WorldGen.spawnEye = v;
			});
			StateSnapshot.Gameplay.AddVal<int>("WorldGen.spawnHardBoss", () => WorldGen.spawnHardBoss, delegate(int v)
			{
				WorldGen.spawnHardBoss = v;
			});
			StateSnapshot.Gameplay.AddVal<bool>("WorldGen.spawnMeteor", () => WorldGen.spawnMeteor, delegate(bool v)
			{
				WorldGen.spawnMeteor = v;
			});
			StateSnapshot.Gameplay.AddVal<int>("WorldGen.npcSpawnDelay", () => WorldGen.npcSpawnDelay, delegate(int v)
			{
				WorldGen.npcSpawnDelay = v;
			});
			StateSnapshot.Gameplay.AddVal<int>("WorldGen.prioritizedTownNPCType", () => WorldGen.prioritizedTownNPCType, delegate(int v)
			{
				WorldGen.prioritizedTownNPCType = v;
			});
			StateSnapshot.Gameplay.AddVal<int>("WorldGen.homelessSpawnTimeout", () => WorldGen.homelessSpawnTimeout, delegate(int v)
			{
				WorldGen.homelessSpawnTimeout = v;
			});
			StateSnapshot.Gameplay.AddVal<byte>("WorldGen.tEvil", () => WorldGen.tEvil, delegate(byte v)
			{
				WorldGen.tEvil = v;
			});
			StateSnapshot.Gameplay.AddVal<byte>("WorldGen.tBlood", () => WorldGen.tBlood, delegate(byte v)
			{
				WorldGen.tBlood = v;
			});
			StateSnapshot.Gameplay.AddVal<byte>("WorldGen.tGood", () => WorldGen.tGood, delegate(byte v)
			{
				WorldGen.tGood = v;
			});
			StateSnapshot.Gameplay.AddRef<Dictionary<Point, bool[]>>("PressurePlateHelper.PressurePlatesPressed", () => PressurePlateHelper.PressurePlatesPressed, delegate(Dictionary<Point, bool[]> v)
			{
				PressurePlateHelper.PressurePlatesPressed = v;
			});
			NPCDamageTracker.AddGameplaySnapshotComponents();
			StateSnapshot.Gameplay.AddRef<ParticleRenderer>("Main.ParticleSystem_World_OverPlayers", () => Main.ParticleSystem_World_OverPlayers, delegate(ParticleRenderer v)
			{
				Main.ParticleSystem_World_OverPlayers = v;
			});
			StateSnapshot.Gameplay.AddRef<ParticleRenderer>("Main.ParticleSystem_World_BehindPlayers", () => Main.ParticleSystem_World_BehindPlayers, delegate(ParticleRenderer v)
			{
				Main.ParticleSystem_World_BehindPlayers = v;
			});
			Lighting.AddGameplaySnapshotComponents();
		}

		// Token: 0x06002009 RID: 8201 RVA: 0x00527F58 File Offset: 0x00526158
		private static void AddInputComponents()
		{
			StateSnapshot.Input.AddVal<int>("Main.mouseX", () => Main.mouseX, delegate(int v)
			{
				Main.mouseX = v;
			});
			StateSnapshot.Input.AddVal<int>("Main.mouseY", () => Main.mouseY, delegate(int v)
			{
				Main.mouseY = v;
			});
			StateSnapshot.Input.AddVal<int>("Main.lastMouseX", () => Main.lastMouseX, delegate(int v)
			{
				Main.lastMouseX = v;
			});
			StateSnapshot.Input.AddVal<int>("Main.lastMouseY", () => Main.lastMouseY, delegate(int v)
			{
				Main.lastMouseY = v;
			});
			StateSnapshot.Input.AddVal<bool>("Main.mouseLeft", () => Main.mouseLeft, delegate(bool v)
			{
				Main.mouseLeft = v;
			});
			StateSnapshot.Input.AddVal<bool>("Main.mouseRight", () => Main.mouseRight, delegate(bool v)
			{
				Main.mouseRight = v;
			});
			StateSnapshot.Input.AddVal<Vector2>("Main.screenPosition", () => Main.screenPosition, delegate(Vector2 v)
			{
				Main.screenPosition = v;
			});
			StateSnapshot.Input.AddVal<int>("Main.screenWidth", () => Main.screenWidth, delegate(int v)
			{
				Main.screenWidth = v;
			});
			StateSnapshot.Input.AddVal<int>("Main.screenHeight", () => Main.screenHeight, delegate(int v)
			{
				Main.screenHeight = v;
			});
			StateSnapshot.Input.AddVal<bool>("Main.SmartCursorWanted_Mouse", () => Main.SmartCursorWanted_Mouse, delegate(bool v)
			{
				Main.SmartCursorWanted_Mouse = v;
			});
			StateSnapshot.Input.AddVal<bool>("Main.SmartCursorWanted_GamePad", () => Main.SmartCursorWanted_GamePad, delegate(bool v)
			{
				Main.SmartCursorWanted_GamePad = v;
			});
			StateSnapshot.Input.AddVal<bool>("Main.HoveringOverAnNPC", () => Main.HoveringOverAnNPC, delegate(bool v)
			{
				Main.HoveringOverAnNPC = v;
			});
			StateSnapshot.Input.AddVal<bool>("Main.drawingPlayerChat", () => Main.drawingPlayerChat, delegate(bool v)
			{
				Main.drawingPlayerChat = v;
			});
			StateSnapshot.Input.AddVal<bool>("Main.editSign", () => Main.editSign, delegate(bool v)
			{
				Main.editSign = v;
			});
			StateSnapshot.Input.AddVal<bool>("Main.editChest", () => Main.editChest, delegate(bool v)
			{
				Main.editChest = v;
			});
			StateSnapshot.Input.AddVal<bool>("Main.blockInput", () => Main.blockInput, delegate(bool v)
			{
				Main.blockInput = v;
			});
			StateSnapshot.Input.AddVal<bool>("FocusHelper.IsSelectedApplication", () => FocusHelper.IsSelectedApplication, delegate(bool v)
			{
				FocusHelper.IsSelectedApplication = v;
			});
			StateSnapshot.Input.AddVal<bool>("Main.LocalPlayer.delayUseItem", () => Main.LocalPlayer.delayUseItem, delegate(bool v)
			{
				Main.LocalPlayer.delayUseItem = v;
			});
			PlayerInput.AddInputSnapshotComponents();
			LockOnHelper.AddInputSnapshotComponents();
		}

		// Token: 0x0600200A RID: 8202 RVA: 0x005284D9 File Offset: 0x005266D9
		public StateSnapshot(StateSnapshotDefinition definition, object[] clones)
		{
			this._definition = definition;
			this._clones = clones;
		}

		// Token: 0x0600200B RID: 8203 RVA: 0x005284EF File Offset: 0x005266EF
		public void Restore()
		{
			this._definition.Restore(this._clones);
		}

		// Token: 0x04001B32 RID: 6962
		public static readonly StateSnapshotDefinition Gameplay = new StateSnapshotDefinition();

		// Token: 0x04001B33 RID: 6963
		public static readonly StateSnapshotDefinition Input = new StateSnapshotDefinition();

		// Token: 0x04001B34 RID: 6964
		private readonly StateSnapshotDefinition _definition;

		// Token: 0x04001B35 RID: 6965
		private readonly object[] _clones;

		// Token: 0x0200027E RID: 638
		private sealed class WorldHeaderComponent : StateSnapshotDefinition.Component
		{
			// Token: 0x0600200C RID: 8204 RVA: 0x00528502 File Offset: 0x00526702
			public WorldHeaderComponent() : base("WorldHeaderComponent")
			{
			}

			// Token: 0x0600200D RID: 8205 RVA: 0x0052850F File Offset: 0x0052670F
			public override object Backup(DeepCloneContext ctx)
			{
				WorldFile.SetTempToOngoing();
				MemoryStream memoryStream = new MemoryStream();
				WorldFile.SaveWorldFlags(new BinaryWriter(memoryStream));
				return memoryStream;
			}

			// Token: 0x0600200E RID: 8206 RVA: 0x00528526 File Offset: 0x00526726
			public override void Restore(object clone, DeepCloneContext ctx)
			{
				MemoryStream memoryStream = (MemoryStream)clone;
				memoryStream.Position = 0L;
				WorldFile.LoadWorldFlags(new BinaryReader(memoryStream), 329);
				WorldFile.SetOngoingToTemps();
			}
		}

		// Token: 0x0200027F RID: 639
		private sealed class TilesComponent : StateSnapshotDefinition.Component
		{
			// Token: 0x0600200F RID: 8207 RVA: 0x0052854A File Offset: 0x0052674A
			public TilesComponent() : base("Main.tile")
			{
			}

			// Token: 0x06002010 RID: 8208 RVA: 0x00528558 File Offset: 0x00526758
			public override object Backup(DeepCloneContext ctx)
			{
				StateSnapshot.TilesComponent.TileData[] data = new StateSnapshot.TilesComponent.TileData[Main.maxTilesX * Main.maxTilesY];
				FastParallel.For(0, Main.maxTilesX, delegate(int x0, int x1, object _)
				{
					StateSnapshot.TilesComponent.BackupRange(x0, x1, data);
				}, null);
				return data;
			}

			// Token: 0x06002011 RID: 8209 RVA: 0x005285A0 File Offset: 0x005267A0
			private unsafe static void BackupRange(int x0, int x1, StateSnapshot.TilesComponent.TileData[] data)
			{
				int maxTilesY = Main.maxTilesY;
				Tile[,] tile = Main.tile;
				fixed (StateSnapshot.TilesComponent.TileData* ptr = &data[x0 * maxTilesY])
				{
					StateSnapshot.TilesComponent.TileData* ptr2 = ptr;
					for (int i = x0; i < x1; i++)
					{
						for (int j = 0; j < maxTilesY; j++)
						{
							fixed (ushort* ptr3 = &tile[i, j].type)
							{
								ushort* ptr4 = ptr3;
								*(ptr2++) = *(StateSnapshot.TilesComponent.TileData*)ptr4;
							}
						}
					}
				}
			}

			// Token: 0x06002012 RID: 8210 RVA: 0x0052861C File Offset: 0x0052681C
			public override void Restore(object clone, DeepCloneContext ctx)
			{
				StateSnapshot.TilesComponent.TileData[] data = (StateSnapshot.TilesComponent.TileData[])clone;
				FastParallel.For(0, Main.maxTilesX, delegate(int x0, int x1, object _)
				{
					StateSnapshot.TilesComponent.RestoreRange(x0, x1, data);
				}, null);
			}

			// Token: 0x06002013 RID: 8211 RVA: 0x00528654 File Offset: 0x00526854
			private unsafe static void RestoreRange(int x0, int x1, StateSnapshot.TilesComponent.TileData[] data)
			{
				int maxTilesY = Main.maxTilesY;
				Tile[,] tile = Main.tile;
				fixed (StateSnapshot.TilesComponent.TileData* ptr = &data[x0 * maxTilesY])
				{
					StateSnapshot.TilesComponent.TileData* ptr2 = ptr;
					for (int i = x0; i < x1; i++)
					{
						for (int j = 0; j < maxTilesY; j++)
						{
							fixed (ushort* ptr3 = &tile[i, j].type)
							{
								*(StateSnapshot.TilesComponent.TileData*)ptr3 = *(ptr2++);
							}
						}
					}
				}
			}

			// Token: 0x02000280 RID: 640
			private struct TileData
			{
				// Token: 0x04001B36 RID: 6966
				private long a;

				// Token: 0x04001B37 RID: 6967
				private long b;
			}
		}
	}
}

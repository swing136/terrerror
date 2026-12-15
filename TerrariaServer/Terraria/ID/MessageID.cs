using System;
using Terraria.Utilities;

namespace Terraria.ID
{
	// Token: 0x02000419 RID: 1049
	public class MessageID
	{
		// Token: 0x04004C6F RID: 19567
		public const byte NeverCalled = 0;

		// Token: 0x04004C70 RID: 19568
		public const byte Hello = 1;

		// Token: 0x04004C71 RID: 19569
		public const byte Kick = 2;

		// Token: 0x04004C72 RID: 19570
		public const byte PlayerInfo = 3;

		// Token: 0x04004C73 RID: 19571
		public const byte SyncPlayer = 4;

		// Token: 0x04004C74 RID: 19572
		public const byte SyncEquipment = 5;

		// Token: 0x04004C75 RID: 19573
		public const byte RequestWorldData = 6;

		// Token: 0x04004C76 RID: 19574
		public const byte WorldData = 7;

		// Token: 0x04004C77 RID: 19575
		public const byte SpawnTileData = 8;

		// Token: 0x04004C78 RID: 19576
		public const byte StatusTextSize = 9;

		// Token: 0x04004C79 RID: 19577
		public const byte TileSection = 10;

		// Token: 0x04004C7A RID: 19578
		[Old("Deprecated. Framing happens as needed after TileSection is sent.")]
		public const byte TileFrameSection = 11;

		// Token: 0x04004C7B RID: 19579
		public const byte PlayerSpawn = 12;

		// Token: 0x04004C7C RID: 19580
		public const byte PlayerControls = 13;

		// Token: 0x04004C7D RID: 19581
		public const byte PlayerActive = 14;

		// Token: 0x04004C7E RID: 19582
		[Old("Deprecated.")]
		public const byte Unknown15 = 15;

		// Token: 0x04004C7F RID: 19583
		public const byte PlayerLifeMana = 16;

		// Token: 0x04004C80 RID: 19584
		public const byte TileManipulation = 17;

		// Token: 0x04004C81 RID: 19585
		public const byte SetTime = 18;

		// Token: 0x04004C82 RID: 19586
		public const byte ToggleDoorState = 19;

		// Token: 0x04004C83 RID: 19587
		public const byte AreaTileChange = 20;

		// Token: 0x04004C84 RID: 19588
		public const byte SyncItem = 21;

		// Token: 0x04004C85 RID: 19589
		public const byte ItemOwner = 22;

		// Token: 0x04004C86 RID: 19590
		public const byte SyncNPC = 23;

		// Token: 0x04004C87 RID: 19591
		public const byte UnusedMeleeStrike = 24;

		// Token: 0x04004C88 RID: 19592
		[Old("Deprecated. Use NetTextModule instead.")]
		public const byte Unused25 = 25;

		// Token: 0x04004C89 RID: 19593
		[Old("Deprecated.")]
		public const byte Unused26 = 26;

		// Token: 0x04004C8A RID: 19594
		public const byte SyncProjectile = 27;

		// Token: 0x04004C8B RID: 19595
		public const byte DamageNPC = 28;

		// Token: 0x04004C8C RID: 19596
		public const byte KillProjectile = 29;

		// Token: 0x04004C8D RID: 19597
		public const byte TogglePVP = 30;

		// Token: 0x04004C8E RID: 19598
		public const byte RequestChestOpen = 31;

		// Token: 0x04004C8F RID: 19599
		public const byte SyncChestItem = 32;

		// Token: 0x04004C90 RID: 19600
		public const byte SyncPlayerChest = 33;

		// Token: 0x04004C91 RID: 19601
		public const byte ChestUpdates = 34;

		// Token: 0x04004C92 RID: 19602
		public const byte PlayerHeal = 35;

		// Token: 0x04004C93 RID: 19603
		public const byte SyncPlayerZone = 36;

		// Token: 0x04004C94 RID: 19604
		public const byte RequestPassword = 37;

		// Token: 0x04004C95 RID: 19605
		public const byte SendPassword = 38;

		// Token: 0x04004C96 RID: 19606
		public const byte ReleaseItemOwnership = 39;

		// Token: 0x04004C97 RID: 19607
		public const byte SyncTalkNPC = 40;

		// Token: 0x04004C98 RID: 19608
		public const byte ItemRotationAndAnimation = 41;

		// Token: 0x04004C99 RID: 19609
		public const byte Unknown42 = 42;

		// Token: 0x04004C9A RID: 19610
		public const byte ManaEffect = 43;

		// Token: 0x04004C9B RID: 19611
		[Old("Deprecated.")]
		public const byte Unknown44 = 44;

		// Token: 0x04004C9C RID: 19612
		public const byte TeamChange = 45;

		// Token: 0x04004C9D RID: 19613
		public const byte OpenSignRequest = 46;

		// Token: 0x04004C9E RID: 19614
		public const byte OpenSignResponse = 47;

		// Token: 0x04004C9F RID: 19615
		[Old("Deprecated. Use NetLiquidModule instead.")]
		public const byte LiquidUpdate = 48;

		// Token: 0x04004CA0 RID: 19616
		public const byte InitialSpawn = 49;

		// Token: 0x04004CA1 RID: 19617
		public const byte PlayerBuffs = 50;

		// Token: 0x04004CA2 RID: 19618
		public const byte MiscDataSync = 51;

		// Token: 0x04004CA3 RID: 19619
		public const byte LockAndUnlock = 52;

		// Token: 0x04004CA4 RID: 19620
		public const byte AddNPCBuff = 53;

		// Token: 0x04004CA5 RID: 19621
		public const byte NPCBuffs = 54;

		// Token: 0x04004CA6 RID: 19622
		public const byte AddPlayerBuffPvP = 55;

		// Token: 0x04004CA7 RID: 19623
		public const byte UniqueTownNPCInfoSyncRequest = 56;

		// Token: 0x04004CA8 RID: 19624
		public const byte Unknown57 = 57;

		// Token: 0x04004CA9 RID: 19625
		public const byte InstrumentSound = 58;

		// Token: 0x04004CAA RID: 19626
		public const byte HitSwitch = 59;

		// Token: 0x04004CAB RID: 19627
		public const byte Unknown60 = 60;

		// Token: 0x04004CAC RID: 19628
		public const byte SpawnBossUseLicenseStartEvent = 61;

		// Token: 0x04004CAD RID: 19629
		public const byte SyncDodge = 62;

		// Token: 0x04004CAE RID: 19630
		public const byte SyncTilePaintOrCoating = 63;

		// Token: 0x04004CAF RID: 19631
		public const byte SyncWallPaintOrCoating = 64;

		// Token: 0x04004CB0 RID: 19632
		public const byte TeleportEntity = 65;

		// Token: 0x04004CB1 RID: 19633
		public const byte Unknown66 = 66;

		// Token: 0x04004CB2 RID: 19634
		public const byte Unknown67 = 67;

		// Token: 0x04004CB3 RID: 19635
		public const byte Unknown68 = 68;

		// Token: 0x04004CB4 RID: 19636
		public const byte ChestName = 69;

		// Token: 0x04004CB5 RID: 19637
		public const byte BugCatching = 70;

		// Token: 0x04004CB6 RID: 19638
		public const byte BugReleasing = 71;

		// Token: 0x04004CB7 RID: 19639
		public const byte TravelMerchantItems = 72;

		// Token: 0x04004CB8 RID: 19640
		public const byte RequestTeleportationByServer = 73;

		// Token: 0x04004CB9 RID: 19641
		public const byte AnglerQuest = 74;

		// Token: 0x04004CBA RID: 19642
		public const byte AnglerQuestFinished = 75;

		// Token: 0x04004CBB RID: 19643
		public const byte QuestsCountSync = 76;

		// Token: 0x04004CBC RID: 19644
		public const byte TemporaryAnimation = 77;

		// Token: 0x04004CBD RID: 19645
		public const byte InvasionProgressReport = 78;

		// Token: 0x04004CBE RID: 19646
		public const byte PlaceObject = 79;

		// Token: 0x04004CBF RID: 19647
		public const byte SyncPlayerChestIndex = 80;

		// Token: 0x04004CC0 RID: 19648
		public const byte CombatTextInt = 81;

		// Token: 0x04004CC1 RID: 19649
		public const byte NetModules = 82;

		// Token: 0x04004CC2 RID: 19650
		[Old("Deprecated.")]
		public const byte Unused83 = 83;

		// Token: 0x04004CC3 RID: 19651
		public const byte PlayerStealth = 84;

		// Token: 0x04004CC4 RID: 19652
		public const byte QuickStackChests = 85;

		// Token: 0x04004CC5 RID: 19653
		public const byte TileEntitySharing = 86;

		// Token: 0x04004CC6 RID: 19654
		public const byte TileEntityPlacement = 87;

		// Token: 0x04004CC7 RID: 19655
		public const byte ItemTweaker = 88;

		// Token: 0x04004CC8 RID: 19656
		public const byte ItemFrameTryPlacing = 89;

		// Token: 0x04004CC9 RID: 19657
		public const byte SpawnInstancedItem = 90;

		// Token: 0x04004CCA RID: 19658
		public const byte SyncEmoteBubble = 91;

		// Token: 0x04004CCB RID: 19659
		public const byte SyncExtraValue = 92;

		// Token: 0x04004CCC RID: 19660
		public const byte SocialHandshake = 93;

		// Token: 0x04004CCD RID: 19661
		public const byte DevCommands = 94;

		// Token: 0x04004CCE RID: 19662
		public const byte MurderSomeoneElsesPortal = 95;

		// Token: 0x04004CCF RID: 19663
		public const byte TeleportPlayerThroughPortal = 96;

		// Token: 0x04004CD0 RID: 19664
		public const byte AchievementMessageNPCKilled = 97;

		// Token: 0x04004CD1 RID: 19665
		public const byte AchievementMessageEventHappened = 98;

		// Token: 0x04004CD2 RID: 19666
		public const byte MinionRestTargetUpdate = 99;

		// Token: 0x04004CD3 RID: 19667
		public const byte TeleportNPCThroughPortal = 100;

		// Token: 0x04004CD4 RID: 19668
		public const byte UpdateTowerShieldStrengths = 101;

		// Token: 0x04004CD5 RID: 19669
		public const byte NebulaLevelupRequest = 102;

		// Token: 0x04004CD6 RID: 19670
		public const byte MoonlordHorror = 103;

		// Token: 0x04004CD7 RID: 19671
		public const byte ShopOverride = 104;

		// Token: 0x04004CD8 RID: 19672
		public const byte GemLockToggle = 105;

		// Token: 0x04004CD9 RID: 19673
		public const byte PoofOfSmoke = 106;

		// Token: 0x04004CDA RID: 19674
		public const byte SmartTextMessage = 107;

		// Token: 0x04004CDB RID: 19675
		public const byte WiredCannonShot = 108;

		// Token: 0x04004CDC RID: 19676
		public const byte MassWireOperation = 109;

		// Token: 0x04004CDD RID: 19677
		public const byte MassWireOperationPay = 110;

		// Token: 0x04004CDE RID: 19678
		public const byte ToggleParty = 111;

		// Token: 0x04004CDF RID: 19679
		public const byte SpecialFX = 112;

		// Token: 0x04004CE0 RID: 19680
		public const byte CrystalInvasionStart = 113;

		// Token: 0x04004CE1 RID: 19681
		public const byte CrystalInvasionWipeAllTheThingsss = 114;

		// Token: 0x04004CE2 RID: 19682
		public const byte MinionAttackTargetUpdate = 115;

		// Token: 0x04004CE3 RID: 19683
		public const byte CrystalInvasionSendWaitTime = 116;

		// Token: 0x04004CE4 RID: 19684
		public const byte PlayerHurtV2 = 117;

		// Token: 0x04004CE5 RID: 19685
		public const byte PlayerDeathV2 = 118;

		// Token: 0x04004CE6 RID: 19686
		public const byte CombatTextString = 119;

		// Token: 0x04004CE7 RID: 19687
		public const byte Emoji = 120;

		// Token: 0x04004CE8 RID: 19688
		public const byte TEDisplayDollDataSync = 121;

		// Token: 0x04004CE9 RID: 19689
		public const byte RequestTileEntityInteraction = 122;

		// Token: 0x04004CEA RID: 19690
		public const byte WeaponsRackTryPlacing = 123;

		// Token: 0x04004CEB RID: 19691
		public const byte TEHatRackItemSync = 124;

		// Token: 0x04004CEC RID: 19692
		public const byte SyncTilePicking = 125;

		// Token: 0x04004CED RID: 19693
		public const byte SyncRevengeMarker = 126;

		// Token: 0x04004CEE RID: 19694
		public const byte RemoveRevengeMarker = 127;

		// Token: 0x04004CEF RID: 19695
		public const byte LandGolfBallInCup = 128;

		// Token: 0x04004CF0 RID: 19696
		public const byte FinishedConnectingToServer = 129;

		// Token: 0x04004CF1 RID: 19697
		public const byte FishOutNPC = 130;

		// Token: 0x04004CF2 RID: 19698
		public const byte TamperWithNPC = 131;

		// Token: 0x04004CF3 RID: 19699
		public const byte PlayLegacySound = 132;

		// Token: 0x04004CF4 RID: 19700
		public const byte FoodPlatterTryPlacing = 133;

		// Token: 0x04004CF5 RID: 19701
		public const byte UpdatePlayerLuckFactors = 134;

		// Token: 0x04004CF6 RID: 19702
		public const byte DeadPlayer = 135;

		// Token: 0x04004CF7 RID: 19703
		public const byte SyncCavernMonsterType = 136;

		// Token: 0x04004CF8 RID: 19704
		public const byte RequestNPCBuffRemoval = 137;

		// Token: 0x04004CF9 RID: 19705
		public const byte ClientSyncedInventory = 138;

		// Token: 0x04004CFA RID: 19706
		public const byte SetCountsAsHostForGameplay = 139;

		// Token: 0x04004CFB RID: 19707
		public const byte SetMiscEventValues = 140;

		// Token: 0x04004CFC RID: 19708
		public const byte RequestLucyPopup = 141;

		// Token: 0x04004CFD RID: 19709
		public const byte SyncProjectileTrackers = 142;

		// Token: 0x04004CFE RID: 19710
		public const byte CrystalInvasionRequestedToSkipWaitTime = 143;

		// Token: 0x04004CFF RID: 19711
		public const byte RequestQuestEffect = 144;

		// Token: 0x04004D00 RID: 19712
		public const byte SyncItemsWithShimmerDeprecated = 145;

		// Token: 0x04004D01 RID: 19713
		public const byte ShimmerActions = 146;

		// Token: 0x04004D02 RID: 19714
		public const byte SyncLoadout = 147;

		// Token: 0x04004D03 RID: 19715
		public const byte SyncItemCannotBeTakenByEnemiesDeprecated = 148;

		// Token: 0x04004D04 RID: 19716
		public const byte DeadCellsDisplayJarTryPlacing = 149;

		// Token: 0x04004D05 RID: 19717
		public const byte SpectatePlayer = 150;

		// Token: 0x04004D06 RID: 19718
		public const byte SyncItemDespawn = 151;

		// Token: 0x04004D07 RID: 19719
		public const byte ItemUseSound = 152;

		// Token: 0x04004D08 RID: 19720
		public const byte NPCDebuffDamage = 153;

		// Token: 0x04004D09 RID: 19721
		public const byte Ping = 154;

		// Token: 0x04004D0A RID: 19722
		public const byte SyncChestSize = 155;

		// Token: 0x04004D0B RID: 19723
		public const byte TELeashedEntityAnchorPlaceItem = 156;

		// Token: 0x04004D0C RID: 19724
		public const byte TeamChangeFromUI = 157;

		// Token: 0x04004D0D RID: 19725
		public const byte ExtraSpawnSectionLoaded = 158;

		// Token: 0x04004D0E RID: 19726
		public const byte RequestSection = 159;

		// Token: 0x04004D0F RID: 19727
		public const byte ItemPosition = 160;

		// Token: 0x04004D10 RID: 19728
		public const byte HostToken = 161;

		// Token: 0x04004D11 RID: 19729
		public const byte DamageNPCAck = 162;

		// Token: 0x04004D12 RID: 19730
		public const byte ServerInfo = 163;

		// Token: 0x04004D13 RID: 19731
		public const byte PlayerPlatformInfo = 164;

		// Token: 0x04004D14 RID: 19732
		public const byte CustomServerAck = 165;

		// Token: 0x04004D15 RID: 19733
		public static readonly byte Count = 166;
	}
}

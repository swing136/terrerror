using System;
using Terraria.Utilities;

namespace Terraria.ID
{
	// Token: 0x02000429 RID: 1065
	public class MessageID
	{
		// Token: 0x04004DCA RID: 19914
		public const byte NeverCalled = 0;

		// Token: 0x04004DCB RID: 19915
		public const byte Hello = 1;

		// Token: 0x04004DCC RID: 19916
		public const byte Kick = 2;

		// Token: 0x04004DCD RID: 19917
		public const byte PlayerInfo = 3;

		// Token: 0x04004DCE RID: 19918
		public const byte SyncPlayer = 4;

		// Token: 0x04004DCF RID: 19919
		public const byte SyncEquipment = 5;

		// Token: 0x04004DD0 RID: 19920
		public const byte RequestWorldData = 6;

		// Token: 0x04004DD1 RID: 19921
		public const byte WorldData = 7;

		// Token: 0x04004DD2 RID: 19922
		public const byte SpawnTileData = 8;

		// Token: 0x04004DD3 RID: 19923
		public const byte StatusTextSize = 9;

		// Token: 0x04004DD4 RID: 19924
		public const byte TileSection = 10;

		// Token: 0x04004DD5 RID: 19925
		[Old("Deprecated. Framing happens as needed after TileSection is sent.")]
		public const byte TileFrameSection = 11;

		// Token: 0x04004DD6 RID: 19926
		public const byte PlayerSpawn = 12;

		// Token: 0x04004DD7 RID: 19927
		public const byte PlayerControls = 13;

		// Token: 0x04004DD8 RID: 19928
		public const byte PlayerActive = 14;

		// Token: 0x04004DD9 RID: 19929
		[Old("Deprecated.")]
		public const byte Unknown15 = 15;

		// Token: 0x04004DDA RID: 19930
		public const byte PlayerLifeMana = 16;

		// Token: 0x04004DDB RID: 19931
		public const byte TileManipulation = 17;

		// Token: 0x04004DDC RID: 19932
		public const byte SetTime = 18;

		// Token: 0x04004DDD RID: 19933
		public const byte ToggleDoorState = 19;

		// Token: 0x04004DDE RID: 19934
		public const byte AreaTileChange = 20;

		// Token: 0x04004DDF RID: 19935
		public const byte SyncItem = 21;

		// Token: 0x04004DE0 RID: 19936
		public const byte ItemOwner = 22;

		// Token: 0x04004DE1 RID: 19937
		public const byte SyncNPC = 23;

		// Token: 0x04004DE2 RID: 19938
		public const byte UnusedMeleeStrike = 24;

		// Token: 0x04004DE3 RID: 19939
		[Old("Deprecated. Use NetTextModule instead.")]
		public const byte Unused25 = 25;

		// Token: 0x04004DE4 RID: 19940
		[Old("Deprecated.")]
		public const byte Unused26 = 26;

		// Token: 0x04004DE5 RID: 19941
		public const byte SyncProjectile = 27;

		// Token: 0x04004DE6 RID: 19942
		public const byte DamageNPC = 28;

		// Token: 0x04004DE7 RID: 19943
		public const byte KillProjectile = 29;

		// Token: 0x04004DE8 RID: 19944
		public const byte TogglePVP = 30;

		// Token: 0x04004DE9 RID: 19945
		public const byte RequestChestOpen = 31;

		// Token: 0x04004DEA RID: 19946
		public const byte SyncChestItem = 32;

		// Token: 0x04004DEB RID: 19947
		public const byte SyncPlayerChest = 33;

		// Token: 0x04004DEC RID: 19948
		public const byte ChestUpdates = 34;

		// Token: 0x04004DED RID: 19949
		public const byte PlayerHeal = 35;

		// Token: 0x04004DEE RID: 19950
		public const byte SyncPlayerZone = 36;

		// Token: 0x04004DEF RID: 19951
		public const byte RequestPassword = 37;

		// Token: 0x04004DF0 RID: 19952
		public const byte SendPassword = 38;

		// Token: 0x04004DF1 RID: 19953
		public const byte ReleaseItemOwnership = 39;

		// Token: 0x04004DF2 RID: 19954
		public const byte SyncTalkNPC = 40;

		// Token: 0x04004DF3 RID: 19955
		public const byte ItemRotationAndAnimation = 41;

		// Token: 0x04004DF4 RID: 19956
		public const byte Unknown42 = 42;

		// Token: 0x04004DF5 RID: 19957
		public const byte ManaEffect = 43;

		// Token: 0x04004DF6 RID: 19958
		[Old("Deprecated.")]
		public const byte Unknown44 = 44;

		// Token: 0x04004DF7 RID: 19959
		public const byte TeamChange = 45;

		// Token: 0x04004DF8 RID: 19960
		public const byte OpenSignRequest = 46;

		// Token: 0x04004DF9 RID: 19961
		public const byte OpenSignResponse = 47;

		// Token: 0x04004DFA RID: 19962
		[Old("Deprecated. Use NetLiquidModule instead.")]
		public const byte LiquidUpdate = 48;

		// Token: 0x04004DFB RID: 19963
		public const byte InitialSpawn = 49;

		// Token: 0x04004DFC RID: 19964
		public const byte PlayerBuffs = 50;

		// Token: 0x04004DFD RID: 19965
		public const byte MiscDataSync = 51;

		// Token: 0x04004DFE RID: 19966
		public const byte LockAndUnlock = 52;

		// Token: 0x04004DFF RID: 19967
		public const byte AddNPCBuff = 53;

		// Token: 0x04004E00 RID: 19968
		public const byte NPCBuffs = 54;

		// Token: 0x04004E01 RID: 19969
		public const byte AddPlayerBuffPvP = 55;

		// Token: 0x04004E02 RID: 19970
		public const byte UniqueTownNPCInfoSyncRequest = 56;

		// Token: 0x04004E03 RID: 19971
		public const byte Unknown57 = 57;

		// Token: 0x04004E04 RID: 19972
		public const byte InstrumentSound = 58;

		// Token: 0x04004E05 RID: 19973
		public const byte HitSwitch = 59;

		// Token: 0x04004E06 RID: 19974
		public const byte Unknown60 = 60;

		// Token: 0x04004E07 RID: 19975
		public const byte SpawnBossUseLicenseStartEvent = 61;

		// Token: 0x04004E08 RID: 19976
		public const byte SyncDodge = 62;

		// Token: 0x04004E09 RID: 19977
		public const byte SyncTilePaintOrCoating = 63;

		// Token: 0x04004E0A RID: 19978
		public const byte SyncWallPaintOrCoating = 64;

		// Token: 0x04004E0B RID: 19979
		public const byte TeleportEntity = 65;

		// Token: 0x04004E0C RID: 19980
		public const byte Unknown66 = 66;

		// Token: 0x04004E0D RID: 19981
		public const byte Unknown67 = 67;

		// Token: 0x04004E0E RID: 19982
		public const byte Unknown68 = 68;

		// Token: 0x04004E0F RID: 19983
		public const byte ChestName = 69;

		// Token: 0x04004E10 RID: 19984
		public const byte BugCatching = 70;

		// Token: 0x04004E11 RID: 19985
		public const byte BugReleasing = 71;

		// Token: 0x04004E12 RID: 19986
		public const byte TravelMerchantItems = 72;

		// Token: 0x04004E13 RID: 19987
		public const byte RequestTeleportationByServer = 73;

		// Token: 0x04004E14 RID: 19988
		public const byte AnglerQuest = 74;

		// Token: 0x04004E15 RID: 19989
		public const byte AnglerQuestFinished = 75;

		// Token: 0x04004E16 RID: 19990
		public const byte QuestsCountSync = 76;

		// Token: 0x04004E17 RID: 19991
		public const byte TemporaryAnimation = 77;

		// Token: 0x04004E18 RID: 19992
		public const byte InvasionProgressReport = 78;

		// Token: 0x04004E19 RID: 19993
		public const byte PlaceObject = 79;

		// Token: 0x04004E1A RID: 19994
		public const byte SyncPlayerChestIndex = 80;

		// Token: 0x04004E1B RID: 19995
		public const byte CombatTextInt = 81;

		// Token: 0x04004E1C RID: 19996
		public const byte NetModules = 82;

		// Token: 0x04004E1D RID: 19997
		[Old("Deprecated.")]
		public const byte Unused83 = 83;

		// Token: 0x04004E1E RID: 19998
		public const byte PlayerStealth = 84;

		// Token: 0x04004E1F RID: 19999
		public const byte QuickStackChests = 85;

		// Token: 0x04004E20 RID: 20000
		public const byte TileEntitySharing = 86;

		// Token: 0x04004E21 RID: 20001
		public const byte TileEntityPlacement = 87;

		// Token: 0x04004E22 RID: 20002
		public const byte ItemTweaker = 88;

		// Token: 0x04004E23 RID: 20003
		public const byte ItemFrameTryPlacing = 89;

		// Token: 0x04004E24 RID: 20004
		public const byte SpawnInstancedItem = 90;

		// Token: 0x04004E25 RID: 20005
		public const byte SyncEmoteBubble = 91;

		// Token: 0x04004E26 RID: 20006
		public const byte SyncExtraValue = 92;

		// Token: 0x04004E27 RID: 20007
		public const byte SocialHandshake = 93;

		// Token: 0x04004E28 RID: 20008
		public const byte DevCommands = 94;

		// Token: 0x04004E29 RID: 20009
		public const byte MurderSomeoneElsesPortal = 95;

		// Token: 0x04004E2A RID: 20010
		public const byte TeleportPlayerThroughPortal = 96;

		// Token: 0x04004E2B RID: 20011
		public const byte AchievementMessageNPCKilled = 97;

		// Token: 0x04004E2C RID: 20012
		public const byte AchievementMessageEventHappened = 98;

		// Token: 0x04004E2D RID: 20013
		public const byte MinionRestTargetUpdate = 99;

		// Token: 0x04004E2E RID: 20014
		public const byte TeleportNPCThroughPortal = 100;

		// Token: 0x04004E2F RID: 20015
		public const byte UpdateTowerShieldStrengths = 101;

		// Token: 0x04004E30 RID: 20016
		public const byte NebulaLevelupRequest = 102;

		// Token: 0x04004E31 RID: 20017
		public const byte MoonlordHorror = 103;

		// Token: 0x04004E32 RID: 20018
		public const byte ShopOverride = 104;

		// Token: 0x04004E33 RID: 20019
		public const byte GemLockToggle = 105;

		// Token: 0x04004E34 RID: 20020
		public const byte PoofOfSmoke = 106;

		// Token: 0x04004E35 RID: 20021
		public const byte SmartTextMessage = 107;

		// Token: 0x04004E36 RID: 20022
		public const byte WiredCannonShot = 108;

		// Token: 0x04004E37 RID: 20023
		public const byte MassWireOperation = 109;

		// Token: 0x04004E38 RID: 20024
		public const byte MassWireOperationPay = 110;

		// Token: 0x04004E39 RID: 20025
		public const byte ToggleParty = 111;

		// Token: 0x04004E3A RID: 20026
		public const byte SpecialFX = 112;

		// Token: 0x04004E3B RID: 20027
		public const byte CrystalInvasionStart = 113;

		// Token: 0x04004E3C RID: 20028
		public const byte CrystalInvasionWipeAllTheThingsss = 114;

		// Token: 0x04004E3D RID: 20029
		public const byte MinionAttackTargetUpdate = 115;

		// Token: 0x04004E3E RID: 20030
		public const byte CrystalInvasionSendWaitTime = 116;

		// Token: 0x04004E3F RID: 20031
		public const byte PlayerHurtV2 = 117;

		// Token: 0x04004E40 RID: 20032
		public const byte PlayerDeathV2 = 118;

		// Token: 0x04004E41 RID: 20033
		public const byte CombatTextString = 119;

		// Token: 0x04004E42 RID: 20034
		public const byte Emoji = 120;

		// Token: 0x04004E43 RID: 20035
		public const byte TEDisplayDollDataSync = 121;

		// Token: 0x04004E44 RID: 20036
		public const byte RequestTileEntityInteraction = 122;

		// Token: 0x04004E45 RID: 20037
		public const byte WeaponsRackTryPlacing = 123;

		// Token: 0x04004E46 RID: 20038
		public const byte TEHatRackItemSync = 124;

		// Token: 0x04004E47 RID: 20039
		public const byte SyncTilePicking = 125;

		// Token: 0x04004E48 RID: 20040
		public const byte SyncRevengeMarker = 126;

		// Token: 0x04004E49 RID: 20041
		public const byte RemoveRevengeMarker = 127;

		// Token: 0x04004E4A RID: 20042
		public const byte LandGolfBallInCup = 128;

		// Token: 0x04004E4B RID: 20043
		public const byte FinishedConnectingToServer = 129;

		// Token: 0x04004E4C RID: 20044
		public const byte FishOutNPC = 130;

		// Token: 0x04004E4D RID: 20045
		public const byte TamperWithNPC = 131;

		// Token: 0x04004E4E RID: 20046
		public const byte PlayLegacySound = 132;

		// Token: 0x04004E4F RID: 20047
		public const byte FoodPlatterTryPlacing = 133;

		// Token: 0x04004E50 RID: 20048
		public const byte UpdatePlayerLuckFactors = 134;

		// Token: 0x04004E51 RID: 20049
		public const byte DeadPlayer = 135;

		// Token: 0x04004E52 RID: 20050
		public const byte SyncCavernMonsterType = 136;

		// Token: 0x04004E53 RID: 20051
		public const byte RequestNPCBuffRemoval = 137;

		// Token: 0x04004E54 RID: 20052
		public const byte ClientSyncedInventory = 138;

		// Token: 0x04004E55 RID: 20053
		public const byte SetCountsAsHostForGameplay = 139;

		// Token: 0x04004E56 RID: 20054
		public const byte SetMiscEventValues = 140;

		// Token: 0x04004E57 RID: 20055
		public const byte RequestLucyPopup = 141;

		// Token: 0x04004E58 RID: 20056
		public const byte SyncProjectileTrackers = 142;

		// Token: 0x04004E59 RID: 20057
		public const byte CrystalInvasionRequestedToSkipWaitTime = 143;

		// Token: 0x04004E5A RID: 20058
		public const byte RequestQuestEffect = 144;

		// Token: 0x04004E5B RID: 20059
		public const byte SyncItemsWithShimmerDeprecated = 145;

		// Token: 0x04004E5C RID: 20060
		public const byte ShimmerActions = 146;

		// Token: 0x04004E5D RID: 20061
		public const byte SyncLoadout = 147;

		// Token: 0x04004E5E RID: 20062
		public const byte SyncItemCannotBeTakenByEnemiesDeprecated = 148;

		// Token: 0x04004E5F RID: 20063
		public const byte DeadCellsDisplayJarTryPlacing = 149;

		// Token: 0x04004E60 RID: 20064
		public const byte SpectatePlayer = 150;

		// Token: 0x04004E61 RID: 20065
		public const byte SyncItemDespawn = 151;

		// Token: 0x04004E62 RID: 20066
		public const byte ItemUseSound = 152;

		// Token: 0x04004E63 RID: 20067
		public const byte NPCDebuffDamage = 153;

		// Token: 0x04004E64 RID: 20068
		public const byte Ping = 154;

		// Token: 0x04004E65 RID: 20069
		public const byte SyncChestSize = 155;

		// Token: 0x04004E66 RID: 20070
		public const byte TELeashedEntityAnchorPlaceItem = 156;

		// Token: 0x04004E67 RID: 20071
		public const byte TeamChangeFromUI = 157;

		// Token: 0x04004E68 RID: 20072
		public const byte ExtraSpawnSectionLoaded = 158;

		// Token: 0x04004E69 RID: 20073
		public const byte RequestSection = 159;

		// Token: 0x04004E6A RID: 20074
		public const byte ItemPosition = 160;

		// Token: 0x04004E6B RID: 20075
		public const byte HostToken = 161;

		// Token: 0x04004E6C RID: 20076
		public const byte DamageNPCAck = 162;

		// Token: 0x04004E6D RID: 20077
		public const byte ServerInfo = 163;

		// Token: 0x04004E6E RID: 20078
		public const byte PlayerPlatformInfo = 164;

		// Token: 0x04004E6F RID: 20079
		public const byte CustomServerAck = 165;

		// Token: 0x04004E70 RID: 20080
		public static readonly byte Count = 166;
	}
}

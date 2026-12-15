using System;
using System.Collections.Generic;
using System.Linq;
using Terraria.GameContent.NetModules;
using Terraria.Net;

namespace Terraria.GameContent.Ambience
{
	// Token: 0x02000A4E RID: 2638
	public class AmbienceServer
	{
		// Token: 0x06004E34 RID: 20020 RVA: 0x006D0157 File Offset: 0x006CE357
		private static bool IsSunnyDay()
		{
			return !Main.IsItRaining && Main.dayTime && !Main.eclipse;
		}

		// Token: 0x06004E35 RID: 20021 RVA: 0x006D0171 File Offset: 0x006CE371
		private static bool IsSunset()
		{
			return Main.dayTime && Main.time > 40500.0;
		}

		// Token: 0x06004E36 RID: 20022 RVA: 0x006D018C File Offset: 0x006CE38C
		private static bool IsCalmNight()
		{
			return !Main.IsItRaining && !Main.dayTime && !Main.bloodMoon && !Main.pumpkinMoon && !Main.snowMoon;
		}

		// Token: 0x06004E37 RID: 20023 RVA: 0x006D01B4 File Offset: 0x006CE3B4
		public AmbienceServer()
		{
			this.ResetSpawnTime();
			this._spawnConditions[SkyEntityType.BirdsV] = new Func<bool>(AmbienceServer.IsSunnyDay);
			this._spawnConditions[SkyEntityType.Wyvern] = (() => AmbienceServer.IsSunnyDay() && Main.hardMode);
			this._spawnConditions[SkyEntityType.Airship] = (() => AmbienceServer.IsSunnyDay() && Main.IsItAHappyWindyDay);
			this._spawnConditions[SkyEntityType.AirBalloon] = (() => AmbienceServer.IsSunnyDay() && !Main.IsItAHappyWindyDay);
			this._spawnConditions[SkyEntityType.Eyeball] = (() => !Main.dayTime);
			this._spawnConditions[SkyEntityType.Butterflies] = (() => AmbienceServer.IsSunnyDay() && !Main.IsItAHappyWindyDay && !NPC.TooWindyForButterflies && NPC.butterflyChance < 6);
			this._spawnConditions[SkyEntityType.LostKite] = (() => Main.dayTime && !Main.eclipse && Main.IsItAHappyWindyDay);
			this._spawnConditions[SkyEntityType.Vulture] = (() => AmbienceServer.IsSunnyDay());
			this._spawnConditions[SkyEntityType.Bats] = (() => (AmbienceServer.IsSunset() && AmbienceServer.IsSunnyDay()) || AmbienceServer.IsCalmNight());
			this._spawnConditions[SkyEntityType.PixiePosse] = (() => AmbienceServer.IsSunnyDay() || AmbienceServer.IsCalmNight());
			this._spawnConditions[SkyEntityType.Seagulls] = (() => AmbienceServer.IsSunnyDay());
			this._spawnConditions[SkyEntityType.SlimeBalloons] = (() => AmbienceServer.IsSunnyDay() && Main.IsItAHappyWindyDay);
			this._spawnConditions[SkyEntityType.Gastropods] = (() => AmbienceServer.IsCalmNight());
			this._spawnConditions[SkyEntityType.Pegasus] = (() => AmbienceServer.IsSunnyDay());
			this._spawnConditions[SkyEntityType.EaterOfSouls] = (() => AmbienceServer.IsSunnyDay() || AmbienceServer.IsCalmNight());
			this._spawnConditions[SkyEntityType.Crimera] = (() => AmbienceServer.IsSunnyDay() || AmbienceServer.IsCalmNight());
			this._spawnConditions[SkyEntityType.Hellbats] = (() => true);
			this._secondarySpawnConditionsPerPlayer[SkyEntityType.Vulture] = ((Player player) => player.ZoneDesert);
			this._secondarySpawnConditionsPerPlayer[SkyEntityType.PixiePosse] = ((Player player) => player.ZoneHallow);
			this._secondarySpawnConditionsPerPlayer[SkyEntityType.Seagulls] = ((Player player) => player.ZoneBeach);
			this._secondarySpawnConditionsPerPlayer[SkyEntityType.Gastropods] = ((Player player) => player.ZoneHallow);
			this._secondarySpawnConditionsPerPlayer[SkyEntityType.Pegasus] = ((Player player) => player.ZoneHallow);
			this._secondarySpawnConditionsPerPlayer[SkyEntityType.EaterOfSouls] = ((Player player) => player.ZoneCorrupt);
			this._secondarySpawnConditionsPerPlayer[SkyEntityType.Crimera] = ((Player player) => player.ZoneCrimson);
			this._secondarySpawnConditionsPerPlayer[SkyEntityType.Bats] = ((Player player) => player.ZoneJungle);
		}

		// Token: 0x06004E38 RID: 20024 RVA: 0x006D061F File Offset: 0x006CE81F
		private bool IsPlayerAtRightHeightForType(SkyEntityType type, Player plr)
		{
			if (type == SkyEntityType.Hellbats)
			{
				return AmbienceServer.IsPlayerInAPlaceWhereTheyCanSeeAmbienceHell(plr);
			}
			return AmbienceServer.IsPlayerInAPlaceWhereTheyCanSeeAmbienceSky(plr);
		}

		// Token: 0x06004E39 RID: 20025 RVA: 0x006D0634 File Offset: 0x006CE834
		public void Update()
		{
			this.SpawnForcedEntities();
			if (this._updatesUntilNextAttempt > 0)
			{
				this._updatesUntilNextAttempt -= Main.dayRate;
				return;
			}
			this.ResetSpawnTime();
			IEnumerable<SkyEntityType> source = from pair in this._spawnConditions
			where pair.Value()
			select pair.Key;
			if (source.Count((SkyEntityType type) => true) == 0)
			{
				return;
			}
			Player player;
			AmbienceServer.FindPlayerThatCanSeeBackgroundAmbience(out player);
			if (player == null)
			{
				return;
			}
			IEnumerable<SkyEntityType> source2 = from type in source
			where this.IsPlayerAtRightHeightForType(type, player) && this._secondarySpawnConditionsPerPlayer.ContainsKey(type) && this._secondarySpawnConditionsPerPlayer[type](player)
			select type;
			int num = source2.Count((SkyEntityType type) => true);
			if (num == 0 || Main.rand.Next(5) < 3)
			{
				source2 = from type in source
				where this.IsPlayerAtRightHeightForType(type, player) && (!this._secondarySpawnConditionsPerPlayer.ContainsKey(type) || this._secondarySpawnConditionsPerPlayer[type](player))
				select type;
				num = source2.Count((SkyEntityType type) => true);
			}
			if (num == 0)
			{
				return;
			}
			SkyEntityType type2 = source2.ElementAt(Main.rand.Next(num));
			this.SpawnForPlayer(player, type2);
		}

		// Token: 0x06004E3A RID: 20026 RVA: 0x006D07A9 File Offset: 0x006CE9A9
		public void ResetSpawnTime()
		{
			this._updatesUntilNextAttempt = Main.rand.Next(600, 7200);
			if (Main.tenthAnniversaryWorld)
			{
				this._updatesUntilNextAttempt /= 2;
			}
		}

		// Token: 0x06004E3B RID: 20027 RVA: 0x006D07DA File Offset: 0x006CE9DA
		public void ForceEntitySpawn(AmbienceServer.AmbienceSpawnInfo info)
		{
			this._forcedSpawns.Add(info);
		}

		// Token: 0x06004E3C RID: 20028 RVA: 0x006D07E8 File Offset: 0x006CE9E8
		private void SpawnForcedEntities()
		{
			if (this._forcedSpawns.Count == 0)
			{
				return;
			}
			for (int i = this._forcedSpawns.Count - 1; i >= 0; i--)
			{
				AmbienceServer.AmbienceSpawnInfo ambienceSpawnInfo = this._forcedSpawns[i];
				Player player;
				if (ambienceSpawnInfo.targetPlayer == -1)
				{
					AmbienceServer.FindPlayerThatCanSeeBackgroundAmbience(out player);
				}
				else
				{
					player = Main.player[ambienceSpawnInfo.targetPlayer];
				}
				if (player != null && this.IsPlayerAtRightHeightForType(ambienceSpawnInfo.skyEntityType, player))
				{
					this.SpawnForPlayer(player, ambienceSpawnInfo.skyEntityType);
				}
				this._forcedSpawns.RemoveAt(i);
			}
		}

		// Token: 0x06004E3D RID: 20029 RVA: 0x006D0874 File Offset: 0x006CEA74
		private static void FindPlayerThatCanSeeBackgroundAmbience(out Player player)
		{
			player = null;
			int num = Main.player.Count((Player plr) => plr.active && AmbienceServer.IsPlayerInAPlaceWhereTheyCanSeeAmbience(plr));
			if (num == 0)
			{
				return;
			}
			player = (from plr in Main.player
			where plr.active && AmbienceServer.IsPlayerInAPlaceWhereTheyCanSeeAmbience(plr)
			select plr).ElementAt(Main.rand.Next(num));
		}

		// Token: 0x06004E3E RID: 20030 RVA: 0x006D08ED File Offset: 0x006CEAED
		private static bool IsPlayerInAPlaceWhereTheyCanSeeAmbience(Player plr)
		{
			return AmbienceServer.IsPlayerInAPlaceWhereTheyCanSeeAmbienceSky(plr) || AmbienceServer.IsPlayerInAPlaceWhereTheyCanSeeAmbienceHell(plr);
		}

		// Token: 0x06004E3F RID: 20031 RVA: 0x006D08FF File Offset: 0x006CEAFF
		private static bool IsPlayerInAPlaceWhereTheyCanSeeAmbienceSky(Player plr)
		{
			return (double)plr.position.Y <= Main.worldSurface * 16.0 + 1600.0;
		}

		// Token: 0x06004E40 RID: 20032 RVA: 0x006D092B File Offset: 0x006CEB2B
		private static bool IsPlayerInAPlaceWhereTheyCanSeeAmbienceHell(Player plr)
		{
			return plr.position.Y >= (float)((Main.UnderworldLayer - 100) * 16);
		}

		// Token: 0x06004E41 RID: 20033 RVA: 0x006D0949 File Offset: 0x006CEB49
		private void SpawnForPlayer(Player player, SkyEntityType type)
		{
			NetManager.Instance.BroadcastOrLoopback(NetAmbienceModule.SerializeSkyEntitySpawn(player, type));
		}

		// Token: 0x0400758A RID: 30090
		private const int MINIMUM_SECONDS_BETWEEN_SPAWNS = 10;

		// Token: 0x0400758B RID: 30091
		private const int MAXIMUM_SECONDS_BETWEEN_SPAWNS = 120;

		// Token: 0x0400758C RID: 30092
		private readonly Dictionary<SkyEntityType, Func<bool>> _spawnConditions = new Dictionary<SkyEntityType, Func<bool>>();

		// Token: 0x0400758D RID: 30093
		private readonly Dictionary<SkyEntityType, Func<Player, bool>> _secondarySpawnConditionsPerPlayer = new Dictionary<SkyEntityType, Func<Player, bool>>();

		// Token: 0x0400758E RID: 30094
		private int _updatesUntilNextAttempt;

		// Token: 0x0400758F RID: 30095
		private List<AmbienceServer.AmbienceSpawnInfo> _forcedSpawns = new List<AmbienceServer.AmbienceSpawnInfo>();

		// Token: 0x02000A4F RID: 2639
		public struct AmbienceSpawnInfo
		{
			// Token: 0x04007590 RID: 30096
			public SkyEntityType skyEntityType;

			// Token: 0x04007591 RID: 30097
			public int targetPlayer;
		}
	}
}

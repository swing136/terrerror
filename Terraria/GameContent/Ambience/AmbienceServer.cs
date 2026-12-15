using System;
using System.Collections.Generic;
using System.Linq;
using Terraria.GameContent.NetModules;
using Terraria.Net;

namespace Terraria.GameContent.Ambience
{
	// Token: 0x02000765 RID: 1893
	public class AmbienceServer
	{
		// Token: 0x06003AC4 RID: 15044 RVA: 0x005FE162 File Offset: 0x005FC362
		private static bool IsSunnyDay()
		{
			return !Main.IsItRaining && Main.dayTime && !Main.eclipse;
		}

		// Token: 0x06003AC5 RID: 15045 RVA: 0x005FE17C File Offset: 0x005FC37C
		private static bool IsSunset()
		{
			return Main.dayTime && Main.time > 40500.0;
		}

		// Token: 0x06003AC6 RID: 15046 RVA: 0x005FE197 File Offset: 0x005FC397
		private static bool IsCalmNight()
		{
			return !Main.IsItRaining && !Main.dayTime && !Main.bloodMoon && !Main.pumpkinMoon && !Main.snowMoon;
		}

		// Token: 0x06003AC7 RID: 15047 RVA: 0x005FE1C0 File Offset: 0x005FC3C0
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

		// Token: 0x06003AC8 RID: 15048 RVA: 0x005FE62B File Offset: 0x005FC82B
		private bool IsPlayerAtRightHeightForType(SkyEntityType type, Player plr)
		{
			if (type == SkyEntityType.Hellbats)
			{
				return AmbienceServer.IsPlayerInAPlaceWhereTheyCanSeeAmbienceHell(plr);
			}
			return AmbienceServer.IsPlayerInAPlaceWhereTheyCanSeeAmbienceSky(plr);
		}

		// Token: 0x06003AC9 RID: 15049 RVA: 0x005FE640 File Offset: 0x005FC840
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

		// Token: 0x06003ACA RID: 15050 RVA: 0x005FE7B5 File Offset: 0x005FC9B5
		public void ResetSpawnTime()
		{
			this._updatesUntilNextAttempt = Main.rand.Next(600, 7200);
			if (Main.tenthAnniversaryWorld)
			{
				this._updatesUntilNextAttempt /= 2;
			}
		}

		// Token: 0x06003ACB RID: 15051 RVA: 0x005FE7E6 File Offset: 0x005FC9E6
		public void ForceEntitySpawn(AmbienceServer.AmbienceSpawnInfo info)
		{
			this._forcedSpawns.Add(info);
		}

		// Token: 0x06003ACC RID: 15052 RVA: 0x005FE7F4 File Offset: 0x005FC9F4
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

		// Token: 0x06003ACD RID: 15053 RVA: 0x005FE880 File Offset: 0x005FCA80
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

		// Token: 0x06003ACE RID: 15054 RVA: 0x005FE8F9 File Offset: 0x005FCAF9
		private static bool IsPlayerInAPlaceWhereTheyCanSeeAmbience(Player plr)
		{
			return AmbienceServer.IsPlayerInAPlaceWhereTheyCanSeeAmbienceSky(plr) || AmbienceServer.IsPlayerInAPlaceWhereTheyCanSeeAmbienceHell(plr);
		}

		// Token: 0x06003ACF RID: 15055 RVA: 0x005FE90B File Offset: 0x005FCB0B
		private static bool IsPlayerInAPlaceWhereTheyCanSeeAmbienceSky(Player plr)
		{
			return (double)plr.position.Y <= Main.worldSurface * 16.0 + 1600.0;
		}

		// Token: 0x06003AD0 RID: 15056 RVA: 0x005FE937 File Offset: 0x005FCB37
		private static bool IsPlayerInAPlaceWhereTheyCanSeeAmbienceHell(Player plr)
		{
			return plr.position.Y >= (float)((Main.UnderworldLayer - 100) * 16);
		}

		// Token: 0x06003AD1 RID: 15057 RVA: 0x005FE955 File Offset: 0x005FCB55
		private void SpawnForPlayer(Player player, SkyEntityType type)
		{
			NetManager.Instance.BroadcastOrLoopback(NetAmbienceModule.SerializeSkyEntitySpawn(player, type));
		}

		// Token: 0x04006742 RID: 26434
		private const int MINIMUM_SECONDS_BETWEEN_SPAWNS = 10;

		// Token: 0x04006743 RID: 26435
		private const int MAXIMUM_SECONDS_BETWEEN_SPAWNS = 120;

		// Token: 0x04006744 RID: 26436
		private readonly Dictionary<SkyEntityType, Func<bool>> _spawnConditions = new Dictionary<SkyEntityType, Func<bool>>();

		// Token: 0x04006745 RID: 26437
		private readonly Dictionary<SkyEntityType, Func<Player, bool>> _secondarySpawnConditionsPerPlayer = new Dictionary<SkyEntityType, Func<Player, bool>>();

		// Token: 0x04006746 RID: 26438
		private int _updatesUntilNextAttempt;

		// Token: 0x04006747 RID: 26439
		private List<AmbienceServer.AmbienceSpawnInfo> _forcedSpawns = new List<AmbienceServer.AmbienceSpawnInfo>();

		// Token: 0x02000766 RID: 1894
		public struct AmbienceSpawnInfo
		{
			// Token: 0x04006748 RID: 26440
			public SkyEntityType skyEntityType;

			// Token: 0x04006749 RID: 26441
			public int targetPlayer;
		}
	}
}

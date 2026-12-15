using System;
using System.Collections.Generic;
using System.IO;
using Terraria.GameContent.NetModules;
using Terraria.Net;

namespace Terraria.GameContent.Creative
{
	// Token: 0x0200090F RID: 2319
	public class CreativePowerManager
	{
		// Token: 0x060047E1 RID: 18401 RVA: 0x0069DD13 File Offset: 0x0069BF13
		private CreativePowerManager()
		{
		}

		// Token: 0x060047E2 RID: 18402 RVA: 0x0069DD34 File Offset: 0x0069BF34
		public void Register<T>(string nameInServerConfig) where T : ICreativePower, new()
		{
			T t = Activator.CreateInstance<T>();
			CreativePowerManager.PowerTypeStorage<T>.Power = t;
			CreativePowerManager.PowerTypeStorage<T>.Id = this._powersCount;
			CreativePowerManager.PowerTypeStorage<T>.Name = nameInServerConfig;
			t.DefaultPermissionLevel = PowerPermissionLevel.CanBeChangedByEveryone;
			t.CurrentPermissionLevel = PowerPermissionLevel.CanBeChangedByEveryone;
			this._powersById[this._powersCount] = t;
			this._powersByName[nameInServerConfig] = t;
			t.PowerId = this._powersCount;
			t.ServerConfigName = nameInServerConfig;
			this._powersCount += 1;
		}

		// Token: 0x060047E3 RID: 18403 RVA: 0x0069DDD3 File Offset: 0x0069BFD3
		public T GetPower<T>() where T : ICreativePower
		{
			return CreativePowerManager.PowerTypeStorage<T>.Power;
		}

		// Token: 0x060047E4 RID: 18404 RVA: 0x0069DDDA File Offset: 0x0069BFDA
		public ushort GetPowerId<T>() where T : ICreativePower
		{
			return CreativePowerManager.PowerTypeStorage<T>.Id;
		}

		// Token: 0x060047E5 RID: 18405 RVA: 0x0069DDE1 File Offset: 0x0069BFE1
		public bool TryGetPower(ushort id, out ICreativePower power)
		{
			return this._powersById.TryGetValue(id, out power);
		}

		// Token: 0x060047E6 RID: 18406 RVA: 0x0069DDF0 File Offset: 0x0069BFF0
		public static void TryListingPermissionsFrom(string line)
		{
			int length = "journeypermission_".Length;
			if (line.Length < length)
			{
				return;
			}
			if (!line.ToLower().StartsWith("journeypermission_"))
			{
				return;
			}
			string[] array = line.Substring(length).Split(new char[]
			{
				'='
			});
			if (array.Length != 2)
			{
				return;
			}
			int value;
			if (!int.TryParse(array[1].Trim(), out value))
			{
				return;
			}
			PowerPermissionLevel powerPermissionLevel = (PowerPermissionLevel)Utils.Clamp<int>(value, 0, 2);
			string key = array[0].Trim().ToLower();
			CreativePowerManager.Initialize();
			ICreativePower creativePower;
			if (!CreativePowerManager.Instance._powersByName.TryGetValue(key, out creativePower))
			{
				return;
			}
			creativePower.DefaultPermissionLevel = powerPermissionLevel;
			creativePower.CurrentPermissionLevel = powerPermissionLevel;
		}

		// Token: 0x060047E7 RID: 18407 RVA: 0x0069DE9C File Offset: 0x0069C09C
		public static void Initialize()
		{
			if (CreativePowerManager._initialized)
			{
				return;
			}
			CreativePowerManager.Instance.Register<CreativePowers.FreezeTime>("time_setfrozen");
			CreativePowerManager.Instance.Register<CreativePowers.StartDayImmediately>("time_setdawn");
			CreativePowerManager.Instance.Register<CreativePowers.StartNoonImmediately>("time_setnoon");
			CreativePowerManager.Instance.Register<CreativePowers.StartNightImmediately>("time_setdusk");
			CreativePowerManager.Instance.Register<CreativePowers.StartMidnightImmediately>("time_setmidnight");
			CreativePowerManager.Instance.Register<CreativePowers.GodmodePower>("godmode");
			CreativePowerManager.Instance.Register<CreativePowers.ModifyWindDirectionAndStrength>("wind_setstrength");
			CreativePowerManager.Instance.Register<CreativePowers.ModifyRainPower>("rain_setstrength");
			CreativePowerManager.Instance.Register<CreativePowers.ModifyTimeRate>("time_setspeed");
			CreativePowerManager.Instance.Register<CreativePowers.FreezeRainPower>("rain_setfrozen");
			CreativePowerManager.Instance.Register<CreativePowers.FreezeWindDirectionAndStrength>("wind_setfrozen");
			CreativePowerManager.Instance.Register<CreativePowers.FarPlacementRangePower>("increaseplacementrange");
			CreativePowerManager.Instance.Register<CreativePowers.DifficultySliderPower>("setdifficulty");
			CreativePowerManager.Instance.Register<CreativePowers.StopBiomeSpreadPower>("biomespread_setfrozen");
			CreativePowerManager.Instance.Register<CreativePowers.SpawnRateSliderPerPlayerPower>("setspawnrate");
			CreativePowerManager._initialized = true;
		}

		// Token: 0x060047E8 RID: 18408 RVA: 0x0069DF98 File Offset: 0x0069C198
		public void Reset()
		{
			foreach (KeyValuePair<ushort, ICreativePower> keyValuePair in this._powersById)
			{
				keyValuePair.Value.CurrentPermissionLevel = keyValuePair.Value.DefaultPermissionLevel;
				IPersistentPerWorldContent persistentPerWorldContent = keyValuePair.Value as IPersistentPerWorldContent;
				if (persistentPerWorldContent != null)
				{
					persistentPerWorldContent.Reset();
				}
				IPersistentPerPlayerContent persistentPerPlayerContent = keyValuePair.Value as IPersistentPerPlayerContent;
				if (persistentPerPlayerContent != null)
				{
					persistentPerPlayerContent.Reset();
				}
			}
		}

		// Token: 0x060047E9 RID: 18409 RVA: 0x0069E028 File Offset: 0x0069C228
		public void SaveToWorld(BinaryWriter writer)
		{
			foreach (KeyValuePair<ushort, ICreativePower> keyValuePair in this._powersById)
			{
				IPersistentPerWorldContent persistentPerWorldContent = keyValuePair.Value as IPersistentPerWorldContent;
				if (persistentPerWorldContent != null)
				{
					writer.Write(true);
					writer.Write(keyValuePair.Key);
					persistentPerWorldContent.Save(writer);
				}
			}
			writer.Write(false);
		}

		// Token: 0x060047EA RID: 18410 RVA: 0x0069E0A8 File Offset: 0x0069C2A8
		public void LoadFromWorld(BinaryReader reader, int versionGameWasLastSavedOn)
		{
			while (reader.ReadBoolean())
			{
				ushort key = reader.ReadUInt16();
				ICreativePower creativePower;
				if (!this._powersById.TryGetValue(key, out creativePower))
				{
					break;
				}
				IPersistentPerWorldContent persistentPerWorldContent = creativePower as IPersistentPerWorldContent;
				if (persistentPerWorldContent == null)
				{
					break;
				}
				persistentPerWorldContent.Load(reader, versionGameWasLastSavedOn);
			}
		}

		// Token: 0x060047EB RID: 18411 RVA: 0x0069E0E8 File Offset: 0x0069C2E8
		public void ValidateWorld(BinaryReader reader, int versionGameWasLastSavedOn)
		{
			while (reader.ReadBoolean())
			{
				ushort key = reader.ReadUInt16();
				ICreativePower creativePower;
				if (!this._powersById.TryGetValue(key, out creativePower))
				{
					break;
				}
				IPersistentPerWorldContent persistentPerWorldContent = creativePower as IPersistentPerWorldContent;
				if (persistentPerWorldContent == null)
				{
					break;
				}
				persistentPerWorldContent.ValidateWorld(reader, versionGameWasLastSavedOn);
			}
		}

		// Token: 0x060047EC RID: 18412 RVA: 0x0069E128 File Offset: 0x0069C328
		public void SyncThingsToJoiningPlayer(int playerIndex)
		{
			foreach (KeyValuePair<ushort, ICreativePower> keyValuePair in this._powersById)
			{
				NetPacket packet = NetCreativePowerPermissionsModule.SerializeCurrentPowerPermissionLevel(keyValuePair.Key, (int)keyValuePair.Value.CurrentPermissionLevel);
				NetManager.Instance.SendToClient(packet, playerIndex);
			}
			foreach (KeyValuePair<ushort, ICreativePower> keyValuePair2 in this._powersById)
			{
				IOnPlayerJoining onPlayerJoining = keyValuePair2.Value as IOnPlayerJoining;
				if (onPlayerJoining != null)
				{
					onPlayerJoining.OnPlayerJoining(playerIndex);
				}
			}
		}

		// Token: 0x060047ED RID: 18413 RVA: 0x0069E1F0 File Offset: 0x0069C3F0
		public void SaveToPlayer(Player player, BinaryWriter writer)
		{
			foreach (KeyValuePair<ushort, ICreativePower> keyValuePair in this._powersById)
			{
				IPersistentPerPlayerContent persistentPerPlayerContent = keyValuePair.Value as IPersistentPerPlayerContent;
				if (persistentPerPlayerContent != null)
				{
					writer.Write(true);
					writer.Write(keyValuePair.Key);
					persistentPerPlayerContent.Save(player, writer);
				}
			}
			writer.Write(false);
		}

		// Token: 0x060047EE RID: 18414 RVA: 0x0069E270 File Offset: 0x0069C470
		public void LoadToPlayer(Player player, BinaryReader reader, int versionGameWasLastSavedOn)
		{
			while (reader.ReadBoolean())
			{
				ushort key = reader.ReadUInt16();
				ICreativePower creativePower;
				if (!this._powersById.TryGetValue(key, out creativePower))
				{
					break;
				}
				IPersistentPerPlayerContent persistentPerPlayerContent = creativePower as IPersistentPerPlayerContent;
				if (persistentPerPlayerContent != null)
				{
					persistentPerPlayerContent.Load(player, reader, versionGameWasLastSavedOn);
				}
			}
			if (player.difficulty != 3)
			{
				this.ResetPowersForPlayer(player);
			}
		}

		// Token: 0x060047EF RID: 18415 RVA: 0x0069E2C4 File Offset: 0x0069C4C4
		public void ApplyLoadedDataToPlayer(Player player)
		{
			foreach (KeyValuePair<ushort, ICreativePower> keyValuePair in this._powersById)
			{
				IPersistentPerPlayerContent persistentPerPlayerContent = keyValuePair.Value as IPersistentPerPlayerContent;
				if (persistentPerPlayerContent != null)
				{
					persistentPerPlayerContent.ApplyLoadedDataToOutOfPlayerFields(player);
				}
			}
		}

		// Token: 0x060047F0 RID: 18416 RVA: 0x0069E328 File Offset: 0x0069C528
		public void ResetPowersForPlayer(Player player)
		{
			foreach (KeyValuePair<ushort, ICreativePower> keyValuePair in this._powersById)
			{
				IPersistentPerPlayerContent persistentPerPlayerContent = keyValuePair.Value as IPersistentPerPlayerContent;
				if (persistentPerPlayerContent != null)
				{
					persistentPerPlayerContent.ResetDataForNewPlayer(player);
				}
			}
		}

		// Token: 0x060047F1 RID: 18417 RVA: 0x0069E38C File Offset: 0x0069C58C
		public void ResetDataForNewPlayer(Player player)
		{
			foreach (KeyValuePair<ushort, ICreativePower> keyValuePair in this._powersById)
			{
				IPersistentPerPlayerContent persistentPerPlayerContent = keyValuePair.Value as IPersistentPerPlayerContent;
				if (persistentPerPlayerContent != null)
				{
					persistentPerPlayerContent.Reset();
					persistentPerPlayerContent.ResetDataForNewPlayer(player);
				}
			}
		}

		// Token: 0x04007225 RID: 29221
		public static readonly CreativePowerManager Instance = new CreativePowerManager();

		// Token: 0x04007226 RID: 29222
		private Dictionary<ushort, ICreativePower> _powersById = new Dictionary<ushort, ICreativePower>();

		// Token: 0x04007227 RID: 29223
		private Dictionary<string, ICreativePower> _powersByName = new Dictionary<string, ICreativePower>();

		// Token: 0x04007228 RID: 29224
		private ushort _powersCount;

		// Token: 0x04007229 RID: 29225
		private static bool _initialized = false;

		// Token: 0x0400722A RID: 29226
		private const string _powerPermissionsLineHeader = "journeypermission_";

		// Token: 0x02000910 RID: 2320
		private class PowerTypeStorage<T> where T : ICreativePower
		{
			// Token: 0x0400722B RID: 29227
			public static ushort Id;

			// Token: 0x0400722C RID: 29228
			public static string Name;

			// Token: 0x0400722D RID: 29229
			public static T Power;
		}
	}
}

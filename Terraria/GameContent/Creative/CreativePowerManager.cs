using System;
using System.Collections.Generic;
using System.IO;
using Terraria.GameContent.NetModules;
using Terraria.Net;

namespace Terraria.GameContent.Creative
{
	// Token: 0x020006C9 RID: 1737
	public class CreativePowerManager
	{
		// Token: 0x060037A8 RID: 14248 RVA: 0x005ECA93 File Offset: 0x005EAC93
		private CreativePowerManager()
		{
		}

		// Token: 0x060037A9 RID: 14249 RVA: 0x005ECAB4 File Offset: 0x005EACB4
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

		// Token: 0x060037AA RID: 14250 RVA: 0x005ECB53 File Offset: 0x005EAD53
		public T GetPower<T>() where T : ICreativePower
		{
			return CreativePowerManager.PowerTypeStorage<T>.Power;
		}

		// Token: 0x060037AB RID: 14251 RVA: 0x005ECB5A File Offset: 0x005EAD5A
		public ushort GetPowerId<T>() where T : ICreativePower
		{
			return CreativePowerManager.PowerTypeStorage<T>.Id;
		}

		// Token: 0x060037AC RID: 14252 RVA: 0x005ECB61 File Offset: 0x005EAD61
		public bool TryGetPower(ushort id, out ICreativePower power)
		{
			return this._powersById.TryGetValue(id, out power);
		}

		// Token: 0x060037AD RID: 14253 RVA: 0x005ECB70 File Offset: 0x005EAD70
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

		// Token: 0x060037AE RID: 14254 RVA: 0x005ECC1C File Offset: 0x005EAE1C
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

		// Token: 0x060037AF RID: 14255 RVA: 0x005ECD18 File Offset: 0x005EAF18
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

		// Token: 0x060037B0 RID: 14256 RVA: 0x005ECDA8 File Offset: 0x005EAFA8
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

		// Token: 0x060037B1 RID: 14257 RVA: 0x005ECE28 File Offset: 0x005EB028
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

		// Token: 0x060037B2 RID: 14258 RVA: 0x005ECE68 File Offset: 0x005EB068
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

		// Token: 0x060037B3 RID: 14259 RVA: 0x005ECEA8 File Offset: 0x005EB0A8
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

		// Token: 0x060037B4 RID: 14260 RVA: 0x005ECF70 File Offset: 0x005EB170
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

		// Token: 0x060037B5 RID: 14261 RVA: 0x005ECFF0 File Offset: 0x005EB1F0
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

		// Token: 0x060037B6 RID: 14262 RVA: 0x005ED044 File Offset: 0x005EB244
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

		// Token: 0x060037B7 RID: 14263 RVA: 0x005ED0A8 File Offset: 0x005EB2A8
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

		// Token: 0x060037B8 RID: 14264 RVA: 0x005ED10C File Offset: 0x005EB30C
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

		// Token: 0x040065B9 RID: 26041
		public static readonly CreativePowerManager Instance = new CreativePowerManager();

		// Token: 0x040065BA RID: 26042
		private Dictionary<ushort, ICreativePower> _powersById = new Dictionary<ushort, ICreativePower>();

		// Token: 0x040065BB RID: 26043
		private Dictionary<string, ICreativePower> _powersByName = new Dictionary<string, ICreativePower>();

		// Token: 0x040065BC RID: 26044
		private ushort _powersCount;

		// Token: 0x040065BD RID: 26045
		private static bool _initialized = false;

		// Token: 0x040065BE RID: 26046
		private const string _powerPermissionsLineHeader = "journeypermission_";

		// Token: 0x020006CA RID: 1738
		private class PowerTypeStorage<T> where T : ICreativePower
		{
			// Token: 0x040065BF RID: 26047
			public static ushort Id;

			// Token: 0x040065C0 RID: 26048
			public static string Name;

			// Token: 0x040065C1 RID: 26049
			public static T Power;
		}
	}
}

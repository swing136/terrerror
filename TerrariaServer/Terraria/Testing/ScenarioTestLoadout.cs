using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Utilities;

namespace Terraria.Testing
{
	// Token: 0x0200026D RID: 621
	public class ScenarioTestLoadout
	{
		// Token: 0x06001FBE RID: 8126 RVA: 0x00525E6C File Offset: 0x0052406C
		public void Prepare(Player player)
		{
			this.DayTime = Main.dayTime;
			this.TimeOfDay = (int)Main.time;
			this.SelectedItem = player.selectedItem;
			this.Life = player.statLife;
			this.LifeMax = player.statLifeMax;
			this.Mana = player.statMana;
			this.ManaMax = player.statManaMax;
			this.Fill(this.Minions);
			this.Fill(player.inventory, this.Items_Inventory, 0, 10);
			this.Fill(player.inventory, this.Items_Inventory, 54, 58);
			this.Fill(player.armor, this.Items_Armor, 0, player.armor.Length);
			this.Fill(player.miscEquips, this.Items_Equipment, 0, player.miscEquips.Length);
			this.Fill(player, this.Buffs);
		}

		// Token: 0x06001FBF RID: 8127 RVA: 0x00525F48 File Offset: 0x00524148
		public void Apply(Player player)
		{
			if (Main.netMode != 1)
			{
				Main.dayTime = this.DayTime;
				Main.time = (double)this.TimeOfDay;
			}
			player.statLife = this.Life;
			player.statLifeMax = this.LifeMax;
			player.statMana = this.Mana;
			player.statManaMax = this.ManaMax;
			player.selectedItemState.Select(this.SelectedItem);
			this.Apply(player.inventory, this.Items_Inventory);
			this.Apply(player.inventory, this.Items_Ammo);
			this.Apply(player.armor, this.Items_Armor);
			this.Apply(player.miscEquips, this.Items_Equipment);
			this.Apply(player, this.Minions);
			this.Apply(player, this.Buffs);
		}

		// Token: 0x06001FC0 RID: 8128 RVA: 0x00526018 File Offset: 0x00524218
		public void Fill(List<ScenarioTestLoadout.MinionRecord> records)
		{
			for (int i = 0; i < 1000; i++)
			{
				Projectile projectile = Main.projectile[i];
				if (projectile.active && projectile.owner == Main.myPlayer && projectile.MinionSpawnInfo != null)
				{
					MinionSpawnFromInventoryItem minionSpawnFromInventoryItem = projectile.MinionSpawnInfo as MinionSpawnFromInventoryItem;
					if (minionSpawnFromInventoryItem != null)
					{
						records.Add(new ScenarioTestLoadout.MinionRecord
						{
							ItemType = minionSpawnFromInventoryItem.ItemType,
							ItemPrefix = minionSpawnFromInventoryItem.ItemPrefix
						});
					}
				}
			}
		}

		// Token: 0x06001FC1 RID: 8129 RVA: 0x0052608C File Offset: 0x0052428C
		public void Apply(Player player, List<ScenarioTestLoadout.MinionRecord> records)
		{
			foreach (Projectile projectile2 in Main.projectile)
			{
				if (projectile2.active && projectile2.owner == Main.myPlayer && projectile2.minionSlots > 0)
				{
					projectile2.Kill();
				}
			}
			MinionRespawner minionRespawner = new MinionRespawner();
			minionRespawner.Replace(from x in records
			select new MinionSpawnFromInventoryItem(x.ItemType, x.ItemPrefix));
			minionRespawner.RestoreMinionsFor(player);
		}

		// Token: 0x06001FC2 RID: 8130 RVA: 0x0052610C File Offset: 0x0052430C
		public void Fill(Player player, List<ScenarioTestLoadout.BuffRecord> records)
		{
			for (int i = 0; i < Player.maxBuffs; i++)
			{
				if (player.buffType[i] != 0)
				{
					records.Add(new ScenarioTestLoadout.BuffRecord
					{
						Index = i,
						Type = BuffID.Search.GetName(player.buffType[i]),
						Time = player.buffTime[i]
					});
				}
			}
		}

		// Token: 0x06001FC3 RID: 8131 RVA: 0x0052616C File Offset: 0x0052436C
		public void Apply(Player player, List<ScenarioTestLoadout.BuffRecord> records)
		{
			foreach (ScenarioTestLoadout.BuffRecord buffRecord in records)
			{
				player.buffType[buffRecord.Index] = BuffID.Search.GetId(buffRecord.Type);
				player.buffTime[buffRecord.Index] = buffRecord.Time;
			}
		}

		// Token: 0x06001FC4 RID: 8132 RVA: 0x005261E4 File Offset: 0x005243E4
		public void Fill(Item[] items, List<ScenarioTestLoadout.ItemRecord> records, int rangeStart, int rangeEndExclusive)
		{
			for (int i = rangeStart; i < rangeEndExclusive; i++)
			{
				Item item = items[i];
				records.Add(new ScenarioTestLoadout.ItemRecord
				{
					Index = i,
					Type = ItemID.Search.GetName(item.type),
					Prefix = (int)item.prefix,
					Stack = item.stack
				});
			}
		}

		// Token: 0x06001FC5 RID: 8133 RVA: 0x00526244 File Offset: 0x00524444
		public void Apply(Item[] items, List<ScenarioTestLoadout.ItemRecord> records)
		{
			foreach (ScenarioTestLoadout.ItemRecord itemRecord in records)
			{
				int type;
				if (ItemID.Search.TryGetId(itemRecord.Type, out type))
				{
					Item item = new Item(type, null);
					item.Prefix(itemRecord.Prefix);
					item.stack = itemRecord.Stack;
					items[itemRecord.Index] = item;
				}
			}
		}

		// Token: 0x06001FC6 RID: 8134 RVA: 0x005262CC File Offset: 0x005244CC
		public static ScenarioTestLoadout Deserialize(string json)
		{
			return JsonConvert.DeserializeObject<ScenarioTestLoadout>(json, ScenarioTestLoadout.SerializerSettings);
		}

		// Token: 0x06001FC7 RID: 8135 RVA: 0x005262D9 File Offset: 0x005244D9
		public static string Serialize(ScenarioTestLoadout loadout)
		{
			return JsonConvert.SerializeObject(loadout, typeof(ScenarioTestLoadout), 1, ScenarioTestLoadout.SerializerSettings);
		}

		// Token: 0x06001FC8 RID: 8136 RVA: 0x005262F4 File Offset: 0x005244F4
		public static bool TryReadFromFriendlyName(out ScenarioTestLoadout config, string name)
		{
			config = null;
			string path = ScenarioTestLoadout.ToFilePath(name);
			bool result;
			try
			{
				if (!File.Exists(path))
				{
					result = false;
				}
				else
				{
					config = ScenarioTestLoadout.Deserialize(File.ReadAllText(path));
					result = true;
				}
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06001FC9 RID: 8137 RVA: 0x00526340 File Offset: 0x00524540
		public static bool TryReadFromFilePath(out ScenarioTestLoadout config, string FilePath)
		{
			config = null;
			bool result;
			try
			{
				if (!File.Exists(FilePath))
				{
					result = false;
				}
				else
				{
					config = ScenarioTestLoadout.Deserialize(File.ReadAllText(FilePath));
					result = true;
				}
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06001FCA RID: 8138 RVA: 0x00526384 File Offset: 0x00524584
		public static void Set(ScenarioTestLoadout config, string name)
		{
			Directory.CreateDirectory(ScenarioTestLoadout.LoadoutsPath);
			File.WriteAllText(ScenarioTestLoadout.ToFilePath(name), ScenarioTestLoadout.Serialize(config));
		}

		// Token: 0x06001FCB RID: 8139 RVA: 0x005263A2 File Offset: 0x005245A2
		private static string ToFilePath(string name)
		{
			return Path.Combine(ScenarioTestLoadout.LoadoutsPath, name + ".json");
		}

		// Token: 0x06001FCC RID: 8140 RVA: 0x005263BC File Offset: 0x005245BC
		public static void Clear(string name)
		{
			string path = ScenarioTestLoadout.ToFilePath(name);
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}

		// Token: 0x06001FCD RID: 8141 RVA: 0x005263DE File Offset: 0x005245DE
		public static string[] FindAll()
		{
			if (!Directory.Exists(ScenarioTestLoadout.LoadoutsPath))
			{
				return new string[0];
			}
			return Directory.GetFiles(ScenarioTestLoadout.LoadoutsPath, "*json");
		}

		// Token: 0x04001AFE RID: 6910
		public bool DayTime;

		// Token: 0x04001AFF RID: 6911
		public int TimeOfDay;

		// Token: 0x04001B00 RID: 6912
		public int SelectedItem;

		// Token: 0x04001B01 RID: 6913
		public int Life;

		// Token: 0x04001B02 RID: 6914
		public int LifeMax;

		// Token: 0x04001B03 RID: 6915
		public int Mana;

		// Token: 0x04001B04 RID: 6916
		public int ManaMax;

		// Token: 0x04001B05 RID: 6917
		public List<ScenarioTestLoadout.MinionRecord> Minions = new List<ScenarioTestLoadout.MinionRecord>();

		// Token: 0x04001B06 RID: 6918
		public List<ScenarioTestLoadout.ItemRecord> Items_Inventory = new List<ScenarioTestLoadout.ItemRecord>();

		// Token: 0x04001B07 RID: 6919
		public List<ScenarioTestLoadout.ItemRecord> Items_Ammo = new List<ScenarioTestLoadout.ItemRecord>();

		// Token: 0x04001B08 RID: 6920
		public List<ScenarioTestLoadout.ItemRecord> Items_Armor = new List<ScenarioTestLoadout.ItemRecord>();

		// Token: 0x04001B09 RID: 6921
		public List<ScenarioTestLoadout.ItemRecord> Items_Equipment = new List<ScenarioTestLoadout.ItemRecord>();

		// Token: 0x04001B0A RID: 6922
		public List<ScenarioTestLoadout.BuffRecord> Buffs = new List<ScenarioTestLoadout.BuffRecord>();

		// Token: 0x04001B0B RID: 6923
		private static readonly string LoadoutsPath = Path.Combine(Main.SavePath, "Loadouts");

		// Token: 0x04001B0C RID: 6924
		private static readonly JsonSerializerSettings SerializerSettings = new JsonSerializerSettings
		{
			ContractResolver = new EasyDeserializationJsonContractResolver(),
			TypeNameHandling = 4,
			DefaultValueHandling = 1
		};

		// Token: 0x0200026E RID: 622
		public class ItemRecord
		{
			// Token: 0x04001B0D RID: 6925
			public int Index;

			// Token: 0x04001B0E RID: 6926
			public string Type;

			// Token: 0x04001B0F RID: 6927
			public int Prefix;

			// Token: 0x04001B10 RID: 6928
			public int Stack;
		}

		// Token: 0x0200026F RID: 623
		public class BuffRecord
		{
			// Token: 0x04001B11 RID: 6929
			public int Index;

			// Token: 0x04001B12 RID: 6930
			public string Type;

			// Token: 0x04001B13 RID: 6931
			public int Time;
		}

		// Token: 0x02000270 RID: 624
		public class MinionRecord
		{
			// Token: 0x04001B14 RID: 6932
			public int ItemType;

			// Token: 0x04001B15 RID: 6933
			public int ItemPrefix;
		}
	}
}

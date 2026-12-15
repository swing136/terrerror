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
	// Token: 0x020002AE RID: 686
	public class ScenarioTestLoadout
	{
		// Token: 0x060022FD RID: 8957 RVA: 0x0054B000 File Offset: 0x00549200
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

		// Token: 0x060022FE RID: 8958 RVA: 0x0054B0DC File Offset: 0x005492DC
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

		// Token: 0x060022FF RID: 8959 RVA: 0x0054B1AC File Offset: 0x005493AC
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

		// Token: 0x06002300 RID: 8960 RVA: 0x0054B220 File Offset: 0x00549420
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

		// Token: 0x06002301 RID: 8961 RVA: 0x0054B2A0 File Offset: 0x005494A0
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

		// Token: 0x06002302 RID: 8962 RVA: 0x0054B300 File Offset: 0x00549500
		public void Apply(Player player, List<ScenarioTestLoadout.BuffRecord> records)
		{
			foreach (ScenarioTestLoadout.BuffRecord buffRecord in records)
			{
				player.buffType[buffRecord.Index] = BuffID.Search.GetId(buffRecord.Type);
				player.buffTime[buffRecord.Index] = buffRecord.Time;
			}
		}

		// Token: 0x06002303 RID: 8963 RVA: 0x0054B378 File Offset: 0x00549578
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

		// Token: 0x06002304 RID: 8964 RVA: 0x0054B3D8 File Offset: 0x005495D8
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

		// Token: 0x06002305 RID: 8965 RVA: 0x0054B460 File Offset: 0x00549660
		public static ScenarioTestLoadout Deserialize(string json)
		{
			return JsonConvert.DeserializeObject<ScenarioTestLoadout>(json, ScenarioTestLoadout.SerializerSettings);
		}

		// Token: 0x06002306 RID: 8966 RVA: 0x0054B46D File Offset: 0x0054966D
		public static string Serialize(ScenarioTestLoadout loadout)
		{
			return JsonConvert.SerializeObject(loadout, typeof(ScenarioTestLoadout), 1, ScenarioTestLoadout.SerializerSettings);
		}

		// Token: 0x06002307 RID: 8967 RVA: 0x0054B488 File Offset: 0x00549688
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

		// Token: 0x06002308 RID: 8968 RVA: 0x0054B4D4 File Offset: 0x005496D4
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

		// Token: 0x06002309 RID: 8969 RVA: 0x0054B518 File Offset: 0x00549718
		public static void Set(ScenarioTestLoadout config, string name)
		{
			Directory.CreateDirectory(ScenarioTestLoadout.LoadoutsPath);
			File.WriteAllText(ScenarioTestLoadout.ToFilePath(name), ScenarioTestLoadout.Serialize(config));
		}

		// Token: 0x0600230A RID: 8970 RVA: 0x0054B536 File Offset: 0x00549736
		private static string ToFilePath(string name)
		{
			return Path.Combine(ScenarioTestLoadout.LoadoutsPath, name + ".json");
		}

		// Token: 0x0600230B RID: 8971 RVA: 0x0054B550 File Offset: 0x00549750
		public static void Clear(string name)
		{
			string path = ScenarioTestLoadout.ToFilePath(name);
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}

		// Token: 0x0600230C RID: 8972 RVA: 0x0054B572 File Offset: 0x00549772
		public static string[] FindAll()
		{
			if (!Directory.Exists(ScenarioTestLoadout.LoadoutsPath))
			{
				return new string[0];
			}
			return Directory.GetFiles(ScenarioTestLoadout.LoadoutsPath, "*json");
		}

		// Token: 0x04001D00 RID: 7424
		public bool DayTime;

		// Token: 0x04001D01 RID: 7425
		public int TimeOfDay;

		// Token: 0x04001D02 RID: 7426
		public int SelectedItem;

		// Token: 0x04001D03 RID: 7427
		public int Life;

		// Token: 0x04001D04 RID: 7428
		public int LifeMax;

		// Token: 0x04001D05 RID: 7429
		public int Mana;

		// Token: 0x04001D06 RID: 7430
		public int ManaMax;

		// Token: 0x04001D07 RID: 7431
		public List<ScenarioTestLoadout.MinionRecord> Minions = new List<ScenarioTestLoadout.MinionRecord>();

		// Token: 0x04001D08 RID: 7432
		public List<ScenarioTestLoadout.ItemRecord> Items_Inventory = new List<ScenarioTestLoadout.ItemRecord>();

		// Token: 0x04001D09 RID: 7433
		public List<ScenarioTestLoadout.ItemRecord> Items_Ammo = new List<ScenarioTestLoadout.ItemRecord>();

		// Token: 0x04001D0A RID: 7434
		public List<ScenarioTestLoadout.ItemRecord> Items_Armor = new List<ScenarioTestLoadout.ItemRecord>();

		// Token: 0x04001D0B RID: 7435
		public List<ScenarioTestLoadout.ItemRecord> Items_Equipment = new List<ScenarioTestLoadout.ItemRecord>();

		// Token: 0x04001D0C RID: 7436
		public List<ScenarioTestLoadout.BuffRecord> Buffs = new List<ScenarioTestLoadout.BuffRecord>();

		// Token: 0x04001D0D RID: 7437
		private static readonly string LoadoutsPath = Path.Combine(Main.SavePath, "Loadouts");

		// Token: 0x04001D0E RID: 7438
		private static readonly JsonSerializerSettings SerializerSettings = new JsonSerializerSettings
		{
			ContractResolver = new EasyDeserializationJsonContractResolver(),
			TypeNameHandling = 4,
			DefaultValueHandling = 1
		};

		// Token: 0x020002AF RID: 687
		public class ItemRecord
		{
			// Token: 0x04001D0F RID: 7439
			public int Index;

			// Token: 0x04001D10 RID: 7440
			public string Type;

			// Token: 0x04001D11 RID: 7441
			public int Prefix;

			// Token: 0x04001D12 RID: 7442
			public int Stack;
		}

		// Token: 0x020002B0 RID: 688
		public class BuffRecord
		{
			// Token: 0x04001D13 RID: 7443
			public int Index;

			// Token: 0x04001D14 RID: 7444
			public string Type;

			// Token: 0x04001D15 RID: 7445
			public int Time;
		}

		// Token: 0x020002B1 RID: 689
		public class MinionRecord
		{
			// Token: 0x04001D16 RID: 7446
			public int ItemType;

			// Token: 0x04001D17 RID: 7447
			public int ItemPrefix;
		}
	}
}

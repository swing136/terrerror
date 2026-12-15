using System;
using System.IO;
using Terraria.DataStructures;

namespace Terraria
{
	// Token: 0x0200008D RID: 141
	public class EquipmentLoadout : IFixLoadedData
	{
		// Token: 0x06000962 RID: 2402 RVA: 0x002E77A5 File Offset: 0x002E59A5
		public EquipmentLoadout()
		{
			this.Armor = this.CreateItemArray(20);
			this.Dye = this.CreateItemArray(10);
			this.Hide = new bool[10];
		}

		// Token: 0x06000963 RID: 2403 RVA: 0x002E77D8 File Offset: 0x002E59D8
		private Item[] CreateItemArray(int length)
		{
			Item[] array = new Item[length];
			for (int i = 0; i < length; i++)
			{
				array[i] = new Item();
			}
			return array;
		}

		// Token: 0x06000964 RID: 2404 RVA: 0x002E7804 File Offset: 0x002E5A04
		public void Serialize(BinaryWriter writer)
		{
			for (int i = 0; i < this.Armor.Length; i++)
			{
				this.Armor[i].Serialize(writer, true);
			}
			for (int j = 0; j < this.Dye.Length; j++)
			{
				this.Dye[j].Serialize(writer, true);
			}
			for (int k = 0; k < this.Hide.Length; k++)
			{
				writer.Write(this.Hide[k]);
			}
		}

		// Token: 0x06000965 RID: 2405 RVA: 0x002E7878 File Offset: 0x002E5A78
		public void Deserialize(BinaryReader reader, int gameVersion)
		{
			for (int i = 0; i < this.Armor.Length; i++)
			{
				this.Armor[i].DeserializeFrom(reader, gameVersion >= 322);
			}
			for (int j = 0; j < this.Dye.Length; j++)
			{
				this.Dye[j].DeserializeFrom(reader, gameVersion >= 322);
			}
			for (int k = 0; k < this.Hide.Length; k++)
			{
				this.Hide[k] = reader.ReadBoolean();
			}
		}

		// Token: 0x06000966 RID: 2406 RVA: 0x002E7900 File Offset: 0x002E5B00
		public void Swap(Player player)
		{
			Item[] armor = player.armor;
			for (int i = 0; i < armor.Length; i++)
			{
				Utils.Swap<Item>(ref armor[i], ref this.Armor[i]);
			}
			Item[] dye = player.dye;
			for (int j = 0; j < dye.Length; j++)
			{
				Utils.Swap<Item>(ref dye[j], ref this.Dye[j]);
			}
			bool[] hideVisibleAccessory = player.hideVisibleAccessory;
			for (int k = 0; k < hideVisibleAccessory.Length; k++)
			{
				Utils.Swap<bool>(ref hideVisibleAccessory[k], ref this.Hide[k]);
			}
		}

		// Token: 0x06000967 RID: 2407 RVA: 0x002E79A0 File Offset: 0x002E5BA0
		public void TryDroppingItems(Player player, IEntitySource source)
		{
			for (int i = 0; i < this.Armor.Length; i++)
			{
				player.TryDroppingSingleItem(source, this.Armor[i]);
			}
			for (int j = 0; j < this.Dye.Length; j++)
			{
				player.TryDroppingSingleItem(source, this.Dye[j]);
			}
		}

		// Token: 0x06000968 RID: 2408 RVA: 0x002E79F4 File Offset: 0x002E5BF4
		public void FixLoadedData()
		{
			for (int i = 0; i < this.Armor.Length; i++)
			{
				this.Armor[i].FixAgainstExploit();
			}
			for (int j = 0; j < this.Dye.Length; j++)
			{
				this.Dye[j].FixAgainstExploit();
			}
			Player.FixLoadedData_EliminiateDuplicateAccessories(this.Armor);
		}

		// Token: 0x06000969 RID: 2409 RVA: 0x002E7A4C File Offset: 0x002E5C4C
		public void CopyVisuals(EquipmentLoadout other)
		{
			for (int i = 0; i < this.Armor.Length; i++)
			{
				this.Armor[i] = other.Armor[i].Clone();
			}
			for (int j = 0; j < this.Dye.Length; j++)
			{
				this.Dye[j] = other.Dye[j].Clone();
			}
		}

		// Token: 0x040006F4 RID: 1780
		public Item[] Armor;

		// Token: 0x040006F5 RID: 1781
		public Item[] Dye;

		// Token: 0x040006F6 RID: 1782
		public bool[] Hide;
	}
}

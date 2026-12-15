using System;
using System.IO;
using Terraria.DataStructures;

namespace Terraria
{
	// Token: 0x02000094 RID: 148
	public class EquipmentLoadout : IFixLoadedData
	{
		// Token: 0x06000B70 RID: 2928 RVA: 0x00279BD1 File Offset: 0x00277DD1
		public EquipmentLoadout()
		{
			this.Armor = this.CreateItemArray(20);
			this.Dye = this.CreateItemArray(10);
			this.Hide = new bool[10];
		}

		// Token: 0x06000B71 RID: 2929 RVA: 0x00279C04 File Offset: 0x00277E04
		private Item[] CreateItemArray(int length)
		{
			Item[] array = new Item[length];
			for (int i = 0; i < length; i++)
			{
				array[i] = new Item();
			}
			return array;
		}

		// Token: 0x06000B72 RID: 2930 RVA: 0x00279C30 File Offset: 0x00277E30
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

		// Token: 0x06000B73 RID: 2931 RVA: 0x00279CA4 File Offset: 0x00277EA4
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

		// Token: 0x06000B74 RID: 2932 RVA: 0x00279D2C File Offset: 0x00277F2C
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

		// Token: 0x06000B75 RID: 2933 RVA: 0x00279DCC File Offset: 0x00277FCC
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

		// Token: 0x06000B76 RID: 2934 RVA: 0x00279E20 File Offset: 0x00278020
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

		// Token: 0x06000B77 RID: 2935 RVA: 0x00279E78 File Offset: 0x00278078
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

		// Token: 0x04000BB2 RID: 2994
		public Item[] Armor;

		// Token: 0x04000BB3 RID: 2995
		public Item[] Dye;

		// Token: 0x04000BB4 RID: 2996
		public bool[] Hide;
	}
}

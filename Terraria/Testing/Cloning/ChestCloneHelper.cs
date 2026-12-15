using System;

namespace Terraria.Testing.Cloning
{
	// Token: 0x020002DF RID: 735
	public class ChestCloneHelper : BackupRestoreHelper<Chest>
	{
		// Token: 0x0600248D RID: 9357 RVA: 0x00550C54 File Offset: 0x0054EE54
		public override Chest TryQuickBackup(Chest src, DeepCloneContext ctx)
		{
			Chest chest = DeepCloning.ShallowClone<Chest>(src);
			if (chest.item != null)
			{
				Item[] array = chest.item = DeepCloning.ShallowClone<Item[]>(chest.item);
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = this.Backup(array[i]);
				}
			}
			return chest;
		}

		// Token: 0x0600248E RID: 9358 RVA: 0x00550CA0 File Offset: 0x0054EEA0
		private Item Backup(Item item)
		{
			if (!item.IsAir)
			{
				return DeepCloning.Clone<Item>(item, null);
			}
			return ChestCloneHelper._dummy;
		}

		// Token: 0x0600248F RID: 9359 RVA: 0x00550CB8 File Offset: 0x0054EEB8
		public override Chest TryQuickRestore(Chest backup, Chest current, DeepCloneContext ctx)
		{
			Chest chest = DeepCloning.ShallowClone<Chest>(backup);
			Item[] item = backup.item;
			if (item != null)
			{
				Array.Resize<Item>(ref current.item, item.Length);
				Item[] array = chest.item = current.item;
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = this.Restore(item[i], array[i]);
				}
			}
			return chest;
		}

		// Token: 0x06002490 RID: 9360 RVA: 0x00550D1C File Offset: 0x0054EF1C
		private Item Restore(Item backup, Item current)
		{
			if (current == null)
			{
				return DeepCloning.Clone<Item>(backup, null);
			}
			if (!current.IsNetStateDifferent(backup))
			{
				return current;
			}
			if (backup == ChestCloneHelper._dummy)
			{
				current.TurnToAir();
			}
			else
			{
				current.SetDefaults(backup.type, backup.Variant);
				current.stack = backup.stack;
				current.Prefix((int)backup.prefix);
				current.favorited = backup.favorited;
			}
			return current;
		}

		// Token: 0x04001E76 RID: 7798
		private static readonly Item _dummy = new Item();
	}
}

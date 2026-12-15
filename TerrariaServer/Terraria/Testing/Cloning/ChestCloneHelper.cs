using System;

namespace Terraria.Testing.Cloning
{
	// Token: 0x0200028C RID: 652
	public class ChestCloneHelper : BackupRestoreHelper<Chest>
	{
		// Token: 0x060020D9 RID: 8409 RVA: 0x00529508 File Offset: 0x00527708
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

		// Token: 0x060020DA RID: 8410 RVA: 0x00529554 File Offset: 0x00527754
		private Item Backup(Item item)
		{
			if (!item.IsAir)
			{
				return DeepCloning.Clone<Item>(item, null);
			}
			return ChestCloneHelper._dummy;
		}

		// Token: 0x060020DB RID: 8411 RVA: 0x0052956C File Offset: 0x0052776C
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

		// Token: 0x060020DC RID: 8412 RVA: 0x005295D0 File Offset: 0x005277D0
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

		// Token: 0x04001C03 RID: 7171
		private static readonly Item _dummy = new Item();
	}
}

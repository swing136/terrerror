using System;

namespace Terraria.Testing.Cloning
{
	// Token: 0x0200028A RID: 650
	public class ActiveCloneHelper<T> : BackupRestoreHelper<T> where T : class, new()
	{
		// Token: 0x060020CF RID: 8399 RVA: 0x0052945E File Offset: 0x0052765E
		public ActiveCloneHelper(Predicate<T> active, Action<T> setInactive)
		{
			this.Active = active;
			this.SetInactive = setInactive;
		}

		// Token: 0x060020D0 RID: 8400 RVA: 0x00529474 File Offset: 0x00527674
		public override T TryQuickBackup(T src, DeepCloneContext ctx)
		{
			if (this.Active(src))
			{
				return default(T);
			}
			return ActiveCloneHelper<T>._dummy;
		}

		// Token: 0x060020D1 RID: 8401 RVA: 0x005294A0 File Offset: 0x005276A0
		public override T TryQuickRestore(T backup, T current, DeepCloneContext ctx)
		{
			if (backup != ActiveCloneHelper<T>._dummy)
			{
				return default(T);
			}
			if (current == null)
			{
				current = Activator.CreateInstance<T>();
			}
			this.SetInactive(current);
			return current;
		}

		// Token: 0x04001BFF RID: 7167
		private static readonly T _dummy = Activator.CreateInstance<T>();

		// Token: 0x04001C00 RID: 7168
		private readonly Predicate<T> Active;

		// Token: 0x04001C01 RID: 7169
		private readonly Action<T> SetInactive;
	}
}

using System;

namespace Terraria.Testing.Cloning
{
	// Token: 0x020002DD RID: 733
	public class ActiveCloneHelper<T> : BackupRestoreHelper<T> where T : class, new()
	{
		// Token: 0x06002483 RID: 9347 RVA: 0x00550BA9 File Offset: 0x0054EDA9
		public ActiveCloneHelper(Predicate<T> active, Action<T> setInactive)
		{
			this.Active = active;
			this.SetInactive = setInactive;
		}

		// Token: 0x06002484 RID: 9348 RVA: 0x00550BC0 File Offset: 0x0054EDC0
		public override T TryQuickBackup(T src, DeepCloneContext ctx)
		{
			if (this.Active(src))
			{
				return default(T);
			}
			return ActiveCloneHelper<T>._dummy;
		}

		// Token: 0x06002485 RID: 9349 RVA: 0x00550BEC File Offset: 0x0054EDEC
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

		// Token: 0x04001E72 RID: 7794
		private static readonly T _dummy = Activator.CreateInstance<T>();

		// Token: 0x04001E73 RID: 7795
		private readonly Predicate<T> Active;

		// Token: 0x04001E74 RID: 7796
		private readonly Action<T> SetInactive;
	}
}

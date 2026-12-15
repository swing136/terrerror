using System;

namespace Terraria.Testing.Cloning
{
	// Token: 0x0200028B RID: 651
	public abstract class BackupRestoreHelper<T> where T : class
	{
		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x060020D3 RID: 8403 RVA: 0x005294F1 File Offset: 0x005276F1
		// (set) Token: 0x060020D4 RID: 8404 RVA: 0x005294F8 File Offset: 0x005276F8
		public static BackupRestoreHelper<T> Instance { get; private set; }

		// Token: 0x060020D5 RID: 8405 RVA: 0x00529500 File Offset: 0x00527700
		public static void Register(BackupRestoreHelper<T> helper)
		{
			BackupRestoreHelper<T>.Instance = helper;
		}

		// Token: 0x060020D6 RID: 8406
		public abstract T TryQuickBackup(T src, DeepCloneContext ctx);

		// Token: 0x060020D7 RID: 8407
		public abstract T TryQuickRestore(T backup, T current, DeepCloneContext ctx);
	}
}

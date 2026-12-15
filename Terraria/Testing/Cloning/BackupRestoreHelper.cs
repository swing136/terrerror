using System;

namespace Terraria.Testing.Cloning
{
	// Token: 0x020002DE RID: 734
	public abstract class BackupRestoreHelper<T> where T : class
	{
		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06002487 RID: 9351 RVA: 0x00550C3D File Offset: 0x0054EE3D
		// (set) Token: 0x06002488 RID: 9352 RVA: 0x00550C44 File Offset: 0x0054EE44
		public static BackupRestoreHelper<T> Instance { get; private set; }

		// Token: 0x06002489 RID: 9353 RVA: 0x00550C4C File Offset: 0x0054EE4C
		public static void Register(BackupRestoreHelper<T> helper)
		{
			BackupRestoreHelper<T>.Instance = helper;
		}

		// Token: 0x0600248A RID: 9354
		public abstract T TryQuickBackup(T src, DeepCloneContext ctx);

		// Token: 0x0600248B RID: 9355
		public abstract T TryQuickRestore(T backup, T current, DeepCloneContext ctx);
	}
}

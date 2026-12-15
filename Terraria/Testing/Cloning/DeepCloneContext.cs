using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Terraria.Testing.Cloning
{
	// Token: 0x020002F1 RID: 753
	public sealed class DeepCloneContext
	{
		// Token: 0x17000356 RID: 854
		// (get) Token: 0x06002505 RID: 9477 RVA: 0x00552644 File Offset: 0x00550844
		public bool IsBackup
		{
			get
			{
				return this._isBackup;
			}
		}

		// Token: 0x06002506 RID: 9478 RVA: 0x0055264C File Offset: 0x0055084C
		public DeepCloneContext(int capacityHint = 0, bool isBackup = false)
		{
			this._isBackup = isBackup;
			this.Map = new Dictionary<object, object>(capacityHint, RefEqualityComparer.Instance);
		}

		// Token: 0x06002507 RID: 9479 RVA: 0x0055266C File Offset: 0x0055086C
		internal void AddClone<T>(T src, T clone) where T : class
		{
			this.Map.Add(src, clone);
		}

		// Token: 0x06002508 RID: 9480 RVA: 0x00552688 File Offset: 0x00550888
		internal bool TryGetClone<T>(T src, out T clone) where T : class
		{
			object obj;
			if (this.Map.TryGetValue(src, out obj))
			{
				clone = (T)((object)obj);
				return true;
			}
			clone = default(T);
			return false;
		}

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06002509 RID: 9481 RVA: 0x005526C0 File Offset: 0x005508C0
		public int MapSize
		{
			get
			{
				return this.Map.Count;
			}
		}

		// Token: 0x0600250A RID: 9482 RVA: 0x005526D0 File Offset: 0x005508D0
		public void DumpMap()
		{
			if (!DeepCloning.DiagnosticsEnabled)
			{
				return;
			}
			File.WriteAllLines(Path.Combine(Main.SavePath, "dev", "clone-gen", "map.txt"), from k in this.Map.Keys
			select k.GetType() into t
			group t by t into g
			orderby g.Count<Type>() descending
			select g.Count<Type>() + ": " + DeepCloning.DebugTypeName(g.Key));
		}

		// Token: 0x0600250B RID: 9483 RVA: 0x005527A0 File Offset: 0x005509A0
		internal bool TryQuickClone<T>(T src, out T clone) where T : class
		{
			BackupRestoreHelper<T> instance = BackupRestoreHelper<T>.Instance;
			clone = ((instance != null) ? instance.TryQuickBackup(src, this) : default(T));
			return clone != null;
		}

		// Token: 0x0600250C RID: 9484 RVA: 0x005527E0 File Offset: 0x005509E0
		internal bool TryQuickRestore<T>(T backup, T current, out T clone) where T : class
		{
			BackupRestoreHelper<T> instance = BackupRestoreHelper<T>.Instance;
			clone = ((instance != null) ? instance.TryQuickRestore(backup, current, this) : default(T));
			return clone != null;
		}

		// Token: 0x04001EA7 RID: 7847
		private readonly bool _isBackup;

		// Token: 0x04001EA8 RID: 7848
		private readonly Dictionary<object, object> Map;
	}
}

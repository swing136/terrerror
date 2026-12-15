using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Terraria.Testing.Cloning
{
	// Token: 0x0200029E RID: 670
	public sealed class DeepCloneContext
	{
		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06002151 RID: 8529 RVA: 0x0052AEF8 File Offset: 0x005290F8
		public bool IsBackup
		{
			get
			{
				return this._isBackup;
			}
		}

		// Token: 0x06002152 RID: 8530 RVA: 0x0052AF00 File Offset: 0x00529100
		public DeepCloneContext(int capacityHint = 0, bool isBackup = false)
		{
			this._isBackup = isBackup;
			this.Map = new Dictionary<object, object>(capacityHint, RefEqualityComparer.Instance);
		}

		// Token: 0x06002153 RID: 8531 RVA: 0x0052AF20 File Offset: 0x00529120
		internal void AddClone<T>(T src, T clone) where T : class
		{
			this.Map.Add(src, clone);
		}

		// Token: 0x06002154 RID: 8532 RVA: 0x0052AF3C File Offset: 0x0052913C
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

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06002155 RID: 8533 RVA: 0x0052AF74 File Offset: 0x00529174
		public int MapSize
		{
			get
			{
				return this.Map.Count;
			}
		}

		// Token: 0x06002156 RID: 8534 RVA: 0x0052AF84 File Offset: 0x00529184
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

		// Token: 0x06002157 RID: 8535 RVA: 0x0052B054 File Offset: 0x00529254
		internal bool TryQuickClone<T>(T src, out T clone) where T : class
		{
			BackupRestoreHelper<T> instance = BackupRestoreHelper<T>.Instance;
			clone = ((instance != null) ? instance.TryQuickBackup(src, this) : default(T));
			return clone != null;
		}

		// Token: 0x06002158 RID: 8536 RVA: 0x0052B094 File Offset: 0x00529294
		internal bool TryQuickRestore<T>(T backup, T current, out T clone) where T : class
		{
			BackupRestoreHelper<T> instance = BackupRestoreHelper<T>.Instance;
			clone = ((instance != null) ? instance.TryQuickRestore(backup, current, this) : default(T));
			return clone != null;
		}

		// Token: 0x04001C34 RID: 7220
		private readonly bool _isBackup;

		// Token: 0x04001C35 RID: 7221
		private readonly Dictionary<object, object> Map;
	}
}

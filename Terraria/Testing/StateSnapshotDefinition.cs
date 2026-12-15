using System;
using System.Collections.Generic;
using System.Linq;
using Terraria.Testing.Cloning;

namespace Terraria.Testing
{
	// Token: 0x020002B3 RID: 691
	public class StateSnapshotDefinition
	{
		// Token: 0x06002315 RID: 8981 RVA: 0x0054B645 File Offset: 0x00549845
		public void AddRef<T>(string name, Func<T> get, Action<T> set) where T : class
		{
			this.Add(new StateSnapshotDefinition.ReferenceComponent<T>(name, get, set));
		}

		// Token: 0x06002316 RID: 8982 RVA: 0x0054B655 File Offset: 0x00549855
		public void AddVal<T>(string name, Func<T> get, Action<T> set) where T : struct
		{
			this.Add(new StateSnapshotDefinition.ValueComponent<T>(name, get, set));
		}

		// Token: 0x06002317 RID: 8983 RVA: 0x0054B665 File Offset: 0x00549865
		public void AddCollection<T>(string name, List<T> inst)
		{
			this.Add(new StateSnapshotDefinition.ListComponent<T>(name, inst));
		}

		// Token: 0x06002318 RID: 8984 RVA: 0x0054B674 File Offset: 0x00549874
		public void AddCollection(string name, Array inst)
		{
			this.Add(new StateSnapshotDefinition.ArrayComponent(name, inst));
		}

		// Token: 0x06002319 RID: 8985 RVA: 0x0054B683 File Offset: 0x00549883
		public void Add(StateSnapshotDefinition.Component c)
		{
			this._components.Add(c);
		}

		// Token: 0x0600231A RID: 8986 RVA: 0x0054B694 File Offset: 0x00549894
		public StateSnapshot Capture()
		{
			DeepCloneContext ctx = new DeepCloneContext(this._capacityHint, true);
			StateSnapshot result = new StateSnapshot(this, (from c in this._components
			select c.Backup(ctx)).ToArray<object>());
			ctx.DumpMap();
			this._capacityHint = ctx.MapSize + ctx.MapSize / 2;
			return result;
		}

		// Token: 0x0600231B RID: 8987 RVA: 0x0054B708 File Offset: 0x00549908
		public void Restore(object[] clones)
		{
			DeepCloneContext deepCloneContext = new DeepCloneContext(this._capacityHint, false);
			for (int i = 0; i < this._components.Count; i++)
			{
				this._components[i].Restore(clones[i], deepCloneContext);
			}
			deepCloneContext.DumpMap();
			this._capacityHint = deepCloneContext.MapSize + deepCloneContext.MapSize / 2;
		}

		// Token: 0x04001D1A RID: 7450
		private readonly List<StateSnapshotDefinition.Component> _components = new List<StateSnapshotDefinition.Component>();

		// Token: 0x04001D1B RID: 7451
		private int _capacityHint;

		// Token: 0x020002B4 RID: 692
		public abstract class Component
		{
			// Token: 0x0600231D RID: 8989 RVA: 0x0054B77B File Offset: 0x0054997B
			protected Component(string name)
			{
				this.Name = name;
			}

			// Token: 0x0600231E RID: 8990 RVA: 0x0054B78A File Offset: 0x0054998A
			public override string ToString()
			{
				return this.Name;
			}

			// Token: 0x0600231F RID: 8991
			public abstract object Backup(DeepCloneContext ctx);

			// Token: 0x06002320 RID: 8992
			public abstract void Restore(object clone, DeepCloneContext ctx);

			// Token: 0x04001D1C RID: 7452
			private readonly string Name;
		}

		// Token: 0x020002B5 RID: 693
		public class ReferenceComponent<T> : StateSnapshotDefinition.Component where T : class
		{
			// Token: 0x06002321 RID: 8993 RVA: 0x0054B792 File Offset: 0x00549992
			public ReferenceComponent(string name, Func<T> get, Action<T> set) : base(name)
			{
				this._get = get;
				this._set = set;
			}

			// Token: 0x06002322 RID: 8994 RVA: 0x0054B7A9 File Offset: 0x005499A9
			public override object Backup(DeepCloneContext ctx)
			{
				return DeepCloning.Clone<T>(this._get(), ctx);
			}

			// Token: 0x06002323 RID: 8995 RVA: 0x0054B7C1 File Offset: 0x005499C1
			public void Restore(T clone, DeepCloneContext ctx)
			{
				this._set(DeepCloning.Restore<T>(clone, this._get(), ctx));
			}

			// Token: 0x06002324 RID: 8996 RVA: 0x0054B7E0 File Offset: 0x005499E0
			public override void Restore(object clone, DeepCloneContext ctx)
			{
				this.Restore((T)((object)clone), ctx);
			}

			// Token: 0x04001D1D RID: 7453
			private readonly Func<T> _get;

			// Token: 0x04001D1E RID: 7454
			private readonly Action<T> _set;
		}

		// Token: 0x020002B6 RID: 694
		public class ValueComponent<T> : StateSnapshotDefinition.Component where T : struct
		{
			// Token: 0x06002325 RID: 8997 RVA: 0x0054B7EF File Offset: 0x005499EF
			public ValueComponent(string name, Func<T> get, Action<T> set) : base(name)
			{
				this._get = get;
				this._set = set;
			}

			// Token: 0x06002326 RID: 8998 RVA: 0x0054B806 File Offset: 0x00549A06
			public override object Backup(DeepCloneContext ctx)
			{
				return DeepCloning.CloneStruct<T>(this._get(), ctx);
			}

			// Token: 0x06002327 RID: 8999 RVA: 0x0054B81E File Offset: 0x00549A1E
			public override void Restore(object clone, DeepCloneContext ctx)
			{
				this._set(DeepCloning.RestoreStruct<T>((T)((object)clone), this._get(), ctx));
			}

			// Token: 0x04001D1F RID: 7455
			private readonly Func<T> _get;

			// Token: 0x04001D20 RID: 7456
			private readonly Action<T> _set;
		}

		// Token: 0x020002B7 RID: 695
		public class ListComponent<T> : StateSnapshotDefinition.Component
		{
			// Token: 0x06002328 RID: 9000 RVA: 0x0054B842 File Offset: 0x00549A42
			public ListComponent(string name, List<T> list) : base(name)
			{
				this._list = list;
			}

			// Token: 0x06002329 RID: 9001 RVA: 0x0054B852 File Offset: 0x00549A52
			public override object Backup(DeepCloneContext ctx)
			{
				T[] array = this._list.ToArray();
				DeepCloning.CloneChildren<T[]>(array, ctx);
				return array;
			}

			// Token: 0x0600232A RID: 9002 RVA: 0x0054B866 File Offset: 0x00549A66
			public override void Restore(object clone, DeepCloneContext ctx)
			{
				this.Restore((T[])clone, ctx);
			}

			// Token: 0x0600232B RID: 9003 RVA: 0x0054B875 File Offset: 0x00549A75
			private void Restore(T[] clone, DeepCloneContext ctx)
			{
				this._list.Clear();
				this._list.AddRange(DeepCloning.Restore<T[]>(clone, null, ctx));
			}

			// Token: 0x04001D21 RID: 7457
			private readonly List<T> _list;
		}

		// Token: 0x020002B8 RID: 696
		public class ArrayComponent : StateSnapshotDefinition.Component
		{
			// Token: 0x0600232C RID: 9004 RVA: 0x0054B895 File Offset: 0x00549A95
			public ArrayComponent(string name, Array array) : base(name)
			{
				this._array = array;
			}

			// Token: 0x0600232D RID: 9005 RVA: 0x0054B8A5 File Offset: 0x00549AA5
			public override object Backup(DeepCloneContext ctx)
			{
				return DeepCloning.Clone<Array>(this._array, ctx);
			}

			// Token: 0x0600232E RID: 9006 RVA: 0x0054B8B3 File Offset: 0x00549AB3
			public override void Restore(object clone, DeepCloneContext ctx)
			{
				this.Restore((Array)clone, ctx);
			}

			// Token: 0x0600232F RID: 9007 RVA: 0x0054B8C2 File Offset: 0x00549AC2
			private void Restore(Array clone, DeepCloneContext ctx)
			{
				Array.Copy(DeepCloning.Restore<Array>(clone, this._array, ctx), this._array, clone.Length);
			}

			// Token: 0x04001D22 RID: 7458
			private readonly Array _array;
		}
	}
}

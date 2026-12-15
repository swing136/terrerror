using System;
using System.Collections.Generic;
using System.Linq;
using Terraria.Testing.Cloning;

namespace Terraria.Testing
{
	// Token: 0x02000276 RID: 630
	public class StateSnapshotDefinition
	{
		// Token: 0x06001FEA RID: 8170 RVA: 0x00526BD3 File Offset: 0x00524DD3
		public void AddRef<T>(string name, Func<T> get, Action<T> set) where T : class
		{
			this.Add(new StateSnapshotDefinition.ReferenceComponent<T>(name, get, set));
		}

		// Token: 0x06001FEB RID: 8171 RVA: 0x00526BE3 File Offset: 0x00524DE3
		public void AddVal<T>(string name, Func<T> get, Action<T> set) where T : struct
		{
			this.Add(new StateSnapshotDefinition.ValueComponent<T>(name, get, set));
		}

		// Token: 0x06001FEC RID: 8172 RVA: 0x00526BF3 File Offset: 0x00524DF3
		public void AddCollection<T>(string name, List<T> inst)
		{
			this.Add(new StateSnapshotDefinition.ListComponent<T>(name, inst));
		}

		// Token: 0x06001FED RID: 8173 RVA: 0x00526C02 File Offset: 0x00524E02
		public void AddCollection(string name, Array inst)
		{
			this.Add(new StateSnapshotDefinition.ArrayComponent(name, inst));
		}

		// Token: 0x06001FEE RID: 8174 RVA: 0x00526C11 File Offset: 0x00524E11
		public void Add(StateSnapshotDefinition.Component c)
		{
			this._components.Add(c);
		}

		// Token: 0x06001FEF RID: 8175 RVA: 0x00526C20 File Offset: 0x00524E20
		public StateSnapshot Capture()
		{
			DeepCloneContext ctx = new DeepCloneContext(this._capacityHint, true);
			StateSnapshot result = new StateSnapshot(this, (from c in this._components
			select c.Backup(ctx)).ToArray<object>());
			ctx.DumpMap();
			this._capacityHint = ctx.MapSize + ctx.MapSize / 2;
			return result;
		}

		// Token: 0x06001FF0 RID: 8176 RVA: 0x00526C94 File Offset: 0x00524E94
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

		// Token: 0x04001B28 RID: 6952
		private readonly List<StateSnapshotDefinition.Component> _components = new List<StateSnapshotDefinition.Component>();

		// Token: 0x04001B29 RID: 6953
		private int _capacityHint;

		// Token: 0x02000277 RID: 631
		public abstract class Component
		{
			// Token: 0x06001FF2 RID: 8178 RVA: 0x00526D07 File Offset: 0x00524F07
			protected Component(string name)
			{
				this.Name = name;
			}

			// Token: 0x06001FF3 RID: 8179 RVA: 0x00526D16 File Offset: 0x00524F16
			public override string ToString()
			{
				return this.Name;
			}

			// Token: 0x06001FF4 RID: 8180
			public abstract object Backup(DeepCloneContext ctx);

			// Token: 0x06001FF5 RID: 8181
			public abstract void Restore(object clone, DeepCloneContext ctx);

			// Token: 0x04001B2A RID: 6954
			private readonly string Name;
		}

		// Token: 0x02000278 RID: 632
		public class ReferenceComponent<T> : StateSnapshotDefinition.Component where T : class
		{
			// Token: 0x06001FF6 RID: 8182 RVA: 0x00526D1E File Offset: 0x00524F1E
			public ReferenceComponent(string name, Func<T> get, Action<T> set) : base(name)
			{
				this._get = get;
				this._set = set;
			}

			// Token: 0x06001FF7 RID: 8183 RVA: 0x00526D35 File Offset: 0x00524F35
			public override object Backup(DeepCloneContext ctx)
			{
				return DeepCloning.Clone<T>(this._get(), ctx);
			}

			// Token: 0x06001FF8 RID: 8184 RVA: 0x00526D4D File Offset: 0x00524F4D
			public void Restore(T clone, DeepCloneContext ctx)
			{
				this._set(DeepCloning.Restore<T>(clone, this._get(), ctx));
			}

			// Token: 0x06001FF9 RID: 8185 RVA: 0x00526D6C File Offset: 0x00524F6C
			public override void Restore(object clone, DeepCloneContext ctx)
			{
				this.Restore((T)((object)clone), ctx);
			}

			// Token: 0x04001B2B RID: 6955
			private readonly Func<T> _get;

			// Token: 0x04001B2C RID: 6956
			private readonly Action<T> _set;
		}

		// Token: 0x02000279 RID: 633
		public class ValueComponent<T> : StateSnapshotDefinition.Component where T : struct
		{
			// Token: 0x06001FFA RID: 8186 RVA: 0x00526D7B File Offset: 0x00524F7B
			public ValueComponent(string name, Func<T> get, Action<T> set) : base(name)
			{
				this._get = get;
				this._set = set;
			}

			// Token: 0x06001FFB RID: 8187 RVA: 0x00526D92 File Offset: 0x00524F92
			public override object Backup(DeepCloneContext ctx)
			{
				return DeepCloning.CloneStruct<T>(this._get(), ctx);
			}

			// Token: 0x06001FFC RID: 8188 RVA: 0x00526DAA File Offset: 0x00524FAA
			public override void Restore(object clone, DeepCloneContext ctx)
			{
				this._set(DeepCloning.RestoreStruct<T>((T)((object)clone), this._get(), ctx));
			}

			// Token: 0x04001B2D RID: 6957
			private readonly Func<T> _get;

			// Token: 0x04001B2E RID: 6958
			private readonly Action<T> _set;
		}

		// Token: 0x0200027A RID: 634
		public class ListComponent<T> : StateSnapshotDefinition.Component
		{
			// Token: 0x06001FFD RID: 8189 RVA: 0x00526DCE File Offset: 0x00524FCE
			public ListComponent(string name, List<T> list) : base(name)
			{
				this._list = list;
			}

			// Token: 0x06001FFE RID: 8190 RVA: 0x00526DDE File Offset: 0x00524FDE
			public override object Backup(DeepCloneContext ctx)
			{
				T[] array = this._list.ToArray();
				DeepCloning.CloneChildren<T[]>(array, ctx);
				return array;
			}

			// Token: 0x06001FFF RID: 8191 RVA: 0x00526DF2 File Offset: 0x00524FF2
			public override void Restore(object clone, DeepCloneContext ctx)
			{
				this.Restore((T[])clone, ctx);
			}

			// Token: 0x06002000 RID: 8192 RVA: 0x00526E01 File Offset: 0x00525001
			private void Restore(T[] clone, DeepCloneContext ctx)
			{
				this._list.Clear();
				this._list.AddRange(DeepCloning.Restore<T[]>(clone, null, ctx));
			}

			// Token: 0x04001B2F RID: 6959
			private readonly List<T> _list;
		}

		// Token: 0x0200027B RID: 635
		public class ArrayComponent : StateSnapshotDefinition.Component
		{
			// Token: 0x06002001 RID: 8193 RVA: 0x00526E21 File Offset: 0x00525021
			public ArrayComponent(string name, Array array) : base(name)
			{
				this._array = array;
			}

			// Token: 0x06002002 RID: 8194 RVA: 0x00526E31 File Offset: 0x00525031
			public override object Backup(DeepCloneContext ctx)
			{
				return DeepCloning.Clone<Array>(this._array, ctx);
			}

			// Token: 0x06002003 RID: 8195 RVA: 0x00526E3F File Offset: 0x0052503F
			public override void Restore(object clone, DeepCloneContext ctx)
			{
				this.Restore((Array)clone, ctx);
			}

			// Token: 0x06002004 RID: 8196 RVA: 0x00526E4E File Offset: 0x0052504E
			private void Restore(Array clone, DeepCloneContext ctx)
			{
				Array.Copy(DeepCloning.Restore<Array>(clone, this._array, ctx), this._array, clone.Length);
			}

			// Token: 0x04001B30 RID: 6960
			private readonly Array _array;
		}
	}
}

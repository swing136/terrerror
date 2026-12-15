using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x020000A3 RID: 163
	public sealed class ModelEffectCollection : ReadOnlyCollection<Effect>
	{
		// Token: 0x060013C6 RID: 5062 RVA: 0x0002E780 File Offset: 0x0002C980
		internal ModelEffectCollection(IList<Effect> list) : base(list)
		{
		}

		// Token: 0x060013C7 RID: 5063 RVA: 0x0002E789 File Offset: 0x0002C989
		internal ModelEffectCollection() : base(new List<Effect>())
		{
		}

		// Token: 0x060013C8 RID: 5064 RVA: 0x0002E796 File Offset: 0x0002C996
		public new ModelEffectCollection.Enumerator GetEnumerator()
		{
			return new ModelEffectCollection.Enumerator((List<Effect>)base.Items);
		}

		// Token: 0x060013C9 RID: 5065 RVA: 0x0002E7A8 File Offset: 0x0002C9A8
		internal void Add(Effect item)
		{
			base.Items.Add(item);
		}

		// Token: 0x060013CA RID: 5066 RVA: 0x0002E7B6 File Offset: 0x0002C9B6
		internal void Remove(Effect item)
		{
			base.Items.Remove(item);
		}

		// Token: 0x020003D3 RID: 979
		public struct Enumerator : IEnumerator<Effect>, IDisposable, IEnumerator
		{
			// Token: 0x170003AB RID: 939
			// (get) Token: 0x06001AE7 RID: 6887 RVA: 0x0004059F File Offset: 0x0003E79F
			public Effect Current
			{
				get
				{
					return this.enumerator.Current;
				}
			}

			// Token: 0x06001AE8 RID: 6888 RVA: 0x000405AC File Offset: 0x0003E7AC
			internal Enumerator(List<Effect> list)
			{
				this.enumerator = list.GetEnumerator();
				this.disposed = false;
			}

			// Token: 0x06001AE9 RID: 6889 RVA: 0x000405C1 File Offset: 0x0003E7C1
			public void Dispose()
			{
				if (!this.disposed)
				{
					this.enumerator.Dispose();
					this.disposed = true;
				}
			}

			// Token: 0x06001AEA RID: 6890 RVA: 0x000405DD File Offset: 0x0003E7DD
			public bool MoveNext()
			{
				return this.enumerator.MoveNext();
			}

			// Token: 0x170003AC RID: 940
			// (get) Token: 0x06001AEB RID: 6891 RVA: 0x000405EA File Offset: 0x0003E7EA
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x06001AEC RID: 6892 RVA: 0x000405F4 File Offset: 0x0003E7F4
			void IEnumerator.Reset()
			{
				IEnumerator enumerator = this.enumerator;
				enumerator.Reset();
				this.enumerator = (List<Effect>.Enumerator)enumerator;
			}

			// Token: 0x04001DC2 RID: 7618
			private List<Effect>.Enumerator enumerator;

			// Token: 0x04001DC3 RID: 7619
			private bool disposed;
		}
	}
}

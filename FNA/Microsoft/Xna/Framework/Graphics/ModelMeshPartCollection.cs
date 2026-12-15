using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x020000A7 RID: 167
	public sealed class ModelMeshPartCollection : ReadOnlyCollection<ModelMeshPart>
	{
		// Token: 0x060013EE RID: 5102 RVA: 0x0002EB87 File Offset: 0x0002CD87
		internal ModelMeshPartCollection(IList<ModelMeshPart> list) : base(list)
		{
		}

		// Token: 0x060013EF RID: 5103 RVA: 0x0002EB90 File Offset: 0x0002CD90
		public new ModelMeshPartCollection.Enumerator GetEnumerator()
		{
			return new ModelMeshPartCollection.Enumerator(this);
		}

		// Token: 0x020003D5 RID: 981
		public struct Enumerator : IEnumerator<ModelMeshPart>, IDisposable, IEnumerator
		{
			// Token: 0x06001AF3 RID: 6899 RVA: 0x00040683 File Offset: 0x0003E883
			internal Enumerator(ModelMeshPartCollection collection)
			{
				this.collection = collection;
				this.position = -1;
			}

			// Token: 0x170003AF RID: 943
			// (get) Token: 0x06001AF4 RID: 6900 RVA: 0x00040693 File Offset: 0x0003E893
			public ModelMeshPart Current
			{
				get
				{
					return this.collection[this.position];
				}
			}

			// Token: 0x06001AF5 RID: 6901 RVA: 0x000406A6 File Offset: 0x0003E8A6
			public bool MoveNext()
			{
				this.position++;
				return this.position < this.collection.Count;
			}

			// Token: 0x06001AF6 RID: 6902 RVA: 0x000406C9 File Offset: 0x0003E8C9
			public void Dispose()
			{
			}

			// Token: 0x170003B0 RID: 944
			// (get) Token: 0x06001AF7 RID: 6903 RVA: 0x000406CB File Offset: 0x0003E8CB
			object IEnumerator.Current
			{
				get
				{
					return this.collection[this.position];
				}
			}

			// Token: 0x06001AF8 RID: 6904 RVA: 0x000406DE File Offset: 0x0003E8DE
			void IEnumerator.Reset()
			{
				this.position = -1;
			}

			// Token: 0x04001DC6 RID: 7622
			private readonly ModelMeshPartCollection collection;

			// Token: 0x04001DC7 RID: 7623
			private int position;
		}
	}
}

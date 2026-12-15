using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x020000A5 RID: 165
	public sealed class ModelMeshCollection : ReadOnlyCollection<ModelMesh>
	{
		// Token: 0x170002C4 RID: 708
		public ModelMesh this[string meshName]
		{
			get
			{
				ModelMesh result;
				if (!this.TryGetValue(meshName, out result))
				{
					throw new KeyNotFoundException();
				}
				return result;
			}
		}

		// Token: 0x060013DA RID: 5082 RVA: 0x0002E9AB File Offset: 0x0002CBAB
		internal ModelMeshCollection(IList<ModelMesh> list) : base(list)
		{
		}

		// Token: 0x060013DB RID: 5083 RVA: 0x0002E9B4 File Offset: 0x0002CBB4
		public bool TryGetValue(string meshName, out ModelMesh value)
		{
			if (string.IsNullOrEmpty(meshName))
			{
				throw new ArgumentNullException("meshName");
			}
			foreach (ModelMesh modelMesh in this)
			{
				if (string.Compare(modelMesh.Name, meshName, StringComparison.Ordinal) == 0)
				{
					value = modelMesh;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x060013DC RID: 5084 RVA: 0x0002EA2C File Offset: 0x0002CC2C
		public new ModelMeshCollection.Enumerator GetEnumerator()
		{
			return new ModelMeshCollection.Enumerator(this);
		}

		// Token: 0x020003D4 RID: 980
		public struct Enumerator : IEnumerator<ModelMesh>, IDisposable, IEnumerator
		{
			// Token: 0x06001AED RID: 6893 RVA: 0x0004061F File Offset: 0x0003E81F
			internal Enumerator(ModelMeshCollection collection)
			{
				this.collection = collection;
				this.position = -1;
			}

			// Token: 0x170003AD RID: 941
			// (get) Token: 0x06001AEE RID: 6894 RVA: 0x0004062F File Offset: 0x0003E82F
			public ModelMesh Current
			{
				get
				{
					return this.collection[this.position];
				}
			}

			// Token: 0x06001AEF RID: 6895 RVA: 0x00040642 File Offset: 0x0003E842
			public bool MoveNext()
			{
				this.position++;
				return this.position < this.collection.Count;
			}

			// Token: 0x06001AF0 RID: 6896 RVA: 0x00040665 File Offset: 0x0003E865
			public void Dispose()
			{
			}

			// Token: 0x170003AE RID: 942
			// (get) Token: 0x06001AF1 RID: 6897 RVA: 0x00040667 File Offset: 0x0003E867
			object IEnumerator.Current
			{
				get
				{
					return this.collection[this.position];
				}
			}

			// Token: 0x06001AF2 RID: 6898 RVA: 0x0004067A File Offset: 0x0003E87A
			void IEnumerator.Reset()
			{
				this.position = -1;
			}

			// Token: 0x04001DC4 RID: 7620
			private readonly ModelMeshCollection collection;

			// Token: 0x04001DC5 RID: 7621
			private int position;
		}
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x020000A2 RID: 162
	public class ModelBoneCollection : ReadOnlyCollection<ModelBone>
	{
		// Token: 0x170002BD RID: 701
		public ModelBone this[string boneName]
		{
			get
			{
				ModelBone result;
				if (this.TryGetValue(boneName, out result))
				{
					return result;
				}
				throw new KeyNotFoundException();
			}
		}

		// Token: 0x060013C3 RID: 5059 RVA: 0x0002E70B File Offset: 0x0002C90B
		internal ModelBoneCollection(IList<ModelBone> list) : base(list)
		{
		}

		// Token: 0x060013C4 RID: 5060 RVA: 0x0002E714 File Offset: 0x0002C914
		public bool TryGetValue(string boneName, out ModelBone value)
		{
			foreach (ModelBone modelBone in base.Items)
			{
				if (modelBone.Name == boneName)
				{
					value = modelBone;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x060013C5 RID: 5061 RVA: 0x0002E778 File Offset: 0x0002C978
		public new ModelBoneCollection.Enumerator GetEnumerator()
		{
			return new ModelBoneCollection.Enumerator(this);
		}

		// Token: 0x020003D2 RID: 978
		public struct Enumerator : IEnumerator<ModelBone>, IDisposable, IEnumerator
		{
			// Token: 0x06001AE1 RID: 6881 RVA: 0x0004053B File Offset: 0x0003E73B
			internal Enumerator(ModelBoneCollection collection)
			{
				this.collection = collection;
				this.position = -1;
			}

			// Token: 0x170003A9 RID: 937
			// (get) Token: 0x06001AE2 RID: 6882 RVA: 0x0004054B File Offset: 0x0003E74B
			public ModelBone Current
			{
				get
				{
					return this.collection[this.position];
				}
			}

			// Token: 0x06001AE3 RID: 6883 RVA: 0x0004055E File Offset: 0x0003E75E
			public bool MoveNext()
			{
				this.position++;
				return this.position < this.collection.Count;
			}

			// Token: 0x06001AE4 RID: 6884 RVA: 0x00040581 File Offset: 0x0003E781
			public void Dispose()
			{
			}

			// Token: 0x170003AA RID: 938
			// (get) Token: 0x06001AE5 RID: 6885 RVA: 0x00040583 File Offset: 0x0003E783
			object IEnumerator.Current
			{
				get
				{
					return this.collection[this.position];
				}
			}

			// Token: 0x06001AE6 RID: 6886 RVA: 0x00040596 File Offset: 0x0003E796
			void IEnumerator.Reset()
			{
				this.position = -1;
			}

			// Token: 0x04001DC0 RID: 7616
			private readonly ModelBoneCollection collection;

			// Token: 0x04001DC1 RID: 7617
			private int position;
		}
	}
}

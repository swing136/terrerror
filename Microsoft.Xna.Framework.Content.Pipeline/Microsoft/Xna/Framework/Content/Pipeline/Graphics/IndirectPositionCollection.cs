using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Xna.Framework.Content.Pipeline.Graphics
{
	// Token: 0x020000C0 RID: 192
	public sealed class IndirectPositionCollection : IList<Vector3>, ICollection<Vector3>, IEnumerable<Vector3>, IEnumerable
	{
		// Token: 0x0600040C RID: 1036 RVA: 0x00016D54 File Offset: 0x00016154
		internal IndirectPositionCollection(GeometryContent geometry, VertexChannel<int> positionIndices)
		{
			this.geometry = geometry;
			this.positionIndices = positionIndices;
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x0600040D RID: 1037 RVA: 0x00016D78 File Offset: 0x00016178
		public int Count
		{
			get
			{
				return this.positionIndices.Count;
			}
		}

		// Token: 0x170001B8 RID: 440
		public Vector3 this[int index]
		{
			get
			{
				if (index < 0 || index >= this.positionIndices.Count)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				int num = this.positionIndices[index];
				MeshContent parent = this.geometry.Parent;
				if (parent == null)
				{
					throw new InvalidOperationException(Resources.IndirectPositionCollectionHasNoParent);
				}
				PositionCollection positions = parent.Positions;
				if (num < 0 || num >= positions.Count)
				{
					throw new InvalidOperationException(Resources.VertexContentPositionIndexOutOfRange);
				}
				return positions[num];
			}
			set
			{
				throw new NotSupportedException(Resources.IndirectPositionCollectionIsReadOnly);
			}
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x00016E20 File Offset: 0x00016220
		public IEnumerator<Vector3> GetEnumerator()
		{
			for (int index = 0; index < this.Count; index++)
			{
				yield return this[index];
			}
			yield break;
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x00016E3C File Offset: 0x0001623C
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x00016E50 File Offset: 0x00016250
		public int IndexOf(Vector3 item)
		{
			for (int i = 0; i < this.Count; i++)
			{
				if (this[i] == item)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x00016E80 File Offset: 0x00016280
		public bool Contains(Vector3 item)
		{
			return this.IndexOf(item) >= 0;
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x00016E9C File Offset: 0x0001629C
		public void CopyTo(Vector3[] array, int arrayIndex)
		{
			foreach (Vector3 vector in this)
			{
				array[arrayIndex++] = vector;
			}
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000415 RID: 1045 RVA: 0x00016EFC File Offset: 0x000162FC
		bool ICollection<Vector3>.IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x00016F0C File Offset: 0x0001630C
		void ICollection<Vector3>.Add(Vector3 item)
		{
			throw new NotSupportedException(Resources.IndirectPositionCollectionIsReadOnly);
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x00016F24 File Offset: 0x00016324
		void ICollection<Vector3>.Clear()
		{
			throw new NotSupportedException(Resources.IndirectPositionCollectionIsReadOnly);
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x00016F3C File Offset: 0x0001633C
		void IList<Vector3>.Insert(int index, Vector3 item)
		{
			throw new NotSupportedException(Resources.IndirectPositionCollectionIsReadOnly);
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x00016F54 File Offset: 0x00016354
		bool ICollection<Vector3>.Remove(Vector3 item)
		{
			throw new NotSupportedException(Resources.IndirectPositionCollectionIsReadOnly);
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x00016F6C File Offset: 0x0001636C
		void IList<Vector3>.RemoveAt(int index)
		{
			throw new NotSupportedException(Resources.IndirectPositionCollectionIsReadOnly);
		}

		// Token: 0x04000261 RID: 609
		private GeometryContent geometry;

		// Token: 0x04000262 RID: 610
		private VertexChannel<int> positionIndices;
	}
}

using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Xna.Framework.Content.Pipeline.Graphics
{
	// Token: 0x020000CD RID: 205
	public abstract class VertexChannel : IList, ICollection, IEnumerable
	{
		// Token: 0x0600045F RID: 1119 RVA: 0x00018CA4 File Offset: 0x000180A4
		internal VertexChannel(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			this.name = name;
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000460 RID: 1120 RVA: 0x00018CD4 File Offset: 0x000180D4
		[ContentSerializerIgnore]
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000461 RID: 1121
		[ContentSerializerIgnore]
		public abstract Type ElementType { get; }

		// Token: 0x06000462 RID: 1122
		public abstract IEnumerable<TargetType> ReadConvertedContent<TargetType>();

		// Token: 0x06000463 RID: 1123
		internal abstract void AddRange(IEnumerable collection);

		// Token: 0x06000464 RID: 1124
		internal abstract void InsertRange(int index, int count);

		// Token: 0x06000465 RID: 1125
		internal abstract void RemoveRange(int index, int count);

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000466 RID: 1126
		internal abstract IList InternalData { get; }

		// Token: 0x06000467 RID: 1127 RVA: 0x00018CE8 File Offset: 0x000180E8
		public bool Contains(object value)
		{
			return this.InternalData.Contains(value);
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x00018D04 File Offset: 0x00018104
		public void CopyTo(Array array, int index)
		{
			this.InternalData.CopyTo(array, index);
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000469 RID: 1129 RVA: 0x00018D20 File Offset: 0x00018120
		public int Count
		{
			get
			{
				return this.InternalData.Count;
			}
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x00018D38 File Offset: 0x00018138
		public IEnumerator GetEnumerator()
		{
			return this.InternalData.GetEnumerator();
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x00018D50 File Offset: 0x00018150
		public int IndexOf(object value)
		{
			return this.InternalData.IndexOf(value);
		}

		// Token: 0x170001C4 RID: 452
		public object this[int index]
		{
			get
			{
				return this.InternalData[index];
			}
			set
			{
				this.InternalData[index] = value;
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x0600046E RID: 1134 RVA: 0x00018DA4 File Offset: 0x000181A4
		bool IList.IsFixedSize
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x0600046F RID: 1135 RVA: 0x00018DB4 File Offset: 0x000181B4
		bool IList.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000470 RID: 1136 RVA: 0x00018DC4 File Offset: 0x000181C4
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000471 RID: 1137 RVA: 0x00018DD4 File Offset: 0x000181D4
		object ICollection.SyncRoot
		{
			get
			{
				return this.InternalData.SyncRoot;
			}
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x00018DEC File Offset: 0x000181EC
		int IList.Add(object value)
		{
			throw new NotSupportedException(Resources.VertexChannelIsFixedSize);
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x00018E04 File Offset: 0x00018204
		void IList.Clear()
		{
			throw new NotSupportedException(Resources.VertexChannelIsFixedSize);
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x00018E1C File Offset: 0x0001821C
		void IList.Insert(int index, object value)
		{
			throw new NotSupportedException(Resources.VertexChannelIsFixedSize);
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x00018E34 File Offset: 0x00018234
		void IList.Remove(object value)
		{
			throw new NotSupportedException(Resources.VertexChannelIsFixedSize);
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x00018E4C File Offset: 0x0001824C
		void IList.RemoveAt(int index)
		{
			throw new NotSupportedException(Resources.VertexChannelIsFixedSize);
		}

		// Token: 0x04000280 RID: 640
		private string name;
	}
}

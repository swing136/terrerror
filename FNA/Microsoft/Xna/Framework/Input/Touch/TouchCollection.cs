using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Xna.Framework.Input.Touch
{
	// Token: 0x02000071 RID: 113
	public struct TouchCollection : IList<TouchLocation>, ICollection<TouchLocation>, IEnumerable<TouchLocation>, IEnumerable
	{
		// Token: 0x170001DD RID: 477
		// (get) Token: 0x060010C9 RID: 4297 RVA: 0x00024555 File Offset: 0x00022755
		public int Count
		{
			get
			{
				if (this.touches == null)
				{
					return 0;
				}
				return this.touches.Count;
			}
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x060010CA RID: 4298 RVA: 0x0002456C File Offset: 0x0002276C
		public bool IsConnected
		{
			get
			{
				return TouchPanel.TouchDeviceExists;
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x060010CB RID: 4299 RVA: 0x00024573 File Offset: 0x00022773
		public bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170001E0 RID: 480
		public TouchLocation this[int index]
		{
			get
			{
				if (this.touches == null)
				{
					throw new ArgumentOutOfRangeException();
				}
				return this.touches[index];
			}
			set
			{
				this.touches[index] = value;
			}
		}

		// Token: 0x060010CE RID: 4302 RVA: 0x000245A1 File Offset: 0x000227A1
		public TouchCollection(TouchLocation[] touches)
		{
			this.touches = new List<TouchLocation>(touches);
		}

		// Token: 0x060010CF RID: 4303 RVA: 0x000245AF File Offset: 0x000227AF
		public void Add(TouchLocation item)
		{
			this.touches.Add(item);
		}

		// Token: 0x060010D0 RID: 4304 RVA: 0x000245BD File Offset: 0x000227BD
		public void Clear()
		{
			this.touches.Clear();
		}

		// Token: 0x060010D1 RID: 4305 RVA: 0x000245CA File Offset: 0x000227CA
		public bool Contains(TouchLocation item)
		{
			return this.touches != null && this.touches.Contains(item);
		}

		// Token: 0x060010D2 RID: 4306 RVA: 0x000245E2 File Offset: 0x000227E2
		public void CopyTo(TouchLocation[] array, int arrayIndex)
		{
			if (this.touches == null)
			{
				return;
			}
			this.touches.CopyTo(array, arrayIndex);
		}

		// Token: 0x060010D3 RID: 4307 RVA: 0x000245FC File Offset: 0x000227FC
		public bool FindById(int id, out TouchLocation touchLocation)
		{
			if (this.touches != null)
			{
				foreach (TouchLocation touchLocation2 in this.touches)
				{
					if (touchLocation2.Id == id)
					{
						touchLocation = touchLocation2;
						return true;
					}
				}
			}
			touchLocation = new TouchLocation(-1, TouchLocationState.Invalid, Vector2.Zero);
			return false;
		}

		// Token: 0x060010D4 RID: 4308 RVA: 0x0002467C File Offset: 0x0002287C
		public TouchCollection.Enumerator GetEnumerator()
		{
			return new TouchCollection.Enumerator(this);
		}

		// Token: 0x060010D5 RID: 4309 RVA: 0x00024689 File Offset: 0x00022889
		public int IndexOf(TouchLocation item)
		{
			if (this.touches == null)
			{
				return -1;
			}
			return this.touches.IndexOf(item);
		}

		// Token: 0x060010D6 RID: 4310 RVA: 0x000246A1 File Offset: 0x000228A1
		public void Insert(int index, TouchLocation item)
		{
			this.touches.Insert(index, item);
		}

		// Token: 0x060010D7 RID: 4311 RVA: 0x000246B0 File Offset: 0x000228B0
		public bool Remove(TouchLocation item)
		{
			return this.touches.Remove(item);
		}

		// Token: 0x060010D8 RID: 4312 RVA: 0x000246BE File Offset: 0x000228BE
		public void RemoveAt(int index)
		{
			this.touches.RemoveAt(index);
		}

		// Token: 0x060010D9 RID: 4313 RVA: 0x000246CC File Offset: 0x000228CC
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new TouchCollection.Enumerator(this);
		}

		// Token: 0x060010DA RID: 4314 RVA: 0x000246DE File Offset: 0x000228DE
		IEnumerator<TouchLocation> IEnumerable<TouchLocation>.GetEnumerator()
		{
			return new TouchCollection.Enumerator(this);
		}

		// Token: 0x04000795 RID: 1941
		private readonly List<TouchLocation> touches;

		// Token: 0x020003A4 RID: 932
		public struct Enumerator : IEnumerator<TouchLocation>, IDisposable, IEnumerator
		{
			// Token: 0x06001AC4 RID: 6852 RVA: 0x000404B8 File Offset: 0x0003E6B8
			internal Enumerator(TouchCollection collection)
			{
				this.collection = collection;
				this.position = -1;
			}

			// Token: 0x170003A7 RID: 935
			// (get) Token: 0x06001AC5 RID: 6853 RVA: 0x000404C8 File Offset: 0x0003E6C8
			public TouchLocation Current
			{
				get
				{
					return this.collection[this.position];
				}
			}

			// Token: 0x06001AC6 RID: 6854 RVA: 0x000404DB File Offset: 0x0003E6DB
			public bool MoveNext()
			{
				this.position++;
				return this.position < this.collection.Count;
			}

			// Token: 0x06001AC7 RID: 6855 RVA: 0x000404FE File Offset: 0x0003E6FE
			public void Dispose()
			{
			}

			// Token: 0x170003A8 RID: 936
			// (get) Token: 0x06001AC8 RID: 6856 RVA: 0x00040500 File Offset: 0x0003E700
			object IEnumerator.Current
			{
				get
				{
					return this.collection[this.position];
				}
			}

			// Token: 0x06001AC9 RID: 6857 RVA: 0x00040518 File Offset: 0x0003E718
			void IEnumerator.Reset()
			{
				this.position = -1;
			}

			// Token: 0x04001C4D RID: 7245
			private TouchCollection collection;

			// Token: 0x04001C4E RID: 7246
			private int position;
		}
	}
}

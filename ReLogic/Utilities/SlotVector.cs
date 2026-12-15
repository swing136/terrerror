using System;
using System.Collections;
using System.Collections.Generic;

namespace ReLogic.Utilities
{
	// Token: 0x02000015 RID: 21
	public class SlotVector<T> : IEnumerable<SlotVector<T>.ItemPair>, IEnumerable
	{
		// Token: 0x17000014 RID: 20
		public T this[int index]
		{
			get
			{
				if (index < 0 || index >= this._array.Length)
				{
					throw new IndexOutOfRangeException();
				}
				if (!this._array[index].Id.IsActive)
				{
					throw new KeyNotFoundException();
				}
				return this._array[index].Value;
			}
			set
			{
				if (index < 0 || index >= this._array.Length)
				{
					throw new IndexOutOfRangeException();
				}
				if (!this._array[index].Id.IsActive)
				{
					throw new KeyNotFoundException();
				}
				this._array[index] = new SlotVector<T>.ItemPair(value, this._array[index].Id);
			}
		}

		// Token: 0x17000015 RID: 21
		public T this[SlotId id]
		{
			get
			{
				uint index = id.Index;
				if (index < 0U || (ulong)index >= (ulong)((long)this._array.Length))
				{
					throw new IndexOutOfRangeException();
				}
				if (!this._array[(int)((UIntPtr)index)].Id.IsActive || id != this._array[(int)((UIntPtr)index)].Id)
				{
					throw new KeyNotFoundException();
				}
				return this._array[(int)((UIntPtr)index)].Value;
			}
			set
			{
				uint index = id.Index;
				if (index < 0U || (ulong)index >= (ulong)((long)this._array.Length))
				{
					throw new IndexOutOfRangeException();
				}
				if (!this._array[(int)((UIntPtr)index)].Id.IsActive || id != this._array[(int)((UIntPtr)index)].Id)
				{
					throw new KeyNotFoundException();
				}
				this._array[(int)((UIntPtr)index)] = new SlotVector<T>.ItemPair(value, id);
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600007B RID: 123 RVA: 0x0000362F File Offset: 0x0000182F
		public int Count
		{
			get
			{
				return this._count;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600007C RID: 124 RVA: 0x00003637 File Offset: 0x00001837
		public int Capacity
		{
			get
			{
				return this._array.Length;
			}
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00003641 File Offset: 0x00001841
		public SlotVector(int capacity)
		{
			this._array = new SlotVector<T>.ItemPair[capacity];
			this.Clear();
		}

		// Token: 0x0600007E RID: 126 RVA: 0x0000365C File Offset: 0x0000185C
		public SlotId Add(T value)
		{
			if (this._freeHead == 65535U)
			{
				return new SlotId(65535U);
			}
			uint freeHead = this._freeHead;
			SlotVector<T>.ItemPair itemPair = this._array[(int)((UIntPtr)freeHead)];
			if (this._freeHead >= this._usedSpaceLength)
			{
				this._usedSpaceLength = this._freeHead + 1U;
			}
			this._freeHead = itemPair.Id.Index;
			this._array[(int)((UIntPtr)freeHead)] = new SlotVector<T>.ItemPair(value, itemPair.Id.ToActive(freeHead));
			this._count++;
			return this._array[(int)((UIntPtr)freeHead)].Id;
		}

		// Token: 0x0600007F RID: 127 RVA: 0x0000371C File Offset: 0x0000191C
		public void Clear()
		{
			this._usedSpaceLength = 0U;
			this._count = 0;
			this._freeHead = 0U;
			uint num = 0U;
			while ((ulong)num < (ulong)((long)(this._array.Length - 1)))
			{
				this._array[(int)((UIntPtr)num)] = new SlotVector<T>.ItemPair(default(T), new SlotId(num + 1U));
				num += 1U;
			}
			this._array[this._array.Length - 1] = new SlotVector<T>.ItemPair(default(T), new SlotId(65535U));
		}

		// Token: 0x06000080 RID: 128 RVA: 0x000037B0 File Offset: 0x000019B0
		public bool Remove(SlotId id)
		{
			if (id.IsActive)
			{
				uint index = id.Index;
				this._array[(int)((UIntPtr)index)] = new SlotVector<T>.ItemPair(default(T), id.ToInactive(this._freeHead));
				this._freeHead = index;
				this._count--;
				return true;
			}
			return false;
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00003814 File Offset: 0x00001A14
		public bool Has(SlotId id)
		{
			uint index = id.Index;
			return index >= 0U && (ulong)index < (ulong)((long)this._array.Length) && this._array[(int)((UIntPtr)index)].Id.IsActive && !(id != this._array[(int)((UIntPtr)index)].Id);
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00003880 File Offset: 0x00001A80
		public bool Has(int index)
		{
			return index >= 0 && index < this._array.Length && this._array[index].Id.IsActive;
		}

		// Token: 0x06000083 RID: 131 RVA: 0x000038C4 File Offset: 0x00001AC4
		public SlotVector<T>.ItemPair GetPair(int index)
		{
			if (this.Has(index))
			{
				return this._array[index];
			}
			return new SlotVector<T>.ItemPair(default(T), SlotId.Invalid);
		}

		// Token: 0x06000084 RID: 132 RVA: 0x000038FF File Offset: 0x00001AFF
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new SlotVector<T>.Enumerator(this);
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00003907 File Offset: 0x00001B07
		IEnumerator<SlotVector<T>.ItemPair> IEnumerable<SlotVector<!0>.ItemPair>.GetEnumerator()
		{
			return new SlotVector<T>.Enumerator(this);
		}

		// Token: 0x04000041 RID: 65
		private const uint MAX_INDEX = 65535U;

		// Token: 0x04000042 RID: 66
		private SlotVector<T>.ItemPair[] _array;

		// Token: 0x04000043 RID: 67
		private uint _freeHead;

		// Token: 0x04000044 RID: 68
		private uint _usedSpaceLength;

		// Token: 0x04000045 RID: 69
		private int _count;

		// Token: 0x02000016 RID: 22
		public class Enumerator : IEnumerator<SlotVector<T>.ItemPair>, IDisposable, IEnumerator
		{
			// Token: 0x06000086 RID: 134 RVA: 0x0000390F File Offset: 0x00001B0F
			public Enumerator(SlotVector<T> slotVector)
			{
				this._slotVector = slotVector;
			}

			// Token: 0x17000018 RID: 24
			// (get) Token: 0x06000087 RID: 135 RVA: 0x00003925 File Offset: 0x00001B25
			SlotVector<T>.ItemPair IEnumerator<SlotVector<!0>.ItemPair>.Current
			{
				get
				{
					return this._slotVector.GetPair(this._index);
				}
			}

			// Token: 0x17000019 RID: 25
			// (get) Token: 0x06000088 RID: 136 RVA: 0x00003938 File Offset: 0x00001B38
			object IEnumerator.Current
			{
				get
				{
					return this._slotVector.GetPair(this._index);
				}
			}

			// Token: 0x06000089 RID: 137 RVA: 0x00003950 File Offset: 0x00001B50
			public void Reset()
			{
				this._index = -1;
			}

			// Token: 0x0600008A RID: 138 RVA: 0x0000395C File Offset: 0x00001B5C
			public bool MoveNext()
			{
				while ((long)(++this._index) < (long)((ulong)this._slotVector._usedSpaceLength))
				{
					if (this._slotVector.Has(this._index))
					{
						return true;
					}
				}
				return false;
			}

			// Token: 0x0600008B RID: 139 RVA: 0x000039A1 File Offset: 0x00001BA1
			void IDisposable.Dispose()
			{
				this._slotVector = null;
			}

			// Token: 0x04000046 RID: 70
			private SlotVector<T> _slotVector;

			// Token: 0x04000047 RID: 71
			private int _index = -1;
		}

		// Token: 0x02000017 RID: 23
		public struct ItemPair
		{
			// Token: 0x0600008C RID: 140 RVA: 0x000039AA File Offset: 0x00001BAA
			public ItemPair(T value, SlotId id)
			{
				this.Value = value;
				this.Id = id;
			}

			// Token: 0x04000048 RID: 72
			public readonly T Value;

			// Token: 0x04000049 RID: 73
			public readonly SlotId Id;
		}
	}
}

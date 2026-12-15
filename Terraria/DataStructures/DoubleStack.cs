using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000ADC RID: 2780
	public class DoubleStack<T1>
	{
		// Token: 0x0600503D RID: 20541 RVA: 0x006D854C File Offset: 0x006D674C
		public DoubleStack(int segmentSize = 1024, int initialSize = 0)
		{
			if (segmentSize < 16)
			{
				segmentSize = 16;
			}
			this._start = segmentSize / 2;
			this._end = this._start;
			this._size = 0;
			this._segmentShiftPosition = segmentSize + this._start;
			initialSize += this._start;
			int num = initialSize / segmentSize + 1;
			this._segmentList = new T1[num][];
			for (int i = 0; i < num; i++)
			{
				this._segmentList[i] = new T1[segmentSize];
			}
			this._segmentSize = segmentSize;
			this._segmentCount = num;
			this._last = this._segmentSize * this._segmentCount - 1;
		}

		// Token: 0x0600503E RID: 20542 RVA: 0x006D85EC File Offset: 0x006D67EC
		public void PushFront(T1 front)
		{
			if (this._start == 0)
			{
				T1[][] array = new T1[this._segmentCount + 1][];
				for (int i = 0; i < this._segmentCount; i++)
				{
					array[i + 1] = this._segmentList[i];
				}
				array[0] = new T1[this._segmentSize];
				this._segmentList = array;
				this._segmentCount++;
				this._start += this._segmentSize;
				this._end += this._segmentSize;
				this._last += this._segmentSize;
			}
			this._start--;
			T1[] array2 = this._segmentList[this._start / this._segmentSize];
			int num = this._start % this._segmentSize;
			array2[num] = front;
			this._size++;
		}

		// Token: 0x0600503F RID: 20543 RVA: 0x006D86D4 File Offset: 0x006D68D4
		public T1 PopFront()
		{
			if (this._size == 0)
			{
				throw new InvalidOperationException("The DoubleStack is empty.");
			}
			T1[] array = this._segmentList[this._start / this._segmentSize];
			int num = this._start % this._segmentSize;
			T1 result = array[num];
			array[num] = default(T1);
			this._start++;
			this._size--;
			if (this._start >= this._segmentShiftPosition)
			{
				T1[] array2 = this._segmentList[0];
				for (int i = 0; i < this._segmentCount - 1; i++)
				{
					this._segmentList[i] = this._segmentList[i + 1];
				}
				this._segmentList[this._segmentCount - 1] = array2;
				this._start -= this._segmentSize;
				this._end -= this._segmentSize;
			}
			if (this._size == 0)
			{
				this._start = this._segmentSize / 2;
				this._end = this._start;
			}
			return result;
		}

		// Token: 0x06005040 RID: 20544 RVA: 0x006D87E4 File Offset: 0x006D69E4
		public T1 PeekFront()
		{
			if (this._size == 0)
			{
				throw new InvalidOperationException("The DoubleStack is empty.");
			}
			T1[] array = this._segmentList[this._start / this._segmentSize];
			int num = this._start % this._segmentSize;
			return array[num];
		}

		// Token: 0x06005041 RID: 20545 RVA: 0x006D882C File Offset: 0x006D6A2C
		public void PushBack(T1 back)
		{
			if (this._end == this._last)
			{
				T1[][] array = new T1[this._segmentCount + 1][];
				for (int i = 0; i < this._segmentCount; i++)
				{
					array[i] = this._segmentList[i];
				}
				array[this._segmentCount] = new T1[this._segmentSize];
				this._segmentCount++;
				this._segmentList = array;
				this._last += this._segmentSize;
			}
			T1[] array2 = this._segmentList[this._end / this._segmentSize];
			int num = this._end % this._segmentSize;
			array2[num] = back;
			this._end++;
			this._size++;
		}

		// Token: 0x06005042 RID: 20546 RVA: 0x006D88F4 File Offset: 0x006D6AF4
		public T1 PopBack()
		{
			if (this._size == 0)
			{
				throw new InvalidOperationException("The DoubleStack is empty.");
			}
			T1[] array = this._segmentList[this._end / this._segmentSize];
			int num = this._end % this._segmentSize;
			T1 result = array[num];
			array[num] = default(T1);
			this._end--;
			this._size--;
			if (this._size == 0)
			{
				this._start = this._segmentSize / 2;
				this._end = this._start;
			}
			return result;
		}

		// Token: 0x06005043 RID: 20547 RVA: 0x006D898C File Offset: 0x006D6B8C
		public T1 PeekBack()
		{
			if (this._size == 0)
			{
				throw new InvalidOperationException("The DoubleStack is empty.");
			}
			T1[] array = this._segmentList[this._end / this._segmentSize];
			int num = this._end % this._segmentSize;
			return array[num];
		}

		// Token: 0x06005044 RID: 20548 RVA: 0x006D89D4 File Offset: 0x006D6BD4
		public void Clear(bool quickClear = false)
		{
			if (!quickClear)
			{
				for (int i = 0; i < this._segmentCount; i++)
				{
					Array.Clear(this._segmentList[i], 0, this._segmentSize);
				}
			}
			this._start = this._segmentSize / 2;
			this._end = this._start;
			this._size = 0;
		}

		// Token: 0x170005C8 RID: 1480
		// (get) Token: 0x06005045 RID: 20549 RVA: 0x006D8A2A File Offset: 0x006D6C2A
		public int Count
		{
			get
			{
				return this._size;
			}
		}

		// Token: 0x0400777D RID: 30589
		private T1[][] _segmentList;

		// Token: 0x0400777E RID: 30590
		private readonly int _segmentSize;

		// Token: 0x0400777F RID: 30591
		private int _segmentCount;

		// Token: 0x04007780 RID: 30592
		private readonly int _segmentShiftPosition;

		// Token: 0x04007781 RID: 30593
		private int _start;

		// Token: 0x04007782 RID: 30594
		private int _end;

		// Token: 0x04007783 RID: 30595
		private int _size;

		// Token: 0x04007784 RID: 30596
		private int _last;
	}
}

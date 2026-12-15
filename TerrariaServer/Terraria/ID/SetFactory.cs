using System;
using System.Collections.Generic;

namespace Terraria.ID
{
	// Token: 0x0200042E RID: 1070
	public class SetFactory
	{
		// Token: 0x060029CA RID: 10698 RVA: 0x00586428 File Offset: 0x00584628
		public SetFactory(int size)
		{
			if (size == 0)
			{
				throw new ArgumentOutOfRangeException("size cannot be 0, the intializer for Count must run first");
			}
			this._size = size;
		}

		// Token: 0x060029CB RID: 10699 RVA: 0x00586488 File Offset: 0x00584688
		protected bool[] GetBoolBuffer()
		{
			object queueLock = this._queueLock;
			bool[] result;
			lock (queueLock)
			{
				if (this._boolBufferCache.Count == 0)
				{
					result = new bool[this._size];
				}
				else
				{
					result = this._boolBufferCache.Dequeue();
				}
			}
			return result;
		}

		// Token: 0x060029CC RID: 10700 RVA: 0x005864EC File Offset: 0x005846EC
		protected int[] GetIntBuffer()
		{
			object queueLock = this._queueLock;
			int[] result;
			lock (queueLock)
			{
				if (this._intBufferCache.Count == 0)
				{
					result = new int[this._size];
				}
				else
				{
					result = this._intBufferCache.Dequeue();
				}
			}
			return result;
		}

		// Token: 0x060029CD RID: 10701 RVA: 0x00586550 File Offset: 0x00584750
		protected ushort[] GetUshortBuffer()
		{
			object queueLock = this._queueLock;
			ushort[] result;
			lock (queueLock)
			{
				if (this._ushortBufferCache.Count == 0)
				{
					result = new ushort[this._size];
				}
				else
				{
					result = this._ushortBufferCache.Dequeue();
				}
			}
			return result;
		}

		// Token: 0x060029CE RID: 10702 RVA: 0x005865B4 File Offset: 0x005847B4
		protected float[] GetFloatBuffer()
		{
			object queueLock = this._queueLock;
			float[] result;
			lock (queueLock)
			{
				if (this._floatBufferCache.Count == 0)
				{
					result = new float[this._size];
				}
				else
				{
					result = this._floatBufferCache.Dequeue();
				}
			}
			return result;
		}

		// Token: 0x060029CF RID: 10703 RVA: 0x00586618 File Offset: 0x00584818
		public void Recycle<T>(T[] buffer)
		{
			object queueLock = this._queueLock;
			lock (queueLock)
			{
				if (typeof(T).Equals(typeof(bool)))
				{
					this._boolBufferCache.Enqueue((bool[])buffer);
				}
				else if (typeof(T).Equals(typeof(int)))
				{
					this._intBufferCache.Enqueue((int[])buffer);
				}
			}
		}

		// Token: 0x060029D0 RID: 10704 RVA: 0x005866AC File Offset: 0x005848AC
		public bool[] CreateBoolSet(params int[] types)
		{
			return this.CreateBoolSet(false, types);
		}

		// Token: 0x060029D1 RID: 10705 RVA: 0x005866B8 File Offset: 0x005848B8
		public bool[] CreateBoolSet(bool defaultState, params int[] types)
		{
			bool[] boolBuffer = this.GetBoolBuffer();
			for (int i = 0; i < boolBuffer.Length; i++)
			{
				boolBuffer[i] = defaultState;
			}
			for (int j = 0; j < types.Length; j++)
			{
				boolBuffer[types[j]] = !defaultState;
			}
			return boolBuffer;
		}

		// Token: 0x060029D2 RID: 10706 RVA: 0x005866F6 File Offset: 0x005848F6
		public int[] CreateIntSet(params int[] types)
		{
			return this.CreateIntSet(-1, types);
		}

		// Token: 0x060029D3 RID: 10707 RVA: 0x00586700 File Offset: 0x00584900
		public int[] CreateIntSet(int defaultState, params int[] inputs)
		{
			if (inputs.Length % 2 != 0)
			{
				throw new Exception("You have a bad length for inputs on CreateArraySet");
			}
			int[] intBuffer = this.GetIntBuffer();
			for (int i = 0; i < intBuffer.Length; i++)
			{
				intBuffer[i] = defaultState;
			}
			for (int j = 0; j < inputs.Length; j += 2)
			{
				intBuffer[inputs[j]] = inputs[j + 1];
			}
			return intBuffer;
		}

		// Token: 0x060029D4 RID: 10708 RVA: 0x00586754 File Offset: 0x00584954
		public ushort[] CreateUshortSet(ushort defaultState, params ushort[] inputs)
		{
			if (inputs.Length % 2 != 0)
			{
				throw new Exception("You have a bad length for inputs on CreateArraySet");
			}
			ushort[] ushortBuffer = this.GetUshortBuffer();
			for (int i = 0; i < ushortBuffer.Length; i++)
			{
				ushortBuffer[i] = defaultState;
			}
			for (int j = 0; j < inputs.Length; j += 2)
			{
				ushortBuffer[(int)inputs[j]] = inputs[j + 1];
			}
			return ushortBuffer;
		}

		// Token: 0x060029D5 RID: 10709 RVA: 0x005867A8 File Offset: 0x005849A8
		public float[] CreateFloatSet(float defaultState, params float[] inputs)
		{
			if (inputs.Length % 2 != 0)
			{
				throw new Exception("You have a bad length for inputs on CreateArraySet");
			}
			float[] floatBuffer = this.GetFloatBuffer();
			for (int i = 0; i < floatBuffer.Length; i++)
			{
				floatBuffer[i] = defaultState;
			}
			for (int j = 0; j < inputs.Length; j += 2)
			{
				floatBuffer[(int)inputs[j]] = inputs[j + 1];
			}
			return floatBuffer;
		}

		// Token: 0x060029D6 RID: 10710 RVA: 0x005867FC File Offset: 0x005849FC
		public T[] CreateCustomSet<T>(T defaultState, params object[] inputs)
		{
			if (inputs.Length % 2 != 0)
			{
				throw new Exception("You have a bad length for inputs on CreateCustomSet");
			}
			T[] array = new T[this._size];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = defaultState;
			}
			if (inputs != null)
			{
				for (int j = 0; j < inputs.Length; j += 2)
				{
					T t;
					if (typeof(T).IsPrimitive)
					{
						t = (T)((object)inputs[j + 1]);
					}
					else if (typeof(T).IsGenericType && typeof(T).GetGenericTypeDefinition() == typeof(Nullable<>))
					{
						t = (T)((object)inputs[j + 1]);
					}
					else if (typeof(T).IsClass)
					{
						t = (T)((object)inputs[j + 1]);
					}
					else
					{
						t = (T)((object)Convert.ChangeType(inputs[j + 1], typeof(T)));
					}
					if (inputs[j] is ushort)
					{
						array[(int)((ushort)inputs[j])] = t;
					}
					else if (inputs[j] is int)
					{
						array[(int)inputs[j]] = t;
					}
					else
					{
						array[(int)((short)inputs[j])] = t;
					}
				}
			}
			return array;
		}

		// Token: 0x040055BB RID: 21947
		protected int _size;

		// Token: 0x040055BC RID: 21948
		private readonly Queue<int[]> _intBufferCache = new Queue<int[]>();

		// Token: 0x040055BD RID: 21949
		private readonly Queue<ushort[]> _ushortBufferCache = new Queue<ushort[]>();

		// Token: 0x040055BE RID: 21950
		private readonly Queue<bool[]> _boolBufferCache = new Queue<bool[]>();

		// Token: 0x040055BF RID: 21951
		private readonly Queue<float[]> _floatBufferCache = new Queue<float[]>();

		// Token: 0x040055C0 RID: 21952
		private object _queueLock = new object();
	}
}

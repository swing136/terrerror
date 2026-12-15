using System;
using System.Collections.Generic;

namespace Terraria.ID
{
	// Token: 0x0200041E RID: 1054
	public class SetFactory
	{
		// Token: 0x06002AE9 RID: 10985 RVA: 0x005758F8 File Offset: 0x00573AF8
		public SetFactory(int size)
		{
			if (size == 0)
			{
				throw new ArgumentOutOfRangeException("size cannot be 0, the intializer for Count must run first");
			}
			this._size = size;
		}

		// Token: 0x06002AEA RID: 10986 RVA: 0x00575958 File Offset: 0x00573B58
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

		// Token: 0x06002AEB RID: 10987 RVA: 0x005759BC File Offset: 0x00573BBC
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

		// Token: 0x06002AEC RID: 10988 RVA: 0x00575A20 File Offset: 0x00573C20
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

		// Token: 0x06002AED RID: 10989 RVA: 0x00575A84 File Offset: 0x00573C84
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

		// Token: 0x06002AEE RID: 10990 RVA: 0x00575AE8 File Offset: 0x00573CE8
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

		// Token: 0x06002AEF RID: 10991 RVA: 0x00575B7C File Offset: 0x00573D7C
		public bool[] CreateBoolSet(params int[] types)
		{
			return this.CreateBoolSet(false, types);
		}

		// Token: 0x06002AF0 RID: 10992 RVA: 0x00575B88 File Offset: 0x00573D88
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

		// Token: 0x06002AF1 RID: 10993 RVA: 0x00575BC6 File Offset: 0x00573DC6
		public int[] CreateIntSet(params int[] types)
		{
			return this.CreateIntSet(-1, types);
		}

		// Token: 0x06002AF2 RID: 10994 RVA: 0x00575BD0 File Offset: 0x00573DD0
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

		// Token: 0x06002AF3 RID: 10995 RVA: 0x00575C24 File Offset: 0x00573E24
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

		// Token: 0x06002AF4 RID: 10996 RVA: 0x00575C78 File Offset: 0x00573E78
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

		// Token: 0x06002AF5 RID: 10997 RVA: 0x00575CCC File Offset: 0x00573ECC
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

		// Token: 0x0400306D RID: 12397
		protected int _size;

		// Token: 0x0400306E RID: 12398
		private readonly Queue<int[]> _intBufferCache = new Queue<int[]>();

		// Token: 0x0400306F RID: 12399
		private readonly Queue<ushort[]> _ushortBufferCache = new Queue<ushort[]>();

		// Token: 0x04003070 RID: 12400
		private readonly Queue<bool[]> _boolBufferCache = new Queue<bool[]>();

		// Token: 0x04003071 RID: 12401
		private readonly Queue<float[]> _floatBufferCache = new Queue<float[]>();

		// Token: 0x04003072 RID: 12402
		private object _queueLock = new object();
	}
}

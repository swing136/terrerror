using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Xna.Framework.Content.Pipeline.Graphics
{
	// Token: 0x020000D1 RID: 209
	public sealed class VertexChannel<T> : VertexChannel, IList<T>, ICollection<!0>, IEnumerable<!0>, IEnumerable
	{
		// Token: 0x060004A4 RID: 1188 RVA: 0x00019ABC File Offset: 0x00018EBC
		internal VertexChannel(string name) : base(name)
		{
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x060004A5 RID: 1189 RVA: 0x00019ADC File Offset: 0x00018EDC
		public override Type ElementType
		{
			get
			{
				return typeof(T);
			}
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x00019AF4 File Offset: 0x00018EF4
		public override IEnumerable<TargetType> ReadConvertedContent<TargetType>()
		{
			Converter<T, TargetType> converter = VectorConverter.GetConverter<T, TargetType>();
			foreach (T value in this.internalData)
			{
				yield return converter(value);
			}
			yield break;
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x00019B14 File Offset: 0x00018F14
		internal override void AddRange(IEnumerable collection)
		{
			foreach (object obj in collection)
			{
				if (obj == null)
				{
					if (typeof(T).IsValueType && !VertexChannel<T>.IsNullableType(typeof(T)))
					{
						throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.VertexChannelAddWrongType, new object[]
						{
							"null",
							typeof(T)
						}));
					}
				}
				else if (!typeof(T).IsAssignableFrom(obj.GetType()))
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.VertexChannelAddWrongType, new object[]
					{
						obj.GetType(),
						typeof(T)
					}));
				}
				this.internalData.Add((T)((object)obj));
			}
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x00019C2C File Offset: 0x0001902C
		private static bool IsNullableType(Type type)
		{
			return type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>);
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x00019C58 File Offset: 0x00019058
		internal void InsertRange(int index, IEnumerable<T> collection)
		{
			this.internalData.InsertRange(index, collection);
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x00019C74 File Offset: 0x00019074
		internal override void InsertRange(int index, int count)
		{
			this.internalData.InsertRange(index, new T[count]);
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x00019C94 File Offset: 0x00019094
		internal override void RemoveRange(int index, int count)
		{
			this.internalData.RemoveRange(index, count);
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x060004AC RID: 1196 RVA: 0x00019CB0 File Offset: 0x000190B0
		internal override IList InternalData
		{
			get
			{
				return this.internalData;
			}
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x00019CC4 File Offset: 0x000190C4
		public bool Contains(T item)
		{
			return this.internalData.Contains(item);
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x00019CE0 File Offset: 0x000190E0
		public void CopyTo(T[] array, int arrayIndex)
		{
			this.internalData.CopyTo(array, arrayIndex);
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x00019CFC File Offset: 0x000190FC
		public int IndexOf(T item)
		{
			return this.internalData.IndexOf(item);
		}

		// Token: 0x170001CF RID: 463
		public T this[int index]
		{
			get
			{
				return this.internalData[index];
			}
			set
			{
				this.internalData[index] = value;
			}
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x00019D50 File Offset: 0x00019150
		public new IEnumerator<T> GetEnumerator()
		{
			return this.internalData.GetEnumerator();
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x060004B3 RID: 1203 RVA: 0x00019D70 File Offset: 0x00019170
		bool ICollection<!0>.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x00019D80 File Offset: 0x00019180
		void ICollection<!0>.Add(T item)
		{
			throw new NotSupportedException(Resources.VertexChannelIsFixedSize);
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x00019D98 File Offset: 0x00019198
		void ICollection<!0>.Clear()
		{
			throw new NotSupportedException(Resources.VertexChannelIsFixedSize);
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x00019DB0 File Offset: 0x000191B0
		void IList<!0>.Insert(int index, T item)
		{
			throw new NotSupportedException(Resources.VertexChannelIsFixedSize);
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x00019DC8 File Offset: 0x000191C8
		bool ICollection<!0>.Remove(T item)
		{
			throw new NotSupportedException(Resources.VertexChannelIsFixedSize);
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x00019DE0 File Offset: 0x000191E0
		void IList<!0>.RemoveAt(int index)
		{
			throw new NotSupportedException(Resources.VertexChannelIsFixedSize);
		}

		// Token: 0x04000286 RID: 646
		internal List<T> internalData = new List<T>();
	}
}

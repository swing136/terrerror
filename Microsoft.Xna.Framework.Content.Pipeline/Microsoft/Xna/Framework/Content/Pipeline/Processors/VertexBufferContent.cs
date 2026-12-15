using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection;

namespace Microsoft.Xna.Framework.Content.Pipeline.Processors
{
	// Token: 0x02000118 RID: 280
	public class VertexBufferContent : ContentItem
	{
		// Token: 0x060006DE RID: 1758 RVA: 0x00023510 File Offset: 0x00022910
		public VertexBufferContent() : this(0)
		{
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x00023524 File Offset: 0x00022924
		public VertexBufferContent(int size)
		{
			this.vertexData = new byte[size];
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x060006E0 RID: 1760 RVA: 0x00023550 File Offset: 0x00022950
		// (set) Token: 0x060006E1 RID: 1761 RVA: 0x00023564 File Offset: 0x00022964
		[ContentSerializer(AllowNull = false)]
		public VertexDeclarationContent VertexDeclaration
		{
			get
			{
				return this.vertexDeclaration;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.vertexDeclaration = value;
			}
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x060006E2 RID: 1762 RVA: 0x00023588 File Offset: 0x00022988
		[SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays")]
		public byte[] VertexData
		{
			get
			{
				return this.vertexData;
			}
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x0002359C File Offset: 0x0002299C
		public void Write<T>(int offset, int stride, IEnumerable<T> data)
		{
			try
			{
				int num = BitCopier.SizeOf(typeof(T));
				if (offset < 0)
				{
					throw new ArgumentOutOfRangeException("offset");
				}
				if (stride < num)
				{
					throw new ArgumentOutOfRangeException("stride");
				}
				if (data == null)
				{
					throw new ArgumentNullException("data");
				}
				T[] array = data as T[];
				if (array == null)
				{
					ICollection<T> collection = data as ICollection<T>;
					if (collection != null)
					{
						array = new T[collection.Count];
						collection.CopyTo(array, 0);
					}
					else
					{
						List<T> list = new List<T>();
						foreach (T item in data)
						{
							list.Add(item);
						}
						array = list.ToArray();
					}
				}
				if (array.Length != 0)
				{
					int num2 = offset + stride * (array.Length - 1) + num;
					if (num2 > this.vertexData.Length)
					{
						byte[] array2 = new byte[num2];
						this.vertexData.CopyTo(array2, 0);
						this.vertexData = array2;
					}
					BitCopier.Copy<T, byte>(array, 0, num, this.vertexData, offset, stride, num, array.Length);
				}
			}
			catch (NotSupportedException innerException)
			{
				throw new NotSupportedException(string.Format(CultureInfo.CurrentCulture, Resources.BadVertexBufferType, new object[]
				{
					typeof(T)
				}), innerException);
			}
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x0002370C File Offset: 0x00022B0C
		public void Write(int offset, int stride, Type dataType, IEnumerable data)
		{
			if (dataType == null)
			{
				throw new ArgumentNullException("dataType");
			}
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			if (!typeof(IEnumerable<>).MakeGenericType(new Type[]
			{
				dataType
			}).IsAssignableFrom(data.GetType()))
			{
				IList list = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(new Type[]
				{
					dataType
				}));
				foreach (object value in data)
				{
					list.Add(value);
				}
				data = list;
			}
			try
			{
				object[] parameters = new object[]
				{
					offset,
					stride,
					data
				};
				VertexBufferContent.genericWriteMethod.MakeGenericMethod(new Type[]
				{
					dataType
				}).Invoke(this, parameters);
			}
			catch (TargetInvocationException ex)
			{
				throw ex.InnerException;
			}
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x00023850 File Offset: 0x00022C50
		private static bool IsGenericWriteMethod(MethodInfo method)
		{
			return method.Name == "Write" && method.IsGenericMethod;
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x00023878 File Offset: 0x00022C78
		public static int SizeOf(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			int result;
			try
			{
				result = BitCopier.SizeOf(type);
			}
			catch (NotSupportedException innerException)
			{
				throw new NotSupportedException(string.Format(CultureInfo.CurrentCulture, Resources.BadVertexBufferType, new object[]
				{
					type
				}), innerException);
			}
			return result;
		}

		// Token: 0x04000355 RID: 853
		private VertexDeclarationContent vertexDeclaration = new VertexDeclarationContent();

		// Token: 0x04000356 RID: 854
		[ContentSerializer(ElementName = "VertexData", AllowNull = false)]
		private byte[] vertexData;

		// Token: 0x04000357 RID: 855
		private static MethodInfo genericWriteMethod = Array.Find<MethodInfo>(typeof(VertexBufferContent).GetMethods(), new Predicate<MethodInfo>(VertexBufferContent.IsGenericWriteMethod));
	}
}

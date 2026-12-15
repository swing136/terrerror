using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x0200000E RID: 14
	internal static class BitCopier
	{
		// Token: 0x06000075 RID: 117 RVA: 0x000010B0 File Offset: 0x000004B0
		public unsafe static void Copy<TSource, TDestination>(TSource[] sourceArray, int sourceOffset, int sourceStride, TDestination[] destinationArray, int destinationOffset, int destinationStride, int valueSize, int valueCount)
		{
			int num = BitCopier.SizeOf(typeof(TSource));
			int num2 = BitCopier.SizeOf(typeof(TDestination));
			if ((long)num != (long)((ulong)sizeof(TSource)) || (long)num2 != (long)((ulong)sizeof(TDestination)))
			{
				throw new NotSupportedException();
			}
			if (sourceArray == null || destinationArray == null)
			{
				throw new ArgumentNullException();
			}
			if (valueSize >= 0 && valueCount >= 0 && sourceOffset >= 0 && destinationOffset >= 0 && sourceStride >= valueSize && destinationStride >= valueSize && (valueCount - 1) * sourceStride + sourceOffset + valueSize <= sourceArray.Length * num && (valueCount - 1) * destinationStride + destinationOffset + valueSize <= destinationArray.Length * num2)
			{
				if (valueCount != 0)
				{
					ref TSource tsource& = ref sourceArray[0];
					ref TDestination tdestination& = ref destinationArray[0];
					byte* ptr = ref tsource& + sourceOffset;
					byte* ptr2 = ref tdestination& + destinationOffset;
					if (valueCount > 0)
					{
						do
						{
							if (0 < valueSize)
							{
								byte* ptr3 = ptr2;
								int num3 = (int)(ptr - ptr2);
								int num4 = valueSize;
								do
								{
									*ptr3 = num3[ptr3];
									ptr3++;
									num4--;
								}
								while (num4 != 0);
							}
							ptr = sourceStride + ptr;
							ptr2 = destinationStride + ptr2;
							valueCount--;
						}
						while (valueCount > 0);
					}
				}
				return;
			}
			throw new ArgumentOutOfRangeException();
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00001008 File Offset: 0x00000408
		public static int SizeOf(Type type)
		{
			int num;
			if (BitCopier.typeSizes.TryGetValue(type, out num))
			{
				return num;
			}
			if (type.IsValueType && !type.IsAutoLayout)
			{
				num = Marshal.SizeOf(type);
				if (!type.IsPrimitive)
				{
					int num2 = 0;
					FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					int num3 = 0;
					if (0 < fields.Length)
					{
						do
						{
							num2 = BitCopier.SizeOf(fields[num3].FieldType) + num2;
							num3++;
						}
						while (num3 < fields.Length);
					}
					if (num != num2)
					{
						throw new NotSupportedException();
					}
				}
				BitCopier.typeSizes.Add(type, num);
				return num;
			}
			throw new NotSupportedException();
		}

		// Token: 0x04000075 RID: 117
		private static Dictionary<Type, int> typeSizes = new Dictionary<Type, int>();
	}
}

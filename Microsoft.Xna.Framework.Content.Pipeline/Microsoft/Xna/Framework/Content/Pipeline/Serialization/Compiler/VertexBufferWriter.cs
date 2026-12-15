using System;
using System.Collections.ObjectModel;
using System.Reflection;
using Microsoft.Xna.Framework.Content.Pipeline.Processors;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x0200015C RID: 348
	[ContentTypeWriter]
	internal class VertexBufferWriter : BuiltinTypeWriter<VertexBufferContent>
	{
		// Token: 0x060007E9 RID: 2025 RVA: 0x00027764 File Offset: 0x00026B64
		protected internal override void Write(ContentWriter output, VertexBufferContent value)
		{
			VertexDeclarationContent vertexDeclaration = value.VertexDeclaration;
			output.WriteRawObject<VertexDeclarationContent>(vertexDeclaration);
			byte[] vertexData = value.VertexData;
			if (vertexData.Length == 0)
			{
				throw new InvalidContentException(Resources.ZeroSizeVertexBuffer, value.Identity);
			}
			int num = vertexDeclaration.VertexStride ?? VertexElementValidator.GetVertexStride(vertexDeclaration.VertexElements);
			if (vertexData.Length % num != 0)
			{
				throw new InvalidContentException(Resources.VertexBufferSizeNotMultipleOfStride, value.Identity);
			}
			int value2 = vertexData.Length / num;
			ProfileCapabilities instance = ProfileCapabilities.GetInstance(output.TargetProfile);
			if (vertexData.Length > instance.MaxVertexBufferSize)
			{
				instance.ThrowNotSupportedException(Resources.ProfileTooBig, typeof(VertexBuffer).Name, instance.MaxVertexBufferSize, vertexData.Length);
			}
			output.Write(value2);
			if (output.TargetPlatform == TargetPlatform.Xbox360)
			{
				VertexBufferWriter.WriteXboxBits(output, vertexData, vertexDeclaration.VertexElements, num);
				return;
			}
			output.Write(vertexData);
		}

		// Token: 0x060007EA RID: 2026 RVA: 0x0002784C File Offset: 0x00026C4C
		private static void WriteXboxBits(ContentWriter output, byte[] vertexData, Collection<VertexElement> vertexElements, int vertexStride)
		{
			int[] array = VertexBufferWriter.CreateEndianSwapTable(vertexElements, vertexStride);
			byte[] array2 = new byte[vertexStride];
			for (int i = 0; i < vertexData.Length; i += vertexStride)
			{
				for (int j = 0; j < vertexStride; j++)
				{
					array2[j] = vertexData[i + array[j]];
				}
				output.Write(array2);
			}
		}

		// Token: 0x060007EB RID: 2027 RVA: 0x00027894 File Offset: 0x00026C94
		private static int[] CreateEndianSwapTable(Collection<VertexElement> vertexElements, int vertexStride)
		{
			int[] array = new int[vertexStride];
			for (int i = 0; i < vertexStride; i++)
			{
				array[i] = i;
			}
			foreach (VertexElement vertexElement in vertexElements)
			{
				VertexBufferWriter.AddElementToSwapTable(array, vertexElement.VertexElementFormat, vertexElement.Offset);
			}
			return array;
		}

		// Token: 0x060007EC RID: 2028 RVA: 0x00027910 File Offset: 0x00026D10
		private static void AddElementToSwapTable(int[] swapTable, VertexElementFormat format, int offset)
		{
			if (VertexBufferWriter.Is64BitType(format))
			{
				swapTable[offset] = offset + 7;
				swapTable[offset + 1] = offset + 6;
				swapTable[offset + 2] = offset + 5;
				swapTable[offset + 3] = offset + 4;
				swapTable[offset + 4] = offset + 3;
				swapTable[offset + 5] = offset + 2;
				swapTable[offset + 6] = offset + 1;
				swapTable[offset + 7] = offset;
				return;
			}
			int num = offset + VertexElementValidator.GetTypeSize(format);
			while (offset < num)
			{
				swapTable[offset] = offset + 3;
				swapTable[offset + 1] = offset + 2;
				swapTable[offset + 2] = offset + 1;
				swapTable[offset + 3] = offset;
				offset += 4;
			}
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x00027994 File Offset: 0x00026D94
		private static bool Is64BitType(VertexElementFormat format)
		{
			return format == VertexElementFormat.Short4 || format == VertexElementFormat.NormalizedShort4 || format == VertexElementFormat.HalfVector4;
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x000279B4 File Offset: 0x00026DB4
		public override string GetRuntimeType(TargetPlatform targetPlatform)
		{
			return ContentTypeWriter.GetStrongTypeName(typeof(VertexBuffer), targetPlatform);
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x060007EF RID: 2031 RVA: 0x000279D4 File Offset: 0x00026DD4
		protected override Assembly RuntimeAssembly
		{
			get
			{
				return typeof(VertexBuffer).Assembly;
			}
		}
	}
}

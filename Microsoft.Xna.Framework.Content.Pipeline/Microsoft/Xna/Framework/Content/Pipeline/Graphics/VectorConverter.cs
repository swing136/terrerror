using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Graphics.PackedVector;

namespace Microsoft.Xna.Framework.Content.Pipeline.Graphics
{
	// Token: 0x020000E9 RID: 233
	public static class VectorConverter
	{
		// Token: 0x06000577 RID: 1399 RVA: 0x0001CA9C File Offset: 0x0001BE9C
		static VectorConverter()
		{
			VectorConverter.RegisterType(typeof(float), SurfaceFormat.Single, VertexElementFormat.Single);
			VectorConverter.RegisterType(typeof(Vector2), SurfaceFormat.Vector2, VertexElementFormat.Vector2);
			VectorConverter.RegisterType(typeof(Vector3), VertexElementFormat.Vector3);
			VectorConverter.RegisterType(typeof(Vector4), SurfaceFormat.Vector4, VertexElementFormat.Vector4);
			VectorConverter.RegisterType(typeof(HalfSingle), SurfaceFormat.HalfSingle);
			VectorConverter.RegisterType(typeof(HalfVector2), SurfaceFormat.HalfVector2, VertexElementFormat.HalfVector2);
			VectorConverter.RegisterType(typeof(HalfVector4), SurfaceFormat.HalfVector4, VertexElementFormat.HalfVector4);
			VectorConverter.RegisterType(typeof(Bgra5551), SurfaceFormat.Bgra5551);
			VectorConverter.RegisterType(typeof(Bgr565), SurfaceFormat.Bgr565);
			VectorConverter.RegisterType(typeof(Bgra4444), SurfaceFormat.Bgra4444);
			VectorConverter.RegisterType(typeof(Color), SurfaceFormat.Color, VertexElementFormat.Color);
			VectorConverter.RegisterType(typeof(Rg32), SurfaceFormat.Rg32);
			VectorConverter.RegisterType(typeof(Rgba64), SurfaceFormat.Rgba64);
			VectorConverter.RegisterType(typeof(Rgba1010102), SurfaceFormat.Rgba1010102);
			VectorConverter.RegisterType(typeof(Alpha8), SurfaceFormat.Alpha8);
			VectorConverter.RegisterType(typeof(NormalizedByte2), SurfaceFormat.NormalizedByte2);
			VectorConverter.RegisterType(typeof(NormalizedByte4), SurfaceFormat.NormalizedByte4);
			VectorConverter.RegisterType(typeof(NormalizedShort2), VertexElementFormat.NormalizedShort2);
			VectorConverter.RegisterType(typeof(NormalizedShort4), VertexElementFormat.NormalizedShort4);
			VectorConverter.RegisterType(typeof(Short2), VertexElementFormat.Short2);
			VectorConverter.RegisterType(typeof(Short4), VertexElementFormat.Short4);
			VectorConverter.RegisterType(typeof(Byte4), VertexElementFormat.Byte4);
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x0001CC44 File Offset: 0x0001C044
		private static void RegisterType(Type vectorType, SurfaceFormat surfaceFormat, VertexElementFormat vertexElementFormat)
		{
			VectorConverter.RegisterType(vectorType, surfaceFormat);
			VectorConverter.RegisterType(vectorType, vertexElementFormat);
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x0001CC60 File Offset: 0x0001C060
		private static void RegisterType(Type vectorType, SurfaceFormat surfaceFormat)
		{
			VectorConverter.typeToSurfaceFormat.Add(vectorType, surfaceFormat);
			VectorConverter.surfaceFormatToType.Add(surfaceFormat, vectorType);
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x0001CC88 File Offset: 0x0001C088
		private static void RegisterType(Type vectorType, VertexElementFormat vertexElementFormat)
		{
			VectorConverter.typeToVertexElementFormat.Add(vectorType, vertexElementFormat);
			VectorConverter.vertexElementFormatToType.Add(vertexElementFormat, vectorType);
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x0001CCB0 File Offset: 0x0001C0B0
		public static bool TryGetSurfaceFormat(Type vectorType, out SurfaceFormat surfaceFormat)
		{
			return VectorConverter.typeToSurfaceFormat.TryGetValue(vectorType, out surfaceFormat);
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x0001CCCC File Offset: 0x0001C0CC
		public static bool TryGetVectorType(SurfaceFormat surfaceFormat, out Type vectorType)
		{
			return VectorConverter.surfaceFormatToType.TryGetValue(surfaceFormat, out vectorType);
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x0001CCE8 File Offset: 0x0001C0E8
		public static bool TryGetVertexElementFormat(Type vectorType, out VertexElementFormat vertexElementFormat)
		{
			return VectorConverter.typeToVertexElementFormat.TryGetValue(vectorType, out vertexElementFormat);
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x0001CD04 File Offset: 0x0001C104
		public static bool TryGetVectorType(VertexElementFormat vertexElementFormat, out Type vectorType)
		{
			return VectorConverter.vertexElementFormatToType.TryGetValue(vertexElementFormat, out vectorType);
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x0001CD20 File Offset: 0x0001C120
		internal static Type[] GetSupportedSurfaceFormats()
		{
			return new List<Type>(VectorConverter.typeToSurfaceFormat.Keys).ToArray();
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x0001CD44 File Offset: 0x0001C144
		internal static Type[] GetSupportedVertexElementFormats()
		{
			return new List<Type>(VectorConverter.typeToVertexElementFormat.Keys).ToArray();
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x0001CD68 File Offset: 0x0001C168
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		public static Converter<TInput, TOutput> GetConverter<TInput, TOutput>()
		{
			Converter<TInput, Vector4> unpacker = (Converter<TInput, Vector4>)VectorConverter.GetUnpacker(typeof(TInput));
			Converter<Vector4, TOutput> packer = (Converter<Vector4, TOutput>)VectorConverter.GetPacker(typeof(TOutput));
			return (TInput value) => packer(unpacker(value));
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x0001CDBC File Offset: 0x0001C1BC
		private static object GetUnpacker(Type type)
		{
			if (type == typeof(float))
			{
				return new Converter<float, Vector4>((float value) => new Vector4(value, 0f, 0f, 1f));
			}
			if (type == typeof(Vector2))
			{
				return new Converter<Vector2, Vector4>((Vector2 value) => new Vector4(value.X, value.Y, 0f, 1f));
			}
			if (type == typeof(Vector3))
			{
				return new Converter<Vector3, Vector4>((Vector3 value) => new Vector4(value.X, value.Y, value.Z, 1f));
			}
			if (type == typeof(Vector4))
			{
				return new Converter<Vector4, Vector4>((Vector4 value) => value);
			}
			if (VectorConverter.IsPackedVector(type))
			{
				MethodInfo method = typeof(VectorConverter).GetMethod("MakePackedVectorUnpacker", BindingFlags.Static | BindingFlags.NonPublic);
				return method.MakeGenericMethod(new Type[]
				{
					type
				}).Invoke(null, null);
			}
			throw new NotSupportedException(string.Format(CultureInfo.CurrentCulture, Resources.VectorConverterInvalidType, new object[]
			{
				type
			}));
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x0001CEE4 File Offset: 0x0001C2E4
		private static object GetPacker(Type type)
		{
			if (type == typeof(float))
			{
				return new Converter<Vector4, float>((Vector4 value) => value.X);
			}
			if (type == typeof(Vector2))
			{
				return new Converter<Vector4, Vector2>((Vector4 value) => new Vector2(value.X, value.Y));
			}
			if (type == typeof(Vector3))
			{
				return new Converter<Vector4, Vector3>((Vector4 value) => new Vector3(value.X, value.Y, value.Z));
			}
			if (type == typeof(Vector4))
			{
				return new Converter<Vector4, Vector4>((Vector4 value) => value);
			}
			if (VectorConverter.IsPackedVector(type))
			{
				MethodInfo method = typeof(VectorConverter).GetMethod("MakePackedVectorPacker", BindingFlags.Static | BindingFlags.NonPublic);
				return method.MakeGenericMethod(new Type[]
				{
					type
				}).Invoke(null, null);
			}
			throw new NotSupportedException(string.Format(CultureInfo.CurrentCulture, Resources.VectorConverterInvalidType, new object[]
			{
				type
			}));
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x0001D00C File Offset: 0x0001C40C
		private static bool IsPackedVector(Type type)
		{
			return type.IsValueType && typeof(IPackedVector).IsAssignableFrom(type);
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x0001D034 File Offset: 0x0001C434
		private static Converter<T, Vector4> MakePackedVectorUnpacker<T>() where T : IPackedVector
		{
			return (T value) => value.ToVector4();
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x0001D050 File Offset: 0x0001C450
		private static Converter<Vector4, T> MakePackedVectorPacker<T>() where T : struct, IPackedVector
		{
			return delegate(Vector4 value)
			{
				T result = default(T);
				result.PackFromVector4(value);
				return result;
			};
		}

		// Token: 0x040002C0 RID: 704
		private static Dictionary<Type, SurfaceFormat> typeToSurfaceFormat = new Dictionary<Type, SurfaceFormat>();

		// Token: 0x040002C1 RID: 705
		private static Dictionary<SurfaceFormat, Type> surfaceFormatToType = new Dictionary<SurfaceFormat, Type>();

		// Token: 0x040002C2 RID: 706
		private static Dictionary<Type, VertexElementFormat> typeToVertexElementFormat = new Dictionary<Type, VertexElementFormat>();

		// Token: 0x040002C3 RID: 707
		private static Dictionary<VertexElementFormat, Type> vertexElementFormatToType = new Dictionary<VertexElementFormat, Type>();
	}
}

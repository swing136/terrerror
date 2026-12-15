using System;
using System.Collections.Generic;
using System.Reflection;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x020001AD RID: 429
	internal static class CollectionUtils
	{
		// Token: 0x06000939 RID: 2361 RVA: 0x0002D4D4 File Offset: 0x0002C8D4
		public static bool IsCollection(Type type, bool inherit)
		{
			return CollectionUtils.CollectionElementType(type, inherit) != null;
		}

		// Token: 0x0600093A RID: 2362 RVA: 0x0002D4F0 File Offset: 0x0002C8F0
		public static Type CollectionElementType(Type type, bool inherit)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (!inherit && type.BaseType != null && CollectionUtils.FindCollectionInterface(type.BaseType) != null)
			{
				return null;
			}
			Type type2 = CollectionUtils.FindCollectionInterface(type);
			if (type2 == null)
			{
				return null;
			}
			return type2.GetGenericArguments()[0];
		}

		// Token: 0x0600093B RID: 2363 RVA: 0x0002D554 File Offset: 0x0002C954
		private static Type FindCollectionInterface(Type type)
		{
			Type[] array = type.FindInterfaces(new TypeFilter(CollectionUtils.IsCollectionInterface), null);
			if (array.Length == 1)
			{
				return array[0];
			}
			return null;
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x0002D580 File Offset: 0x0002C980
		private static bool IsCollectionInterface(Type type, object o)
		{
			return type.IsGenericType && type.GetGenericTypeDefinition() == typeof(ICollection<>);
		}
	}
}

using System;
using System.Linq;

namespace ReLogic.Utilities
{
	// Token: 0x02000029 RID: 41
	public static class AttributeUtilities
	{
		// Token: 0x060000E7 RID: 231 RVA: 0x00004858 File Offset: 0x00002A58
		public static T GetAttribute<T>(this Enum value) where T : Attribute
		{
			Type type = value.GetType();
			string name = Enum.GetName(type, value);
			return type.GetField(name).GetCustomAttributes(false).OfType<T>().SingleOrDefault<T>();
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x0000488B File Offset: 0x00002A8B
		public static A GetCacheableAttribute<T, A>() where A : Attribute
		{
			return AttributeUtilities.TypeAttributeCache<T, A>.Value;
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00004892 File Offset: 0x00002A92
		public static T GetAttribute<T>(this Type type) where T : Attribute
		{
			return type.GetCustomAttributes(false).OfType<T>().SingleOrDefault<T>();
		}

		// Token: 0x0200002A RID: 42
		private static class TypeAttributeCache<T, A> where A : Attribute
		{
			// Token: 0x04000064 RID: 100
			public static readonly A Value = typeof(T).GetAttribute<A>();
		}
	}
}

using System;
using System.Reflection;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x02000103 RID: 259
	internal static class ContentExtensions
	{
		// Token: 0x060016E5 RID: 5861 RVA: 0x0003867F File Offset: 0x0003687F
		public static ConstructorInfo GetDefaultConstructor(this Type type)
		{
			return type.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[0], null);
		}
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Terraria.Testing.Cloning
{
	// Token: 0x02000299 RID: 665
	public static class DeepCloning
	{
		// Token: 0x0600211E RID: 8478 RVA: 0x0052A61C File Offset: 0x0052881C
		static DeepCloning()
		{
			DeepCloning.AddImmutableType<string>();
			DeepCloning.AddImmutableType<Delegate>();
			DeepCloning.AddImmutableType(typeof(IEqualityComparer<>));
			DeepCloning.AddPrivateFieldsUniqueType(typeof(List<>));
			DeepCloning.AddPrivateFieldsUniqueType(typeof(Dictionary<, >));
			DeepCloning.AddPrivateFieldsUniqueType(typeof(HashSet<>));
		}

		// Token: 0x0600211F RID: 8479 RVA: 0x0052A6D0 File Offset: 0x005288D0
		public static T Clone<T>(T source, DeepCloneContext ctx = null) where T : class
		{
			return DeepClassCloning<T>.CloneRef(source, ctx ?? new DeepCloneContext(0, false));
		}

		// Token: 0x06002120 RID: 8480 RVA: 0x0052A6E4 File Offset: 0x005288E4
		public static T Restore<T>(T backup, T current, DeepCloneContext ctx = null) where T : class
		{
			return DeepClassCloning<T>.RestoreRef(backup, current, ctx ?? new DeepCloneContext(0, false));
		}

		// Token: 0x06002121 RID: 8481 RVA: 0x0052A6F9 File Offset: 0x005288F9
		public static T CloneStruct<T>(T source, DeepCloneContext ctx = null) where T : struct
		{
			return DeepStructCloning<T>.CloneStruct(source, ctx ?? new DeepCloneContext(0, false));
		}

		// Token: 0x06002122 RID: 8482 RVA: 0x0052A70D File Offset: 0x0052890D
		public static T RestoreStruct<T>(T backup, T current, DeepCloneContext ctx = null) where T : struct
		{
			return DeepStructCloning<T>.RestoreStruct(backup, current, ctx ?? new DeepCloneContext(0, false));
		}

		// Token: 0x06002123 RID: 8483 RVA: 0x0052A722 File Offset: 0x00528922
		public static void CloneChildren<T>(T clone, DeepCloneContext ctx = null) where T : class
		{
			DeepClassCloning<T>.CloneChildren(clone, ctx ?? new DeepCloneContext(0, false));
		}

		// Token: 0x06002124 RID: 8484 RVA: 0x0052A736 File Offset: 0x00528936
		public static void CloneChildren<T>(ref T clone, DeepCloneContext ctx = null) where T : struct
		{
			DeepStructCloning<T>.CloneChildren(ref clone, ctx ?? new DeepCloneContext(0, false));
		}

		// Token: 0x06002125 RID: 8485 RVA: 0x0052A74F File Offset: 0x0052894F
		public static void RestoreChildren<T>(T clone, T current, DeepCloneContext ctx = null) where T : class
		{
			DeepClassCloning<T>.RestoreChildren(clone, current, ctx ?? new DeepCloneContext(0, false));
		}

		// Token: 0x06002126 RID: 8486 RVA: 0x0052A764 File Offset: 0x00528964
		public static void RestoreChildren<T>(ref T clone, ref T current, DeepCloneContext ctx = null) where T : struct
		{
			DeepStructCloning<T>.RestoreChildren(ref clone, ref current, ctx ?? new DeepCloneContext(0, false));
		}

		// Token: 0x06002127 RID: 8487 RVA: 0x0052A77E File Offset: 0x0052897E
		public static void AddImmutableType<T>()
		{
			DeepCloning.AddImmutableType(typeof(T));
		}

		// Token: 0x06002128 RID: 8488 RVA: 0x0052A790 File Offset: 0x00528990
		public static void AddImmutableType(Type type)
		{
			object @lock = DeepCloning._lock;
			lock (@lock)
			{
				DeepCloning.GetClassConfig(type, true).CloneByReference = true;
			}
		}

		// Token: 0x06002129 RID: 8489 RVA: 0x0052A7D8 File Offset: 0x005289D8
		public static void AddPrivateFieldsUniqueType<T>()
		{
			DeepCloning.AddPrivateFieldsUniqueType(typeof(T));
		}

		// Token: 0x0600212A RID: 8490 RVA: 0x0052A7EC File Offset: 0x005289EC
		public static void AddPrivateFieldsUniqueType(Type type)
		{
			object @lock = DeepCloning._lock;
			lock (@lock)
			{
				DeepCloning.GetClassConfig(type, true).PrivateFieldsUnique = true;
			}
		}

		// Token: 0x0600212B RID: 8491 RVA: 0x0052A834 File Offset: 0x00528A34
		internal static ClassTypeInfo FreezeClassInfo(Type t)
		{
			object @lock = DeepCloning._lock;
			ClassTypeInfo result;
			lock (@lock)
			{
				result = DeepCloning.GetClassConfig(t, false).Freeze();
			}
			return result;
		}

		// Token: 0x0600212C RID: 8492 RVA: 0x0052A87C File Offset: 0x00528A7C
		internal static ClassTypeConfig GetClassConfig(Type t, bool unfrozenOnly = true)
		{
			object @lock = DeepCloning._lock;
			ClassTypeConfig result;
			lock (@lock)
			{
				ClassTypeConfig classTypeConfig;
				if (!DeepCloning._classConfig.TryGetValue(t, out classTypeConfig))
				{
					classTypeConfig = (DeepCloning._classConfig[t] = new ClassTypeConfig(t));
				}
				if (unfrozenOnly && classTypeConfig.IsFrozen)
				{
					throw new Exception("Cannot configure " + t + " after it has been frozen");
				}
				result = classTypeConfig;
			}
			return result;
		}

		// Token: 0x0600212D RID: 8493 RVA: 0x0052A8FC File Offset: 0x00528AFC
		internal static bool NeedsFieldClone(FieldInfo field)
		{
			return Attribute.GetCustomAttribute(field, typeof(CloneByReference)) == null && DeepCloning.NeedsDynamicClone(field.FieldType);
		}

		// Token: 0x0600212E RID: 8494 RVA: 0x0052A920 File Offset: 0x00528B20
		internal static bool NeedsDynamicClone(Type type)
		{
			Type underlyingType = Nullable.GetUnderlyingType(type);
			if (underlyingType != null)
			{
				return DeepCloning.NeedsDynamicClone(underlyingType);
			}
			if (type.IsValueType)
			{
				return !DeepCloning.FreezeStructInfo(type).CloneByValue;
			}
			return !DeepCloning.FreezeClassInfo(type).CloneByReference;
		}

		// Token: 0x0600212F RID: 8495 RVA: 0x0052A96C File Offset: 0x00528B6C
		internal static StructTypeInfo FreezeStructInfo(Type t)
		{
			object @lock = DeepCloning._lock;
			StructTypeInfo result;
			lock (@lock)
			{
				StructTypeInfo structTypeInfo;
				if (!DeepCloning._structInfo.TryGetValue(t, out structTypeInfo))
				{
					structTypeInfo = (DeepCloning._structInfo[t] = new StructTypeInfo(t));
				}
				result = structTypeInfo;
			}
			return result;
		}

		// Token: 0x06002130 RID: 8496 RVA: 0x0052A9CC File Offset: 0x00528BCC
		private static IEnumerable<Type> DirectAncestors(Type type)
		{
			if (type.BaseType != null)
			{
				yield return type.BaseType;
			}
			foreach (Type type2 in type.GetInterfaces())
			{
				yield return type2;
			}
			Type[] array = null;
			yield break;
		}

		// Token: 0x06002131 RID: 8497 RVA: 0x0052A9DC File Offset: 0x00528BDC
		internal static IEnumerable<Type> AncestorConfigTypes(Type type)
		{
			if (type.IsGenericType && !type.IsGenericTypeDefinition)
			{
				yield return type.GetGenericTypeDefinition();
			}
			foreach (Type type2 in DeepCloning.DirectAncestors(type))
			{
				yield return type2.ContainsGenericParameters ? type2.GetGenericTypeDefinition() : type2;
			}
			IEnumerator<Type> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06002132 RID: 8498 RVA: 0x0052A9EC File Offset: 0x00528BEC
		internal static IEnumerable<FieldInfo> GetAllInstanceFields(Type type)
		{
			BindingFlags flags = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
			Type t = type;
			while (t != null && t != typeof(object))
			{
				foreach (FieldInfo fieldInfo in t.GetFields(flags))
				{
					yield return fieldInfo;
				}
				FieldInfo[] array = null;
				t = t.BaseType;
			}
			t = null;
			yield break;
		}

		// Token: 0x06002133 RID: 8499 RVA: 0x0052A9FC File Offset: 0x00528BFC
		public static string DebugTypeName(Type type)
		{
			if (type.IsGenericType)
			{
				return type.Name + "<" + string.Join(", ", from t in type.GetGenericArguments()
				select DeepCloning.DebugTypeName(t)) + ">";
			}
			return type.Name;
		}

		// Token: 0x06002134 RID: 8500 RVA: 0x0052AA61 File Offset: 0x00528C61
		public static T ShallowClone<T>(T obj) where T : class
		{
			return (T)((object)DeepCloning._memberwiseClone(obj));
		}

		// Token: 0x04001C17 RID: 7191
		public static bool DiagnosticsEnabled = Program.LaunchParameters.ContainsKey("-diagclone");

		// Token: 0x04001C18 RID: 7192
		private static readonly object _lock = new object();

		// Token: 0x04001C19 RID: 7193
		private static readonly Dictionary<Type, ClassTypeConfig> _classConfig = new Dictionary<Type, ClassTypeConfig>();

		// Token: 0x04001C1A RID: 7194
		private static readonly Dictionary<Type, StructTypeInfo> _structInfo = new Dictionary<Type, StructTypeInfo>();

		// Token: 0x04001C1B RID: 7195
		private static readonly Func<object, object> _memberwiseClone = (Func<object, object>)Delegate.CreateDelegate(typeof(Func<object, object>), typeof(object).GetMethod("MemberwiseClone", BindingFlags.Instance | BindingFlags.NonPublic));
	}
}

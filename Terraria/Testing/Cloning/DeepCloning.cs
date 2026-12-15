using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Terraria.Testing.Cloning
{
	// Token: 0x020002EC RID: 748
	public static class DeepCloning
	{
		// Token: 0x060024D2 RID: 9426 RVA: 0x00551D68 File Offset: 0x0054FF68
		static DeepCloning()
		{
			DeepCloning.AddImmutableType<string>();
			DeepCloning.AddImmutableType<Delegate>();
			DeepCloning.AddImmutableType(typeof(IEqualityComparer<>));
			DeepCloning.AddPrivateFieldsUniqueType(typeof(List<>));
			DeepCloning.AddPrivateFieldsUniqueType(typeof(Dictionary<, >));
			DeepCloning.AddPrivateFieldsUniqueType(typeof(HashSet<>));
		}

		// Token: 0x060024D3 RID: 9427 RVA: 0x00551E1C File Offset: 0x0055001C
		public static T Clone<T>(T source, DeepCloneContext ctx = null) where T : class
		{
			return DeepClassCloning<T>.CloneRef(source, ctx ?? new DeepCloneContext(0, false));
		}

		// Token: 0x060024D4 RID: 9428 RVA: 0x00551E30 File Offset: 0x00550030
		public static T Restore<T>(T backup, T current, DeepCloneContext ctx = null) where T : class
		{
			return DeepClassCloning<T>.RestoreRef(backup, current, ctx ?? new DeepCloneContext(0, false));
		}

		// Token: 0x060024D5 RID: 9429 RVA: 0x00551E45 File Offset: 0x00550045
		public static T CloneStruct<T>(T source, DeepCloneContext ctx = null) where T : struct
		{
			return DeepStructCloning<T>.CloneStruct(source, ctx ?? new DeepCloneContext(0, false));
		}

		// Token: 0x060024D6 RID: 9430 RVA: 0x00551E59 File Offset: 0x00550059
		public static T RestoreStruct<T>(T backup, T current, DeepCloneContext ctx = null) where T : struct
		{
			return DeepStructCloning<T>.RestoreStruct(backup, current, ctx ?? new DeepCloneContext(0, false));
		}

		// Token: 0x060024D7 RID: 9431 RVA: 0x00551E6E File Offset: 0x0055006E
		public static void CloneChildren<T>(T clone, DeepCloneContext ctx = null) where T : class
		{
			DeepClassCloning<T>.CloneChildren(clone, ctx ?? new DeepCloneContext(0, false));
		}

		// Token: 0x060024D8 RID: 9432 RVA: 0x00551E82 File Offset: 0x00550082
		public static void CloneChildren<T>(ref T clone, DeepCloneContext ctx = null) where T : struct
		{
			DeepStructCloning<T>.CloneChildren(ref clone, ctx ?? new DeepCloneContext(0, false));
		}

		// Token: 0x060024D9 RID: 9433 RVA: 0x00551E9B File Offset: 0x0055009B
		public static void RestoreChildren<T>(T clone, T current, DeepCloneContext ctx = null) where T : class
		{
			DeepClassCloning<T>.RestoreChildren(clone, current, ctx ?? new DeepCloneContext(0, false));
		}

		// Token: 0x060024DA RID: 9434 RVA: 0x00551EB0 File Offset: 0x005500B0
		public static void RestoreChildren<T>(ref T clone, ref T current, DeepCloneContext ctx = null) where T : struct
		{
			DeepStructCloning<T>.RestoreChildren(ref clone, ref current, ctx ?? new DeepCloneContext(0, false));
		}

		// Token: 0x060024DB RID: 9435 RVA: 0x00551ECA File Offset: 0x005500CA
		public static void AddImmutableType<T>()
		{
			DeepCloning.AddImmutableType(typeof(T));
		}

		// Token: 0x060024DC RID: 9436 RVA: 0x00551EDC File Offset: 0x005500DC
		public static void AddImmutableType(Type type)
		{
			object @lock = DeepCloning._lock;
			lock (@lock)
			{
				DeepCloning.GetClassConfig(type, true).CloneByReference = true;
			}
		}

		// Token: 0x060024DD RID: 9437 RVA: 0x00551F24 File Offset: 0x00550124
		public static void AddPrivateFieldsUniqueType<T>()
		{
			DeepCloning.AddPrivateFieldsUniqueType(typeof(T));
		}

		// Token: 0x060024DE RID: 9438 RVA: 0x00551F38 File Offset: 0x00550138
		public static void AddPrivateFieldsUniqueType(Type type)
		{
			object @lock = DeepCloning._lock;
			lock (@lock)
			{
				DeepCloning.GetClassConfig(type, true).PrivateFieldsUnique = true;
			}
		}

		// Token: 0x060024DF RID: 9439 RVA: 0x00551F80 File Offset: 0x00550180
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

		// Token: 0x060024E0 RID: 9440 RVA: 0x00551FC8 File Offset: 0x005501C8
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

		// Token: 0x060024E1 RID: 9441 RVA: 0x00552048 File Offset: 0x00550248
		internal static bool NeedsFieldClone(FieldInfo field)
		{
			return Attribute.GetCustomAttribute(field, typeof(CloneByReference)) == null && DeepCloning.NeedsDynamicClone(field.FieldType);
		}

		// Token: 0x060024E2 RID: 9442 RVA: 0x0055206C File Offset: 0x0055026C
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

		// Token: 0x060024E3 RID: 9443 RVA: 0x005520B8 File Offset: 0x005502B8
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

		// Token: 0x060024E4 RID: 9444 RVA: 0x00552118 File Offset: 0x00550318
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

		// Token: 0x060024E5 RID: 9445 RVA: 0x00552128 File Offset: 0x00550328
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

		// Token: 0x060024E6 RID: 9446 RVA: 0x00552138 File Offset: 0x00550338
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

		// Token: 0x060024E7 RID: 9447 RVA: 0x00552148 File Offset: 0x00550348
		public static string DebugTypeName(Type type)
		{
			if (type.IsGenericType)
			{
				return type.Name + "<" + string.Join(", ", from t in type.GetGenericArguments()
				select DeepCloning.DebugTypeName(t)) + ">";
			}
			return type.Name;
		}

		// Token: 0x060024E8 RID: 9448 RVA: 0x005521AD File Offset: 0x005503AD
		public static T ShallowClone<T>(T obj) where T : class
		{
			return (T)((object)DeepCloning._memberwiseClone(obj));
		}

		// Token: 0x04001E8A RID: 7818
		public static bool DiagnosticsEnabled = Program.LaunchParameters.ContainsKey("-diagclone");

		// Token: 0x04001E8B RID: 7819
		private static readonly object _lock = new object();

		// Token: 0x04001E8C RID: 7820
		private static readonly Dictionary<Type, ClassTypeConfig> _classConfig = new Dictionary<Type, ClassTypeConfig>();

		// Token: 0x04001E8D RID: 7821
		private static readonly Dictionary<Type, StructTypeInfo> _structInfo = new Dictionary<Type, StructTypeInfo>();

		// Token: 0x04001E8E RID: 7822
		private static readonly Func<object, object> _memberwiseClone = (Func<object, object>)Delegate.CreateDelegate(typeof(Func<object, object>), typeof(object).GetMethod("MemberwiseClone", BindingFlags.Instance | BindingFlags.NonPublic));
	}
}

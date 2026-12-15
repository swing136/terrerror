using System;
using System.Reflection;
using System.Reflection.Emit;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x020001B3 RID: 435
	internal static class ReflectionEmitUtils
	{
		// Token: 0x06000962 RID: 2402 RVA: 0x0002DE64 File Offset: 0x0002D264
		private static T GenerateMethod<T>(Type returnType, Type[] argumentTypes, Type ownerType, Action<ILGenerator> codeGenerator)
		{
			DynamicMethod dynamicMethod;
			if (ownerType.IsArray || ownerType.IsInterface)
			{
				dynamicMethod = new DynamicMethod("ReflectionEmitUtils", returnType, argumentTypes, ownerType.Module);
			}
			else
			{
				dynamicMethod = new DynamicMethod("ReflectionEmitUtils", returnType, argumentTypes, ownerType);
			}
			ILGenerator ilgenerator = dynamicMethod.GetILGenerator();
			codeGenerator(ilgenerator);
			ilgenerator.Emit(OpCodes.Ret);
			return (T)((object)dynamicMethod.CreateDelegate(typeof(T)));
		}

		// Token: 0x06000963 RID: 2403 RVA: 0x0002DED4 File Offset: 0x0002D2D4
		private static ReflectionEmitUtils.GetterMethod GenerateGetter(Type memberType, Type parentType, Action<ILGenerator> codeGenerator)
		{
			Type typeFromHandle = typeof(object);
			Type[] argumentTypes = new Type[]
			{
				typeof(object)
			};
			return ReflectionEmitUtils.GenerateMethod<ReflectionEmitUtils.GetterMethod>(typeFromHandle, argumentTypes, parentType, delegate(ILGenerator il)
			{
				il.Emit(OpCodes.Ldarg_0);
				if (parentType.IsValueType)
				{
					il.Emit(OpCodes.Unbox, parentType);
				}
				else
				{
					il.Emit(OpCodes.Castclass, parentType);
				}
				codeGenerator(il);
				if (memberType.IsValueType)
				{
					il.Emit(OpCodes.Box, memberType);
				}
			});
		}

		// Token: 0x06000964 RID: 2404 RVA: 0x0002DF38 File Offset: 0x0002D338
		public static ReflectionEmitUtils.GetterMethod GenerateGetter(FieldInfo fieldInfo)
		{
			return ReflectionEmitUtils.GenerateGetter(fieldInfo.FieldType, fieldInfo.DeclaringType, delegate(ILGenerator il)
			{
				il.Emit(OpCodes.Ldfld, fieldInfo);
			});
		}

		// Token: 0x06000965 RID: 2405 RVA: 0x0002DF7C File Offset: 0x0002D37C
		public static ReflectionEmitUtils.GetterMethod GenerateGetter(PropertyInfo propertyInfo)
		{
			return ReflectionEmitUtils.GenerateGetter(propertyInfo.PropertyType, propertyInfo.DeclaringType, delegate(ILGenerator il)
			{
				MethodInfo getMethod = propertyInfo.GetGetMethod(true);
				il.Emit(OpCodes.Callvirt, getMethod);
			});
		}

		// Token: 0x06000966 RID: 2406 RVA: 0x0002DFC0 File Offset: 0x0002D3C0
		private static ReflectionEmitUtils.SetterMethod GenerateSetter(Type memberType, Type parentType, Action<ILGenerator> codeGenerator)
		{
			Type typeFromHandle = typeof(void);
			Type[] argumentTypes = new Type[]
			{
				typeof(object),
				typeof(object)
			};
			return ReflectionEmitUtils.GenerateMethod<ReflectionEmitUtils.SetterMethod>(typeFromHandle, argumentTypes, parentType, delegate(ILGenerator il)
			{
				il.Emit(OpCodes.Ldarg_0);
				if (parentType.IsValueType)
				{
					il.Emit(OpCodes.Unbox, parentType);
				}
				else
				{
					il.Emit(OpCodes.Castclass, parentType);
				}
				il.Emit(OpCodes.Ldarg_1);
				il.Emit(OpCodes.Unbox_Any, memberType);
				codeGenerator(il);
			});
		}

		// Token: 0x06000967 RID: 2407 RVA: 0x0002E030 File Offset: 0x0002D430
		public static ReflectionEmitUtils.SetterMethod GenerateSetter(FieldInfo fieldInfo)
		{
			return ReflectionEmitUtils.GenerateSetter(fieldInfo.FieldType, fieldInfo.DeclaringType, delegate(ILGenerator il)
			{
				il.Emit(OpCodes.Stfld, fieldInfo);
			});
		}

		// Token: 0x06000968 RID: 2408 RVA: 0x0002E074 File Offset: 0x0002D474
		public static ReflectionEmitUtils.SetterMethod GenerateSetter(PropertyInfo propertyInfo)
		{
			return ReflectionEmitUtils.GenerateSetter(propertyInfo.PropertyType, propertyInfo.DeclaringType, delegate(ILGenerator il)
			{
				MethodInfo setMethod = propertyInfo.GetSetMethod(true);
				il.Emit(OpCodes.Callvirt, setMethod);
			});
		}

		// Token: 0x06000969 RID: 2409 RVA: 0x0002E0B8 File Offset: 0x0002D4B8
		public static ReflectionEmitUtils.ConstructorMethod GenerateConstructor(Type type)
		{
			ConstructorInfo constructor = null;
			if (!type.IsValueType)
			{
				constructor = type.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Type.EmptyTypes, null);
				if (constructor == null)
				{
					return null;
				}
			}
			Type typeFromHandle = typeof(object);
			Type[] emptyTypes = Type.EmptyTypes;
			return ReflectionEmitUtils.GenerateMethod<ReflectionEmitUtils.ConstructorMethod>(typeFromHandle, emptyTypes, type, delegate(ILGenerator il)
			{
				if (type.IsValueType)
				{
					il.DeclareLocal(type);
					il.Emit(OpCodes.Ldloca_S, 0);
					il.Emit(OpCodes.Initobj, type);
					il.Emit(OpCodes.Ldloc_0);
					il.Emit(OpCodes.Box, type);
					return;
				}
				il.Emit(OpCodes.Newobj, constructor);
			});
		}

		// Token: 0x0600096A RID: 2410 RVA: 0x0002E13C File Offset: 0x0002D53C
		public static ReflectionEmitUtils.SetterMethod GenerateAddToCollection(Type collectionType, Type elementType)
		{
			Type typeFromHandle = typeof(void);
			Type[] argumentTypes = new Type[]
			{
				typeof(object),
				typeof(object)
			};
			return ReflectionEmitUtils.GenerateMethod<ReflectionEmitUtils.SetterMethod>(typeFromHandle, argumentTypes, elementType, delegate(ILGenerator il)
			{
				il.Emit(OpCodes.Ldarg_0);
				il.Emit(OpCodes.Castclass, collectionType);
				il.Emit(OpCodes.Ldarg_1);
				il.Emit(OpCodes.Unbox_Any, elementType);
				Type[] types = new Type[]
				{
					elementType
				};
				MethodInfo method = collectionType.GetMethod("Add", types);
				il.Emit(OpCodes.Callvirt, method);
			});
		}

		// Token: 0x020001B4 RID: 436
		// (Invoke) Token: 0x0600096C RID: 2412
		public delegate object GetterMethod(object parent);

		// Token: 0x020001B5 RID: 437
		// (Invoke) Token: 0x06000970 RID: 2416
		public delegate void SetterMethod(object parent, object value);

		// Token: 0x020001B6 RID: 438
		// (Invoke) Token: 0x06000974 RID: 2420
		public delegate object ConstructorMethod();
	}
}

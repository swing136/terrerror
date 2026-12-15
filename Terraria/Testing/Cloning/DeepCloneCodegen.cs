using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;

namespace Terraria.Testing.Cloning
{
	// Token: 0x020002E1 RID: 737
	internal static class DeepCloneCodegen
	{
		// Token: 0x0600249E RID: 9374 RVA: 0x005510B0 File Offset: 0x0054F2B0
		internal static void GenerateClassDelegates<T>(ClassTypeInfo selfInfo, out CloneClassChildren<T> cloneChildren, out RestoreClassChildren<T> restoreChildren) where T : class
		{
			Type typeFromHandle = typeof(T);
			DynamicMethod dynamicMethod = DeepCloneCodegen.BuildCloneChildrenDynamicMethod(typeFromHandle, new Type[]
			{
				typeFromHandle,
				typeof(DeepCloneContext)
			}, selfInfo.PrivateFieldsUnique);
			cloneChildren = (CloneClassChildren<T>)dynamicMethod.CreateDelegate(typeof(CloneClassChildren<T>));
			DynamicMethod dynamicMethod2 = DeepCloneCodegen.BuildRestoreChildrenDynamicMethod(typeFromHandle, new Type[]
			{
				typeFromHandle,
				typeFromHandle,
				typeof(DeepCloneContext)
			}, selfInfo.PrivateFieldsUnique);
			restoreChildren = (RestoreClassChildren<T>)dynamicMethod2.CreateDelegate(typeof(RestoreClassChildren<T>));
		}

		// Token: 0x0600249F RID: 9375 RVA: 0x00551144 File Offset: 0x0054F344
		internal static void GenerateStructDelegates<T>(out CloneStructChildren<T> cloneChildren, out RestoreStructChildren<T> restoreChildren) where T : struct
		{
			Type typeFromHandle = typeof(T);
			Type type = typeFromHandle.MakeByRefType();
			DynamicMethod dynamicMethod = DeepCloneCodegen.BuildCloneChildrenDynamicMethod(typeFromHandle, new Type[]
			{
				type,
				typeof(DeepCloneContext)
			}, false);
			cloneChildren = (CloneStructChildren<T>)dynamicMethod.CreateDelegate(typeof(CloneStructChildren<T>));
			DynamicMethod dynamicMethod2 = DeepCloneCodegen.BuildRestoreChildrenDynamicMethod(typeFromHandle, new Type[]
			{
				type,
				type,
				typeof(DeepCloneContext)
			}, false);
			restoreChildren = (RestoreStructChildren<T>)dynamicMethod2.CreateDelegate(typeof(RestoreStructChildren<T>));
		}

		// Token: 0x060024A0 RID: 9376 RVA: 0x005511D4 File Offset: 0x0054F3D4
		internal static void GetArrayDelegates<T>(Type elemType, out CloneClassChildren<T> cloneChildren, out RestoreClassChildren<T> restoreChildren) where T : class
		{
			if (typeof(T).GetArrayRank() > 2)
			{
				throw new Exception("Only 1d and 2d arrays are supported due to runtime/codegen limitations");
			}
			string str = (typeof(T).GetArrayRank() == 2) ? "2D" : "";
			string name = (elemType.IsValueType ? "CloneStructElements" : "CloneClassElements") + str;
			string name2 = (elemType.IsValueType ? "RestoreStructElements" : "RestoreClassElements") + str;
			cloneChildren = (CloneClassChildren<T>)Delegate.CreateDelegate(typeof(CloneClassChildren<T>), typeof(DeepCloneCodegen).GetMethod(name, BindingFlags.Static | BindingFlags.NonPublic).MakeGenericMethod(new Type[]
			{
				elemType
			}));
			restoreChildren = (RestoreClassChildren<T>)Delegate.CreateDelegate(typeof(RestoreClassChildren<T>), typeof(DeepCloneCodegen).GetMethod(name2, BindingFlags.Static | BindingFlags.NonPublic).MakeGenericMethod(new Type[]
			{
				elemType
			}));
		}

		// Token: 0x060024A1 RID: 9377 RVA: 0x005512C4 File Offset: 0x0054F4C4
		private static DynamicMethod BuildCloneChildrenDynamicMethod(Type type, Type[] paramTypes, bool uniqueRef)
		{
			string text = "CloneChildren_" + type.Name;
			DynamicMethod dynamicMethod = new DynamicMethod(text, null, paramTypes, type, true);
			LoggingILGenerator loggingILGenerator = new LoggingILGenerator(dynamicMethod.GetILGenerator(), text);
			DeepCloneCodegen.EmitCloneChildrenForType(loggingILGenerator, type, uniqueRef, null);
			loggingILGenerator.Emit(OpCodes.Ret);
			DeepCloneCodegen.WriteILLog(type, "CloneChildren", loggingILGenerator.GetLog());
			return dynamicMethod;
		}

		// Token: 0x060024A2 RID: 9378 RVA: 0x00551320 File Offset: 0x0054F520
		private static void EmitCloneChildrenForType(LoggingILGenerator il, Type type, bool uniqueRef, List<FieldInfo> path = null)
		{
			path = (path ?? new List<FieldInfo>());
			foreach (FieldInfo fieldInfo in DeepCloning.GetAllInstanceFields(type))
			{
				if (DeepCloning.NeedsFieldClone(fieldInfo))
				{
					Type fieldType = fieldInfo.FieldType;
					if (fieldType.IsValueType)
					{
						path.Add(fieldInfo);
						DeepCloneCodegen.EmitCloneChildrenForType(il, fieldType, false, path);
						path.RemoveAt(path.Count - 1);
					}
					else
					{
						StringBuilder log = il.log;
						string[] array = new string[5];
						array[0] = "// ";
						array[1] = fieldType.Name;
						array[2] = " ";
						int num = 3;
						string text;
						if (path.Count <= 0)
						{
							text = "";
						}
						else
						{
							text = string.Join(".", from f in path
							select f.Name) + ".";
						}
						array[num] = text;
						array[4] = fieldInfo.Name;
						log.AppendLine(string.Concat(array));
						DeepCloneCodegen.EmitFieldCloneChildren(il, fieldInfo, uniqueRef, path);
					}
				}
			}
		}

		// Token: 0x060024A3 RID: 9379 RVA: 0x00551444 File Offset: 0x0054F644
		private static void EmitFieldCloneChildren(LoggingILGenerator il, FieldInfo leaf, bool uniqueRef, List<FieldInfo> path)
		{
			il.Emit(OpCodes.Ldarg_0);
			foreach (FieldInfo field in path)
			{
				il.Emit(OpCodes.Ldflda, field);
			}
			il.Emit(OpCodes.Dup);
			il.Emit(OpCodes.Ldfld, leaf);
			DeepCloneCodegen.EmitCloneCall(il, leaf.FieldType, uniqueRef);
			il.Emit(OpCodes.Stfld, leaf);
		}

		// Token: 0x060024A4 RID: 9380 RVA: 0x005514D4 File Offset: 0x0054F6D4
		private static void EmitCloneCall(LoggingILGenerator il, Type ft, bool uniqueRef)
		{
			ClassTypeInfo classTypeInfo = DeepCloning.FreezeClassInfo(ft);
			if (uniqueRef && !classTypeInfo.NeedsPolymorphicClone && classTypeInfo.CloneByValue)
			{
				Label label = il.DefineLabel();
				il.Emit(OpCodes.Dup);
				il.Emit(OpCodes.Brfalse, label);
				il.Emit(OpCodes.Callvirt, DeepCloneCodegen._memberwiseCloneMethod);
				il.Emit(OpCodes.Castclass, ft);
				il.MarkLabel(label);
				return;
			}
			il.Emit(OpCodes.Ldarg_1);
			il.Emit(OpCodes.Call, classTypeInfo.GetHelperMethod(uniqueRef ? "CloneUniqueRef" : "CloneRef"));
		}

		// Token: 0x060024A5 RID: 9381 RVA: 0x00551568 File Offset: 0x0054F768
		private static DynamicMethod BuildRestoreChildrenDynamicMethod(Type type, Type[] paramTypes, bool uniqueRef)
		{
			string text = "RestoreChildren_" + type.Name;
			DynamicMethod dynamicMethod = new DynamicMethod(text, null, paramTypes, type, true);
			LoggingILGenerator loggingILGenerator = new LoggingILGenerator(dynamicMethod.GetILGenerator(), text);
			DeepCloneCodegen.EmitRestoreChildrenForType(loggingILGenerator, type, uniqueRef, null);
			loggingILGenerator.Emit(OpCodes.Ret);
			DeepCloneCodegen.WriteILLog(type, "RestoreChildren", loggingILGenerator.GetLog());
			return dynamicMethod;
		}

		// Token: 0x060024A6 RID: 9382 RVA: 0x005515C4 File Offset: 0x0054F7C4
		private static void EmitRestoreChildrenForType(LoggingILGenerator il, Type type, bool uniqueRef, List<FieldInfo> path = null)
		{
			path = (path ?? new List<FieldInfo>());
			foreach (FieldInfo fieldInfo in DeepCloning.GetAllInstanceFields(type))
			{
				if (DeepCloning.NeedsFieldClone(fieldInfo))
				{
					Type fieldType = fieldInfo.FieldType;
					if (fieldType.IsValueType)
					{
						path.Add(fieldInfo);
						DeepCloneCodegen.EmitRestoreChildrenForType(il, fieldType, false, path);
						path.RemoveAt(path.Count - 1);
					}
					else
					{
						il.log.AppendLine("// " + DeepCloning.DebugTypeName(fieldType) + " " + string.Join(".", (from f in path
						select f.Name).Concat(new string[]
						{
							fieldInfo.Name
						})));
						DeepCloneCodegen.EmitFieldRestoreChildren(il, fieldInfo, uniqueRef, path);
					}
				}
			}
		}

		// Token: 0x060024A7 RID: 9383 RVA: 0x005516C4 File Offset: 0x0054F8C4
		private static void EmitFieldRestoreChildren(LoggingILGenerator il, FieldInfo leaf, bool uniqueRef, List<FieldInfo> path)
		{
			il.Emit(OpCodes.Ldarg_0);
			foreach (FieldInfo field in path)
			{
				il.Emit(OpCodes.Ldflda, field);
			}
			il.Emit(OpCodes.Dup);
			il.Emit(OpCodes.Ldfld, leaf);
			il.Emit(OpCodes.Ldarg_1);
			foreach (FieldInfo field2 in path)
			{
				il.Emit(OpCodes.Ldfld, field2);
			}
			il.Emit(OpCodes.Ldfld, leaf);
			DeepCloneCodegen.EmitRestoreCall(il, leaf.FieldType, uniqueRef);
			il.Emit(OpCodes.Stfld, leaf);
		}

		// Token: 0x060024A8 RID: 9384 RVA: 0x005517AC File Offset: 0x0054F9AC
		private static void EmitRestoreCall(LoggingILGenerator il, Type ft, bool uniqueRef)
		{
			ClassTypeInfo classTypeInfo = DeepCloning.FreezeClassInfo(ft);
			if (uniqueRef && !classTypeInfo.NeedsPolymorphicClone && classTypeInfo.CloneByValue)
			{
				il.Emit(OpCodes.Pop);
				Label label = il.DefineLabel();
				il.Emit(OpCodes.Dup);
				il.Emit(OpCodes.Brfalse, label);
				il.Emit(OpCodes.Callvirt, DeepCloneCodegen._memberwiseCloneMethod);
				il.Emit(OpCodes.Castclass, ft);
				il.MarkLabel(label);
				return;
			}
			il.Emit(OpCodes.Ldarg_2);
			il.Emit(OpCodes.Call, classTypeInfo.GetHelperMethod(uniqueRef ? "RestoreUniqueRef" : "RestoreRef"));
		}

		// Token: 0x060024A9 RID: 9385 RVA: 0x0055184C File Offset: 0x0054FA4C
		private static void CloneClassElements<E>(E[] clone, DeepCloneContext ctx) where E : class
		{
			for (int i = 0; i < clone.Length; i++)
			{
				clone[i] = DeepClassCloning<E>.CloneRef(clone[i], ctx);
			}
		}

		// Token: 0x060024AA RID: 9386 RVA: 0x0055187C File Offset: 0x0054FA7C
		private static void CloneStructElements<E>(E[] clone, DeepCloneContext ctx) where E : struct
		{
			CloneStructChildren<E> cloneChildren = DeepStructCloning<E>.CloneChildren;
			for (int i = 0; i < clone.Length; i++)
			{
				cloneChildren(ref clone[i], ctx);
			}
		}

		// Token: 0x060024AB RID: 9387 RVA: 0x005518AC File Offset: 0x0054FAAC
		private static void RestoreClassElements<E>(E[] clone, E[] current, DeepCloneContext ctx) where E : class
		{
			int num = Math.Min((current == null) ? 0 : current.Length, clone.Length);
			int i;
			for (i = 0; i < num; i++)
			{
				clone[i] = DeepClassCloning<E>.RestoreRef(clone[i], current[i], ctx);
			}
			while (i < clone.Length)
			{
				clone[i] = DeepClassCloning<E>.CloneRef(clone[i], ctx);
				i++;
			}
		}

		// Token: 0x060024AC RID: 9388 RVA: 0x00551914 File Offset: 0x0054FB14
		private static void RestoreStructElements<E>(E[] clone, E[] current, DeepCloneContext ctx) where E : struct
		{
			RestoreStructChildren<E> restoreChildren = DeepStructCloning<E>.RestoreChildren;
			int num = Math.Min((current == null) ? 0 : current.Length, clone.Length);
			int i;
			for (i = 0; i < num; i++)
			{
				restoreChildren(ref clone[i], ref current[i], ctx);
			}
			CloneStructChildren<E> cloneChildren = DeepStructCloning<E>.CloneChildren;
			while (i < clone.Length)
			{
				cloneChildren(ref clone[i], ctx);
				i++;
			}
		}

		// Token: 0x060024AD RID: 9389 RVA: 0x0055197C File Offset: 0x0054FB7C
		private static void CloneClassElements2D<E>(E[,] clone, DeepCloneContext ctx) where E : class
		{
			for (int i = 0; i < clone.GetLength(0); i++)
			{
				for (int j = 0; j < clone.GetLength(1); j++)
				{
					clone[i, j] = DeepClassCloning<E>.CloneRef(clone[i, j], ctx);
				}
			}
		}

		// Token: 0x060024AE RID: 9390 RVA: 0x005519C4 File Offset: 0x0054FBC4
		private static void CloneStructElements2D<E>(E[,] clone, DeepCloneContext ctx) where E : struct
		{
			CloneStructChildren<E> cloneChildren = DeepStructCloning<E>.CloneChildren;
			for (int i = 0; i < clone.GetLength(0); i++)
			{
				for (int j = 0; j < clone.GetLength(1); j++)
				{
					cloneChildren(ref clone[i, j], ctx);
				}
			}
		}

		// Token: 0x060024AF RID: 9391 RVA: 0x00551A0C File Offset: 0x0054FC0C
		private static void RestoreClassElements2D<E>(E[,] clone, E[,] current, DeepCloneContext ctx) where E : class
		{
			for (int i = 0; i < clone.GetLength(0); i++)
			{
				for (int j = 0; j < clone.GetLength(1); j++)
				{
					clone[i, j] = DeepClassCloning<E>.RestoreRef(clone[i, j], (current != null) ? current[i, j] : default(E), ctx);
				}
			}
		}

		// Token: 0x060024B0 RID: 9392 RVA: 0x00551A6C File Offset: 0x0054FC6C
		private static void RestoreStructElements2D<E>(E[,] clone, E[,] current, DeepCloneContext ctx) where E : struct
		{
			RestoreStructChildren<E> restoreChildren = DeepStructCloning<E>.RestoreChildren;
			for (int i = 0; i < clone.GetLength(0); i++)
			{
				for (int j = 0; j < clone.GetLength(1); j++)
				{
					restoreChildren(ref clone[i, j], ref current[i, j], ctx);
				}
			}
		}

		// Token: 0x060024B1 RID: 9393 RVA: 0x00551ABC File Offset: 0x0054FCBC
		private static void WriteILLog(Type type, string variant, string log)
		{
			if (!DeepCloning.DiagnosticsEnabled)
			{
				return;
			}
			try
			{
				string text = Path.Combine(Main.SavePath, "dev", "clone-gen");
				Directory.CreateDirectory(text);
				File.WriteAllText(Path.Combine(text, DeepCloning.DebugTypeName(type).Replace('<', '[').Replace('>', ']') + "." + variant + ".il"), log);
			}
			catch
			{
			}
		}

		// Token: 0x04001E79 RID: 7801
		private static readonly MethodInfo _memberwiseCloneMethod = typeof(object).GetMethod("MemberwiseClone", BindingFlags.Instance | BindingFlags.NonPublic);
	}
}

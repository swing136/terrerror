using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;

namespace Terraria.Testing.Cloning
{
	// Token: 0x0200028E RID: 654
	internal static class DeepCloneCodegen
	{
		// Token: 0x060020EA RID: 8426 RVA: 0x00529964 File Offset: 0x00527B64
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

		// Token: 0x060020EB RID: 8427 RVA: 0x005299F8 File Offset: 0x00527BF8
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

		// Token: 0x060020EC RID: 8428 RVA: 0x00529A88 File Offset: 0x00527C88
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

		// Token: 0x060020ED RID: 8429 RVA: 0x00529B78 File Offset: 0x00527D78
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

		// Token: 0x060020EE RID: 8430 RVA: 0x00529BD4 File Offset: 0x00527DD4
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

		// Token: 0x060020EF RID: 8431 RVA: 0x00529CF8 File Offset: 0x00527EF8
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

		// Token: 0x060020F0 RID: 8432 RVA: 0x00529D88 File Offset: 0x00527F88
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

		// Token: 0x060020F1 RID: 8433 RVA: 0x00529E1C File Offset: 0x0052801C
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

		// Token: 0x060020F2 RID: 8434 RVA: 0x00529E78 File Offset: 0x00528078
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

		// Token: 0x060020F3 RID: 8435 RVA: 0x00529F78 File Offset: 0x00528178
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

		// Token: 0x060020F4 RID: 8436 RVA: 0x0052A060 File Offset: 0x00528260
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

		// Token: 0x060020F5 RID: 8437 RVA: 0x0052A100 File Offset: 0x00528300
		private static void CloneClassElements<E>(E[] clone, DeepCloneContext ctx) where E : class
		{
			for (int i = 0; i < clone.Length; i++)
			{
				clone[i] = DeepClassCloning<E>.CloneRef(clone[i], ctx);
			}
		}

		// Token: 0x060020F6 RID: 8438 RVA: 0x0052A130 File Offset: 0x00528330
		private static void CloneStructElements<E>(E[] clone, DeepCloneContext ctx) where E : struct
		{
			CloneStructChildren<E> cloneChildren = DeepStructCloning<E>.CloneChildren;
			for (int i = 0; i < clone.Length; i++)
			{
				cloneChildren(ref clone[i], ctx);
			}
		}

		// Token: 0x060020F7 RID: 8439 RVA: 0x0052A160 File Offset: 0x00528360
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

		// Token: 0x060020F8 RID: 8440 RVA: 0x0052A1C8 File Offset: 0x005283C8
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

		// Token: 0x060020F9 RID: 8441 RVA: 0x0052A230 File Offset: 0x00528430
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

		// Token: 0x060020FA RID: 8442 RVA: 0x0052A278 File Offset: 0x00528478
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

		// Token: 0x060020FB RID: 8443 RVA: 0x0052A2C0 File Offset: 0x005284C0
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

		// Token: 0x060020FC RID: 8444 RVA: 0x0052A320 File Offset: 0x00528520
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

		// Token: 0x060020FD RID: 8445 RVA: 0x0052A370 File Offset: 0x00528570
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

		// Token: 0x04001C06 RID: 7174
		private static readonly MethodInfo _memberwiseCloneMethod = typeof(object).GetMethod("MemberwiseClone", BindingFlags.Instance | BindingFlags.NonPublic);
	}
}

using System;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Terraria.Testing.Cloning
{
	// Token: 0x020002A1 RID: 673
	internal static class DeepClassCloning<T> where T : class
	{
		// Token: 0x06002163 RID: 8547 RVA: 0x0052B134 File Offset: 0x00529334
		static DeepClassCloning()
		{
			if (DeepClassCloning<T>.Info.CloneByReference || DeepClassCloning<T>.Info.CloneByValue)
			{
				DeepClassCloning<T>._CloneChildren = delegate(T clone, DeepCloneContext ctx)
				{
				};
				DeepClassCloning<T>._RestoreChildren = delegate(T clone, T current, DeepCloneContext ctx)
				{
				};
				return;
			}
			if (typeof(T).IsArray)
			{
				DeepCloneCodegen.GetArrayDelegates<T>(typeof(T).GetElementType(), out DeepClassCloning<T>._CloneChildren, out DeepClassCloning<T>._RestoreChildren);
				return;
			}
			DeepCloneCodegen.GenerateClassDelegates<T>(DeepClassCloning<T>.Info, out DeepClassCloning<T>._CloneChildren, out DeepClassCloning<T>._RestoreChildren);
		}

		// Token: 0x06002164 RID: 8548 RVA: 0x0052B1DC File Offset: 0x005293DC
		public static T CloneRef(T src, DeepCloneContext ctx)
		{
			return DeepClassCloning<T>.CloneRef(src, ctx, false);
		}

		// Token: 0x06002165 RID: 8549 RVA: 0x0052B1E6 File Offset: 0x005293E6
		public static T CloneUniqueRef(T src, DeepCloneContext ctx)
		{
			return DeepClassCloning<T>.CloneRef(src, ctx, true);
		}

		// Token: 0x06002166 RID: 8550 RVA: 0x0052B1F0 File Offset: 0x005293F0
		private static T CloneRef(T src, DeepCloneContext ctx, bool unique)
		{
			if (src == null)
			{
				return default(T);
			}
			if (DeepClassCloning<T>.Info.CloneByReference)
			{
				return src;
			}
			if (DeepClassCloning<T>.Info.NeedsPolymorphicClone && src.GetType() != typeof(T))
			{
				return DeepClassCloning<T>.GetPolymorphicDispatch<Func<T, DeepCloneContext, bool, T>>(ref DeepClassCloning<T>._polymorphicClone, "PolymorphicClone", src.GetType())(src, ctx, unique);
			}
			T t;
			if (ctx.TryQuickClone<T>(src, out t))
			{
				return t;
			}
			if (!unique && ctx.TryGetClone<T>(src, out t))
			{
				return t;
			}
			t = DeepCloning.ShallowClone<T>(src);
			if (!unique)
			{
				ctx.AddClone<T>(src, t);
			}
			DeepClassCloning<T>._CloneChildren(t, ctx);
			return t;
		}

		// Token: 0x06002167 RID: 8551 RVA: 0x0052B2A4 File Offset: 0x005294A4
		public static T RestoreRef(T backup, T current, DeepCloneContext ctx)
		{
			return DeepClassCloning<T>.RestoreRef(backup, current, ctx, false);
		}

		// Token: 0x06002168 RID: 8552 RVA: 0x0052B2AF File Offset: 0x005294AF
		public static T RestoreUniqueRef(T backup, T current, DeepCloneContext ctx)
		{
			return DeepClassCloning<T>.RestoreRef(backup, current, ctx, true);
		}

		// Token: 0x06002169 RID: 8553 RVA: 0x0052B2BC File Offset: 0x005294BC
		private static T RestoreRef(T backup, T current, DeepCloneContext ctx, bool unique = false)
		{
			if (backup == null)
			{
				return default(T);
			}
			if (DeepClassCloning<T>.Info.CloneByReference)
			{
				return backup;
			}
			if (DeepClassCloning<T>.Info.NeedsPolymorphicClone && backup.GetType() != typeof(T))
			{
				return DeepClassCloning<T>.GetPolymorphicDispatch<Func<T, T, DeepCloneContext, bool, T>>(ref DeepClassCloning<T>._polymorphicRestore, "PolymorphicRestore", backup.GetType())(backup, current, ctx, unique);
			}
			T t;
			if (ctx.TryQuickRestore<T>(backup, current, out t))
			{
				return t;
			}
			if (current == null)
			{
				return DeepClassCloning<T>.CloneRef(backup, ctx, unique);
			}
			T result;
			if (!unique && ctx.TryGetClone<T>(backup, out result))
			{
				return result;
			}
			t = DeepCloning.ShallowClone<T>(backup);
			if (!unique)
			{
				ctx.AddClone<T>(backup, t);
			}
			DeepClassCloning<T>._RestoreChildren(t, current, ctx);
			return t;
		}

		// Token: 0x0600216A RID: 8554 RVA: 0x0052B384 File Offset: 0x00529584
		public static void CloneChildren(T clone, DeepCloneContext ctx)
		{
			if (!DeepClassCloning<T>.Info.NeedsPolymorphicClone || clone.GetType() == typeof(T))
			{
				DeepClassCloning<T>._CloneChildren(clone, ctx);
				return;
			}
			DeepClassCloning<T>.GetPolymorphicDispatch<Action<T, DeepCloneContext>>(ref DeepClassCloning<T>._polymorphicCloneChildren, "PolymorphicCloneChildren", clone.GetType())(clone, ctx);
		}

		// Token: 0x0600216B RID: 8555 RVA: 0x0052B3E8 File Offset: 0x005295E8
		public static void RestoreChildren(T clone, T current, DeepCloneContext ctx)
		{
			if (!DeepClassCloning<T>.Info.NeedsPolymorphicClone || clone.GetType() == typeof(T))
			{
				DeepClassCloning<T>._RestoreChildren(clone, current, ctx);
				return;
			}
			DeepClassCloning<T>.GetPolymorphicDispatch<Action<T, T, DeepCloneContext>>(ref DeepClassCloning<T>._polymorphicRestoreChildren, "PolymorphicRestoreChildren", clone.GetType())(clone, current, ctx);
		}

		// Token: 0x0600216C RID: 8556 RVA: 0x0052B450 File Offset: 0x00529650
		private static F GetPolymorphicDispatch<F>(ref ConditionalWeakTable<Type, F> table, string methodName, Type u) where F : class
		{
			if (table == null)
			{
				table = new ConditionalWeakTable<Type, F>();
			}
			F result;
			if (table.TryGetValue(u, out result))
			{
				return result;
			}
			return table.GetValue(u, (Type key) => (F)((object)typeof(DeepClassCloning<T>).GetMethod(key.IsValueType ? (methodName + "Boxed") : methodName, (BindingFlags)(-1)).MakeGenericMethod(new Type[]
			{
				key
			}).Invoke(null, null)));
		}

		// Token: 0x0600216D RID: 8557 RVA: 0x0052B497 File Offset: 0x00529697
		private static Func<T, DeepCloneContext, bool, T> PolymorphicClone<U>() where U : class, T
		{
			return (T src, DeepCloneContext ctx, bool unique) => (T)((object)DeepClassCloning<U>.CloneRef((U)((object)src), ctx, unique));
		}

		// Token: 0x0600216E RID: 8558 RVA: 0x0052B4B8 File Offset: 0x005296B8
		private static Func<T, DeepCloneContext, bool, T> PolymorphicCloneBoxed<U>() where U : struct, T
		{
			return (T src, DeepCloneContext ctx, bool unique) => (T)((object)DeepStructCloning<U>.CloneStruct((U)((object)src), ctx));
		}

		// Token: 0x0600216F RID: 8559 RVA: 0x0052B4D9 File Offset: 0x005296D9
		private static Func<T, T, DeepCloneContext, bool, T> PolymorphicRestore<U>() where U : class, T
		{
			return (T backup, T current, DeepCloneContext ctx, bool unique) => (T)((object)DeepClassCloning<U>.RestoreRef((U)((object)backup), current as U, ctx, unique));
		}

		// Token: 0x06002170 RID: 8560 RVA: 0x0052B4FA File Offset: 0x005296FA
		private static Func<T, T, DeepCloneContext, bool, T> PolymorphicRestoreBoxed<U>() where U : struct, T
		{
			return (T backup, T current, DeepCloneContext ctx, bool unique) => (T)((object)DeepStructCloning<U>.RestoreStruct((U)((object)backup), (current is U) ? ((U)((object)current)) : default(U), ctx));
		}

		// Token: 0x06002171 RID: 8561 RVA: 0x0052B51B File Offset: 0x0052971B
		private static Action<T, DeepCloneContext> PolymorphicCloneChildren<U>() where U : class, T
		{
			return delegate(T clone, DeepCloneContext ctx)
			{
				DeepClassCloning<U>._CloneChildren((U)((object)clone), ctx);
			};
		}

		// Token: 0x06002172 RID: 8562 RVA: 0x0052B53C File Offset: 0x0052973C
		private static Action<T, T, DeepCloneContext> PolymorphicRestoreChildren<U>() where U : class, T
		{
			return delegate(T clone, T current, DeepCloneContext ctx)
			{
				DeepClassCloning<U>._RestoreChildren((U)((object)clone), current as U, ctx);
			};
		}

		// Token: 0x04001C3C RID: 7228
		private static readonly ClassTypeInfo Info = DeepCloning.FreezeClassInfo(typeof(T));

		// Token: 0x04001C3D RID: 7229
		private static readonly CloneClassChildren<T> _CloneChildren;

		// Token: 0x04001C3E RID: 7230
		private static readonly RestoreClassChildren<T> _RestoreChildren;

		// Token: 0x04001C3F RID: 7231
		private static ConditionalWeakTable<Type, Func<T, DeepCloneContext, bool, T>> _polymorphicClone;

		// Token: 0x04001C40 RID: 7232
		private static ConditionalWeakTable<Type, Func<T, T, DeepCloneContext, bool, T>> _polymorphicRestore;

		// Token: 0x04001C41 RID: 7233
		private static ConditionalWeakTable<Type, Action<T, DeepCloneContext>> _polymorphicCloneChildren;

		// Token: 0x04001C42 RID: 7234
		private static ConditionalWeakTable<Type, Action<T, T, DeepCloneContext>> _polymorphicRestoreChildren;
	}
}

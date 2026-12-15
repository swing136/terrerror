using System;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Terraria.Testing.Cloning
{
	// Token: 0x020002F4 RID: 756
	internal static class DeepClassCloning<T> where T : class
	{
		// Token: 0x06002517 RID: 9495 RVA: 0x00552880 File Offset: 0x00550A80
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

		// Token: 0x06002518 RID: 9496 RVA: 0x00552928 File Offset: 0x00550B28
		public static T CloneRef(T src, DeepCloneContext ctx)
		{
			return DeepClassCloning<T>.CloneRef(src, ctx, false);
		}

		// Token: 0x06002519 RID: 9497 RVA: 0x00552932 File Offset: 0x00550B32
		public static T CloneUniqueRef(T src, DeepCloneContext ctx)
		{
			return DeepClassCloning<T>.CloneRef(src, ctx, true);
		}

		// Token: 0x0600251A RID: 9498 RVA: 0x0055293C File Offset: 0x00550B3C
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

		// Token: 0x0600251B RID: 9499 RVA: 0x005529F0 File Offset: 0x00550BF0
		public static T RestoreRef(T backup, T current, DeepCloneContext ctx)
		{
			return DeepClassCloning<T>.RestoreRef(backup, current, ctx, false);
		}

		// Token: 0x0600251C RID: 9500 RVA: 0x005529FB File Offset: 0x00550BFB
		public static T RestoreUniqueRef(T backup, T current, DeepCloneContext ctx)
		{
			return DeepClassCloning<T>.RestoreRef(backup, current, ctx, true);
		}

		// Token: 0x0600251D RID: 9501 RVA: 0x00552A08 File Offset: 0x00550C08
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

		// Token: 0x0600251E RID: 9502 RVA: 0x00552AD0 File Offset: 0x00550CD0
		public static void CloneChildren(T clone, DeepCloneContext ctx)
		{
			if (!DeepClassCloning<T>.Info.NeedsPolymorphicClone || clone.GetType() == typeof(T))
			{
				DeepClassCloning<T>._CloneChildren(clone, ctx);
				return;
			}
			DeepClassCloning<T>.GetPolymorphicDispatch<Action<T, DeepCloneContext>>(ref DeepClassCloning<T>._polymorphicCloneChildren, "PolymorphicCloneChildren", clone.GetType())(clone, ctx);
		}

		// Token: 0x0600251F RID: 9503 RVA: 0x00552B34 File Offset: 0x00550D34
		public static void RestoreChildren(T clone, T current, DeepCloneContext ctx)
		{
			if (!DeepClassCloning<T>.Info.NeedsPolymorphicClone || clone.GetType() == typeof(T))
			{
				DeepClassCloning<T>._RestoreChildren(clone, current, ctx);
				return;
			}
			DeepClassCloning<T>.GetPolymorphicDispatch<Action<T, T, DeepCloneContext>>(ref DeepClassCloning<T>._polymorphicRestoreChildren, "PolymorphicRestoreChildren", clone.GetType())(clone, current, ctx);
		}

		// Token: 0x06002520 RID: 9504 RVA: 0x00552B9C File Offset: 0x00550D9C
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

		// Token: 0x06002521 RID: 9505 RVA: 0x00552BE3 File Offset: 0x00550DE3
		private static Func<T, DeepCloneContext, bool, T> PolymorphicClone<U>() where U : class, T
		{
			return (T src, DeepCloneContext ctx, bool unique) => (T)((object)DeepClassCloning<U>.CloneRef((U)((object)src), ctx, unique));
		}

		// Token: 0x06002522 RID: 9506 RVA: 0x00552C04 File Offset: 0x00550E04
		private static Func<T, DeepCloneContext, bool, T> PolymorphicCloneBoxed<U>() where U : struct, T
		{
			return (T src, DeepCloneContext ctx, bool unique) => (T)((object)DeepStructCloning<U>.CloneStruct((U)((object)src), ctx));
		}

		// Token: 0x06002523 RID: 9507 RVA: 0x00552C25 File Offset: 0x00550E25
		private static Func<T, T, DeepCloneContext, bool, T> PolymorphicRestore<U>() where U : class, T
		{
			return (T backup, T current, DeepCloneContext ctx, bool unique) => (T)((object)DeepClassCloning<U>.RestoreRef((U)((object)backup), current as U, ctx, unique));
		}

		// Token: 0x06002524 RID: 9508 RVA: 0x00552C46 File Offset: 0x00550E46
		private static Func<T, T, DeepCloneContext, bool, T> PolymorphicRestoreBoxed<U>() where U : struct, T
		{
			return (T backup, T current, DeepCloneContext ctx, bool unique) => (T)((object)DeepStructCloning<U>.RestoreStruct((U)((object)backup), (current is U) ? ((U)((object)current)) : default(U), ctx));
		}

		// Token: 0x06002525 RID: 9509 RVA: 0x00552C67 File Offset: 0x00550E67
		private static Action<T, DeepCloneContext> PolymorphicCloneChildren<U>() where U : class, T
		{
			return delegate(T clone, DeepCloneContext ctx)
			{
				DeepClassCloning<U>._CloneChildren((U)((object)clone), ctx);
			};
		}

		// Token: 0x06002526 RID: 9510 RVA: 0x00552C88 File Offset: 0x00550E88
		private static Action<T, T, DeepCloneContext> PolymorphicRestoreChildren<U>() where U : class, T
		{
			return delegate(T clone, T current, DeepCloneContext ctx)
			{
				DeepClassCloning<U>._RestoreChildren((U)((object)clone), current as U, ctx);
			};
		}

		// Token: 0x04001EAF RID: 7855
		private static readonly ClassTypeInfo Info = DeepCloning.FreezeClassInfo(typeof(T));

		// Token: 0x04001EB0 RID: 7856
		private static readonly CloneClassChildren<T> _CloneChildren;

		// Token: 0x04001EB1 RID: 7857
		private static readonly RestoreClassChildren<T> _RestoreChildren;

		// Token: 0x04001EB2 RID: 7858
		private static ConditionalWeakTable<Type, Func<T, DeepCloneContext, bool, T>> _polymorphicClone;

		// Token: 0x04001EB3 RID: 7859
		private static ConditionalWeakTable<Type, Func<T, T, DeepCloneContext, bool, T>> _polymorphicRestore;

		// Token: 0x04001EB4 RID: 7860
		private static ConditionalWeakTable<Type, Action<T, DeepCloneContext>> _polymorphicCloneChildren;

		// Token: 0x04001EB5 RID: 7861
		private static ConditionalWeakTable<Type, Action<T, T, DeepCloneContext>> _polymorphicRestoreChildren;
	}
}

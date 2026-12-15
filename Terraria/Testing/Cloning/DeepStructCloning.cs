using System;

namespace Terraria.Testing.Cloning
{
	// Token: 0x020002FD RID: 765
	internal static class DeepStructCloning<T> where T : struct
	{
		// Token: 0x0600253F RID: 9535 RVA: 0x00552E50 File Offset: 0x00551050
		static DeepStructCloning()
		{
			if (DeepStructCloning<T>.Info.CloneByValue)
			{
				DeepStructCloning<T>.CloneChildren = delegate(ref T clone, DeepCloneContext ctx)
				{
				};
				DeepStructCloning<T>.RestoreChildren = delegate(ref T clone, ref T current, DeepCloneContext ctx)
				{
				};
				return;
			}
			DeepCloneCodegen.GenerateStructDelegates<T>(out DeepStructCloning<T>.CloneChildren, out DeepStructCloning<T>.RestoreChildren);
		}

		// Token: 0x06002540 RID: 9536 RVA: 0x00552EB8 File Offset: 0x005510B8
		public static T CloneStruct(T source, DeepCloneContext ctx)
		{
			if (DeepStructCloning<T>.Info.CloneByValue)
			{
				return source;
			}
			T result = source;
			DeepStructCloning<T>.CloneChildren(ref result, ctx);
			return result;
		}

		// Token: 0x06002541 RID: 9537 RVA: 0x00552EE3 File Offset: 0x005510E3
		public static T RestoreStruct(T backup, T current, DeepCloneContext ctx)
		{
			if (DeepStructCloning<T>.Info.CloneByValue)
			{
				return backup;
			}
			DeepStructCloning<T>.RestoreChildren(ref backup, ref current, ctx);
			return backup;
		}

		// Token: 0x04001EC4 RID: 7876
		private static readonly StructTypeInfo Info = DeepCloning.FreezeStructInfo(typeof(T));

		// Token: 0x04001EC5 RID: 7877
		public static readonly CloneStructChildren<T> CloneChildren;

		// Token: 0x04001EC6 RID: 7878
		public static readonly RestoreStructChildren<T> RestoreChildren;
	}
}

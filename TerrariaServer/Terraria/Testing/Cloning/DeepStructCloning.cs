using System;

namespace Terraria.Testing.Cloning
{
	// Token: 0x020002AA RID: 682
	internal static class DeepStructCloning<T> where T : struct
	{
		// Token: 0x0600218B RID: 8587 RVA: 0x0052B704 File Offset: 0x00529904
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

		// Token: 0x0600218C RID: 8588 RVA: 0x0052B76C File Offset: 0x0052996C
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

		// Token: 0x0600218D RID: 8589 RVA: 0x0052B797 File Offset: 0x00529997
		public static T RestoreStruct(T backup, T current, DeepCloneContext ctx)
		{
			if (DeepStructCloning<T>.Info.CloneByValue)
			{
				return backup;
			}
			DeepStructCloning<T>.RestoreChildren(ref backup, ref current, ctx);
			return backup;
		}

		// Token: 0x04001C51 RID: 7249
		private static readonly StructTypeInfo Info = DeepCloning.FreezeStructInfo(typeof(T));

		// Token: 0x04001C52 RID: 7250
		public static readonly CloneStructChildren<T> CloneChildren;

		// Token: 0x04001C53 RID: 7251
		public static readonly RestoreStructChildren<T> RestoreChildren;
	}
}

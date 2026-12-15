using System;
using ReLogic.Reflection;

namespace Terraria.ID
{
	// Token: 0x0200042F RID: 1071
	public class StatusID
	{
		// Token: 0x040055C1 RID: 21953
		public static readonly int Ok = 0;

		// Token: 0x040055C2 RID: 21954
		public static readonly int LaterVersion = 1;

		// Token: 0x040055C3 RID: 21955
		public static readonly int UnknownError = 2;

		// Token: 0x040055C4 RID: 21956
		public static readonly int EmptyFile = 3;

		// Token: 0x040055C5 RID: 21957
		public static readonly int DecryptionError = 4;

		// Token: 0x040055C6 RID: 21958
		public static readonly int BadSectionPointer = 5;

		// Token: 0x040055C7 RID: 21959
		public static readonly int BadFooter = 6;

		// Token: 0x040055C8 RID: 21960
		public static readonly IdDictionary Search = IdDictionary.Create<StatusID, int>();
	}
}

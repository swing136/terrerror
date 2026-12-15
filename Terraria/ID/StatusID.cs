using System;
using ReLogic.Reflection;

namespace Terraria.ID
{
	// Token: 0x0200042C RID: 1068
	public class StatusID
	{
		// Token: 0x04005319 RID: 21273
		public static readonly int Ok = 0;

		// Token: 0x0400531A RID: 21274
		public static readonly int LaterVersion = 1;

		// Token: 0x0400531B RID: 21275
		public static readonly int UnknownError = 2;

		// Token: 0x0400531C RID: 21276
		public static readonly int EmptyFile = 3;

		// Token: 0x0400531D RID: 21277
		public static readonly int DecryptionError = 4;

		// Token: 0x0400531E RID: 21278
		public static readonly int BadSectionPointer = 5;

		// Token: 0x0400531F RID: 21279
		public static readonly int BadFooter = 6;

		// Token: 0x04005320 RID: 21280
		public static readonly IdDictionary Search = IdDictionary.Create<StatusID, int>();
	}
}

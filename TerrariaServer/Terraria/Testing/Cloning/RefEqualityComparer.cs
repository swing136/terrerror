using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Terraria.Testing.Cloning
{
	// Token: 0x020002A0 RID: 672
	internal sealed class RefEqualityComparer : EqualityComparer<object>
	{
		// Token: 0x0600215F RID: 8543 RVA: 0x0052B110 File Offset: 0x00529310
		private RefEqualityComparer()
		{
		}

		// Token: 0x06002160 RID: 8544 RVA: 0x0052B118 File Offset: 0x00529318
		public override bool Equals(object x, object y)
		{
			return x == y;
		}

		// Token: 0x06002161 RID: 8545 RVA: 0x0052B11E File Offset: 0x0052931E
		public override int GetHashCode(object obj)
		{
			return RuntimeHelpers.GetHashCode(obj);
		}

		// Token: 0x04001C3B RID: 7227
		public static readonly RefEqualityComparer Instance = new RefEqualityComparer();
	}
}

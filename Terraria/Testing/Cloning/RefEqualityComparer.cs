using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Terraria.Testing.Cloning
{
	// Token: 0x020002F3 RID: 755
	internal sealed class RefEqualityComparer : EqualityComparer<object>
	{
		// Token: 0x06002513 RID: 9491 RVA: 0x0055285C File Offset: 0x00550A5C
		private RefEqualityComparer()
		{
		}

		// Token: 0x06002514 RID: 9492 RVA: 0x00552864 File Offset: 0x00550A64
		public override bool Equals(object x, object y)
		{
			return x == y;
		}

		// Token: 0x06002515 RID: 9493 RVA: 0x0055286A File Offset: 0x00550A6A
		public override int GetHashCode(object obj)
		{
			return RuntimeHelpers.GetHashCode(obj);
		}

		// Token: 0x04001EAE RID: 7854
		public static readonly RefEqualityComparer Instance = new RefEqualityComparer();
	}
}

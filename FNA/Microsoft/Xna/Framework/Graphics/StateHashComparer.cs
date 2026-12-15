using System;
using System.Collections.Generic;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x020000AA RID: 170
	internal sealed class StateHashComparer : IEqualityComparer<StateHash>
	{
		// Token: 0x060013F9 RID: 5113 RVA: 0x0002EC87 File Offset: 0x0002CE87
		public bool Equals(StateHash x, StateHash y)
		{
			return x.Equals(y);
		}

		// Token: 0x060013FA RID: 5114 RVA: 0x0002EC91 File Offset: 0x0002CE91
		public int GetHashCode(StateHash obj)
		{
			return obj.GetHashCode();
		}

		// Token: 0x0400091A RID: 2330
		public static readonly StateHashComparer Instance = new StateHashComparer();
	}
}

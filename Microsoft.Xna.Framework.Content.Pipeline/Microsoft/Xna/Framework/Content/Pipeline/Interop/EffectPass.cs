using System;
using System.Collections.Generic;

namespace Microsoft.Xna.Framework.Content.Pipeline.Interop
{
	// Token: 0x02000043 RID: 67
	internal class EffectPass
	{
		// Token: 0x060000A4 RID: 164 RVA: 0x0000265C File Offset: 0x00001A5C
		public EffectPass(uint name)
		{
			this.NameOffset = name;
		}

		// Token: 0x040000CF RID: 207
		public uint NameOffset;

		// Token: 0x040000D0 RID: 208
		public EffectAnnotation[] Annotations;

		// Token: 0x040000D1 RID: 209
		public List<EffectAssignment> Assignments;

		// Token: 0x040000D2 RID: 210
		public string Name;

		// Token: 0x040000D3 RID: 211
		public uint BlockIndex;
	}
}

using System;
using System.Collections.Generic;

namespace Microsoft.Xna.Framework.Content.Pipeline.Interop
{
	// Token: 0x02000040 RID: 64
	internal class EffectParameter
	{
		// Token: 0x060000A3 RID: 163 RVA: 0x0000262C File Offset: 0x00001A2C
		public EffectParameter(uint type, uint data, uint flags)
		{
			this.TypeOffset = type;
			this.DataOffset = data;
			this.Flags = flags;
		}

		// Token: 0x040000C4 RID: 196
		public uint TypeOffset;

		// Token: 0x040000C5 RID: 197
		public uint DataOffset;

		// Token: 0x040000C6 RID: 198
		public uint Flags;

		// Token: 0x040000C7 RID: 199
		public EffectAnnotation[] Annotations;

		// Token: 0x040000C8 RID: 200
		public List<EffectAssignment> Assignments;

		// Token: 0x040000C9 RID: 201
		public uint[] ShaderReferences;

		// Token: 0x040000CA RID: 202
		public STypeHeader TypeHeader;

		// Token: 0x040000CB RID: 203
		public uint BlockIndex;
	}
}

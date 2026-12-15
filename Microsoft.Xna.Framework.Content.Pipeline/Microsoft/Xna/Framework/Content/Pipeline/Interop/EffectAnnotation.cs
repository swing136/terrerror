using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Interop
{
	// Token: 0x0200003E RID: 62
	internal class EffectAnnotation
	{
		// Token: 0x060000A0 RID: 160 RVA: 0x00002578 File Offset: 0x00001978
		public EffectAnnotation(uint type, uint data)
		{
			this.TypeOffset = type;
			this.DataOffset = data;
		}

		// Token: 0x040000BB RID: 187
		public uint TypeOffset;

		// Token: 0x040000BC RID: 188
		public uint DataOffset;

		// Token: 0x040000BD RID: 189
		public STypeHeader TypeHeader;
	}
}

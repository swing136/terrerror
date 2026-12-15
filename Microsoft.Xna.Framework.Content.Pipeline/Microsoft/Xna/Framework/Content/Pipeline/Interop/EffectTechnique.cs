using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Interop
{
	// Token: 0x02000044 RID: 68
	internal class EffectTechnique
	{
		// Token: 0x060000A5 RID: 165 RVA: 0x0000267C File Offset: 0x00001A7C
		public EffectTechnique(uint name)
		{
			this.NameOffset = name;
		}

		// Token: 0x040000D4 RID: 212
		public uint NameOffset;

		// Token: 0x040000D5 RID: 213
		public EffectAnnotation[] Annotations;

		// Token: 0x040000D6 RID: 214
		public EffectPass[] Passes;

		// Token: 0x040000D7 RID: 215
		public string Name;
	}
}

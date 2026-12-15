using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Interop
{
	// Token: 0x02000035 RID: 53
	internal class STypeHeader
	{
		// Token: 0x06000097 RID: 151 RVA: 0x000023A0 File Offset: 0x000017A0
		public STypeHeader(ParameterType type, ParameterClass pclass, uint nameOffset, uint semanticOffset, uint elementCount)
		{
			this.Type = type;
			this.Class = pclass;
			this.NameOffset = nameOffset;
			this.SemanticOffset = semanticOffset;
			this.ElementCount = elementCount;
		}

		// Token: 0x04000092 RID: 146
		public ParameterType Type;

		// Token: 0x04000093 RID: 147
		public ParameterClass Class;

		// Token: 0x04000094 RID: 148
		public uint NameOffset;

		// Token: 0x04000095 RID: 149
		public uint SemanticOffset;

		// Token: 0x04000096 RID: 150
		public uint ElementCount;

		// Token: 0x04000097 RID: 151
		public string Name;

		// Token: 0x04000098 RID: 152
		public string Semantic;

		// Token: 0x04000099 RID: 153
		public uint BlockAdvance;
	}
}

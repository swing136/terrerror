using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Interop
{
	// Token: 0x02000039 RID: 57
	internal class ShaderConstantInfo
	{
		// Token: 0x0600009B RID: 155 RVA: 0x00002470 File Offset: 0x00001870
		public ShaderConstantInfo(uint nameOffset, RegisterSet registerSet, ushort registerIndex, ushort registerCount, ushort flags, uint typeInfoOffset, uint defaultValue)
		{
			this.NameOffset = nameOffset;
			this.RegisterSet = registerSet;
			this.RegisterIndex = registerIndex;
			this.RegisterCount = registerCount;
			this.Flags = flags;
			this.TypeInfoOffset = typeInfoOffset;
			this.DefaultValue = defaultValue;
		}

		// Token: 0x040000A3 RID: 163
		public uint NameOffset;

		// Token: 0x040000A4 RID: 164
		public RegisterSet RegisterSet;

		// Token: 0x040000A5 RID: 165
		public ushort RegisterIndex;

		// Token: 0x040000A6 RID: 166
		public ushort RegisterCount;

		// Token: 0x040000A7 RID: 167
		public ushort Flags;

		// Token: 0x040000A8 RID: 168
		public uint TypeInfoOffset;

		// Token: 0x040000A9 RID: 169
		public uint DefaultValue;

		// Token: 0x040000AA RID: 170
		public string Name;
	}
}

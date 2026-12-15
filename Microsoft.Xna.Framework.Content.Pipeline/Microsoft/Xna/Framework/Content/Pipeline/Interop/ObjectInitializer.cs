using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Interop
{
	// Token: 0x0200003D RID: 61
	internal class ObjectInitializer
	{
		// Token: 0x0600009F RID: 159 RVA: 0x00002550 File Offset: 0x00001950
		public ObjectInitializer(uint referenceIndex, byte[] data)
		{
			this.ReferenceIndex = referenceIndex;
			this.ObjectData = data;
		}

		// Token: 0x040000B8 RID: 184
		public uint ReferenceIndex;

		// Token: 0x040000B9 RID: 185
		public byte[] ObjectData;

		// Token: 0x040000BA RID: 186
		public ShaderConstantTable ShaderConstantTable;
	}
}

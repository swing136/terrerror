using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Interop
{
	// Token: 0x0200003A RID: 58
	internal class ShaderConstantTable
	{
		// Token: 0x0600009C RID: 156 RVA: 0x000024C0 File Offset: 0x000018C0
		public ShaderConstantTable(uint size, uint creatorOffset, uint version, uint constantCount, uint constantOffset, uint flags, uint targetOffset)
		{
			this.Size = size;
			this.CreatorOffset = creatorOffset;
			this.Version = version;
			this.ConstantCount = constantCount;
			this.ConstantOffset = constantOffset;
			this.Flags = flags;
			this.TargetOffset = targetOffset;
		}

		// Token: 0x040000AB RID: 171
		public uint Size;

		// Token: 0x040000AC RID: 172
		public uint CreatorOffset;

		// Token: 0x040000AD RID: 173
		public uint Version;

		// Token: 0x040000AE RID: 174
		public uint ConstantCount;

		// Token: 0x040000AF RID: 175
		public uint ConstantOffset;

		// Token: 0x040000B0 RID: 176
		public uint Flags;

		// Token: 0x040000B1 RID: 177
		public uint TargetOffset;

		// Token: 0x040000B2 RID: 178
		public ShaderConstantInfo[] Constants;

		// Token: 0x040000B3 RID: 179
		public string Creator;

		// Token: 0x040000B4 RID: 180
		public string Target;
	}
}

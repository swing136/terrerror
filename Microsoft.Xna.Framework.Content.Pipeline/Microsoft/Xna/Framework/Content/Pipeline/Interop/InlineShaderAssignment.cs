using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Interop
{
	// Token: 0x0200003B RID: 59
	internal class InlineShaderAssignment
	{
		// Token: 0x0600009D RID: 157 RVA: 0x00002510 File Offset: 0x00001910
		public InlineShaderAssignment(byte[] shaderBytecode)
		{
			this.ShaderBytecode = shaderBytecode;
		}

		// Token: 0x040000B5 RID: 181
		public byte[] ShaderBytecode;

		// Token: 0x040000B6 RID: 182
		public ShaderConstantTable ShaderConstantTable;
	}
}

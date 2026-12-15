using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Interop
{
	// Token: 0x02000038 RID: 56
	internal class IndexedAssignment
	{
		// Token: 0x0600009A RID: 154 RVA: 0x00002448 File Offset: 0x00001848
		public IndexedAssignment(string parameterName, byte[] fxlvmCode)
		{
			this.ParameterName = parameterName;
			this.FXLVMCode = fxlvmCode;
		}

		// Token: 0x040000A1 RID: 161
		public string ParameterName;

		// Token: 0x040000A2 RID: 162
		public byte[] FXLVMCode;
	}
}

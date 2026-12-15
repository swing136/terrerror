using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Interop
{
	// Token: 0x0200003C RID: 60
	internal class ExpressionAssignment
	{
		// Token: 0x0600009E RID: 158 RVA: 0x00002530 File Offset: 0x00001930
		public ExpressionAssignment(byte[] fxlvmCode)
		{
			this.FXLVMCode = fxlvmCode;
		}

		// Token: 0x040000B7 RID: 183
		public byte[] FXLVMCode;
	}
}

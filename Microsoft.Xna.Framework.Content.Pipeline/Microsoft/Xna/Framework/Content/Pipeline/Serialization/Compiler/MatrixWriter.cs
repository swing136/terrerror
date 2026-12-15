using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x02000135 RID: 309
	[ContentTypeWriter]
	internal class MatrixWriter : BuiltinTypeWriter<Matrix>
	{
		// Token: 0x06000784 RID: 1924 RVA: 0x0002684C File Offset: 0x00025C4C
		protected internal override void Write(ContentWriter output, Matrix value)
		{
			output.Write(value);
		}
	}
}

using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x02000148 RID: 328
	[ContentTypeWriter]
	internal class Int32Writer : BuiltinTypeWriter<int>
	{
		// Token: 0x060007B0 RID: 1968 RVA: 0x00026D60 File Offset: 0x00026160
		protected internal override void Write(ContentWriter output, int value)
		{
			output.Write(value);
		}
	}
}

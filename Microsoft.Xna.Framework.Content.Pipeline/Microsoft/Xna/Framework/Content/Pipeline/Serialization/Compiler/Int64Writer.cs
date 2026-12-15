using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x0200014A RID: 330
	[ContentTypeWriter]
	internal class Int64Writer : BuiltinTypeWriter<long>
	{
		// Token: 0x060007B4 RID: 1972 RVA: 0x00026DB0 File Offset: 0x000261B0
		protected internal override void Write(ContentWriter output, long value)
		{
			output.Write(value);
		}
	}
}

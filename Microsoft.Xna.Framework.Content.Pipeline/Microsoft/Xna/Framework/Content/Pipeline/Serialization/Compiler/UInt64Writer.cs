using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x0200014B RID: 331
	[ContentTypeWriter]
	internal class UInt64Writer : BuiltinTypeWriter<ulong>
	{
		// Token: 0x060007B6 RID: 1974 RVA: 0x00026DD8 File Offset: 0x000261D8
		protected internal override void Write(ContentWriter output, ulong value)
		{
			output.Write(value);
		}
	}
}

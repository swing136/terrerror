using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x02000149 RID: 329
	[ContentTypeWriter]
	internal class UInt32Writer : BuiltinTypeWriter<uint>
	{
		// Token: 0x060007B2 RID: 1970 RVA: 0x00026D88 File Offset: 0x00026188
		protected internal override void Write(ContentWriter output, uint value)
		{
			output.Write(value);
		}
	}
}

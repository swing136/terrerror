using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x02000144 RID: 324
	[ContentTypeWriter]
	internal class ByteWriter : BuiltinTypeWriter<byte>
	{
		// Token: 0x060007A8 RID: 1960 RVA: 0x00026CC0 File Offset: 0x000260C0
		protected internal override void Write(ContentWriter output, byte value)
		{
			output.Write(value);
		}
	}
}

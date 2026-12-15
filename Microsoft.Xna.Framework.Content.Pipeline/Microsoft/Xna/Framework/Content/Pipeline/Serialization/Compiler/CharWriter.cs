using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x0200014F RID: 335
	[ContentTypeWriter]
	internal class CharWriter : BuiltinTypeWriter<char>
	{
		// Token: 0x060007BE RID: 1982 RVA: 0x00026E78 File Offset: 0x00026278
		protected internal override void Write(ContentWriter output, char value)
		{
			output.Write(value);
		}
	}
}

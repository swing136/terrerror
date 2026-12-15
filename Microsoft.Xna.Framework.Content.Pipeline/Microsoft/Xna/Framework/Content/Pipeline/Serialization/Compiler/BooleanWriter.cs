using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x0200014E RID: 334
	[ContentTypeWriter]
	internal class BooleanWriter : BuiltinTypeWriter<bool>
	{
		// Token: 0x060007BC RID: 1980 RVA: 0x00026E50 File Offset: 0x00026250
		protected internal override void Write(ContentWriter output, bool value)
		{
			output.Write(value);
		}
	}
}

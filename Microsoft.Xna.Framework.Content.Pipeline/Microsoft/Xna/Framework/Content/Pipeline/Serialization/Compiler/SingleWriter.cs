using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x0200014C RID: 332
	[ContentTypeWriter]
	internal class SingleWriter : BuiltinTypeWriter<float>
	{
		// Token: 0x060007B8 RID: 1976 RVA: 0x00026E00 File Offset: 0x00026200
		protected internal override void Write(ContentWriter output, float value)
		{
			output.Write(value);
		}
	}
}

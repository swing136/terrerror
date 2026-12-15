using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x02000146 RID: 326
	[ContentTypeWriter]
	internal class Int16Writer : BuiltinTypeWriter<short>
	{
		// Token: 0x060007AC RID: 1964 RVA: 0x00026D10 File Offset: 0x00026110
		protected internal override void Write(ContentWriter output, short value)
		{
			output.Write(value);
		}
	}
}

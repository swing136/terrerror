using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x0200014D RID: 333
	[ContentTypeWriter]
	internal class DoubleWriter : BuiltinTypeWriter<double>
	{
		// Token: 0x060007BA RID: 1978 RVA: 0x00026E28 File Offset: 0x00026228
		protected internal override void Write(ContentWriter output, double value)
		{
			output.Write(value);
		}
	}
}

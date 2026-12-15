using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x02000147 RID: 327
	[ContentTypeWriter]
	internal class UInt16Writer : BuiltinTypeWriter<ushort>
	{
		// Token: 0x060007AE RID: 1966 RVA: 0x00026D38 File Offset: 0x00026138
		protected internal override void Write(ContentWriter output, ushort value)
		{
			output.Write(value);
		}
	}
}

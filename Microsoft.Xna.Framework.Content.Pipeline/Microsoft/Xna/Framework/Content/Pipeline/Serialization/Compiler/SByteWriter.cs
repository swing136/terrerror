using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x02000145 RID: 325
	[ContentTypeWriter]
	internal class SByteWriter : BuiltinTypeWriter<sbyte>
	{
		// Token: 0x060007AA RID: 1962 RVA: 0x00026CE8 File Offset: 0x000260E8
		protected internal override void Write(ContentWriter output, sbyte value)
		{
			output.Write(value);
		}
	}
}

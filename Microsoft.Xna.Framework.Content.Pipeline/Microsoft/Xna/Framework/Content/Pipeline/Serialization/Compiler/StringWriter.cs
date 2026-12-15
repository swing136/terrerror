using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x02000143 RID: 323
	[ContentTypeWriter]
	internal class StringWriter : BuiltinTypeWriter<string>
	{
		// Token: 0x060007A6 RID: 1958 RVA: 0x00026C98 File Offset: 0x00026098
		protected internal override void Write(ContentWriter output, string value)
		{
			output.Write(value);
		}
	}
}

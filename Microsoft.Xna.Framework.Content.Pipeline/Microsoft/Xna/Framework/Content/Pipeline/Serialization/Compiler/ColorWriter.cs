using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x0200013F RID: 319
	[ContentTypeWriter]
	internal class ColorWriter : BuiltinTypeWriter<Color>
	{
		// Token: 0x06000799 RID: 1945 RVA: 0x00026B2C File Offset: 0x00025F2C
		protected internal override void Write(ContentWriter output, Color value)
		{
			output.Write(value.PackedValue);
		}
	}
}

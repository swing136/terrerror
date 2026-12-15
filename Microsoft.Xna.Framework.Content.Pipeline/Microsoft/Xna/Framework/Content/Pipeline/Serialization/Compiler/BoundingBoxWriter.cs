using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x0200013A RID: 314
	[ContentTypeWriter]
	internal class BoundingBoxWriter : BuiltinTypeWriter<BoundingBox>
	{
		// Token: 0x0600078E RID: 1934 RVA: 0x0002696C File Offset: 0x00025D6C
		protected internal override void Write(ContentWriter output, BoundingBox value)
		{
			output.Write(value.Min);
			output.Write(value.Max);
		}
	}
}

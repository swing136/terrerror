using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x02000132 RID: 306
	[ContentTypeWriter]
	internal class Vector2Writer : BuiltinTypeWriter<Vector2>
	{
		// Token: 0x0600077E RID: 1918 RVA: 0x000267D4 File Offset: 0x00025BD4
		protected internal override void Write(ContentWriter output, Vector2 value)
		{
			output.Write(value);
		}
	}
}

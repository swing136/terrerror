using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x02000139 RID: 313
	[ContentTypeWriter]
	internal class RectangleWriter : BuiltinTypeWriter<Rectangle>
	{
		// Token: 0x0600078C RID: 1932 RVA: 0x00026914 File Offset: 0x00025D14
		protected internal override void Write(ContentWriter output, Rectangle value)
		{
			output.Write(value.X);
			output.Write(value.Y);
			output.Write(value.Width);
			output.Write(value.Height);
		}
	}
}

using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x02000138 RID: 312
	[ContentTypeWriter]
	internal class PointWriter : BuiltinTypeWriter<Point>
	{
		// Token: 0x0600078A RID: 1930 RVA: 0x000268D8 File Offset: 0x00025CD8
		protected internal override void Write(ContentWriter output, Point value)
		{
			output.Write(value.X);
			output.Write(value.Y);
		}
	}
}

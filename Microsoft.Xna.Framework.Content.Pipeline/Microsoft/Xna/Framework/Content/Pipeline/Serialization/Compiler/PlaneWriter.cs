using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x02000137 RID: 311
	[ContentTypeWriter]
	internal class PlaneWriter : BuiltinTypeWriter<Plane>
	{
		// Token: 0x06000788 RID: 1928 RVA: 0x0002689C File Offset: 0x00025C9C
		protected internal override void Write(ContentWriter output, Plane value)
		{
			output.Write(value.Normal);
			output.Write(value.D);
		}
	}
}

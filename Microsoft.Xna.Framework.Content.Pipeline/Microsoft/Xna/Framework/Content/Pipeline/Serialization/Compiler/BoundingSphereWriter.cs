using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x0200013B RID: 315
	[ContentTypeWriter]
	internal class BoundingSphereWriter : BuiltinTypeWriter<BoundingSphere>
	{
		// Token: 0x06000790 RID: 1936 RVA: 0x000269A8 File Offset: 0x00025DA8
		protected internal override void Write(ContentWriter output, BoundingSphere value)
		{
			output.Write(value.Center);
			output.Write(value.Radius);
		}
	}
}

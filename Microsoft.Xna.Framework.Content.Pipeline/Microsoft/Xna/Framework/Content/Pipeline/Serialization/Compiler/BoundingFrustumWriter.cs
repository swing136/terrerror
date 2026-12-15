using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x0200013C RID: 316
	[ContentTypeWriter]
	internal class BoundingFrustumWriter : BuiltinTypeWriter<BoundingFrustum>
	{
		// Token: 0x06000792 RID: 1938 RVA: 0x000269E4 File Offset: 0x00025DE4
		protected internal override void Write(ContentWriter output, BoundingFrustum value)
		{
			output.Write(value.Matrix);
		}
	}
}

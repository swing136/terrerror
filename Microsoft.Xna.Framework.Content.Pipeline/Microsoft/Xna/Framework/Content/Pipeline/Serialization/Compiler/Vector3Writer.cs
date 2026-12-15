using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x02000133 RID: 307
	[ContentTypeWriter]
	internal class Vector3Writer : BuiltinTypeWriter<Vector3>
	{
		// Token: 0x06000780 RID: 1920 RVA: 0x000267FC File Offset: 0x00025BFC
		protected internal override void Write(ContentWriter output, Vector3 value)
		{
			output.Write(value);
		}
	}
}

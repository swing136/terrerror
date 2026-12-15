using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x02000134 RID: 308
	[ContentTypeWriter]
	internal class Vector4Writer : BuiltinTypeWriter<Vector4>
	{
		// Token: 0x06000782 RID: 1922 RVA: 0x00026824 File Offset: 0x00025C24
		protected internal override void Write(ContentWriter output, Vector4 value)
		{
			output.Write(value);
		}
	}
}

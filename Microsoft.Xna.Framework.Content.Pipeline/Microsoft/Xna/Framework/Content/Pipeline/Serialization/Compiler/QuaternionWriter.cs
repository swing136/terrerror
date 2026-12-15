using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x02000136 RID: 310
	[ContentTypeWriter]
	internal class QuaternionWriter : BuiltinTypeWriter<Quaternion>
	{
		// Token: 0x06000786 RID: 1926 RVA: 0x00026874 File Offset: 0x00025C74
		protected internal override void Write(ContentWriter output, Quaternion value)
		{
			output.Write(value);
		}
	}
}

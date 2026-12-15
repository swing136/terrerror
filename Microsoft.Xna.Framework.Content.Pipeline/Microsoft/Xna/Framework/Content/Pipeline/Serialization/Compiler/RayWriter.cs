using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x0200013D RID: 317
	[ContentTypeWriter]
	internal class RayWriter : BuiltinTypeWriter<Ray>
	{
		// Token: 0x06000794 RID: 1940 RVA: 0x00026A14 File Offset: 0x00025E14
		protected internal override void Write(ContentWriter output, Ray value)
		{
			output.Write(value.Position);
			output.Write(value.Direction);
		}
	}
}

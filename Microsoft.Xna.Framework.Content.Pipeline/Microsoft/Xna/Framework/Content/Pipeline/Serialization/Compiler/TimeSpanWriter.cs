using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x02000151 RID: 337
	[ContentTypeWriter]
	internal class TimeSpanWriter : BuiltinTypeWriter<TimeSpan>
	{
		// Token: 0x060007C2 RID: 1986 RVA: 0x00026EEC File Offset: 0x000262EC
		protected internal override void Write(ContentWriter output, TimeSpan value)
		{
			output.Write(value.Ticks);
		}
	}
}

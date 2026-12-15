using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x02000150 RID: 336
	[ContentTypeWriter]
	internal class DateTimeWriter : BuiltinTypeWriter<DateTime>
	{
		// Token: 0x060007C0 RID: 1984 RVA: 0x00026EA0 File Offset: 0x000262A0
		protected internal override void Write(ContentWriter output, DateTime value)
		{
			DateTimeKind kind = value.Kind;
			if (kind == DateTimeKind.Local)
			{
				value = value.ToUniversalTime();
			}
			output.Write(value.Ticks | (long)kind << 62);
		}
	}
}

using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x02000152 RID: 338
	[ContentTypeWriter]
	internal class DecimalWriter : BuiltinTypeWriter<decimal>
	{
		// Token: 0x060007C4 RID: 1988 RVA: 0x00026F1C File Offset: 0x0002631C
		protected internal override void Write(ContentWriter output, decimal value)
		{
			foreach (int value2 in decimal.GetBits(value))
			{
				output.Write(value2);
			}
		}
	}
}

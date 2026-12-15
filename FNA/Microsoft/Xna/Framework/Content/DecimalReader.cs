using System;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x02000113 RID: 275
	internal class DecimalReader : ContentTypeReader<decimal>
	{
		// Token: 0x06001733 RID: 5939 RVA: 0x00039C5D File Offset: 0x00037E5D
		internal DecimalReader()
		{
		}

		// Token: 0x06001734 RID: 5940 RVA: 0x00039C65 File Offset: 0x00037E65
		protected internal override decimal Read(ContentReader input, decimal existingInstance)
		{
			return input.ReadDecimal();
		}
	}
}

using System;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x02000115 RID: 277
	internal class DoubleReader : ContentTypeReader<double>
	{
		// Token: 0x06001739 RID: 5945 RVA: 0x00039DA0 File Offset: 0x00037FA0
		internal DoubleReader()
		{
		}

		// Token: 0x0600173A RID: 5946 RVA: 0x00039DA8 File Offset: 0x00037FA8
		protected internal override double Read(ContentReader input, double existingInstance)
		{
			return input.ReadDouble();
		}
	}
}

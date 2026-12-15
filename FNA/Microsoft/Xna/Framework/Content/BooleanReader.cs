using System;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x0200010A RID: 266
	internal class BooleanReader : ContentTypeReader<bool>
	{
		// Token: 0x06001721 RID: 5921 RVA: 0x00039AD8 File Offset: 0x00037CD8
		internal BooleanReader()
		{
		}

		// Token: 0x06001722 RID: 5922 RVA: 0x00039AE0 File Offset: 0x00037CE0
		protected internal override bool Read(ContentReader input, bool existingInstance)
		{
			return input.ReadBoolean();
		}
	}
}

using System;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x0200011B RID: 283
	internal class ExternalReferenceReader : ContentTypeReader
	{
		// Token: 0x06001746 RID: 5958 RVA: 0x0003A23A File Offset: 0x0003843A
		public ExternalReferenceReader() : base(null)
		{
		}

		// Token: 0x06001747 RID: 5959 RVA: 0x0003A243 File Offset: 0x00038443
		protected internal override object Read(ContentReader input, object existingInstance)
		{
			return input.ReadExternalReference<object>();
		}
	}
}

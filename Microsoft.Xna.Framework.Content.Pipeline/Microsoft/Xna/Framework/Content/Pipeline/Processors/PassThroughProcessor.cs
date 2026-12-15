using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Processors
{
	// Token: 0x02000104 RID: 260
	[LocalizedContentProcessor("PassThroughProcessorDisplayName")]
	public class PassThroughProcessor : ContentProcessor<object, object>
	{
		// Token: 0x0600064B RID: 1611 RVA: 0x00021B40 File Offset: 0x00020F40
		public override object Process(object input, ContentProcessorContext context)
		{
			return input;
		}
	}
}

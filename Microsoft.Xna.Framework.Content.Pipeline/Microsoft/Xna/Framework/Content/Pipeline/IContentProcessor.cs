using System;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x020000F3 RID: 243
	public interface IContentProcessor
	{
		// Token: 0x060005A8 RID: 1448
		object Process(object input, ContentProcessorContext context);

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x060005A9 RID: 1449
		Type InputType { get; }

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x060005AA RID: 1450
		Type OutputType { get; }
	}
}

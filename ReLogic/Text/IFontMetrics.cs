using System;

namespace ReLogic.Text
{
	// Token: 0x0200001E RID: 30
	public interface IFontMetrics
	{
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060000A9 RID: 169
		int LineSpacing { get; }

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000AA RID: 170
		float CharacterSpacing { get; }

		// Token: 0x060000AB RID: 171
		GlyphMetrics GetCharacterMetrics(char character);
	}
}

using System;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.GameContent.UI.BigProgressBar
{
	// Token: 0x020007A9 RID: 1961
	internal interface IBigProgressBar
	{
		// Token: 0x06003C30 RID: 15408
		bool ValidateAndCollectNecessaryInfo(ref BigProgressBarInfo info);

		// Token: 0x06003C31 RID: 15409
		void Draw(ref BigProgressBarInfo info, SpriteBatch spriteBatch);
	}
}

using System;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.GameContent.UI.BigProgressBar
{
	// Token: 0x020006CB RID: 1739
	internal interface IBigProgressBar
	{
		// Token: 0x06003C83 RID: 15491
		bool ValidateAndCollectNecessaryInfo(ref BigProgressBarInfo info);

		// Token: 0x06003C84 RID: 15492
		void Draw(ref BigProgressBarInfo info, SpriteBatch spriteBatch);
	}
}

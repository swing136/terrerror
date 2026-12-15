using System;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.GameContent.UI.BigProgressBar
{
	// Token: 0x020007B1 RID: 1969
	public class NeverValidProgressBar : IBigProgressBar
	{
		// Token: 0x06003C4D RID: 15437 RVA: 0x001EA4A7 File Offset: 0x001E86A7
		public bool ValidateAndCollectNecessaryInfo(ref BigProgressBarInfo info)
		{
			return false;
		}

		// Token: 0x06003C4E RID: 15438 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void Draw(ref BigProgressBarInfo info, SpriteBatch spriteBatch)
		{
		}
	}
}

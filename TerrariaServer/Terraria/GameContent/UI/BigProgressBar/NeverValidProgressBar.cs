using System;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.GameContent.UI.BigProgressBar
{
	// Token: 0x020006D3 RID: 1747
	public class NeverValidProgressBar : IBigProgressBar
	{
		// Token: 0x06003CA0 RID: 15520 RVA: 0x001D13AB File Offset: 0x001CF5AB
		public bool ValidateAndCollectNecessaryInfo(ref BigProgressBarInfo info)
		{
			return false;
		}

		// Token: 0x06003CA1 RID: 15521 RVA: 0x0001997E File Offset: 0x00017B7E
		public void Draw(ref BigProgressBarInfo info, SpriteBatch spriteBatch)
		{
		}
	}
}

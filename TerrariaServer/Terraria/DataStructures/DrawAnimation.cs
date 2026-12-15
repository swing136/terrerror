using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.DataStructures
{
	// Token: 0x02000ADC RID: 2780
	public class DrawAnimation
	{
		// Token: 0x0600503D RID: 20541 RVA: 0x0001997E File Offset: 0x00017B7E
		public virtual void Update()
		{
		}

		// Token: 0x0600503E RID: 20542 RVA: 0x006D6D06 File Offset: 0x006D4F06
		public virtual Rectangle GetFrame(Texture2D texture, int frameCounterOverride = -1)
		{
			return texture.Frame(1, 1, 0, 0, 0, 0);
		}

		// Token: 0x0400777E RID: 30590
		public int Frame;

		// Token: 0x0400777F RID: 30591
		public int FrameCount;

		// Token: 0x04007780 RID: 30592
		public int TicksPerFrame;

		// Token: 0x04007781 RID: 30593
		public int FrameCounter;
	}
}

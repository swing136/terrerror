using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.DataStructures
{
	// Token: 0x02000ADD RID: 2781
	public class DrawAnimation
	{
		// Token: 0x06005046 RID: 20550 RVA: 0x0000B7AA File Offset: 0x000099AA
		public virtual void Update()
		{
		}

		// Token: 0x06005047 RID: 20551 RVA: 0x006D8A32 File Offset: 0x006D6C32
		public virtual Rectangle GetFrame(Texture2D texture, int frameCounterOverride = -1)
		{
			return texture.Frame(1, 1, 0, 0, 0, 0);
		}

		// Token: 0x04007785 RID: 30597
		public int Frame;

		// Token: 0x04007786 RID: 30598
		public int FrameCount;

		// Token: 0x04007787 RID: 30599
		public int TicksPerFrame;

		// Token: 0x04007788 RID: 30600
		public int FrameCounter;
	}
}

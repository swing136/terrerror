using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.DataStructures
{
	// Token: 0x02000AF2 RID: 2802
	public class TileDrawInfo
	{
		// Token: 0x04007874 RID: 30836
		public Tile tileCache;

		// Token: 0x04007875 RID: 30837
		public ushort typeCache;

		// Token: 0x04007876 RID: 30838
		public short tileFrameX;

		// Token: 0x04007877 RID: 30839
		public short tileFrameY;

		// Token: 0x04007878 RID: 30840
		public Texture2D drawTexture;

		// Token: 0x04007879 RID: 30841
		public Color tileLight;

		// Token: 0x0400787A RID: 30842
		public int tileTop;

		// Token: 0x0400787B RID: 30843
		public int tileWidth;

		// Token: 0x0400787C RID: 30844
		public int tileHeight;

		// Token: 0x0400787D RID: 30845
		public int halfBrickHeight;

		// Token: 0x0400787E RID: 30846
		public int addFrY;

		// Token: 0x0400787F RID: 30847
		public int addFrX;

		// Token: 0x04007880 RID: 30848
		public SpriteEffects tileSpriteEffect;

		// Token: 0x04007881 RID: 30849
		public Texture2D glowTexture;

		// Token: 0x04007882 RID: 30850
		public Rectangle glowSourceRect;

		// Token: 0x04007883 RID: 30851
		public Color glowColor;

		// Token: 0x04007884 RID: 30852
		public Vector3[] colorSlices = new Vector3[9];

		// Token: 0x04007885 RID: 30853
		public Color finalColor;

		// Token: 0x04007886 RID: 30854
		public Color colorTint;
	}
}

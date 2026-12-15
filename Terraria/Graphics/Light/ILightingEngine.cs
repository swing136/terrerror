using System;
using Microsoft.Xna.Framework;

namespace Terraria.Graphics.Light
{
	// Token: 0x0200049C RID: 1180
	public interface ILightingEngine
	{
		// Token: 0x06002D29 RID: 11561
		void Rebuild();

		// Token: 0x06002D2A RID: 11562
		void AddLight(int x, int y, Vector3 color);

		// Token: 0x06002D2B RID: 11563
		void ProcessArea(Rectangle area);

		// Token: 0x06002D2C RID: 11564
		Vector3 GetColor(int x, int y);

		// Token: 0x06002D2D RID: 11565
		void Clear();
	}
}

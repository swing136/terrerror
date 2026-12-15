using System;
using Microsoft.Xna.Framework;

namespace Terraria.Graphics.Light
{
	// Token: 0x02000475 RID: 1141
	public interface ILightingEngine
	{
		// Token: 0x06002B52 RID: 11090
		void Rebuild();

		// Token: 0x06002B53 RID: 11091
		void AddLight(int x, int y, Vector3 color);

		// Token: 0x06002B54 RID: 11092
		void ProcessArea(Rectangle area);

		// Token: 0x06002B55 RID: 11093
		Vector3 GetColor(int x, int y);

		// Token: 0x06002B56 RID: 11094
		void Clear();
	}
}

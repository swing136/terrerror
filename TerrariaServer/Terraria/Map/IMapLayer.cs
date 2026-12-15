using System;

namespace Terraria.Map
{
	// Token: 0x02000375 RID: 885
	public interface IMapLayer
	{
		// Token: 0x06002746 RID: 10054
		void Draw(ref MapOverlayDrawContext context, ref string text);
	}
}

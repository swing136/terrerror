using System;
using Terraria.Testing;

namespace Terraria.UI
{
	// Token: 0x02000232 RID: 562
	public class LegacyGameInterfaceLayer : GameInterfaceLayer
	{
		// Token: 0x06001DFD RID: 7677 RVA: 0x0051E7DA File Offset: 0x0051C9DA
		public LegacyGameInterfaceLayer(string name, GameInterfaceDrawMethod drawMethod, InterfaceScaleType scaleType = InterfaceScaleType.Game) : base(name, scaleType)
		{
			Invariant.Assert(drawMethod != null, "drawMethod should never be null.");
			this._drawMethod = drawMethod;
		}

		// Token: 0x06001DFE RID: 7678 RVA: 0x0051E7F9 File Offset: 0x0051C9F9
		protected override bool DrawSelf()
		{
			return this._drawMethod();
		}

		// Token: 0x04001879 RID: 6265
		private GameInterfaceDrawMethod _drawMethod;
	}
}

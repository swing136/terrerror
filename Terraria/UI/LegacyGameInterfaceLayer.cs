using System;
using Terraria.Testing;

namespace Terraria.UI
{
	// Token: 0x02000273 RID: 627
	public class LegacyGameInterfaceLayer : GameInterfaceLayer
	{
		// Token: 0x060020DE RID: 8414 RVA: 0x00538DEE File Offset: 0x00536FEE
		public LegacyGameInterfaceLayer(string name, GameInterfaceDrawMethod drawMethod, InterfaceScaleType scaleType = InterfaceScaleType.Game) : base(name, scaleType)
		{
			Invariant.Assert(drawMethod != null, "drawMethod should never be null.");
			this._drawMethod = drawMethod;
		}

		// Token: 0x060020DF RID: 8415 RVA: 0x00538E0D File Offset: 0x0053700D
		protected override bool DrawSelf()
		{
			return this._drawMethod();
		}

		// Token: 0x04001A65 RID: 6757
		private GameInterfaceDrawMethod _drawMethod;
	}
}

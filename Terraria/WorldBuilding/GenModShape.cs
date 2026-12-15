using System;

namespace Terraria.WorldBuilding
{
	// Token: 0x020001BE RID: 446
	public abstract class GenModShape : GenShape
	{
		// Token: 0x06001D6A RID: 7530 RVA: 0x0052832C File Offset: 0x0052652C
		public GenModShape(ShapeData data)
		{
			this._data = data;
		}

		// Token: 0x040017E5 RID: 6117
		protected ShapeData _data;
	}
}

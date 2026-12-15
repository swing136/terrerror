using System;

namespace Terraria.WorldBuilding
{
	// Token: 0x0200015C RID: 348
	public abstract class GenModShape : GenShape
	{
		// Token: 0x06001908 RID: 6408 RVA: 0x004F39D0 File Offset: 0x004F1BD0
		public GenModShape(ShapeData data)
		{
			this._data = data;
		}

		// Token: 0x04001500 RID: 5376
		protected ShapeData _data;
	}
}

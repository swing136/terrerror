using System;

namespace Terraria.WorldBuilding
{
	// Token: 0x02000196 RID: 406
	public abstract class GenCondition : GenBase
	{
		// Token: 0x06001D0B RID: 7435 RVA: 0x0052748C File Offset: 0x0052568C
		public bool IsValid(int x, int y)
		{
			switch (this._areaType)
			{
			case GenCondition.AreaType.And:
				for (int i = x; i < x + this._width; i++)
				{
					for (int j = y; j < y + this._height; j++)
					{
						if (!this.CheckValidity(i, j))
						{
							return this.InvertResults;
						}
					}
				}
				return !this.InvertResults;
			case GenCondition.AreaType.Or:
				for (int k = x; k < x + this._width; k++)
				{
					for (int l = y; l < y + this._height; l++)
					{
						if (this.CheckValidity(k, l))
						{
							return !this.InvertResults;
						}
					}
				}
				return this.InvertResults;
			case GenCondition.AreaType.None:
				return this.CheckValidity(x, y) ^ this.InvertResults;
			default:
				return true;
			}
		}

		// Token: 0x06001D0C RID: 7436 RVA: 0x0052754F File Offset: 0x0052574F
		public GenCondition Not()
		{
			this.InvertResults = !this.InvertResults;
			return this;
		}

		// Token: 0x06001D0D RID: 7437 RVA: 0x00527561 File Offset: 0x00525761
		public GenCondition AreaOr(int width, int height)
		{
			this._areaType = GenCondition.AreaType.Or;
			this._width = width;
			this._height = height;
			return this;
		}

		// Token: 0x06001D0E RID: 7438 RVA: 0x00527579 File Offset: 0x00525779
		public GenCondition AreaAnd(int width, int height)
		{
			this._areaType = GenCondition.AreaType.And;
			this._width = width;
			this._height = height;
			return this;
		}

		// Token: 0x06001D0F RID: 7439
		protected abstract bool CheckValidity(int x, int y);

		// Token: 0x040017AB RID: 6059
		private bool InvertResults;

		// Token: 0x040017AC RID: 6060
		private int _width;

		// Token: 0x040017AD RID: 6061
		private int _height;

		// Token: 0x040017AE RID: 6062
		private GenCondition.AreaType _areaType = GenCondition.AreaType.None;

		// Token: 0x02000197 RID: 407
		private enum AreaType
		{
			// Token: 0x040017B0 RID: 6064
			And,
			// Token: 0x040017B1 RID: 6065
			Or,
			// Token: 0x040017B2 RID: 6066
			None
		}
	}
}

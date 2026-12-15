using System;

namespace Terraria.WorldBuilding
{
	// Token: 0x02000134 RID: 308
	public abstract class GenCondition : GenBase
	{
		// Token: 0x060018A9 RID: 6313 RVA: 0x004F2B30 File Offset: 0x004F0D30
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

		// Token: 0x060018AA RID: 6314 RVA: 0x004F2BF3 File Offset: 0x004F0DF3
		public GenCondition Not()
		{
			this.InvertResults = !this.InvertResults;
			return this;
		}

		// Token: 0x060018AB RID: 6315 RVA: 0x004F2C05 File Offset: 0x004F0E05
		public GenCondition AreaOr(int width, int height)
		{
			this._areaType = GenCondition.AreaType.Or;
			this._width = width;
			this._height = height;
			return this;
		}

		// Token: 0x060018AC RID: 6316 RVA: 0x004F2C1D File Offset: 0x004F0E1D
		public GenCondition AreaAnd(int width, int height)
		{
			this._areaType = GenCondition.AreaType.And;
			this._width = width;
			this._height = height;
			return this;
		}

		// Token: 0x060018AD RID: 6317
		protected abstract bool CheckValidity(int x, int y);

		// Token: 0x040014C6 RID: 5318
		private bool InvertResults;

		// Token: 0x040014C7 RID: 5319
		private int _width;

		// Token: 0x040014C8 RID: 5320
		private int _height;

		// Token: 0x040014C9 RID: 5321
		private GenCondition.AreaType _areaType = GenCondition.AreaType.None;

		// Token: 0x02000135 RID: 309
		private enum AreaType
		{
			// Token: 0x040014CB RID: 5323
			And,
			// Token: 0x040014CC RID: 5324
			Or,
			// Token: 0x040014CD RID: 5325
			None
		}
	}
}

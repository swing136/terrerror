using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.DataStructures
{
	// Token: 0x02000AF1 RID: 2801
	public struct SpriteFrame
	{
		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x060050FB RID: 20731 RVA: 0x006F815A File Offset: 0x006F635A
		// (set) Token: 0x060050FC RID: 20732 RVA: 0x006F8162 File Offset: 0x006F6362
		public byte CurrentColumn
		{
			get
			{
				return this._currentColumn;
			}
			set
			{
				this._currentColumn = value;
			}
		}

		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x060050FD RID: 20733 RVA: 0x006F816B File Offset: 0x006F636B
		// (set) Token: 0x060050FE RID: 20734 RVA: 0x006F8173 File Offset: 0x006F6373
		public byte CurrentRow
		{
			get
			{
				return this._currentRow;
			}
			set
			{
				this._currentRow = value;
			}
		}

		// Token: 0x060050FF RID: 20735 RVA: 0x006F817C File Offset: 0x006F637C
		public SpriteFrame(byte columns, byte rows)
		{
			this.PaddingX = 2;
			this.PaddingY = 2;
			this._currentColumn = 0;
			this._currentRow = 0;
			this.ColumnCount = columns;
			this.RowCount = rows;
		}

		// Token: 0x06005100 RID: 20736 RVA: 0x006F81A8 File Offset: 0x006F63A8
		public SpriteFrame(byte columns, byte rows, byte currentColumn, byte currentRow)
		{
			this.PaddingX = 2;
			this.PaddingY = 2;
			this._currentColumn = currentColumn;
			this._currentRow = currentRow;
			this.ColumnCount = columns;
			this.RowCount = rows;
		}

		// Token: 0x06005101 RID: 20737 RVA: 0x006F81D8 File Offset: 0x006F63D8
		public SpriteFrame With(byte columnToUse, byte rowToUse)
		{
			SpriteFrame result = this;
			result.CurrentColumn = columnToUse;
			result.CurrentRow = rowToUse;
			return result;
		}

		// Token: 0x06005102 RID: 20738 RVA: 0x006F8200 File Offset: 0x006F6400
		public Rectangle GetSourceRectangle(Texture2D texture)
		{
			int num = texture.Width / (int)this.ColumnCount;
			int num2 = texture.Height / (int)this.RowCount;
			return new Rectangle((int)this.CurrentColumn * num, (int)this.CurrentRow * num2, num - ((this.ColumnCount == 1) ? 0 : this.PaddingX), num2 - ((this.RowCount == 1) ? 0 : this.PaddingY));
		}

		// Token: 0x0400786E RID: 30830
		public int PaddingX;

		// Token: 0x0400786F RID: 30831
		public int PaddingY;

		// Token: 0x04007870 RID: 30832
		private byte _currentColumn;

		// Token: 0x04007871 RID: 30833
		private byte _currentRow;

		// Token: 0x04007872 RID: 30834
		public readonly byte ColumnCount;

		// Token: 0x04007873 RID: 30835
		public readonly byte RowCount;
	}
}

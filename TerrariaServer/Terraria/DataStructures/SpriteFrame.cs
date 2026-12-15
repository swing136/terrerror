using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.DataStructures
{
	// Token: 0x02000AF4 RID: 2804
	public struct SpriteFrame
	{
		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x0600510D RID: 20749 RVA: 0x006F66C1 File Offset: 0x006F48C1
		// (set) Token: 0x0600510E RID: 20750 RVA: 0x006F66C9 File Offset: 0x006F48C9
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

		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x0600510F RID: 20751 RVA: 0x006F66D2 File Offset: 0x006F48D2
		// (set) Token: 0x06005110 RID: 20752 RVA: 0x006F66DA File Offset: 0x006F48DA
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

		// Token: 0x06005111 RID: 20753 RVA: 0x006F66E3 File Offset: 0x006F48E3
		public SpriteFrame(byte columns, byte rows)
		{
			this.PaddingX = 2;
			this.PaddingY = 2;
			this._currentColumn = 0;
			this._currentRow = 0;
			this.ColumnCount = columns;
			this.RowCount = rows;
		}

		// Token: 0x06005112 RID: 20754 RVA: 0x006F670F File Offset: 0x006F490F
		public SpriteFrame(byte columns, byte rows, byte currentColumn, byte currentRow)
		{
			this.PaddingX = 2;
			this.PaddingY = 2;
			this._currentColumn = currentColumn;
			this._currentRow = currentRow;
			this.ColumnCount = columns;
			this.RowCount = rows;
		}

		// Token: 0x06005113 RID: 20755 RVA: 0x006F673C File Offset: 0x006F493C
		public SpriteFrame With(byte columnToUse, byte rowToUse)
		{
			SpriteFrame result = this;
			result.CurrentColumn = columnToUse;
			result.CurrentRow = rowToUse;
			return result;
		}

		// Token: 0x06005114 RID: 20756 RVA: 0x006F6764 File Offset: 0x006F4964
		public Rectangle GetSourceRectangle(Texture2D texture)
		{
			int num = texture.Width / (int)this.ColumnCount;
			int num2 = texture.Height / (int)this.RowCount;
			return new Rectangle((int)this.CurrentColumn * num, (int)this.CurrentRow * num2, num - ((this.ColumnCount == 1) ? 0 : this.PaddingX), num2 - ((this.RowCount == 1) ? 0 : this.PaddingY));
		}

		// Token: 0x04007871 RID: 30833
		public int PaddingX;

		// Token: 0x04007872 RID: 30834
		public int PaddingY;

		// Token: 0x04007873 RID: 30835
		private byte _currentColumn;

		// Token: 0x04007874 RID: 30836
		private byte _currentRow;

		// Token: 0x04007875 RID: 30837
		public readonly byte ColumnCount;

		// Token: 0x04007876 RID: 30838
		public readonly byte RowCount;
	}
}

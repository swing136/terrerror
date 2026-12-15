using System;
using Microsoft.Xna.Framework;

namespace Terraria.WorldBuilding
{
	// Token: 0x020001DF RID: 479
	public class SimpleStructure : GenStructure
	{
		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06001DD6 RID: 7638 RVA: 0x00529660 File Offset: 0x00527860
		public int Width
		{
			get
			{
				return this._width;
			}
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06001DD7 RID: 7639 RVA: 0x00529668 File Offset: 0x00527868
		public int Height
		{
			get
			{
				return this._height;
			}
		}

		// Token: 0x06001DD8 RID: 7640 RVA: 0x00529670 File Offset: 0x00527870
		public SimpleStructure(params string[] data)
		{
			this.ReadData(data);
		}

		// Token: 0x06001DD9 RID: 7641 RVA: 0x0052967F File Offset: 0x0052787F
		public SimpleStructure(string data)
		{
			this.ReadData(data.Split(new char[]
			{
				'\n'
			}));
		}

		// Token: 0x06001DDA RID: 7642 RVA: 0x005296A0 File Offset: 0x005278A0
		private void ReadData(string[] lines)
		{
			this._height = lines.Length;
			this._width = lines[0].Length;
			this._data = new int[this._width, this._height];
			for (int i = 0; i < this._height; i++)
			{
				for (int j = 0; j < this._width; j++)
				{
					int num = (int)lines[i][j];
					if (num >= 48 && num <= 57)
					{
						this._data[j, i] = num - 48;
					}
					else
					{
						this._data[j, i] = -1;
					}
				}
			}
		}

		// Token: 0x06001DDB RID: 7643 RVA: 0x00529732 File Offset: 0x00527932
		public SimpleStructure SetActions(params GenAction[] actions)
		{
			this._actions = actions;
			return this;
		}

		// Token: 0x06001DDC RID: 7644 RVA: 0x0052973C File Offset: 0x0052793C
		public SimpleStructure Mirror(bool horizontalMirror, bool verticalMirror)
		{
			this._xMirror = horizontalMirror;
			this._yMirror = verticalMirror;
			return this;
		}

		// Token: 0x06001DDD RID: 7645 RVA: 0x00529750 File Offset: 0x00527950
		public override bool Place(Point origin, StructureMap structures, GenerationProgress progress)
		{
			if (!structures.CanPlace(new Rectangle(origin.X, origin.Y, this._width, this._height), 0))
			{
				return false;
			}
			for (int i = 0; i < this._width; i++)
			{
				for (int j = 0; j < this._height; j++)
				{
					int num = this._xMirror ? (-i) : i;
					int num2 = this._yMirror ? (-j) : j;
					if (this._data[i, j] != -1 && !this._actions[this._data[i, j]].Apply(origin, num + origin.X, num2 + origin.Y, new object[0]))
					{
						return false;
					}
				}
			}
			structures.AddProtectedStructure(new Rectangle(origin.X, origin.Y, this._width, this._height), 0);
			return true;
		}

		// Token: 0x040018A3 RID: 6307
		private int[,] _data;

		// Token: 0x040018A4 RID: 6308
		private int _width;

		// Token: 0x040018A5 RID: 6309
		private int _height;

		// Token: 0x040018A6 RID: 6310
		private GenAction[] _actions;

		// Token: 0x040018A7 RID: 6311
		private bool _xMirror;

		// Token: 0x040018A8 RID: 6312
		private bool _yMirror;
	}
}

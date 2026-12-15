using System;
using Microsoft.Xna.Framework;

namespace Terraria.WorldBuilding
{
	// Token: 0x0200017E RID: 382
	public class SimpleStructure : GenStructure
	{
		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06001981 RID: 6529 RVA: 0x004F4E58 File Offset: 0x004F3058
		public int Width
		{
			get
			{
				return this._width;
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06001982 RID: 6530 RVA: 0x004F4E60 File Offset: 0x004F3060
		public int Height
		{
			get
			{
				return this._height;
			}
		}

		// Token: 0x06001983 RID: 6531 RVA: 0x004F4E68 File Offset: 0x004F3068
		public SimpleStructure(params string[] data)
		{
			this.ReadData(data);
		}

		// Token: 0x06001984 RID: 6532 RVA: 0x004F4E77 File Offset: 0x004F3077
		public SimpleStructure(string data)
		{
			this.ReadData(data.Split(new char[]
			{
				'\n'
			}));
		}

		// Token: 0x06001985 RID: 6533 RVA: 0x004F4E98 File Offset: 0x004F3098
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

		// Token: 0x06001986 RID: 6534 RVA: 0x004F4F2A File Offset: 0x004F312A
		public SimpleStructure SetActions(params GenAction[] actions)
		{
			this._actions = actions;
			return this;
		}

		// Token: 0x06001987 RID: 6535 RVA: 0x004F4F34 File Offset: 0x004F3134
		public SimpleStructure Mirror(bool horizontalMirror, bool verticalMirror)
		{
			this._xMirror = horizontalMirror;
			this._yMirror = verticalMirror;
			return this;
		}

		// Token: 0x06001988 RID: 6536 RVA: 0x004F4F48 File Offset: 0x004F3148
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

		// Token: 0x040015C3 RID: 5571
		private int[,] _data;

		// Token: 0x040015C4 RID: 5572
		private int _width;

		// Token: 0x040015C5 RID: 5573
		private int _height;

		// Token: 0x040015C6 RID: 5574
		private GenAction[] _actions;

		// Token: 0x040015C7 RID: 5575
		private bool _xMirror;

		// Token: 0x040015C8 RID: 5576
		private bool _yMirror;
	}
}

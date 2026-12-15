using System;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;

namespace Terraria.WorldBuilding
{
	// Token: 0x0200015D RID: 349
	public static class ModShapes
	{
		// Token: 0x0200015E RID: 350
		public class All : GenModShape
		{
			// Token: 0x06001909 RID: 6409 RVA: 0x004F39DF File Offset: 0x004F1BDF
			public All(ShapeData data) : base(data)
			{
			}

			// Token: 0x0600190A RID: 6410 RVA: 0x004F39E8 File Offset: 0x004F1BE8
			public override bool Perform(Point origin, GenAction action)
			{
				foreach (Point16 point in this._data.GetData())
				{
					if (!base.UnitApply(action, origin, (int)point.X + origin.X, (int)point.Y + origin.Y, new object[0]) && this._quitOnFail)
					{
						return false;
					}
				}
				return true;
			}
		}

		// Token: 0x0200015F RID: 351
		public class OuterOutline : GenModShape
		{
			// Token: 0x0600190B RID: 6411 RVA: 0x004F3A74 File Offset: 0x004F1C74
			public OuterOutline(ShapeData data, bool useDiagonals = true, bool useInterior = false) : base(data)
			{
				this._useDiagonals = useDiagonals;
				this._useInterior = useInterior;
			}

			// Token: 0x0600190C RID: 6412 RVA: 0x004F3A8C File Offset: 0x004F1C8C
			public override bool Perform(Point origin, GenAction action)
			{
				int num = this._useDiagonals ? 16 : 8;
				foreach (Point16 point in this._data.GetData())
				{
					if (this._useInterior && !base.UnitApply(action, origin, (int)point.X + origin.X, (int)point.Y + origin.Y, new object[0]) && this._quitOnFail)
					{
						return false;
					}
					for (int i = 0; i < num; i += 2)
					{
						if (!this._data.Contains((int)point.X + ModShapes.OuterOutline.POINT_OFFSETS[i], (int)point.Y + ModShapes.OuterOutline.POINT_OFFSETS[i + 1]) && !base.UnitApply(action, origin, origin.X + (int)point.X + ModShapes.OuterOutline.POINT_OFFSETS[i], origin.Y + (int)point.Y + ModShapes.OuterOutline.POINT_OFFSETS[i + 1], new object[0]) && this._quitOnFail)
						{
							return false;
						}
					}
				}
				return true;
			}

			// Token: 0x04001501 RID: 5377
			private static readonly int[] POINT_OFFSETS = new int[]
			{
				1,
				0,
				-1,
				0,
				0,
				1,
				0,
				-1,
				1,
				1,
				1,
				-1,
				-1,
				1,
				-1,
				-1
			};

			// Token: 0x04001502 RID: 5378
			private bool _useDiagonals;

			// Token: 0x04001503 RID: 5379
			private bool _useInterior;
		}

		// Token: 0x02000160 RID: 352
		public class InnerOutline : GenModShape
		{
			// Token: 0x0600190E RID: 6414 RVA: 0x004F3BD9 File Offset: 0x004F1DD9
			public InnerOutline(ShapeData data, bool useDiagonals = true) : base(data)
			{
				this._useDiagonals = useDiagonals;
			}

			// Token: 0x0600190F RID: 6415 RVA: 0x004F3BEC File Offset: 0x004F1DEC
			public override bool Perform(Point origin, GenAction action)
			{
				int num = this._useDiagonals ? 16 : 8;
				foreach (Point16 point in this._data.GetData())
				{
					bool flag = false;
					for (int i = 0; i < num; i += 2)
					{
						if (!this._data.Contains((int)point.X + ModShapes.InnerOutline.POINT_OFFSETS[i], (int)point.Y + ModShapes.InnerOutline.POINT_OFFSETS[i + 1]))
						{
							flag = true;
							break;
						}
					}
					if (flag && !base.UnitApply(action, origin, (int)point.X + origin.X, (int)point.Y + origin.Y, new object[0]) && this._quitOnFail)
					{
						return false;
					}
				}
				return true;
			}

			// Token: 0x04001504 RID: 5380
			private static readonly int[] POINT_OFFSETS = new int[]
			{
				1,
				0,
				-1,
				0,
				0,
				1,
				0,
				-1,
				1,
				1,
				1,
				-1,
				-1,
				1,
				-1,
				-1
			};

			// Token: 0x04001505 RID: 5381
			private bool _useDiagonals;
		}
	}
}

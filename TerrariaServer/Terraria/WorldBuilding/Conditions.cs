using System;

namespace Terraria.WorldBuilding
{
	// Token: 0x02000136 RID: 310
	public static class Conditions
	{
		// Token: 0x02000137 RID: 311
		public class IsTile : GenCondition
		{
			// Token: 0x060018AF RID: 6319 RVA: 0x004F2C44 File Offset: 0x004F0E44
			public IsTile(params ushort[] types)
			{
				this._types = types;
			}

			// Token: 0x060018B0 RID: 6320 RVA: 0x004F2C54 File Offset: 0x004F0E54
			protected override bool CheckValidity(int x, int y)
			{
				if (!WorldGen.InWorld(x, y, 0))
				{
					return false;
				}
				if (GenBase._tiles[x, y].active())
				{
					for (int i = 0; i < this._types.Length; i++)
					{
						if (GenBase._tiles[x, y].type == this._types[i])
						{
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x040014CE RID: 5326
			private ushort[] _types;
		}

		// Token: 0x02000138 RID: 312
		public class Continue : GenCondition
		{
			// Token: 0x060018B1 RID: 6321 RVA: 0x001D13AB File Offset: 0x001CF5AB
			protected override bool CheckValidity(int x, int y)
			{
				return false;
			}
		}

		// Token: 0x02000139 RID: 313
		public class BoolCheck : GenCondition
		{
			// Token: 0x060018B3 RID: 6323 RVA: 0x004F2CB9 File Offset: 0x004F0EB9
			public BoolCheck(bool theBool)
			{
				this._theBool = theBool;
			}

			// Token: 0x060018B4 RID: 6324 RVA: 0x004F2CC8 File Offset: 0x004F0EC8
			protected override bool CheckValidity(int x, int y)
			{
				return this._theBool;
			}

			// Token: 0x040014CF RID: 5327
			private bool _theBool;
		}

		// Token: 0x0200013A RID: 314
		public class MysticSnake : GenCondition
		{
			// Token: 0x060018B5 RID: 6325 RVA: 0x004F2CD0 File Offset: 0x004F0ED0
			protected override bool CheckValidity(int x, int y)
			{
				return GenBase._tiles[x, y].active() && !Main.tileCut[(int)GenBase._tiles[x, y].type] && GenBase._tiles[x, y].type != 504;
			}
		}

		// Token: 0x0200013B RID: 315
		public class InWorld : GenCondition
		{
			// Token: 0x060018B7 RID: 6327 RVA: 0x004F2D26 File Offset: 0x004F0F26
			public InWorld(int fluff)
			{
				this._fluff = fluff;
			}

			// Token: 0x060018B8 RID: 6328 RVA: 0x004F2D35 File Offset: 0x004F0F35
			protected override bool CheckValidity(int x, int y)
			{
				return WorldGen.InWorld(x, y, this._fluff);
			}

			// Token: 0x040014D0 RID: 5328
			private int _fluff;
		}

		// Token: 0x0200013C RID: 316
		public class IsSolid : GenCondition
		{
			// Token: 0x060018B9 RID: 6329 RVA: 0x004F2D44 File Offset: 0x004F0F44
			protected override bool CheckValidity(int x, int y)
			{
				return WorldGen.InWorld(x, y, 10) && GenBase._tiles[x, y].active() && Main.tileSolid[(int)GenBase._tiles[x, y].type];
			}
		}

		// Token: 0x0200013D RID: 317
		public class HasLava : GenCondition
		{
			// Token: 0x060018BB RID: 6331 RVA: 0x004F2D7F File Offset: 0x004F0F7F
			protected override bool CheckValidity(int x, int y)
			{
				return GenBase._tiles[x, y].liquid > 0 && GenBase._tiles[x, y].liquidType() == 1;
			}
		}

		// Token: 0x0200013E RID: 318
		public class NotNull : GenCondition
		{
			// Token: 0x060018BD RID: 6333 RVA: 0x004F2DAB File Offset: 0x004F0FAB
			protected override bool CheckValidity(int x, int y)
			{
				return GenBase._tiles[x, y] != null;
			}
		}
	}
}

using System;

namespace Terraria.WorldBuilding
{
	// Token: 0x02000198 RID: 408
	public static class Conditions
	{
		// Token: 0x02000199 RID: 409
		public class IsTile : GenCondition
		{
			// Token: 0x06001D11 RID: 7441 RVA: 0x005275A0 File Offset: 0x005257A0
			public IsTile(params ushort[] types)
			{
				this._types = types;
			}

			// Token: 0x06001D12 RID: 7442 RVA: 0x005275B0 File Offset: 0x005257B0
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

			// Token: 0x040017B3 RID: 6067
			private ushort[] _types;
		}

		// Token: 0x0200019A RID: 410
		public class Continue : GenCondition
		{
			// Token: 0x06001D13 RID: 7443 RVA: 0x001EA4A7 File Offset: 0x001E86A7
			protected override bool CheckValidity(int x, int y)
			{
				return false;
			}
		}

		// Token: 0x0200019B RID: 411
		public class BoolCheck : GenCondition
		{
			// Token: 0x06001D15 RID: 7445 RVA: 0x00527615 File Offset: 0x00525815
			public BoolCheck(bool theBool)
			{
				this._theBool = theBool;
			}

			// Token: 0x06001D16 RID: 7446 RVA: 0x00527624 File Offset: 0x00525824
			protected override bool CheckValidity(int x, int y)
			{
				return this._theBool;
			}

			// Token: 0x040017B4 RID: 6068
			private bool _theBool;
		}

		// Token: 0x0200019C RID: 412
		public class MysticSnake : GenCondition
		{
			// Token: 0x06001D17 RID: 7447 RVA: 0x0052762C File Offset: 0x0052582C
			protected override bool CheckValidity(int x, int y)
			{
				return GenBase._tiles[x, y].active() && !Main.tileCut[(int)GenBase._tiles[x, y].type] && GenBase._tiles[x, y].type != 504;
			}
		}

		// Token: 0x0200019D RID: 413
		public class InWorld : GenCondition
		{
			// Token: 0x06001D19 RID: 7449 RVA: 0x00527682 File Offset: 0x00525882
			public InWorld(int fluff)
			{
				this._fluff = fluff;
			}

			// Token: 0x06001D1A RID: 7450 RVA: 0x00527691 File Offset: 0x00525891
			protected override bool CheckValidity(int x, int y)
			{
				return WorldGen.InWorld(x, y, this._fluff);
			}

			// Token: 0x040017B5 RID: 6069
			private int _fluff;
		}

		// Token: 0x0200019E RID: 414
		public class IsSolid : GenCondition
		{
			// Token: 0x06001D1B RID: 7451 RVA: 0x005276A0 File Offset: 0x005258A0
			protected override bool CheckValidity(int x, int y)
			{
				return WorldGen.InWorld(x, y, 10) && GenBase._tiles[x, y].active() && Main.tileSolid[(int)GenBase._tiles[x, y].type];
			}
		}

		// Token: 0x0200019F RID: 415
		public class HasLava : GenCondition
		{
			// Token: 0x06001D1D RID: 7453 RVA: 0x005276DB File Offset: 0x005258DB
			protected override bool CheckValidity(int x, int y)
			{
				return GenBase._tiles[x, y].liquid > 0 && GenBase._tiles[x, y].liquidType() == 1;
			}
		}

		// Token: 0x020001A0 RID: 416
		public class NotNull : GenCondition
		{
			// Token: 0x06001D1F RID: 7455 RVA: 0x00527707 File Offset: 0x00525907
			protected override bool CheckValidity(int x, int y)
			{
				return GenBase._tiles[x, y] != null;
			}
		}
	}
}

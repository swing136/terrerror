using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000A7C RID: 2684
	public class BackgroundVariant
	{
		// Token: 0x170005BA RID: 1466
		// (get) Token: 0x06004F42 RID: 20290 RVA: 0x006D5827 File Offset: 0x006D3A27
		public int[] Backgrounds
		{
			get
			{
				return this._backgrounds;
			}
		}

		// Token: 0x06004F43 RID: 20291 RVA: 0x006D582F File Offset: 0x006D3A2F
		public void Set(int far, int middle, int near)
		{
			this._backgrounds[0] = far;
			this._backgrounds[1] = middle;
			this._backgrounds[2] = near;
		}

		// Token: 0x06004F44 RID: 20292 RVA: 0x006D584C File Offset: 0x006D3A4C
		public void Clear()
		{
			this.Set(-1, -1, -1);
		}

		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x06004F45 RID: 20293 RVA: 0x006D5857 File Offset: 0x006D3A57
		public bool HasAny
		{
			get
			{
				return this._backgrounds[0] != -1 || this._backgrounds[1] != -1 || this._backgrounds[2] != -1;
			}
		}

		// Token: 0x0400768F RID: 30351
		private readonly int[] _backgrounds = new int[]
		{
			-1,
			-1,
			-1
		};
	}
}

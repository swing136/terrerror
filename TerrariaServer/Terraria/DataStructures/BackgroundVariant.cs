using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000A70 RID: 2672
	public class BackgroundVariant
	{
		// Token: 0x170005B2 RID: 1458
		// (get) Token: 0x06004EE3 RID: 20195 RVA: 0x006D290A File Offset: 0x006D0B0A
		public int[] Backgrounds
		{
			get
			{
				return this._backgrounds;
			}
		}

		// Token: 0x06004EE4 RID: 20196 RVA: 0x006D2912 File Offset: 0x006D0B12
		public void Set(int far, int middle, int near)
		{
			this._backgrounds[0] = far;
			this._backgrounds[1] = middle;
			this._backgrounds[2] = near;
		}

		// Token: 0x06004EE5 RID: 20197 RVA: 0x006D292F File Offset: 0x006D0B2F
		public void Clear()
		{
			this.Set(-1, -1, -1);
		}

		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x06004EE6 RID: 20198 RVA: 0x006D293A File Offset: 0x006D0B3A
		public bool HasAny
		{
			get
			{
				return this._backgrounds[0] != -1 || this._backgrounds[1] != -1 || this._backgrounds[2] != -1;
			}
		}

		// Token: 0x0400765C RID: 30300
		private readonly int[] _backgrounds = new int[]
		{
			-1,
			-1,
			-1
		};
	}
}

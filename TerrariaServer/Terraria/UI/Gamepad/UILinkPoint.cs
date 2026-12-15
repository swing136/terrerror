using System;
using Microsoft.Xna.Framework;

namespace Terraria.UI.Gamepad
{
	// Token: 0x0200024D RID: 589
	public class UILinkPoint
	{
		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06001EE1 RID: 7905 RVA: 0x0052145C File Offset: 0x0051F65C
		// (set) Token: 0x06001EE2 RID: 7906 RVA: 0x00521464 File Offset: 0x0051F664
		public int Page { get; private set; }

		// Token: 0x06001EE3 RID: 7907 RVA: 0x0052146D File Offset: 0x0051F66D
		public UILinkPoint(int id, bool enabled, int left, int right, int up, int down)
		{
			this.ID = id;
			this.Enabled = enabled;
			this.Left = left;
			this.Right = right;
			this.Up = up;
			this.Down = down;
		}

		// Token: 0x06001EE4 RID: 7908 RVA: 0x005214A2 File Offset: 0x0051F6A2
		public void SetPage(int page)
		{
			this.Page = page;
		}

		// Token: 0x06001EE5 RID: 7909 RVA: 0x005214AB File Offset: 0x0051F6AB
		public void Unlink()
		{
			this.Left = -3;
			this.Right = -4;
			this.Up = -1;
			this.Down = -2;
		}

		// Token: 0x06001EE6 RID: 7910 RVA: 0x005214CC File Offset: 0x0051F6CC
		public void SetLinks(int left = -3, int right = -4, int up = -1, int down = -2)
		{
			this.Left = left;
			this.Right = right;
			this.Up = up;
			this.Down = down;
		}

		// Token: 0x1400002A RID: 42
		// (add) Token: 0x06001EE7 RID: 7911 RVA: 0x005214EC File Offset: 0x0051F6EC
		// (remove) Token: 0x06001EE8 RID: 7912 RVA: 0x00521524 File Offset: 0x0051F724
		public event Func<string> OnSpecialInteracts;

		// Token: 0x06001EE9 RID: 7913 RVA: 0x00521559 File Offset: 0x0051F759
		public string SpecialInteractions()
		{
			if (this.OnSpecialInteracts != null)
			{
				return this.OnSpecialInteracts();
			}
			return string.Empty;
		}

		// Token: 0x04001A1B RID: 6683
		public int ID;

		// Token: 0x04001A1D RID: 6685
		public bool Enabled;

		// Token: 0x04001A1E RID: 6686
		public Vector2 Position;

		// Token: 0x04001A1F RID: 6687
		public int Left;

		// Token: 0x04001A20 RID: 6688
		public int Right;

		// Token: 0x04001A21 RID: 6689
		public int Up;

		// Token: 0x04001A22 RID: 6690
		public int Down;
	}
}

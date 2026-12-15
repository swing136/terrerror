using System;
using Microsoft.Xna.Framework;

namespace Terraria.UI.Gamepad
{
	// Token: 0x020002A0 RID: 672
	public class UILinkPoint
	{
		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06002295 RID: 8853 RVA: 0x00548BA0 File Offset: 0x00546DA0
		// (set) Token: 0x06002296 RID: 8854 RVA: 0x00548BA8 File Offset: 0x00546DA8
		public int Page { get; private set; }

		// Token: 0x06002297 RID: 8855 RVA: 0x00548BB1 File Offset: 0x00546DB1
		public UILinkPoint(int id, bool enabled, int left, int right, int up, int down)
		{
			this.ID = id;
			this.Enabled = enabled;
			this.Left = left;
			this.Right = right;
			this.Up = up;
			this.Down = down;
		}

		// Token: 0x06002298 RID: 8856 RVA: 0x00548BE6 File Offset: 0x00546DE6
		public void SetPage(int page)
		{
			this.Page = page;
		}

		// Token: 0x06002299 RID: 8857 RVA: 0x00548BEF File Offset: 0x00546DEF
		public void Unlink()
		{
			this.Left = -3;
			this.Right = -4;
			this.Up = -1;
			this.Down = -2;
		}

		// Token: 0x0600229A RID: 8858 RVA: 0x00548C10 File Offset: 0x00546E10
		public void SetLinks(int left = -3, int right = -4, int up = -1, int down = -2)
		{
			this.Left = left;
			this.Right = right;
			this.Up = up;
			this.Down = down;
		}

		// Token: 0x14000033 RID: 51
		// (add) Token: 0x0600229B RID: 8859 RVA: 0x00548C30 File Offset: 0x00546E30
		// (remove) Token: 0x0600229C RID: 8860 RVA: 0x00548C68 File Offset: 0x00546E68
		public event Func<string> OnSpecialInteracts;

		// Token: 0x0600229D RID: 8861 RVA: 0x00548C9D File Offset: 0x00546E9D
		public string SpecialInteractions()
		{
			if (this.OnSpecialInteracts != null)
			{
				return this.OnSpecialInteracts();
			}
			return string.Empty;
		}

		// Token: 0x04001C8E RID: 7310
		public int ID;

		// Token: 0x04001C90 RID: 7312
		public bool Enabled;

		// Token: 0x04001C91 RID: 7313
		public Vector2 Position;

		// Token: 0x04001C92 RID: 7314
		public int Left;

		// Token: 0x04001C93 RID: 7315
		public int Right;

		// Token: 0x04001C94 RID: 7316
		public int Up;

		// Token: 0x04001C95 RID: 7317
		public int Down;
	}
}

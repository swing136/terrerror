using System;
using System.Windows.Forms;

namespace Terraria.Utilities
{
	// Token: 0x020001A7 RID: 423
	public static class MessageBox
	{
		// Token: 0x06001A96 RID: 6806 RVA: 0x004F9131 File Offset: 0x004F7331
		public static DialogResult Show(string message, string title, MessageBoxButtons buttons = MessageBoxButtons.OK, MessageBoxIcon icon = MessageBoxIcon.None)
		{
			return (DialogResult)MessageBox.Show(message, title, (MessageBoxButtons)buttons, (MessageBoxIcon)icon);
		}
	}
}

using System;
using System.Windows.Forms;

namespace Terraria.Utilities
{
	// Token: 0x020001FA RID: 506
	public static class MessageBox
	{
		// Token: 0x06001E86 RID: 7814 RVA: 0x0052C81F File Offset: 0x0052AA1F
		public static DialogResult Show(string message, string title, MessageBoxButtons buttons = MessageBoxButtons.OK, MessageBoxIcon icon = MessageBoxIcon.None)
		{
			return (DialogResult)MessageBox.Show(message, title, (MessageBoxButtons)buttons, (MessageBoxIcon)icon);
		}
	}
}

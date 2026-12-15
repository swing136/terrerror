using System;
using System.Windows.Threading;

namespace Terraria.Social.WeGame
{
	// Token: 0x020002CD RID: 717
	public class CurrentThreadRunner
	{
		// Token: 0x060022D9 RID: 8921 RVA: 0x0052FB54 File Offset: 0x0052DD54
		public CurrentThreadRunner()
		{
			this._dsipatcher = Dispatcher.CurrentDispatcher;
		}

		// Token: 0x060022DA RID: 8922 RVA: 0x0052FB67 File Offset: 0x0052DD67
		public void Run(Action f)
		{
			this._dsipatcher.BeginInvoke(f, new object[0]);
		}

		// Token: 0x04001CD0 RID: 7376
		private Dispatcher _dsipatcher;
	}
}

using System;
using System.Windows.Threading;

namespace Terraria.Social.WeGame
{
	// Token: 0x02000320 RID: 800
	public class CurrentThreadRunner
	{
		// Token: 0x0600268D RID: 9869 RVA: 0x00557218 File Offset: 0x00555418
		public CurrentThreadRunner()
		{
			this._dsipatcher = Dispatcher.CurrentDispatcher;
		}

		// Token: 0x0600268E RID: 9870 RVA: 0x0055722B File Offset: 0x0055542B
		public void Run(Action f)
		{
			this._dsipatcher.BeginInvoke(f, new object[0]);
		}

		// Token: 0x04001F43 RID: 8003
		private Dispatcher _dsipatcher;
	}
}

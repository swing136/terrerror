using System;
using System.Threading.Tasks;

namespace Terraria.Social.WeGame
{
	// Token: 0x020002CE RID: 718
	public class AsyncTaskHelper
	{
		// Token: 0x060022DB RID: 8923 RVA: 0x0052FB7C File Offset: 0x0052DD7C
		private AsyncTaskHelper()
		{
			this._currentThreadRunner = new CurrentThreadRunner();
		}

		// Token: 0x060022DC RID: 8924 RVA: 0x0052FB90 File Offset: 0x0052DD90
		public void RunAsyncTaskAndReply(Action task, Action replay)
		{
			Task.Factory.StartNew(delegate()
			{
				task();
				this._currentThreadRunner.Run(replay);
			});
		}

		// Token: 0x060022DD RID: 8925 RVA: 0x0052FBCF File Offset: 0x0052DDCF
		public void RunAsyncTask(Action task)
		{
			Task.Factory.StartNew(task);
		}

		// Token: 0x04001CD1 RID: 7377
		private CurrentThreadRunner _currentThreadRunner;
	}
}

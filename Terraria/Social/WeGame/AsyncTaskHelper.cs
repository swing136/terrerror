using System;
using System.Threading.Tasks;

namespace Terraria.Social.WeGame
{
	// Token: 0x02000321 RID: 801
	public class AsyncTaskHelper
	{
		// Token: 0x0600268F RID: 9871 RVA: 0x00557240 File Offset: 0x00555440
		private AsyncTaskHelper()
		{
			this._currentThreadRunner = new CurrentThreadRunner();
		}

		// Token: 0x06002690 RID: 9872 RVA: 0x00557254 File Offset: 0x00555454
		public void RunAsyncTaskAndReply(Action task, Action replay)
		{
			Task.Factory.StartNew(delegate()
			{
				task();
				this._currentThreadRunner.Run(replay);
			});
		}

		// Token: 0x06002691 RID: 9873 RVA: 0x00557293 File Offset: 0x00555493
		public void RunAsyncTask(Action task)
		{
			Task.Factory.StartNew(task);
		}

		// Token: 0x04001F44 RID: 8004
		private CurrentThreadRunner _currentThreadRunner;
	}
}

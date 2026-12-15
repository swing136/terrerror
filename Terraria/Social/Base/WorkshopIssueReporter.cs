using System;
using System.Collections.Generic;
using Terraria.DataStructures;
using Terraria.Localization;

namespace Terraria.Social.Base
{
	// Token: 0x02000367 RID: 871
	public class WorkshopIssueReporter : IProvideReports
	{
		// Token: 0x14000043 RID: 67
		// (add) Token: 0x06002819 RID: 10265 RVA: 0x0055C2E4 File Offset: 0x0055A4E4
		// (remove) Token: 0x0600281A RID: 10266 RVA: 0x0055C31C File Offset: 0x0055A51C
		public event Action OnNeedToOpenUI;

		// Token: 0x14000044 RID: 68
		// (add) Token: 0x0600281B RID: 10267 RVA: 0x0055C354 File Offset: 0x0055A554
		// (remove) Token: 0x0600281C RID: 10268 RVA: 0x0055C38C File Offset: 0x0055A58C
		public event Action OnNeedToNotifyUI;

		// Token: 0x0600281D RID: 10269 RVA: 0x0055C3C4 File Offset: 0x0055A5C4
		private void AddReport(string reportText)
		{
			IssueReport item = new IssueReport(reportText);
			this._reports.Add(item);
			while (this._reports.Count > this._maxReports)
			{
				this._reports.RemoveAt(0);
			}
		}

		// Token: 0x0600281E RID: 10270 RVA: 0x0055C405 File Offset: 0x0055A605
		public List<IssueReport> GetReports()
		{
			return this._reports;
		}

		// Token: 0x0600281F RID: 10271 RVA: 0x0055C40D File Offset: 0x0055A60D
		private void OpenReportsScreen()
		{
			if (this.OnNeedToOpenUI != null)
			{
				this.OnNeedToOpenUI();
			}
		}

		// Token: 0x06002820 RID: 10272 RVA: 0x0055C422 File Offset: 0x0055A622
		private void NotifyReportsScreen()
		{
			if (this.OnNeedToNotifyUI != null)
			{
				this.OnNeedToNotifyUI();
			}
		}

		// Token: 0x06002821 RID: 10273 RVA: 0x0055C438 File Offset: 0x0055A638
		public void ReportInstantUploadProblem(string textKey)
		{
			string textValue = Language.GetTextValue(textKey);
			this.AddReport(textValue);
			this.OpenReportsScreen();
		}

		// Token: 0x06002822 RID: 10274 RVA: 0x0055C45C File Offset: 0x0055A65C
		public void ReportInstantUploadProblem(string textKey, object subs)
		{
			string textValueWith = Language.GetTextValueWith(textKey, subs);
			this.AddReport(textValueWith);
			this.OpenReportsScreen();
		}

		// Token: 0x06002823 RID: 10275 RVA: 0x0055C480 File Offset: 0x0055A680
		public void ReportDelayedUploadProblem(string textKey)
		{
			string textValue = Language.GetTextValue(textKey);
			this.AddReport(textValue);
			this.NotifyReportsScreen();
		}

		// Token: 0x06002824 RID: 10276 RVA: 0x0055C4A4 File Offset: 0x0055A6A4
		public void ReportDelayedUploadProblem(string textKey, object subs)
		{
			string textValueWith = Language.GetTextValueWith(textKey, subs);
			this.AddReport(textValueWith);
			this.NotifyReportsScreen();
		}

		// Token: 0x06002825 RID: 10277 RVA: 0x0055C4C8 File Offset: 0x0055A6C8
		public void ReportDownloadProblem(string textKey, string path, Exception exception)
		{
			object obj = new
			{
				FilePath = path,
				Reason = exception.ToString()
			};
			string textValueWith = Language.GetTextValueWith(textKey, obj);
			this.AddReport(textValueWith);
			this.NotifyReportsScreen();
		}

		// Token: 0x06002826 RID: 10278 RVA: 0x0055C4F8 File Offset: 0x0055A6F8
		public void ReportManifestCreationProblem(string textKey, Exception exception)
		{
			object obj = new
			{
				Reason = exception.ToString()
			};
			string textValueWith = Language.GetTextValueWith(textKey, obj);
			this.AddReport(textValueWith);
			this.NotifyReportsScreen();
		}

		// Token: 0x0400201C RID: 8220
		private int _maxReports = 1000;

		// Token: 0x0400201D RID: 8221
		private List<IssueReport> _reports = new List<IssueReport>();
	}
}

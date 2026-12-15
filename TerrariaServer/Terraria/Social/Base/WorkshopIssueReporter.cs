using System;
using System.Collections.Generic;
using Terraria.DataStructures;
using Terraria.Localization;

namespace Terraria.Social.Base
{
	// Token: 0x02000316 RID: 790
	public class WorkshopIssueReporter : IProvideReports
	{
		// Token: 0x1400003A RID: 58
		// (add) Token: 0x0600246E RID: 9326 RVA: 0x00534C64 File Offset: 0x00532E64
		// (remove) Token: 0x0600246F RID: 9327 RVA: 0x00534C9C File Offset: 0x00532E9C
		public event Action OnNeedToOpenUI;

		// Token: 0x1400003B RID: 59
		// (add) Token: 0x06002470 RID: 9328 RVA: 0x00534CD4 File Offset: 0x00532ED4
		// (remove) Token: 0x06002471 RID: 9329 RVA: 0x00534D0C File Offset: 0x00532F0C
		public event Action OnNeedToNotifyUI;

		// Token: 0x06002472 RID: 9330 RVA: 0x00534D44 File Offset: 0x00532F44
		private void AddReport(string reportText)
		{
			IssueReport item = new IssueReport(reportText);
			this._reports.Add(item);
			while (this._reports.Count > this._maxReports)
			{
				this._reports.RemoveAt(0);
			}
		}

		// Token: 0x06002473 RID: 9331 RVA: 0x00534D85 File Offset: 0x00532F85
		public List<IssueReport> GetReports()
		{
			return this._reports;
		}

		// Token: 0x06002474 RID: 9332 RVA: 0x00534D8D File Offset: 0x00532F8D
		private void OpenReportsScreen()
		{
			if (this.OnNeedToOpenUI != null)
			{
				this.OnNeedToOpenUI();
			}
		}

		// Token: 0x06002475 RID: 9333 RVA: 0x00534DA2 File Offset: 0x00532FA2
		private void NotifyReportsScreen()
		{
			if (this.OnNeedToNotifyUI != null)
			{
				this.OnNeedToNotifyUI();
			}
		}

		// Token: 0x06002476 RID: 9334 RVA: 0x00534DB8 File Offset: 0x00532FB8
		public void ReportInstantUploadProblem(string textKey)
		{
			string textValue = Language.GetTextValue(textKey);
			this.AddReport(textValue);
			this.OpenReportsScreen();
		}

		// Token: 0x06002477 RID: 9335 RVA: 0x00534DDC File Offset: 0x00532FDC
		public void ReportInstantUploadProblem(string textKey, object subs)
		{
			string textValueWith = Language.GetTextValueWith(textKey, subs);
			this.AddReport(textValueWith);
			this.OpenReportsScreen();
		}

		// Token: 0x06002478 RID: 9336 RVA: 0x00534E00 File Offset: 0x00533000
		public void ReportDelayedUploadProblem(string textKey)
		{
			string textValue = Language.GetTextValue(textKey);
			this.AddReport(textValue);
			this.NotifyReportsScreen();
		}

		// Token: 0x06002479 RID: 9337 RVA: 0x00534E24 File Offset: 0x00533024
		public void ReportDelayedUploadProblem(string textKey, object subs)
		{
			string textValueWith = Language.GetTextValueWith(textKey, subs);
			this.AddReport(textValueWith);
			this.NotifyReportsScreen();
		}

		// Token: 0x0600247A RID: 9338 RVA: 0x00534E48 File Offset: 0x00533048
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

		// Token: 0x0600247B RID: 9339 RVA: 0x00534E78 File Offset: 0x00533078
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

		// Token: 0x04001DAB RID: 7595
		private int _maxReports = 1000;

		// Token: 0x04001DAC RID: 7596
		private List<IssueReport> _reports = new List<IssueReport>();
	}
}

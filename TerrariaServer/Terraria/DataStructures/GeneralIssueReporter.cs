using System;
using System.Collections.Generic;

namespace Terraria.DataStructures
{
	// Token: 0x02000A80 RID: 2688
	public class GeneralIssueReporter : IProvideReports
	{
		// Token: 0x06004F0D RID: 20237 RVA: 0x006D3278 File Offset: 0x006D1478
		public void AddReport(string textToShow)
		{
			this._reports.Add(new IssueReport(textToShow));
		}

		// Token: 0x06004F0E RID: 20238 RVA: 0x006D328B File Offset: 0x006D148B
		public List<IssueReport> GetReports()
		{
			return this._reports;
		}

		// Token: 0x04007684 RID: 30340
		private List<IssueReport> _reports = new List<IssueReport>();
	}
}

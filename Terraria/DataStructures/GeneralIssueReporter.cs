using System;
using System.Collections.Generic;

namespace Terraria.DataStructures
{
	// Token: 0x02000A8F RID: 2703
	public class GeneralIssueReporter : IProvideReports
	{
		// Token: 0x06004F71 RID: 20337 RVA: 0x006D62DD File Offset: 0x006D44DD
		public void AddReport(string textToShow)
		{
			this._reports.Add(new IssueReport(textToShow));
		}

		// Token: 0x06004F72 RID: 20338 RVA: 0x006D62F0 File Offset: 0x006D44F0
		public List<IssueReport> GetReports()
		{
			return this._reports;
		}

		// Token: 0x040076BB RID: 30395
		private List<IssueReport> _reports = new List<IssueReport>();
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Terraria.Testing.ChatCommands
{
	// Token: 0x02000306 RID: 774
	public class ArgumentListResult : IEnumerable<string>, IEnumerable
	{
		// Token: 0x1700035B RID: 859
		// (get) Token: 0x060025A0 RID: 9632 RVA: 0x00554292 File Offset: 0x00552492
		public int Count
		{
			get
			{
				return this._results.Count;
			}
		}

		// Token: 0x1700035C RID: 860
		public string this[int index]
		{
			get
			{
				return this._results[index];
			}
		}

		// Token: 0x060025A2 RID: 9634 RVA: 0x005542AD File Offset: 0x005524AD
		public ArgumentListResult(IEnumerable<string> results)
		{
			this._results = results.ToList<string>();
			this.IsValid = true;
		}

		// Token: 0x060025A3 RID: 9635 RVA: 0x005542C8 File Offset: 0x005524C8
		private ArgumentListResult(bool isValid)
		{
			this._results = new List<string>();
			this.IsValid = isValid;
		}

		// Token: 0x060025A4 RID: 9636 RVA: 0x005542E2 File Offset: 0x005524E2
		public IEnumerator<string> GetEnumerator()
		{
			return this._results.GetEnumerator();
		}

		// Token: 0x060025A5 RID: 9637 RVA: 0x005542F4 File Offset: 0x005524F4
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x04001EDD RID: 7901
		public static readonly ArgumentListResult Empty = new ArgumentListResult(true);

		// Token: 0x04001EDE RID: 7902
		public static readonly ArgumentListResult Invalid = new ArgumentListResult(false);

		// Token: 0x04001EDF RID: 7903
		public readonly bool IsValid;

		// Token: 0x04001EE0 RID: 7904
		private readonly List<string> _results;
	}
}

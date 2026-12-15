using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Terraria.Testing.ChatCommands
{
	// Token: 0x020002AE RID: 686
	public class ArgumentListResult : IEnumerable<string>, IEnumerable
	{
		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06002197 RID: 8599 RVA: 0x0052B84E File Offset: 0x00529A4E
		public int Count
		{
			get
			{
				return this._results.Count;
			}
		}

		// Token: 0x170002D1 RID: 721
		public string this[int index]
		{
			get
			{
				return this._results[index];
			}
		}

		// Token: 0x06002199 RID: 8601 RVA: 0x0052B869 File Offset: 0x00529A69
		public ArgumentListResult(IEnumerable<string> results)
		{
			this._results = results.ToList<string>();
			this.IsValid = true;
		}

		// Token: 0x0600219A RID: 8602 RVA: 0x0052B884 File Offset: 0x00529A84
		private ArgumentListResult(bool isValid)
		{
			this._results = new List<string>();
			this.IsValid = isValid;
		}

		// Token: 0x0600219B RID: 8603 RVA: 0x0052B89E File Offset: 0x00529A9E
		public IEnumerator<string> GetEnumerator()
		{
			return this._results.GetEnumerator();
		}

		// Token: 0x0600219C RID: 8604 RVA: 0x0052B8B0 File Offset: 0x00529AB0
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x04001C58 RID: 7256
		public static readonly ArgumentListResult Empty = new ArgumentListResult(true);

		// Token: 0x04001C59 RID: 7257
		public static readonly ArgumentListResult Invalid = new ArgumentListResult(false);

		// Token: 0x04001C5A RID: 7258
		public readonly bool IsValid;

		// Token: 0x04001C5B RID: 7259
		private readonly List<string> _results;
	}
}

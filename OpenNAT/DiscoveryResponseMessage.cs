using System;
using System.Collections.Generic;
using System.Linq;

namespace Open.Nat
{
	// Token: 0x02000019 RID: 25
	internal class DiscoveryResponseMessage
	{
		// Token: 0x06000098 RID: 152 RVA: 0x00003DF4 File Offset: 0x00001FF4
		public DiscoveryResponseMessage(string message)
		{
			var source = from h in message.Split(new string[]
			{
				"\r\n"
			}, StringSplitOptions.RemoveEmptyEntries).Skip(1)
			let c = h.Split(new char[]
			{
				':'
			})
			let key = c[0]
			let value = (c.Length > 1) ? string.Join(":", c.Skip(1).ToArray<string>()) : string.Empty
			select new
			{
				Key = key,
				Value = value.Trim()
			};
			this._headers = source.ToDictionary(x => x.Key.ToUpperInvariant(), x => x.Value);
		}

		// Token: 0x17000022 RID: 34
		public string this[string key]
		{
			get
			{
				return this._headers[key.ToUpperInvariant()];
			}
		}

		// Token: 0x04000049 RID: 73
		private readonly IDictionary<string, string> _headers;
	}
}

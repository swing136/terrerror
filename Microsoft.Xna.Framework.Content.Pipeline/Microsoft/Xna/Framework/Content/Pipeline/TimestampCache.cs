using System;
using System.Collections.Generic;
using System.IO;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x020001B8 RID: 440
	[Serializable]
	internal class TimestampCache
	{
		// Token: 0x06000979 RID: 2425 RVA: 0x0002E214 File Offset: 0x0002D614
		public DateTime GetTimestamp(string filename)
		{
			DateTime timestamp;
			if (!this.timestampCache.TryGetValue(filename, out timestamp))
			{
				timestamp = PathUtils.GetTimestamp(filename);
				this.timestampCache.Add(filename, timestamp);
			}
			return timestamp;
		}

		// Token: 0x0600097A RID: 2426 RVA: 0x0002E248 File Offset: 0x0002D648
		public bool FileExists(string filename)
		{
			bool flag;
			if (!this.existsCache.TryGetValue(filename, out flag))
			{
				flag = File.Exists(filename);
				this.existsCache.Add(filename, flag);
			}
			return flag;
		}

		// Token: 0x0600097B RID: 2427 RVA: 0x0002E27C File Offset: 0x0002D67C
		public void Remove(string filename)
		{
			this.timestampCache.Remove(filename);
			this.existsCache.Remove(filename);
		}

		// Token: 0x040003E0 RID: 992
		private Dictionary<string, DateTime> timestampCache = new Dictionary<string, DateTime>();

		// Token: 0x040003E1 RID: 993
		private Dictionary<string, bool> existsCache = new Dictionary<string, bool>();
	}
}

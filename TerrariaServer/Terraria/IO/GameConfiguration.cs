using System;
using Newtonsoft.Json.Linq;

namespace Terraria.IO
{
	// Token: 0x02000332 RID: 818
	public class GameConfiguration
	{
		// Token: 0x06002582 RID: 9602 RVA: 0x00536E90 File Offset: 0x00535090
		public GameConfiguration(JObject configurationRoot)
		{
			this._root = configurationRoot;
		}

		// Token: 0x06002583 RID: 9603 RVA: 0x00536E9F File Offset: 0x0053509F
		public T Get<T>(string entry)
		{
			return this._root[entry].ToObject<T>();
		}

		// Token: 0x04001DFF RID: 7679
		private readonly JObject _root;
	}
}

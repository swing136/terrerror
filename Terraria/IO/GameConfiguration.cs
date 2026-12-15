using System;
using Newtonsoft.Json.Linq;

namespace Terraria.IO
{
	// Token: 0x02000121 RID: 289
	public class GameConfiguration
	{
		// Token: 0x06001975 RID: 6517 RVA: 0x00500C1F File Offset: 0x004FEE1F
		public GameConfiguration(JObject configurationRoot)
		{
			this._root = configurationRoot;
		}

		// Token: 0x06001976 RID: 6518 RVA: 0x00500C2E File Offset: 0x004FEE2E
		public T Get<T>(string entry)
		{
			return this._root[entry].ToObject<T>();
		}

		// Token: 0x04001565 RID: 5477
		private readonly JObject _root;
	}
}

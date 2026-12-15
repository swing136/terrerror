using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using rail;

namespace Terraria.Social.WeGame
{
	// Token: 0x02000332 RID: 818
	[DataContract]
	public class WeGameFriendListInfo
	{
		// Token: 0x04001F79 RID: 8057
		[DataMember]
		public List<RailFriendInfo> _friendList;
	}
}

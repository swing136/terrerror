using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using rail;

namespace Terraria.Social.WeGame
{
	// Token: 0x020002DF RID: 735
	[DataContract]
	public class WeGameFriendListInfo
	{
		// Token: 0x04001D06 RID: 7430
		[DataMember]
		public List<RailFriendInfo> _friendList;
	}
}

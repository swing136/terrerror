using System;
using rail;

namespace Terraria.Net
{
	// Token: 0x02000366 RID: 870
	public class WeGameAddress : RemoteAddress
	{
		// Token: 0x060026DA RID: 9946 RVA: 0x00541154 File Offset: 0x0053F354
		public WeGameAddress(RailID id, string name)
		{
			this.Type = AddressType.WeGame;
			this.rail_id = id;
			this.nickname = name;
		}

		// Token: 0x060026DB RID: 9947 RVA: 0x00541171 File Offset: 0x0053F371
		public override string ToString()
		{
			return "WEGAME_0:" + this.rail_id.id_.ToString();
		}

		// Token: 0x060026DC RID: 9948 RVA: 0x00541049 File Offset: 0x0053F249
		public override string GetIdentifier()
		{
			return this.ToString();
		}

		// Token: 0x060026DD RID: 9949 RVA: 0x0054118D File Offset: 0x0053F38D
		public override bool IsLocalHost()
		{
			return Program.LaunchParameters.ContainsKey("-localwegameid") && Program.LaunchParameters["-localwegameid"].Equals(this.rail_id.id_.ToString());
		}

		// Token: 0x060026DE RID: 9950 RVA: 0x005411C6 File Offset: 0x0053F3C6
		public override string GetFriendlyName()
		{
			return this.nickname;
		}

		// Token: 0x04001F03 RID: 7939
		public readonly RailID rail_id;

		// Token: 0x04001F04 RID: 7940
		private string nickname;
	}
}

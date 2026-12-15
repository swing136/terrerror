using System;
using rail;

namespace Terraria.Net
{
	// Token: 0x0200037E RID: 894
	public class WeGameAddress : RemoteAddress
	{
		// Token: 0x060028A4 RID: 10404 RVA: 0x0055CAD8 File Offset: 0x0055ACD8
		public WeGameAddress(RailID id, string name)
		{
			this.Type = AddressType.WeGame;
			this.rail_id = id;
			this.nickname = name;
		}

		// Token: 0x060028A5 RID: 10405 RVA: 0x0055CAF5 File Offset: 0x0055ACF5
		public override string ToString()
		{
			return "WEGAME_0:" + this.rail_id.id_.ToString();
		}

		// Token: 0x060028A6 RID: 10406 RVA: 0x0055C9CC File Offset: 0x0055ABCC
		public override string GetIdentifier()
		{
			return this.ToString();
		}

		// Token: 0x060028A7 RID: 10407 RVA: 0x0055CB11 File Offset: 0x0055AD11
		public override bool IsLocalHost()
		{
			return Program.LaunchParameters.ContainsKey("-localwegameid") && Program.LaunchParameters["-localwegameid"].Equals(this.rail_id.id_.ToString());
		}

		// Token: 0x060028A8 RID: 10408 RVA: 0x0055CB4A File Offset: 0x0055AD4A
		public override string GetFriendlyName()
		{
			return this.nickname;
		}

		// Token: 0x04002043 RID: 8259
		public readonly RailID rail_id;

		// Token: 0x04002044 RID: 8260
		private string nickname;
	}
}

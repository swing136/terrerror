using System;

namespace Terraria.Testing.ChatCommands
{
	// Token: 0x0200030D RID: 781
	public interface IDebugCommand
	{
		// Token: 0x17000362 RID: 866
		// (get) Token: 0x060025CD RID: 9677
		string Name { get; }

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x060025CE RID: 9678
		string Description { get; }

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x060025CF RID: 9679
		string HelpText { get; }

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x060025D0 RID: 9680
		CommandRequirement Requirements { get; }

		// Token: 0x060025D1 RID: 9681
		bool Process(DebugMessage message);
	}
}

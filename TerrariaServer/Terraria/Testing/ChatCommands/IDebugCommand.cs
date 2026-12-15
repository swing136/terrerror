using System;

namespace Terraria.Testing.ChatCommands
{
	// Token: 0x020002B5 RID: 693
	public interface IDebugCommand
	{
		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x060021C4 RID: 8644
		string Name { get; }

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x060021C5 RID: 8645
		string Description { get; }

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x060021C6 RID: 8646
		string HelpText { get; }

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x060021C7 RID: 8647
		CommandRequirement Requirements { get; }

		// Token: 0x060021C8 RID: 8648
		bool Process(DebugMessage message);
	}
}

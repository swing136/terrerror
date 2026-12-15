using System;

namespace Terraria.Chat.Commands
{
	// Token: 0x02000B0A RID: 2826
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, Inherited = false)]
	public sealed class ChatCommandAttribute : Attribute
	{
		// Token: 0x060051EA RID: 20970 RVA: 0x006F98D4 File Offset: 0x006F7AD4
		public ChatCommandAttribute(string name)
		{
			this.Name = name;
		}

		// Token: 0x040078DA RID: 30938
		public readonly string Name;
	}
}

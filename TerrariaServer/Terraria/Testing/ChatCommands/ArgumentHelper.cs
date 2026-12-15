using System;
using System.Linq;

namespace Terraria.Testing.ChatCommands
{
	// Token: 0x020002AC RID: 684
	public static class ArgumentHelper
	{
		// Token: 0x06002192 RID: 8594 RVA: 0x0052B7C4 File Offset: 0x005299C4
		public static ArgumentListResult ParseList(string arguments)
		{
			return new ArgumentListResult(from arg in arguments.Split(new char[]
			{
				' '
			})
			select arg.Trim() into arg
			where arg.Length != 0
			select arg);
		}
	}
}

using System;
using System.Linq;

namespace Terraria.Testing.ChatCommands
{
	// Token: 0x02000304 RID: 772
	public static class ArgumentHelper
	{
		// Token: 0x0600259B RID: 9627 RVA: 0x00554208 File Offset: 0x00552408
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

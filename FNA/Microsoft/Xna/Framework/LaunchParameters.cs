using System;
using System.Collections.Generic;

namespace Microsoft.Xna.Framework
{
	// Token: 0x0200002A RID: 42
	public class LaunchParameters : Dictionary<string, string>
	{
		// Token: 0x06000C44 RID: 3140 RVA: 0x000144E0 File Offset: 0x000126E0
		public LaunchParameters()
		{
			string[] commandLineArgs = Environment.GetCommandLineArgs();
			for (int i = 0; i < commandLineArgs.Length; i++)
			{
				string text = commandLineArgs[i].TrimStart(LaunchParameters.flags);
				if (text.Length >= 3)
				{
					int num = text.IndexOf(":", 1, text.Length - 2);
					if (num >= 0)
					{
						string key = text.Substring(0, num);
						if (!base.ContainsKey(key))
						{
							base.Add(key, text.Substring(num + 1));
						}
					}
				}
			}
		}

		// Token: 0x0400058A RID: 1418
		private static readonly char[] flags = new char[]
		{
			'/',
			'-'
		};
	}
}

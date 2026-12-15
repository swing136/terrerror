using System;
using System.CodeDom.Compiler;
using System.Configuration;
using System.Runtime.CompilerServices;

namespace Terraria.Properties
{
	// Token: 0x020001C2 RID: 450
	[CompilerGenerated]
	[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "10.0.0.0")]
	internal sealed partial class Settings : ApplicationSettingsBase
	{
		// Token: 0x17000259 RID: 601
		// (get) Token: 0x06001B22 RID: 6946 RVA: 0x004FB22B File Offset: 0x004F942B
		public static Settings Default
		{
			get
			{
				return Settings.defaultInstance;
			}
		}

		// Token: 0x040016AF RID: 5807
		private static Settings defaultInstance = (Settings)SettingsBase.Synchronized(new Settings());
	}
}

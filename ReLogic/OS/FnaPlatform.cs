using System;
using ReLogic.Localization.IME;

namespace ReLogic.OS
{
	// Token: 0x02000018 RID: 24
	internal abstract class FnaPlatform : Platform
	{
		// Token: 0x0600008D RID: 141 RVA: 0x000039BA File Offset: 0x00001BBA
		public FnaPlatform(PlatformType type) : base(type)
		{
		}

		// Token: 0x0600008E RID: 142 RVA: 0x000039C3 File Offset: 0x00001BC3
		protected override PlatformIme CreateIme(IntPtr windowHandle)
		{
			return new FnaIme();
		}
	}
}

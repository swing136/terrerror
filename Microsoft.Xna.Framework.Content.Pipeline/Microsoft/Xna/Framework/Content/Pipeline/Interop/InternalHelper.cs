using System;
using System.Globalization;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Interop
{
	// Token: 0x02000002 RID: 2
	internal static class InternalHelper
	{
		// Token: 0x06000066 RID: 102 RVA: 0x00001864 File Offset: 0x00000C64
		public static string GetErrorString(int hr)
		{
			string empty = string.Empty;
			if (hr <= -2005530600)
			{
				if (hr == -2005530600)
				{
					return "D3DERR_WRONGTEXTUREFORMAT";
				}
				if (hr == -2005532292)
				{
					return "D3DERR_OUTOFVIDEOMEMORY";
				}
				if (hr == -2005532132)
				{
					return "D3DERR_WASSTILLDRAWING";
				}
			}
			else
			{
				switch (hr + 2005530599)
				{
				case 0:
					return "D3DERR_UNSUPPORTEDCOLOROPERATION";
				case 1:
					return "D3DERR_UNSUPPORTEDCOLORARG";
				case 2:
					return "D3DERR_UNSUPPORTEDALPHAOPERATION";
				case 3:
					return "D3DERR_UNSUPPORTEDALPHAARG";
				case 4:
					return "D3DERR_TOOMANYOPERATIONS";
				case 5:
					return "D3DERR_CONFLICTINGTEXTUREFILTER";
				case 6:
					return "D3DERR_UNSUPPORTEDFACTORVALUE";
				case 8:
					return "D3DERR_CONFLICTINGRENDERSTATE";
				case 9:
					return "D3DERR_UNSUPPORTEDTEXTUREFILTER";
				case 13:
					return "D3DERR_CONFLICTINGTEXTUREPALETTE";
				case 14:
					return "D3DERR_DRIVERINTERNALERROR";
				case 77:
					return "D3DERR_NOTFOUND";
				case 78:
					return "D3DERR_MOREDATA";
				case 79:
					return "D3DERR_DEVICELOST";
				case 80:
					return "D3DERR_DEVICENOTRESET";
				case 81:
					return "D3DERR_NOTAVAILABLE";
				case 82:
					return "D3DERR_INVALIDDEVICE";
				case 83:
					return "D3DERR_INVALIDCALL";
				case 84:
					return "D3DERR_DRIVERINVALIDCALL";
				}
			}
			object[] args = new object[]
			{
				hr
			};
			return string.Format(CultureInfo.InvariantCulture, "0x{0:x8}", args);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00009BA8 File Offset: 0x00008FA8
		public static _D3DFORMAT GetD3DFormat(SurfaceFormat format)
		{
			if (format == SurfaceFormat.Color)
			{
				return (_D3DFORMAT)32;
			}
			return <Module>.Microsoft.Xna.Framework.Content.Pipeline.Interop.ConvertXnaFormatToWindows(format);
		}
	}
}

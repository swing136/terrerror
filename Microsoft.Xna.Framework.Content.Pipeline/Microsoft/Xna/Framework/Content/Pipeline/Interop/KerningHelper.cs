using System;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;

namespace Microsoft.Xna.Framework.Content.Pipeline.Interop
{
	// Token: 0x02000051 RID: 81
	internal sealed class KerningHelper : IDisposable
	{
		// Token: 0x060000D6 RID: 214 RVA: 0x00009CEC File Offset: 0x000090EC
		private unsafe void ~KerningHelper()
		{
			HDC__* kerningDC = this._kerningDC;
			if (kerningDC != null)
			{
				<Module>.DeleteDC(kerningDC);
			}
			this._kerningDC = null;
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00009BC8 File Offset: 0x00008FC8
		private void !KerningHelper()
		{
			((IDisposable)this).Dispose();
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00009BE0 File Offset: 0x00008FE0
		public unsafe KerningHelper(IntPtr hFont)
		{
			HDC__* ptr = <Module>.CreateCompatibleDC(null);
			this._kerningDC = ptr;
			if (ptr != null)
			{
				<Module>.SelectObject(this._kerningDC, hFont.ToPointer());
				return;
			}
			throw new NotSupportedException();
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00009C24 File Offset: 0x00009024
		public unsafe Vector3 GetCharacterSpacing([MarshalAs(UnmanagedType.U2)] char c)
		{
			_ABCFLOAT x;
			if (<Module>.GetCharABCWidthsFloatW(this._kerningDC, (uint)c, (uint)c, &x) != null)
			{
				Vector3 result = new Vector3(x, *(ref x + 4), *(ref x + 8));
				return result;
			}
			throw new NotSupportedException();
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00009C68 File Offset: 0x00009068
		[return: MarshalAs(UnmanagedType.U1)]
		public unsafe bool FontContainsCharacter([MarshalAs(UnmanagedType.U2)] char c)
		{
			char c2 = c;
			ushort* ptr = (ushort*)Marshal.StringToHGlobalUni(c2.ToString()).ToPointer();
			ushort num;
			uint glyphIndicesW;
			try
			{
				glyphIndicesW = <Module>.GetGlyphIndicesW(this._kerningDC, ptr, 1, &num, 1);
			}
			finally
			{
				IntPtr hglobal = new IntPtr((void*)ptr);
				Marshal.FreeHGlobal(hglobal);
			}
			if (glyphIndicesW == -1)
			{
				throw new NotSupportedException();
			}
			return ((num != ushort.MaxValue) ? 1 : 0) != 0;
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00009D18 File Offset: 0x00009118
		[HandleProcessCorruptedStateExceptions]
		protected unsafe void Dispose([MarshalAs(UnmanagedType.U1)] bool A_1)
		{
			if (A_1)
			{
				HDC__* kerningDC = this._kerningDC;
				if (kerningDC != null)
				{
					<Module>.DeleteDC(kerningDC);
				}
				this._kerningDC = null;
			}
			else
			{
				try
				{
					this.!KerningHelper();
				}
				finally
				{
					base.Finalize();
				}
			}
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00009D94 File Offset: 0x00009194
		public sealed void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00009D78 File Offset: 0x00009178
		protected sealed override void Finalize()
		{
			this.Dispose(false);
		}

		// Token: 0x04000114 RID: 276
		private unsafe HDC__* _kerningDC;
	}
}

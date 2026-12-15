using System;
using System.Runtime.InteropServices;

namespace Microsoft.Xna.Framework.Content.Pipeline.Interop
{
	// Token: 0x02000014 RID: 20
	internal struct CompilerMacro
	{
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000089 RID: 137 RVA: 0x000014A0 File Offset: 0x000008A0
		// (set) Token: 0x0600008A RID: 138 RVA: 0x000014B8 File Offset: 0x000008B8
		public string Name
		{
			get
			{
				return this.<backing_store>Name;
			}
			set
			{
				this.<backing_store>Name = value;
			}
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600008B RID: 139 RVA: 0x000014D4 File Offset: 0x000008D4
		// (set) Token: 0x0600008C RID: 140 RVA: 0x000014EC File Offset: 0x000008EC
		public string Definition
		{
			get
			{
				return this.<backing_store>Definition;
			}
			set
			{
				this.<backing_store>Definition = value;
			}
		}

		// Token: 0x0600008D RID: 141 RVA: 0x0000162C File Offset: 0x00000A2C
		internal unsafe static void AllocateNative(_D3DXMACRO** ppMacro, uint* pdwNumberItems, CompilerMacro[] managedArray)
		{
			if (ppMacro != null && pdwNumberItems != null)
			{
				if (managedArray != null)
				{
					int num = managedArray.Length;
					if (num > 0)
					{
						uint num2 = (uint)(num + 1);
						_D3DXMACRO* ptr = <Module>.@new((num2 > 536870911U) ? uint.MaxValue : (num2 << 3));
						if (ptr == null)
						{
							throw new InsufficientMemoryException();
						}
						initblk(ptr, 0, managedArray.Length * 8 + 8);
						int num3 = 0;
						if (0 < managedArray.Length)
						{
							do
							{
								sbyte* ptr2;
								if (managedArray[num3].<backing_store>Name != null)
								{
									ptr2 = (sbyte*)Marshal.StringToHGlobalAnsi(managedArray[num3].<backing_store>Name).ToPointer();
								}
								else
								{
									ptr2 = null;
								}
								*(int*)(num3 * 8 / sizeof(_D3DXMACRO) + ptr) = ptr2;
								sbyte* ptr3;
								if (managedArray[num3].<backing_store>Definition != null)
								{
									ptr3 = (sbyte*)Marshal.StringToHGlobalAnsi(managedArray[num3].<backing_store>Definition).ToPointer();
								}
								else
								{
									ptr3 = null;
								}
								*(int*)(ptr + num3 * 8 / sizeof(_D3DXMACRO) + 4 / sizeof(_D3DXMACRO)) = ptr3;
								num3++;
							}
							while (num3 < managedArray.Length);
						}
						*(int*)pdwNumberItems = managedArray.Length;
						*(int*)ppMacro = ptr;
						return;
					}
				}
				*(int*)ppMacro = 0;
				*(int*)pdwNumberItems = 0;
			}
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00001724 File Offset: 0x00000B24
		internal unsafe static void FreeNative(_D3DXMACRO* pMacro, uint dwCount)
		{
			if (pMacro != null)
			{
				uint num = 0;
				if (0 < dwCount)
				{
					do
					{
						uint num2 = (uint)(*(int*)(num * 8 / sizeof(_D3DXMACRO) + pMacro));
						if (num2 != 0U)
						{
							Marshal.FreeHGlobal((IntPtr)num2);
						}
						uint num3 = (uint)(*(int*)(pMacro + num * 8 / sizeof(_D3DXMACRO) + 4 / sizeof(_D3DXMACRO)));
						if (num3 != 0U)
						{
							Marshal.FreeHGlobal((IntPtr)num3);
						}
						num++;
					}
					while (num < dwCount);
				}
				<Module>.delete((void*)pMacro);
			}
		}

		// Token: 0x04000079 RID: 121
		private string <backing_store>Name;

		// Token: 0x0400007A RID: 122
		private string <backing_store>Definition;
	}
}

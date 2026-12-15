using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ReLogic.Localization.IME.Windows
{
	// Token: 0x02000019 RID: 25
	internal static class ImeUi
	{
		// Token: 0x0600008F RID: 143
		[DllImport("ReLogic.Native.dll", CharSet = CharSet.Unicode, EntryPoint = "ImeUi_Initialize")]
		[return: MarshalAs(UnmanagedType.I1)]
		public static extern bool Initialize(IntPtr hWnd, [MarshalAs(UnmanagedType.I1)] bool bDisabled = false);

		// Token: 0x06000090 RID: 144
		[DllImport("ReLogic.Native.dll", CharSet = CharSet.Unicode, EntryPoint = "ImeUi_Uninitialize")]
		[return: MarshalAs(UnmanagedType.I1)]
		public static extern bool Uninitialize();

		// Token: 0x06000091 RID: 145
		[DllImport("ReLogic.Native.dll", CharSet = CharSet.Unicode, EntryPoint = "ImeUi_EnableIme")]
		public static extern void Enable([MarshalAs(UnmanagedType.I1)] bool bEnable);

		// Token: 0x06000092 RID: 146
		[DllImport("ReLogic.Native.dll", CharSet = CharSet.Unicode, EntryPoint = "ImeUi_IsEnabled")]
		[return: MarshalAs(UnmanagedType.I1)]
		public static extern bool IsEnabled();

		// Token: 0x06000093 RID: 147
		[DllImport("ReLogic.Native.dll", CharSet = CharSet.Unicode, EntryPoint = "ImeUi_ProcessMessage")]
		public static extern IntPtr ProcessMessage(IntPtr hWnd, int msg, IntPtr wParam, ref IntPtr lParam, [MarshalAs(UnmanagedType.I1)] ref bool trapped);

		// Token: 0x06000094 RID: 148
		[DllImport("ReLogic.Native.dll", CharSet = CharSet.Unicode, EntryPoint = "ImeUi_GetCompositionString")]
		public static extern IntPtr GetCompositionString();

		// Token: 0x06000095 RID: 149
		[DllImport("ReLogic.Native.dll", CharSet = CharSet.Unicode, EntryPoint = "ImeUi_GetCandidate")]
		public static extern IntPtr GetCandidate(uint index);

		// Token: 0x06000096 RID: 150
		[DllImport("ReLogic.Native.dll", CharSet = CharSet.Unicode, EntryPoint = "ImeUi_GetCandidateSelection")]
		public static extern uint GetCandidateSelection();

		// Token: 0x06000097 RID: 151
		[DllImport("ReLogic.Native.dll", CharSet = CharSet.Unicode, EntryPoint = "ImeUi_GetCandidateCount")]
		public static extern uint GetCandidateCount();

		// Token: 0x06000098 RID: 152
		[DllImport("ReLogic.Native.dll", CharSet = CharSet.Unicode, EntryPoint = "ImeUi_FinalizeString")]
		public static extern void FinalizeString([MarshalAs(UnmanagedType.I1)] bool bSend = false);

		// Token: 0x06000099 RID: 153
		[DllImport("ReLogic.Native.dll", CharSet = CharSet.Unicode, EntryPoint = "ImeUi_GetCandidatePageSize")]
		public static extern uint GetCandidatePageSize();

		// Token: 0x0600009A RID: 154
		[DllImport("ReLogic.Native.dll", CharSet = CharSet.Unicode, EntryPoint = "ImeUi_IsShowCandListWindow")]
		[return: MarshalAs(UnmanagedType.I1)]
		public static extern bool IsCandidateListVisible();

		// Token: 0x0600009B RID: 155
		[DllImport("ReLogic.Native.dll", CharSet = CharSet.Unicode, EntryPoint = "ImeUi_IgnoreHotKey")]
		[return: MarshalAs(UnmanagedType.I1)]
		public static extern bool ShouldIgnoreHotKey(ref Message message);

		// Token: 0x0200001A RID: 26
		public struct LanguageId
		{
			// Token: 0x1700001A RID: 26
			// (get) Token: 0x0600009C RID: 156 RVA: 0x000039CA File Offset: 0x00001BCA
			public ushort Id
			{
				get
				{
					return (ushort)(this._id.ToInt32() & 65535);
				}
			}

			// Token: 0x1700001B RID: 27
			// (get) Token: 0x0600009D RID: 157 RVA: 0x000039DE File Offset: 0x00001BDE
			public ushort Primary
			{
				get
				{
					return this.Id & 1023;
				}
			}

			// Token: 0x1700001C RID: 28
			// (get) Token: 0x0600009E RID: 158 RVA: 0x000039ED File Offset: 0x00001BED
			public ushort Sub
			{
				get
				{
					return (ushort)(this.Id >> 10);
				}
			}

			// Token: 0x0600009F RID: 159 RVA: 0x000039F9 File Offset: 0x00001BF9
			public override bool Equals(object obj)
			{
				return obj is ImeUi.LanguageId && this == (ImeUi.LanguageId)obj;
			}

			// Token: 0x060000A0 RID: 160 RVA: 0x00003A16 File Offset: 0x00001C16
			public override int GetHashCode()
			{
				return this._id.GetHashCode();
			}

			// Token: 0x060000A1 RID: 161 RVA: 0x00003A29 File Offset: 0x00001C29
			public static bool operator ==(ImeUi.LanguageId lhs, ImeUi.LanguageId rhs)
			{
				return lhs._id == rhs._id;
			}

			// Token: 0x060000A2 RID: 162 RVA: 0x00003A3E File Offset: 0x00001C3E
			public static bool operator !=(ImeUi.LanguageId lhs, ImeUi.LanguageId rhs)
			{
				return lhs._id != rhs._id;
			}

			// Token: 0x0400004A RID: 74
			public static readonly ImeUi.LanguageId None = new ImeUi.LanguageId
			{
				_id = IntPtr.Zero
			};

			// Token: 0x0400004B RID: 75
			private IntPtr _id;
		}
	}
}

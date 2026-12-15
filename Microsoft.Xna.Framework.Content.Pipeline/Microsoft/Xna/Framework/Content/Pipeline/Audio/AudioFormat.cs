using System;
using System.Collections.ObjectModel;
using System.Runtime.InteropServices;

namespace Microsoft.Xna.Framework.Content.Pipeline.Audio
{
	// Token: 0x0200007F RID: 127
	public sealed class AudioFormat
	{
		// Token: 0x0600022C RID: 556 RVA: 0x0000F58C File Offset: 0x0000E98C
		internal AudioFormat(byte[] waveFormatEx)
		{
			this.rawFormatBuffer = new byte[waveFormatEx.Length];
			Array.Copy(waveFormatEx, this.rawFormatBuffer, waveFormatEx.Length);
			this.formatBufferCollection = new ReadOnlyCollection<byte>(this.rawFormatBuffer);
			GCHandle gchandle = GCHandle.Alloc(this.rawFormatBuffer, GCHandleType.Pinned);
			WaveFormatEx waveFormatEx2 = (WaveFormatEx)Marshal.PtrToStructure(gchandle.AddrOfPinnedObject(), typeof(WaveFormatEx));
			this.formatTag = (int)waveFormatEx2.formatTag;
			this.channels = (int)waveFormatEx2.channels;
			this.sampleRate = waveFormatEx2.sampleRate;
			this.avgBytesPerSec = waveFormatEx2.avgBytesPerSec;
			this.blockAlign = (int)waveFormatEx2.blockAlign;
			this.bitsPerSample = (int)waveFormatEx2.bitsPerSample;
			gchandle.Free();
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x0600022D RID: 557 RVA: 0x0000F64C File Offset: 0x0000EA4C
		public int Format
		{
			get
			{
				return this.formatTag;
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x0600022E RID: 558 RVA: 0x0000F660 File Offset: 0x0000EA60
		public int ChannelCount
		{
			get
			{
				return this.channels;
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x0600022F RID: 559 RVA: 0x0000F674 File Offset: 0x0000EA74
		public int SampleRate
		{
			get
			{
				return this.sampleRate;
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000230 RID: 560 RVA: 0x0000F688 File Offset: 0x0000EA88
		public int AverageBytesPerSecond
		{
			get
			{
				return this.avgBytesPerSec;
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000231 RID: 561 RVA: 0x0000F69C File Offset: 0x0000EA9C
		public int BlockAlign
		{
			get
			{
				return this.blockAlign;
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000232 RID: 562 RVA: 0x0000F6B0 File Offset: 0x0000EAB0
		public int BitsPerSample
		{
			get
			{
				return this.bitsPerSample;
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000233 RID: 563 RVA: 0x0000F6C4 File Offset: 0x0000EAC4
		public ReadOnlyCollection<byte> NativeWaveFormat
		{
			get
			{
				return this.formatBufferCollection;
			}
		}

		// Token: 0x0400016D RID: 365
		private byte[] rawFormatBuffer;

		// Token: 0x0400016E RID: 366
		private ReadOnlyCollection<byte> formatBufferCollection;

		// Token: 0x0400016F RID: 367
		private int formatTag;

		// Token: 0x04000170 RID: 368
		private int channels;

		// Token: 0x04000171 RID: 369
		private int sampleRate;

		// Token: 0x04000172 RID: 370
		private int avgBytesPerSec;

		// Token: 0x04000173 RID: 371
		private int blockAlign;

		// Token: 0x04000174 RID: 372
		private int bitsPerSample;
	}
}

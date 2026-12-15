using System;
using System.IO;
using Microsoft.Xna.Framework.Audio;
using XPT.Core.Audio.MP3Sharp;

namespace Terraria.Audio
{
	// Token: 0x02000B2F RID: 2863
	public class MP3AudioTrack : ASoundEffectBasedAudioTrack
	{
		// Token: 0x060052E3 RID: 21219 RVA: 0x007004B8 File Offset: 0x006FE6B8
		public MP3AudioTrack(Stream stream)
		{
			this._stream = stream;
			MP3Stream mp3Stream = new MP3Stream(stream);
			int frequency = mp3Stream.Frequency;
			this._mp3Stream = mp3Stream;
			base.CreateSoundEffect(frequency, AudioChannels.Stereo);
		}

		// Token: 0x060052E4 RID: 21220 RVA: 0x007004EF File Offset: 0x006FE6EF
		public override void Reuse()
		{
			this._mp3Stream.Position = 0L;
		}

		// Token: 0x060052E5 RID: 21221 RVA: 0x007004FE File Offset: 0x006FE6FE
		public override void Dispose()
		{
			this._soundEffectInstance.Dispose();
			this._mp3Stream.Dispose();
			this._stream.Dispose();
		}

		// Token: 0x060052E6 RID: 21222 RVA: 0x00700524 File Offset: 0x006FE724
		protected override void ReadAheadPutAChunkIntoTheBuffer()
		{
			byte[] bufferToSubmit = this._bufferToSubmit;
			if (this._mp3Stream.Read(bufferToSubmit, 0, bufferToSubmit.Length) < 1)
			{
				base.Stop(AudioStopOptions.Immediate);
				return;
			}
			this._soundEffectInstance.SubmitBuffer(this._bufferToSubmit);
		}

		// Token: 0x0400796D RID: 31085
		private Stream _stream;

		// Token: 0x0400796E RID: 31086
		private MP3Stream _mp3Stream;
	}
}

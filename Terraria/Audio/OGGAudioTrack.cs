using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework.Audio;
using NVorbis;

namespace Terraria.Audio
{
	// Token: 0x02000B31 RID: 2865
	public class OGGAudioTrack : ASoundEffectBasedAudioTrack
	{
		// Token: 0x060052F3 RID: 21235 RVA: 0x00700756 File Offset: 0x006FE956
		public OGGAudioTrack(Stream streamToRead)
		{
			this._vorbisReader = new VorbisReader(streamToRead, true);
			this.FindLoops();
			base.CreateSoundEffect(this._vorbisReader.SampleRate, (AudioChannels)this._vorbisReader.Channels);
		}

		// Token: 0x060052F4 RID: 21236 RVA: 0x0070078D File Offset: 0x006FE98D
		protected override void ReadAheadPutAChunkIntoTheBuffer()
		{
			this.PrepareBufferToSubmit();
			this._soundEffectInstance.SubmitBuffer(this._bufferToSubmit);
		}

		// Token: 0x060052F5 RID: 21237 RVA: 0x007007A8 File Offset: 0x006FE9A8
		private void PrepareBufferToSubmit()
		{
			byte[] bufferToSubmit = this._bufferToSubmit;
			float[] temporaryBuffer = this._temporaryBuffer;
			VorbisReader vorbisReader = this._vorbisReader;
			int num = vorbisReader.ReadSamples(temporaryBuffer, 0, temporaryBuffer.Length);
			bool flag = this._loopEnd > 0 && vorbisReader.DecodedPosition >= (long)this._loopEnd;
			bool flag2 = num < temporaryBuffer.Length;
			if (flag || flag2)
			{
				vorbisReader.DecodedPosition = (long)this._loopStart;
				vorbisReader.ReadSamples(temporaryBuffer, num, temporaryBuffer.Length - num);
			}
			OGGAudioTrack.ApplyTemporaryBufferTo(temporaryBuffer, bufferToSubmit);
		}

		// Token: 0x060052F6 RID: 21238 RVA: 0x00700824 File Offset: 0x006FEA24
		private static void ApplyTemporaryBufferTo(float[] temporaryBuffer, byte[] samplesBuffer)
		{
			for (int i = 0; i < temporaryBuffer.Length; i++)
			{
				short num = (short)(temporaryBuffer[i] * 32767f);
				samplesBuffer[i * 2] = (byte)num;
				samplesBuffer[i * 2 + 1] = (byte)(num >> 8);
			}
		}

		// Token: 0x060052F7 RID: 21239 RVA: 0x0070085C File Offset: 0x006FEA5C
		public override void Reuse()
		{
			this._vorbisReader.SeekTo(0L, SeekOrigin.Begin);
		}

		// Token: 0x060052F8 RID: 21240 RVA: 0x0070086C File Offset: 0x006FEA6C
		private void FindLoops()
		{
			IDictionary<string, IList<string>> all = this._vorbisReader.Tags.All;
			this.TryReadingTag(all, "LOOPSTART", ref this._loopStart);
			this.TryReadingTag(all, "LOOPEND", ref this._loopEnd);
		}

		// Token: 0x060052F9 RID: 21241 RVA: 0x007008B0 File Offset: 0x006FEAB0
		private void TryReadingTag(IDictionary<string, IList<string>> tags, string entryName, ref int result)
		{
			IList<string> list;
			int num;
			if (tags.TryGetValue(entryName, out list) && list.Count > 0 && int.TryParse(list[0], out num))
			{
				result = num;
			}
		}

		// Token: 0x060052FA RID: 21242 RVA: 0x007008E4 File Offset: 0x006FEAE4
		public override void Dispose()
		{
			this._soundEffectInstance.Dispose();
			this._vorbisReader.Dispose();
		}

		// Token: 0x04007973 RID: 31091
		private VorbisReader _vorbisReader;

		// Token: 0x04007974 RID: 31092
		private int _loopStart;

		// Token: 0x04007975 RID: 31093
		private int _loopEnd;
	}
}

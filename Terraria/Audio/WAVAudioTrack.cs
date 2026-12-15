using System;
using System.IO;
using Microsoft.Xna.Framework.Audio;

namespace Terraria.Audio
{
	// Token: 0x02000B36 RID: 2870
	public class WAVAudioTrack : ASoundEffectBasedAudioTrack
	{
		// Token: 0x06005314 RID: 21268 RVA: 0x00700DC4 File Offset: 0x006FEFC4
		public WAVAudioTrack(Stream stream)
		{
			this._stream = stream;
			BinaryReader binaryReader = new BinaryReader(stream);
			binaryReader.ReadInt32();
			binaryReader.ReadInt32();
			binaryReader.ReadInt32();
			AudioChannels channels = AudioChannels.Mono;
			uint sampleRate = 0U;
			bool flag = false;
			int num = 0;
			while (!flag && num < 10)
			{
				uint num2 = binaryReader.ReadUInt32();
				int chunkSize = binaryReader.ReadInt32();
				if (num2 != 544501094U)
				{
					if (num2 == 1263424842U)
					{
						WAVAudioTrack.SkipJunk(binaryReader, chunkSize);
					}
				}
				else
				{
					binaryReader.ReadInt16();
					channels = (AudioChannels)binaryReader.ReadUInt16();
					sampleRate = binaryReader.ReadUInt32();
					binaryReader.ReadInt32();
					binaryReader.ReadInt16();
					binaryReader.ReadInt16();
					flag = true;
				}
				if (!flag)
				{
					num++;
				}
			}
			binaryReader.ReadInt32();
			binaryReader.ReadInt32();
			this._streamContentStartIndex = stream.Position;
			base.CreateSoundEffect((int)sampleRate, channels);
		}

		// Token: 0x06005315 RID: 21269 RVA: 0x00700E9C File Offset: 0x006FF09C
		private static void SkipJunk(BinaryReader reader, int chunkSize)
		{
			int num = chunkSize;
			if (num % 2 != 0)
			{
				num++;
			}
			reader.ReadBytes(num);
		}

		// Token: 0x06005316 RID: 21270 RVA: 0x00700EBC File Offset: 0x006FF0BC
		protected override void ReadAheadPutAChunkIntoTheBuffer()
		{
			byte[] bufferToSubmit = this._bufferToSubmit;
			if (this._stream.Read(bufferToSubmit, 0, bufferToSubmit.Length) < 1)
			{
				base.Stop(AudioStopOptions.Immediate);
				return;
			}
			this._soundEffectInstance.SubmitBuffer(this._bufferToSubmit);
		}

		// Token: 0x06005317 RID: 21271 RVA: 0x00700EFC File Offset: 0x006FF0FC
		public override void Reuse()
		{
			this._stream.Position = this._streamContentStartIndex;
		}

		// Token: 0x06005318 RID: 21272 RVA: 0x00700F0F File Offset: 0x006FF10F
		public override void Dispose()
		{
			this._soundEffectInstance.Dispose();
			this._stream.Dispose();
		}

		// Token: 0x04007980 RID: 31104
		private long _streamContentStartIndex = -1L;

		// Token: 0x04007981 RID: 31105
		private Stream _stream;

		// Token: 0x04007982 RID: 31106
		private const uint JUNK = 1263424842U;

		// Token: 0x04007983 RID: 31107
		private const uint FMT = 544501094U;
	}
}

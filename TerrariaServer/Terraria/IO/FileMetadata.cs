using System;
using System.IO;

namespace Terraria.IO
{
	// Token: 0x0200033F RID: 831
	public class FileMetadata
	{
		// Token: 0x060025D9 RID: 9689 RVA: 0x00003B7A File Offset: 0x00001D7A
		private FileMetadata()
		{
		}

		// Token: 0x060025DA RID: 9690 RVA: 0x00537CED File Offset: 0x00535EED
		public void Write(BinaryWriter writer)
		{
			writer.Write(27981915666277746UL | (ulong)this.Type << 56);
			writer.Write(this.Revision);
			writer.Write((ulong)((long)((this.IsFavorite.ToInt() & 1) | 0)));
		}

		// Token: 0x060025DB RID: 9691 RVA: 0x00537D2B File Offset: 0x00535F2B
		public void IncrementAndWrite(BinaryWriter writer)
		{
			this.Revision += 1U;
			this.Write(writer);
		}

		// Token: 0x060025DC RID: 9692 RVA: 0x00537D42 File Offset: 0x00535F42
		public static FileMetadata FromCurrentSettings(FileType type)
		{
			return new FileMetadata
			{
				Type = type,
				Revision = 0U,
				IsFavorite = false
			};
		}

		// Token: 0x060025DD RID: 9693 RVA: 0x00537D60 File Offset: 0x00535F60
		public static FileMetadata Read(BinaryReader reader, FileType expectedType)
		{
			FileMetadata fileMetadata = new FileMetadata();
			fileMetadata.Read(reader);
			if (fileMetadata.Type != expectedType)
			{
				throw new FormatException(string.Concat(new string[]
				{
					"Expected type \"",
					Enum.GetName(typeof(FileType), expectedType),
					"\" but found \"",
					Enum.GetName(typeof(FileType), fileMetadata.Type),
					"\"."
				}));
			}
			return fileMetadata;
		}

		// Token: 0x060025DE RID: 9694 RVA: 0x00537DE4 File Offset: 0x00535FE4
		private void Read(BinaryReader reader)
		{
			ulong num = reader.ReadUInt64();
			if ((num & 72057594037927935UL) != 27981915666277746UL)
			{
				throw new FormatException("Expected Re-Logic file format.");
			}
			byte b = (byte)(num >> 56 & 255UL);
			FileType fileType = FileType.None;
			FileType[] array = (FileType[])Enum.GetValues(typeof(FileType));
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] == (FileType)b)
				{
					fileType = array[i];
					break;
				}
			}
			if (fileType == FileType.None)
			{
				throw new FormatException("Found invalid file type.");
			}
			this.Type = fileType;
			this.Revision = reader.ReadUInt32();
			ulong num2 = reader.ReadUInt64();
			this.IsFavorite = ((num2 & 1UL) == 1UL);
		}

		// Token: 0x04001E39 RID: 7737
		public const ulong MAGIC_NUMBER = 27981915666277746UL;

		// Token: 0x04001E3A RID: 7738
		public const int SIZE = 20;

		// Token: 0x04001E3B RID: 7739
		public FileType Type;

		// Token: 0x04001E3C RID: 7740
		public uint Revision;

		// Token: 0x04001E3D RID: 7741
		public bool IsFavorite;
	}
}

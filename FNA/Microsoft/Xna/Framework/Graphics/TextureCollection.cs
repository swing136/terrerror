using System;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x020000CD RID: 205
	public sealed class TextureCollection
	{
		// Token: 0x17000328 RID: 808
		public Texture this[int index]
		{
			get
			{
				return this.textures[index];
			}
			set
			{
				this.textures[index] = value;
				this.modifiedSamplers[index] = true;
			}
		}

		// Token: 0x06001523 RID: 5411 RVA: 0x00034004 File Offset: 0x00032204
		internal TextureCollection(int slots, bool[] modSamplers)
		{
			this.textures = new Texture[slots];
			this.modifiedSamplers = modSamplers;
			for (int i = 0; i < this.textures.Length; i++)
			{
				this.textures[i] = null;
			}
			this.ignoreTargets = false;
		}

		// Token: 0x06001524 RID: 5412 RVA: 0x00034050 File Offset: 0x00032250
		internal void RemoveDisposedTexture(Texture tex)
		{
			for (int i = 0; i < this.textures.Length; i++)
			{
				if (tex == this.textures[i])
				{
					this[i] = null;
				}
			}
		}

		// Token: 0x04000A40 RID: 2624
		internal bool ignoreTargets;

		// Token: 0x04000A41 RID: 2625
		private readonly Texture[] textures;

		// Token: 0x04000A42 RID: 2626
		private readonly bool[] modifiedSamplers;
	}
}

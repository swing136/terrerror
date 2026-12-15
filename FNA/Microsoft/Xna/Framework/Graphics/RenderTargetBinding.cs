using System;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x020000B2 RID: 178
	public struct RenderTargetBinding
	{
		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06001443 RID: 5187 RVA: 0x0003038B File Offset: 0x0002E58B
		public Texture RenderTarget
		{
			get
			{
				return this.renderTarget;
			}
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06001444 RID: 5188 RVA: 0x00030393 File Offset: 0x0002E593
		public CubeMapFace CubeMapFace
		{
			get
			{
				return this.cubeMapFace;
			}
		}

		// Token: 0x06001445 RID: 5189 RVA: 0x0003039B File Offset: 0x0002E59B
		public RenderTargetBinding(RenderTarget2D renderTarget)
		{
			if (renderTarget == null)
			{
				throw new ArgumentNullException("renderTarget");
			}
			this.renderTarget = renderTarget;
			this.cubeMapFace = CubeMapFace.PositiveX;
		}

		// Token: 0x06001446 RID: 5190 RVA: 0x000303B9 File Offset: 0x0002E5B9
		public RenderTargetBinding(RenderTargetCube renderTarget, CubeMapFace cubeMapFace)
		{
			if (renderTarget == null)
			{
				throw new ArgumentNullException("renderTarget");
			}
			if (cubeMapFace < CubeMapFace.PositiveX || cubeMapFace > CubeMapFace.NegativeZ)
			{
				throw new ArgumentOutOfRangeException("cubeMapFace");
			}
			this.renderTarget = renderTarget;
			this.cubeMapFace = cubeMapFace;
		}

		// Token: 0x06001447 RID: 5191 RVA: 0x000303EA File Offset: 0x0002E5EA
		public static implicit operator RenderTargetBinding(RenderTarget2D renderTarget)
		{
			return new RenderTargetBinding(renderTarget);
		}

		// Token: 0x04000981 RID: 2433
		private readonly Texture renderTarget;

		// Token: 0x04000982 RID: 2434
		private readonly CubeMapFace cubeMapFace;
	}
}

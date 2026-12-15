using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using ReLogic.Threading;
using Terraria.Graphics.Capture;
using Terraria.Map;
using Terraria.Testing;

namespace Terraria.Graphics.Light
{
	// Token: 0x0200047B RID: 1147
	public class LightingEngine : ILightingEngine
	{
		// Token: 0x06002B72 RID: 11122 RVA: 0x00594F36 File Offset: 0x00593136
		public void AddLight(int x, int y, Vector3 color)
		{
			if (Main.GameUpdateCount - this._perFrameLightSwapUpdateCount > 8U)
			{
				return;
			}
			this._perFrameLights.Add(new LightingEngine.PerFrameLight(new Point(x, y), color));
		}

		// Token: 0x06002B73 RID: 11123 RVA: 0x00594F60 File Offset: 0x00593160
		public void Clear()
		{
			this._activeLightMap.Clear();
			this._workingLightMap.Clear();
			this._perFrameLights.Clear();
			this._oldPerFrameLights.Clear();
			this._perFrameLightSwapUpdateCount = 0U;
		}

		// Token: 0x06002B74 RID: 11124 RVA: 0x00594F98 File Offset: 0x00593198
		public Vector3 GetColor(int x, int y)
		{
			if (!this._activeProcessedArea.Contains(x, y))
			{
				return Vector3.Zero;
			}
			x -= this._activeProcessedArea.X;
			y -= this._activeProcessedArea.Y;
			return this._activeLightMap[x, y];
		}

		// Token: 0x06002B75 RID: 11125 RVA: 0x00594FE8 File Offset: 0x005931E8
		public void ProcessArea(Rectangle area)
		{
			TimeLogger.StartTimestamp fromTimestamp = TimeLogger.Start();
			switch (this._state)
			{
			case LightingEngine.EngineState.MinimapUpdate:
				if (Main.mapDelay > 0)
				{
					Main.mapDelay--;
				}
				else
				{
					this.ExportToMiniMap();
				}
				Main.renderCount = 3;
				break;
			case LightingEngine.EngineState.ExportMetrics:
				Main.UpdateSceneMetrics();
				Main.renderCount = 0;
				break;
			case LightingEngine.EngineState.Scan:
				this.ProcessScan(area);
				Main.renderCount = 1;
				break;
			case LightingEngine.EngineState.Blur:
				this.ProcessBlur();
				this.Present();
				Main.renderCount = 2;
				break;
			}
			TimeLogger.LightingByPass[(int)this._state].AddTime(fromTimestamp);
			this.IncrementState();
		}

		// Token: 0x06002B76 RID: 11126 RVA: 0x00595084 File Offset: 0x00593284
		private void IncrementState()
		{
			this._state = (this._state + 1) % LightingEngine.EngineState.Max;
		}

		// Token: 0x06002B77 RID: 11127 RVA: 0x00595098 File Offset: 0x00593298
		private void ProcessScan(Rectangle area)
		{
			area.Inflate(28, 28);
			this._workingProcessedArea = area;
			this._workingLightMap.SetSize(area.Width, area.Height);
			this._workingLightMap.NonVisiblePadding = 18;
			this._tileScanner.Update();
			this._tileScanner.ExportTo(area, this._workingLightMap, new TileLightScannerOptions
			{
				DrawInvisibleWalls = Main.ShouldShowInvisibleBlocksAndWalls()
			});
		}

		// Token: 0x06002B78 RID: 11128 RVA: 0x0059510D File Offset: 0x0059330D
		private void ProcessBlur()
		{
			this.UpdateLightDecay();
			this.ApplyPerFrameLights();
			this._workingLightMap.Blur();
		}

		// Token: 0x06002B79 RID: 11129 RVA: 0x00595126 File Offset: 0x00593326
		private void Present()
		{
			Utils.Swap<LightMap>(ref this._activeLightMap, ref this._workingLightMap);
			Utils.Swap<Rectangle>(ref this._activeProcessedArea, ref this._workingProcessedArea);
		}

		// Token: 0x06002B7A RID: 11130 RVA: 0x0059514C File Offset: 0x0059334C
		private void UpdateLightDecay()
		{
			LightMap workingLightMap = this._workingLightMap;
			workingLightMap.LightDecayThroughAir = 0.91f;
			workingLightMap.LightDecayThroughSolid = 0.56f;
			workingLightMap.LightDecayThroughHoney = new Vector3(0.75f, 0.7f, 0.6f) * 0.91f;
			switch (Main.waterStyle)
			{
			case 0:
			case 1:
			case 7:
			case 8:
				workingLightMap.LightDecayThroughWater = new Vector3(0.88f, 0.96f, 1.015f) * 0.91f;
				break;
			case 2:
				workingLightMap.LightDecayThroughWater = new Vector3(0.94f, 0.85f, 1.01f) * 0.91f;
				break;
			case 3:
				workingLightMap.LightDecayThroughWater = new Vector3(0.84f, 0.95f, 1.015f) * 0.91f;
				break;
			case 4:
				workingLightMap.LightDecayThroughWater = new Vector3(0.9f, 0.86f, 1.01f) * 0.91f;
				break;
			case 5:
				workingLightMap.LightDecayThroughWater = new Vector3(0.84f, 0.99f, 1.01f) * 0.91f;
				break;
			case 6:
				workingLightMap.LightDecayThroughWater = new Vector3(0.83f, 0.93f, 0.98f) * 0.91f;
				break;
			case 9:
				workingLightMap.LightDecayThroughWater = new Vector3(1f, 0.88f, 0.84f) * 0.91f;
				break;
			case 10:
				workingLightMap.LightDecayThroughWater = new Vector3(0.83f, 1f, 1f) * 0.91f;
				break;
			case 12:
				workingLightMap.LightDecayThroughWater = new Vector3(0.95f, 0.98f, 0.85f) * 0.91f;
				break;
			case 13:
				workingLightMap.LightDecayThroughWater = new Vector3(0.9f, 1f, 1.02f) * 0.91f;
				break;
			}
			Player perspectivePlayer = Main.SceneMetrics.PerspectivePlayer;
			if (perspectivePlayer.nightVision)
			{
				workingLightMap.LightDecayThroughAir *= 1.03f;
				workingLightMap.LightDecayThroughSolid *= 1.03f;
			}
			if (perspectivePlayer.blind)
			{
				workingLightMap.LightDecayThroughAir *= 0.95f;
				workingLightMap.LightDecayThroughSolid *= 0.95f;
			}
			if (perspectivePlayer.blackout)
			{
				workingLightMap.LightDecayThroughAir *= 0.85f;
				workingLightMap.LightDecayThroughSolid *= 0.85f;
			}
			if (perspectivePlayer.headcovered)
			{
				workingLightMap.LightDecayThroughAir *= 0.85f;
				workingLightMap.LightDecayThroughSolid *= 0.85f;
			}
			workingLightMap.LightDecayThroughAir *= Main.SceneState.airLightDecay;
			workingLightMap.LightDecayThroughSolid *= Main.SceneState.solidLightDecay;
		}

		// Token: 0x06002B7B RID: 11131 RVA: 0x00595458 File Offset: 0x00593658
		private void ApplyPerFrameLights()
		{
			List<LightingEngine.PerFrameLight> list = this._perFrameLights;
			if (Main.GameUpdateCount == this._perFrameLightSwapUpdateCount)
			{
				list = this._oldPerFrameLights;
			}
			for (int i = 0; i < list.Count; i++)
			{
				Point position = list[i].Position;
				if (this._workingProcessedArea.Contains(position))
				{
					Vector3 color = list[i].Color;
					Vector3 vector = this._workingLightMap[position.X - this._workingProcessedArea.X, position.Y - this._workingProcessedArea.Y];
					Vector3.Max(ref vector, ref color, out color);
					this._workingLightMap[position.X - this._workingProcessedArea.X, position.Y - this._workingProcessedArea.Y] = color;
				}
			}
			if (!CaptureManager.Instance.IsCapturing)
			{
				if (Main.GameUpdateCount != this._perFrameLightSwapUpdateCount)
				{
					Utils.Swap<List<LightingEngine.PerFrameLight>>(ref this._perFrameLights, ref this._oldPerFrameLights);
				}
				this._perFrameLights.Clear();
				this._perFrameLightSwapUpdateCount = Main.GameUpdateCount;
			}
		}

		// Token: 0x06002B7C RID: 11132 RVA: 0x0059556B File Offset: 0x0059376B
		public void Rebuild()
		{
			this._activeProcessedArea = Rectangle.Empty;
			this._workingProcessedArea = Rectangle.Empty;
			this._state = LightingEngine.EngineState.MinimapUpdate;
			this._activeLightMap = new LightMap();
			this._workingLightMap = new LightMap();
		}

		// Token: 0x06002B7D RID: 11133 RVA: 0x005955A0 File Offset: 0x005937A0
		private void ExportToMiniMap()
		{
			if (!Main.mapEnabled)
			{
				return;
			}
			if (this._activeProcessedArea.Width <= 0 || this._activeProcessedArea.Height <= 0)
			{
				return;
			}
			Rectangle area = new Rectangle(this._activeProcessedArea.X + 28, this._activeProcessedArea.Y + 28, this._activeProcessedArea.Width - 56, this._activeProcessedArea.Height - 56);
			Rectangle value = new Rectangle(0, 0, Main.maxTilesX, Main.maxTilesY);
			value.Inflate(-40, -40);
			area = Rectangle.Intersect(area, value);
			area = Rectangle.Intersect(area, MapHelper.sceneArea);
			FastParallel.For(area.Left, area.Right, delegate(int start, int end, object context)
			{
				for (int i = start; i < end; i++)
				{
					for (int j = area.Top; j < area.Bottom; j++)
					{
						Vector3 vector = this._activeLightMap[i - this._activeProcessedArea.X, j - this._activeProcessedArea.Y];
						float num = Math.Max(Math.Max(vector.X, vector.Y), vector.Z);
						byte light = (byte)Math.Min(255, (int)(num * 255f));
						Main.Map.UpdateLighting(i, j, light);
					}
				}
			}, null);
			Main.updateMap = new Rectangle?(area);
		}

		// Token: 0x06002B7E RID: 11134 RVA: 0x005956A0 File Offset: 0x005938A0
		internal void AddGameplaySnapshotComponents()
		{
			StateSnapshot.Gameplay.AddCollection<LightingEngine.PerFrameLight>("NewLightingEngine._perFrameLights", this._perFrameLights);
			StateSnapshot.Gameplay.AddCollection<LightingEngine.PerFrameLight>("NewLightingEngine._oldPerFrameLights", this._oldPerFrameLights);
			StateSnapshot.Gameplay.AddVal<uint>("NewLightingEngine._perFrameLightSwapUpdateCount", () => this._perFrameLightSwapUpdateCount, delegate(uint v)
			{
				this._perFrameLightSwapUpdateCount = v;
			});
		}

		// Token: 0x04005CBB RID: 23739
		public const int AREA_PADDING = 28;

		// Token: 0x04005CBC RID: 23740
		private const int NON_VISIBLE_PADDING = 18;

		// Token: 0x04005CBD RID: 23741
		private uint _perFrameLightSwapUpdateCount;

		// Token: 0x04005CBE RID: 23742
		private List<LightingEngine.PerFrameLight> _perFrameLights = new List<LightingEngine.PerFrameLight>();

		// Token: 0x04005CBF RID: 23743
		private List<LightingEngine.PerFrameLight> _oldPerFrameLights = new List<LightingEngine.PerFrameLight>();

		// Token: 0x04005CC0 RID: 23744
		private TileLightScanner _tileScanner = new TileLightScanner();

		// Token: 0x04005CC1 RID: 23745
		private LightMap _activeLightMap = new LightMap();

		// Token: 0x04005CC2 RID: 23746
		private Rectangle _activeProcessedArea;

		// Token: 0x04005CC3 RID: 23747
		private LightMap _workingLightMap = new LightMap();

		// Token: 0x04005CC4 RID: 23748
		private Rectangle _workingProcessedArea;

		// Token: 0x04005CC5 RID: 23749
		private LightingEngine.EngineState _state;

		// Token: 0x0200047C RID: 1148
		private enum EngineState
		{
			// Token: 0x04005CC7 RID: 23751
			MinimapUpdate,
			// Token: 0x04005CC8 RID: 23752
			ExportMetrics,
			// Token: 0x04005CC9 RID: 23753
			Scan,
			// Token: 0x04005CCA RID: 23754
			Blur,
			// Token: 0x04005CCB RID: 23755
			Max
		}

		// Token: 0x0200047D RID: 1149
		private struct PerFrameLight
		{
			// Token: 0x06002B82 RID: 11138 RVA: 0x0059574E File Offset: 0x0059394E
			public PerFrameLight(Point position, Vector3 color)
			{
				this.Position = position;
				this.Color = color;
			}

			// Token: 0x04005CCC RID: 23756
			public readonly Point Position;

			// Token: 0x04005CCD RID: 23757
			public readonly Vector3 Color;
		}
	}
}

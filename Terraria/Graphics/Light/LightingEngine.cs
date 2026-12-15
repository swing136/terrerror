using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using ReLogic.Threading;
using Terraria.Graphics.Capture;
using Terraria.Map;
using Terraria.Testing;

namespace Terraria.Graphics.Light
{
	// Token: 0x020004A2 RID: 1186
	public class LightingEngine : ILightingEngine
	{
		// Token: 0x06002D49 RID: 11593 RVA: 0x005A7F82 File Offset: 0x005A6182
		public void AddLight(int x, int y, Vector3 color)
		{
			if (Main.GameUpdateCount - this._perFrameLightSwapUpdateCount > 8U)
			{
				return;
			}
			this._perFrameLights.Add(new LightingEngine.PerFrameLight(new Point(x, y), color));
		}

		// Token: 0x06002D4A RID: 11594 RVA: 0x005A7FAC File Offset: 0x005A61AC
		public void Clear()
		{
			this._activeLightMap.Clear();
			this._workingLightMap.Clear();
			this._perFrameLights.Clear();
			this._oldPerFrameLights.Clear();
			this._perFrameLightSwapUpdateCount = 0U;
		}

		// Token: 0x06002D4B RID: 11595 RVA: 0x005A7FE4 File Offset: 0x005A61E4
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

		// Token: 0x06002D4C RID: 11596 RVA: 0x005A8034 File Offset: 0x005A6234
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

		// Token: 0x06002D4D RID: 11597 RVA: 0x005A80D0 File Offset: 0x005A62D0
		private void IncrementState()
		{
			this._state = (this._state + 1) % LightingEngine.EngineState.Max;
		}

		// Token: 0x06002D4E RID: 11598 RVA: 0x005A80E4 File Offset: 0x005A62E4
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

		// Token: 0x06002D4F RID: 11599 RVA: 0x005A8159 File Offset: 0x005A6359
		private void ProcessBlur()
		{
			this.UpdateLightDecay();
			this.ApplyPerFrameLights();
			this._workingLightMap.Blur();
		}

		// Token: 0x06002D50 RID: 11600 RVA: 0x005A8172 File Offset: 0x005A6372
		private void Present()
		{
			Utils.Swap<LightMap>(ref this._activeLightMap, ref this._workingLightMap);
			Utils.Swap<Rectangle>(ref this._activeProcessedArea, ref this._workingProcessedArea);
		}

		// Token: 0x06002D51 RID: 11601 RVA: 0x005A8198 File Offset: 0x005A6398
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

		// Token: 0x06002D52 RID: 11602 RVA: 0x005A84A4 File Offset: 0x005A66A4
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

		// Token: 0x06002D53 RID: 11603 RVA: 0x005A85B7 File Offset: 0x005A67B7
		public void Rebuild()
		{
			this._activeProcessedArea = Rectangle.Empty;
			this._workingProcessedArea = Rectangle.Empty;
			this._state = LightingEngine.EngineState.MinimapUpdate;
			this._activeLightMap = new LightMap();
			this._workingLightMap = new LightMap();
		}

		// Token: 0x06002D54 RID: 11604 RVA: 0x005A85EC File Offset: 0x005A67EC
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

		// Token: 0x06002D55 RID: 11605 RVA: 0x005A86EC File Offset: 0x005A68EC
		internal void AddGameplaySnapshotComponents()
		{
			StateSnapshot.Gameplay.AddCollection<LightingEngine.PerFrameLight>("NewLightingEngine._perFrameLights", this._perFrameLights);
			StateSnapshot.Gameplay.AddCollection<LightingEngine.PerFrameLight>("NewLightingEngine._oldPerFrameLights", this._oldPerFrameLights);
			StateSnapshot.Gameplay.AddVal<uint>("NewLightingEngine._perFrameLightSwapUpdateCount", () => this._perFrameLightSwapUpdateCount, delegate(uint v)
			{
				this._perFrameLightSwapUpdateCount = v;
			});
		}

		// Token: 0x04005E03 RID: 24067
		public const int AREA_PADDING = 28;

		// Token: 0x04005E04 RID: 24068
		private const int NON_VISIBLE_PADDING = 18;

		// Token: 0x04005E05 RID: 24069
		private uint _perFrameLightSwapUpdateCount;

		// Token: 0x04005E06 RID: 24070
		private List<LightingEngine.PerFrameLight> _perFrameLights = new List<LightingEngine.PerFrameLight>();

		// Token: 0x04005E07 RID: 24071
		private List<LightingEngine.PerFrameLight> _oldPerFrameLights = new List<LightingEngine.PerFrameLight>();

		// Token: 0x04005E08 RID: 24072
		private TileLightScanner _tileScanner = new TileLightScanner();

		// Token: 0x04005E09 RID: 24073
		private LightMap _activeLightMap = new LightMap();

		// Token: 0x04005E0A RID: 24074
		private Rectangle _activeProcessedArea;

		// Token: 0x04005E0B RID: 24075
		private LightMap _workingLightMap = new LightMap();

		// Token: 0x04005E0C RID: 24076
		private Rectangle _workingProcessedArea;

		// Token: 0x04005E0D RID: 24077
		private LightingEngine.EngineState _state;

		// Token: 0x020004A3 RID: 1187
		private enum EngineState
		{
			// Token: 0x04005E0F RID: 24079
			MinimapUpdate,
			// Token: 0x04005E10 RID: 24080
			ExportMetrics,
			// Token: 0x04005E11 RID: 24081
			Scan,
			// Token: 0x04005E12 RID: 24082
			Blur,
			// Token: 0x04005E13 RID: 24083
			Max
		}

		// Token: 0x020004A4 RID: 1188
		private struct PerFrameLight
		{
			// Token: 0x06002D59 RID: 11609 RVA: 0x005A879A File Offset: 0x005A699A
			public PerFrameLight(Point position, Vector3 color)
			{
				this.Position = position;
				this.Color = color;
			}

			// Token: 0x04005E14 RID: 24084
			public readonly Point Position;

			// Token: 0x04005E15 RID: 24085
			public readonly Vector3 Color;
		}
	}
}

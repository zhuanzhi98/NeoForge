using System;
using System.Buffers;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Godot;
using Godot.Collections;
using ImGuiNET;

namespace ImGuiGodot.Internal;

internal class RdRenderer : IRenderer, IDisposable
{
	protected readonly RenderingDevice RD;

	private readonly Color[] _clearColors = new Color[1]
	{
		new Color(0f, 0f, 0f, 0f)
	};

	private readonly Rid _shader;

	private readonly Rid _pipeline;

	private readonly Rid _sampler;

	private readonly long _vtxFormat;

	private readonly System.Collections.Generic.Dictionary<Rid, Rid> _framebuffers = new System.Collections.Generic.Dictionary<Rid, Rid>();

	private readonly float[] _scale = new float[2];

	private readonly float[] _translate = new float[2];

	private readonly byte[] _pcbuf = new byte[16];

	private readonly ArrayPool<byte> _bufPool = ArrayPool<byte>.Create();

	private Rid _idxBuffer;

	private int _idxBufferSize;

	private Rid _vtxBuffer;

	private int _vtxBufferSize;

	private readonly System.Collections.Generic.Dictionary<nint, Rid> _uniformSets = new System.Collections.Generic.Dictionary<nint, Rid>(8);

	private readonly HashSet<nint> _usedTextures = new HashSet<nint>(8);

	private readonly Rect2 _zeroRect = new Rect2(new Vector2(0f, 0f), new Vector2(0f, 0f));

	private readonly Array<Rid> _srcBuffers = new Array<Rid>();

	private readonly long[] _vtxOffsets = new long[3];

	private readonly Array<RDUniform> _uniformArray = new Array<RDUniform>();

	public string Name => "godot4_net_rd";

	public RdRenderer()
	{
		RD = RenderingServer.GetRenderingDevice();
		if (RD == null)
		{
			throw new RdRendererException("failed to get RenderingDevice");
		}
		using RDShaderFile rDShaderFile = ResourceLoader.Load<RDShaderFile>("res://addons/imgui-godot/data/ImGuiShader.glsl", null, ResourceLoader.CacheMode.Reuse);
		_shader = RD.ShaderCreateFromSpirV(rDShaderFile.GetSpirV());
		if (!_shader.IsValid)
		{
			throw new RdRendererException("failed to create shader");
		}
		uint stride = (uint)Marshal.SizeOf<ImDrawVert>();
		using RDVertexAttribute item = new RDVertexAttribute
		{
			Location = 0u,
			Format = RenderingDevice.DataFormat.R32G32Sfloat,
			Stride = stride,
			Offset = 0u
		};
		using RDVertexAttribute item2 = new RDVertexAttribute
		{
			Location = 1u,
			Format = RenderingDevice.DataFormat.R32G32Sfloat,
			Stride = stride,
			Offset = 8u
		};
		using RDVertexAttribute item3 = new RDVertexAttribute
		{
			Location = 2u,
			Format = RenderingDevice.DataFormat.R8G8B8A8Unorm,
			Stride = stride,
			Offset = 16u
		};
		Array<RDVertexAttribute> vertexDescriptions = new Array<RDVertexAttribute> { item, item2, item3 };
		_vtxFormat = RD.VertexFormatCreate(vertexDescriptions);
		using RDPipelineColorBlendStateAttachment item4 = new RDPipelineColorBlendStateAttachment
		{
			EnableBlend = true,
			SrcColorBlendFactor = RenderingDevice.BlendFactor.SrcAlpha,
			DstColorBlendFactor = RenderingDevice.BlendFactor.OneMinusSrcAlpha,
			ColorBlendOp = RenderingDevice.BlendOperation.Add,
			SrcAlphaBlendFactor = RenderingDevice.BlendFactor.One,
			DstAlphaBlendFactor = RenderingDevice.BlendFactor.OneMinusSrcAlpha,
			AlphaBlendOp = RenderingDevice.BlendOperation.Add
		};
		using RDPipelineColorBlendState rDPipelineColorBlendState = new RDPipelineColorBlendState
		{
			BlendConstant = new Color(0f, 0f, 0f, 0f)
		};
		rDPipelineColorBlendState.Attachments.Add(item4);
		using RDPipelineRasterizationState rasterizationState = new RDPipelineRasterizationState
		{
			FrontFace = RenderingDevice.PolygonFrontFace.CounterClockwise
		};
		using RDAttachmentFormat item5 = new RDAttachmentFormat
		{
			Format = RenderingDevice.DataFormat.R8G8B8A8Unorm,
			Samples = RenderingDevice.TextureSamples.Samples1,
			UsageFlags = 2u
		};
		long framebufferFormat = RD.FramebufferFormatCreate(new Array<RDAttachmentFormat> { item5 });
		_pipeline = RD.RenderPipelineCreate(_shader, framebufferFormat, _vtxFormat, RenderingDevice.RenderPrimitive.Triangles, rasterizationState, new RDPipelineMultisampleState(), new RDPipelineDepthStencilState(), rDPipelineColorBlendState, (RenderingDevice.PipelineDynamicStateFlags)0L);
		if (!_pipeline.IsValid)
		{
			throw new RdRendererException("failed to create pipeline");
		}
		using RDSamplerState state = new RDSamplerState
		{
			MinFilter = RenderingDevice.SamplerFilter.Linear,
			MagFilter = RenderingDevice.SamplerFilter.Linear,
			MipFilter = RenderingDevice.SamplerFilter.Linear,
			RepeatU = RenderingDevice.SamplerRepeatMode.Repeat,
			RepeatV = RenderingDevice.SamplerRepeatMode.Repeat,
			RepeatW = RenderingDevice.SamplerRepeatMode.Repeat
		};
		_sampler = RD.SamplerCreate(state);
		if (!_sampler.IsValid)
		{
			throw new RdRendererException("failed to create sampler");
		}
		_srcBuffers.Resize(3);
		_uniformArray.Resize(1);
	}

	public void InitViewport(Rid vprid)
	{
		RenderingServer.ViewportSetClearMode(vprid, RenderingServer.ViewportClearMode.Never);
	}

	public void CloseViewport(Rid vprid)
	{
	}

	private void SetupBuffers(ImDrawDataPtr drawData)
	{
		int num = Marshal.SizeOf<ImDrawVert>();
		int num2 = 0;
		int num3 = 0;
		int num4 = drawData.TotalIdxCount * 2;
		byte[] array = _bufPool.Rent(num4);
		int num5 = drawData.TotalVtxCount * num;
		byte[] array2 = _bufPool.Rent(num5);
		for (int i = 0; i < drawData.CmdLists.Size; i++)
		{
			ImDrawListPtr imDrawListPtr = drawData.CmdLists[i];
			int num6 = imDrawListPtr.VtxBuffer.Size * num;
			Marshal.Copy(imDrawListPtr.VtxBuffer.Data, array2, num3, num6);
			num3 += num6;
			int num7 = imDrawListPtr.IdxBuffer.Size * 2;
			Marshal.Copy(imDrawListPtr.IdxBuffer.Data, array, num2, num7);
			num2 += num7;
			for (int j = 0; j < imDrawListPtr.CmdBuffer.Size; j++)
			{
				nint texID = imDrawListPtr.CmdBuffer[j].GetTexID();
				if (texID == IntPtr.Zero)
				{
					continue;
				}
				Rid rid = Util.ConstructRid((ulong)texID);
				if (!RD.TextureIsValid(rid))
				{
					continue;
				}
				_usedTextures.Add(texID);
				if (!_uniformSets.ContainsKey(texID))
				{
					using RDUniform rDUniform = new RDUniform
					{
						Binding = 0,
						UniformType = RenderingDevice.UniformType.SamplerWithTexture
					};
					rDUniform.AddId(_sampler);
					rDUniform.AddId(rid);
					_uniformArray[0] = rDUniform;
					_uniformSets[texID] = RD.UniformSetCreate(_uniformArray, _shader, 0u);
				}
			}
		}
		RD.BufferUpdate(_idxBuffer, 0u, (uint)num4, array);
		_bufPool.Return(array);
		RD.BufferUpdate(_vtxBuffer, 0u, (uint)num5, array2);
		_bufPool.Return(array2);
	}

	protected static void ReplaceTextureRids(ImDrawDataPtr drawData)
	{
		for (int i = 0; i < drawData.CmdLists.Size; i++)
		{
			ImDrawListPtr imDrawListPtr = drawData.CmdLists[i];
			for (int j = 0; j < imDrawListPtr.CmdBuffer.Size; j++)
			{
				ImDrawCmdPtr imDrawCmdPtr = imDrawListPtr.CmdBuffer[j];
				imDrawCmdPtr.TextureId = (nint)RenderingServer.TextureGetRdTexture(Util.ConstructRid((ulong)imDrawCmdPtr.TextureId)).Id;
			}
		}
	}

	protected void FreeUnusedTextures()
	{
		foreach (nint key in _uniformSets.Keys)
		{
			if (!_usedTextures.Contains(key))
			{
				RD.FreeRid(_uniformSets[key]);
				_uniformSets.Remove(key);
			}
		}
		_usedTextures.Clear();
	}

	public void Render()
	{
		ImGuiPlatformIOPtr platformIO = ImGui.GetPlatformIO();
		for (int i = 0; i < platformIO.Viewports.Size; i++)
		{
			ImGuiViewportPtr imGuiViewportPtr = platformIO.Viewports[i];
			if (!imGuiViewportPtr.Flags.HasFlag(ImGuiViewportFlags.IsMinimized))
			{
				ReplaceTextureRids(imGuiViewportPtr.DrawData);
				Rid vprid = Util.ConstructRid((ulong)imGuiViewportPtr.RendererUserData);
				RenderOne(GetFramebuffer(vprid), imGuiViewportPtr.DrawData);
			}
		}
		FreeUnusedTextures();
	}

	protected void RenderOne(Rid fb, ImDrawDataPtr drawData)
	{
		if (!fb.IsValid)
		{
			return;
		}
		int num = Marshal.SizeOf<ImDrawVert>();
		_scale[0] = 2f / drawData.DisplaySize.X;
		_scale[1] = 2f / drawData.DisplaySize.Y;
		_translate[0] = -1f - drawData.DisplayPos.X * _scale[0];
		_translate[1] = -1f - drawData.DisplayPos.Y * _scale[1];
		Buffer.BlockCopy(_scale, 0, _pcbuf, 0, 8);
		Buffer.BlockCopy(_translate, 0, _pcbuf, 8, 8);
		if (_idxBufferSize < drawData.TotalIdxCount)
		{
			if (_idxBuffer.IsValid)
			{
				RD.FreeRid(_idxBuffer);
			}
			_idxBuffer = RD.IndexBufferCreate((uint)drawData.TotalIdxCount, RenderingDevice.IndexBufferFormat.Uint16, null, useRestartIndices: false, (RenderingDevice.BufferCreationBits)0L);
			_idxBufferSize = drawData.TotalIdxCount;
		}
		if (_vtxBufferSize < drawData.TotalVtxCount)
		{
			if (_vtxBuffer.IsValid)
			{
				RD.FreeRid(_vtxBuffer);
			}
			_vtxBuffer = RD.VertexBufferCreate((uint)(drawData.TotalVtxCount * num), null, (RenderingDevice.BufferCreationBits)0L);
			_vtxBufferSize = drawData.TotalVtxCount;
		}
		foreach (var (key, uniformSet) in _uniformSets)
		{
			if (!RD.UniformSetIsValid(uniformSet))
			{
				_uniformSets.Remove(key);
			}
		}
		if (drawData.CmdListsCount > 0)
		{
			SetupBuffers(drawData);
		}
		long drawList = RD.DrawListBegin(fb, RenderingDevice.DrawFlags.ClearAll, _clearColors, 1f, 0u, _zeroRect);
		RD.DrawListBindRenderPipeline(drawList, _pipeline);
		RD.DrawListSetPushConstant(drawList, _pcbuf, (uint)_pcbuf.Length);
		int num3 = 0;
		int num4 = 0;
		for (int i = 0; i < drawData.CmdLists.Size; i++)
		{
			ImDrawListPtr imDrawListPtr = drawData.CmdLists[i];
			for (int j = 0; j < imDrawListPtr.CmdBuffer.Size; j++)
			{
				ImDrawCmdPtr imDrawCmdPtr = imDrawListPtr.CmdBuffer[j];
				if (imDrawCmdPtr.ElemCount != 0 && _uniformSets.ContainsKey(imDrawCmdPtr.GetTexID()))
				{
					Rid rid2 = RD.IndexArrayCreate(_idxBuffer, (uint)(imDrawCmdPtr.IdxOffset + num3), imDrawCmdPtr.ElemCount);
					long num5 = (imDrawCmdPtr.VtxOffset + num4) * num;
					Array<Rid> srcBuffers = _srcBuffers;
					Array<Rid> srcBuffers2 = _srcBuffers;
					Rid rid3 = (_srcBuffers[2] = _vtxBuffer);
					Rid value = (srcBuffers2[1] = rid3);
					srcBuffers[0] = value;
					_vtxOffsets[0] = (_vtxOffsets[1] = (_vtxOffsets[2] = num5));
					Rid rid5 = RD.VertexArrayCreate((uint)imDrawListPtr.VtxBuffer.Size, _vtxFormat, _srcBuffers, _vtxOffsets);
					RD.DrawListBindUniformSet(drawList, _uniformSets[imDrawCmdPtr.GetTexID()], 0u);
					RD.DrawListBindIndexArray(drawList, rid2);
					RD.DrawListBindVertexArray(drawList, rid5);
					Rect2 value2 = new Rect2(imDrawCmdPtr.ClipRect.X, imDrawCmdPtr.ClipRect.Y, imDrawCmdPtr.ClipRect.Z - imDrawCmdPtr.ClipRect.X, imDrawCmdPtr.ClipRect.W - imDrawCmdPtr.ClipRect.Y);
					value2.Position -= (Vector2)drawData.DisplayPos.ToVector2I();
					RD.DrawListEnableScissor(drawList, value2);
					RD.DrawListDraw(drawList, useIndices: true, 1u);
					RD.FreeRid(rid2);
					RD.FreeRid(rid5);
				}
			}
			num3 += imDrawListPtr.IdxBuffer.Size;
			num4 += imDrawListPtr.VtxBuffer.Size;
		}
		RD.DrawListEnd();
	}

	public void OnHide()
	{
	}

	public void Dispose()
	{
		RD.FreeRid(_sampler);
		RD.FreeRid(_shader);
		if (_idxBuffer.IsValid)
		{
			RD.FreeRid(_idxBuffer);
		}
		if (_vtxBuffer.IsValid)
		{
			RD.FreeRid(_vtxBuffer);
		}
	}

	protected Rid GetFramebuffer(Rid vprid)
	{
		if (!vprid.IsValid)
		{
			return default(Rid);
		}
		if (_framebuffers.TryGetValue(vprid, out var value) && RD.FramebufferIsValid(value))
		{
			return value;
		}
		Rid item = RenderingServer.TextureGetRdTexture(RenderingServer.ViewportGetTexture(vprid));
		value = RD.FramebufferCreate(new Array<Rid> { item }, -1L);
		_framebuffers[vprid] = value;
		return value;
	}
}

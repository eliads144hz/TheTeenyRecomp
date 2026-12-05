using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace TMPro
{
	[RequireComponent(typeof(UnityEngine.RectTransform))]
	[RequireComponent(typeof(UnityEngine.CanvasRenderer))]
	[ExecuteInEditMode]
	[DisallowMultipleComponent]
	[SelectionBase]
	public class TextMeshProUGUI : TMP_Text, ILayoutElement
	{
		private bool m_isRebuildingLayout;

		[SerializeField]
		private bool m_hasFontAssetChanged;

		[SerializeField]
		protected TMP_SubMeshUI[] m_subTextObjects = new TMP_SubMeshUI[8];

		private float m_previousLossyScaleY = -1f;

		private Vector3[] m_RectTransformCorners = new Vector3[4];

		private CanvasRenderer m_canvasRenderer;

		private Canvas m_canvas;

		private bool m_isFirstAllocation;

		private int m_max_characters = 8;

		private bool m_isMaskingEnabled;

		[SerializeField]
		private Material m_baseMaterial;

		private bool m_isScrollRegionSet;

		private int m_stencilID;

		[SerializeField]
		private Vector4 m_maskOffset;

		private Matrix4x4 m_EnvMapMatrix;

		[NonSerialized]
		private bool m_isRegisteredForEvents;

		private int m_recursiveCountA;

		private int loopCountA;

		public override Material materialForRendering
		{
			get
			{
				return TMP_MaterialManager.GetMaterialForRendering(this, m_sharedMaterial);
			}
		}

		public override bool autoSizeTextContainer
		{
			get
			{
				return m_autoSizeTextContainer;
			}
			set
			{
				if (m_autoSizeTextContainer == value)
				{
					return;
				}
				m_autoSizeTextContainer = value;
				if (m_autoSizeTextContainer)
				{
					CanvasUpdateRegistry.RegisterCanvasElementForLayoutRebuild(this);
					SetLayoutDirty();
				}
			}
		}

		public override Mesh mesh
		{
			get
			{
				return m_mesh;
			}
		}

		public new CanvasRenderer canvasRenderer
		{
			get
			{
				if (m_canvasRenderer == null)
				{
					m_canvasRenderer = GetComponent<CanvasRenderer>();
				}
				return m_canvasRenderer;
			}
		}

		public Vector4 maskOffset
		{
			get
			{
				return m_maskOffset;
			}
			set
			{
				m_maskOffset = value;
				UpdateMask();
				m_havePropertiesChanged = true;
			}
		}

		public void CalculateLayoutInputHorizontal()
		{
			if (gameObject.activeInHierarchy && (m_isCalculateSizeRequired || m_rectTransform.hasChanged))
			{
				m_preferredWidth = GetPreferredWidth();
				ComputeMarginSize();
				m_isLayoutDirty = true;
			}
		}

		public void CalculateLayoutInputVertical()
		{
			if (!gameObject.activeInHierarchy)
			{
				return;
			}
			if (m_isCalculateSizeRequired || m_rectTransform.hasChanged)
			{
				m_preferredHeight = GetPreferredHeight();
				ComputeMarginSize();
				m_isLayoutDirty = true;
			}
			m_isCalculateSizeRequired = false;
		}

		public override void SetVerticesDirty()
		{
			if (m_verticesAlreadyDirty || this == null || !IsActive() || CanvasUpdateRegistry.IsRebuildingGraphics())
			{
				return;
			}
			m_verticesAlreadyDirty = true;
			CanvasUpdateRegistry.RegisterCanvasElementForGraphicRebuild(this);
			if (m_OnDirtyVertsCallback != null)
			{
				m_OnDirtyVertsCallback();
			}
		}

		public override void SetLayoutDirty()
		{
			m_isPreferredWidthDirty = true;
			m_isPreferredHeightDirty = true;
			if (m_layoutAlreadyDirty || this == null || !IsActive())
			{
				return;
			}
			m_layoutAlreadyDirty = true;
			LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
			m_isLayoutDirty = true;
			if (m_OnDirtyLayoutCallback != null)
			{
				m_OnDirtyLayoutCallback();
			}
		}

		public override void SetMaterialDirty()
		{
			if (!(this == null) && IsActive() && !CanvasUpdateRegistry.IsRebuildingGraphics())
			{
				m_isMaterialDirty = true;
				CanvasUpdateRegistry.RegisterCanvasElementForGraphicRebuild(this);
				if (m_OnDirtyMaterialCallback != null)
				{
					m_OnDirtyMaterialCallback();
				}
			}
		}

		public override void SetAllDirty()
		{
			SetLayoutDirty();
			SetVerticesDirty();
			SetMaterialDirty();
		}

		public override void Rebuild(CanvasUpdate update)
		{
			if (this == null)
			{
				return;
			}
			if (update == CanvasUpdate.Prelayout)
			{
				if (m_autoSizeTextContainer)
				{
					m_rectTransform.sizeDelta = GetPreferredValues(float.PositiveInfinity, float.PositiveInfinity);
				}
			}
			else if (update == CanvasUpdate.PreRender)
			{
				OnPreRenderCanvas();
				m_verticesAlreadyDirty = false;
				m_layoutAlreadyDirty = false;
				if (m_isMaterialDirty)
				{
					UpdateMaterial();
					m_isMaterialDirty = false;
				}
			}
		}

		private void UpdateSubObjectPivot()
		{
			if (m_textInfo != null)
			{
				for (int i = 1; i < m_subTextObjects.Length && m_subTextObjects[i] != null; i++)
				{
					m_subTextObjects[i].SetPivotDirty();
				}
			}
		}

		public override Material GetModifiedMaterial(Material baseMaterial)
		{
			Material material = baseMaterial;
			if (m_ShouldRecalculateStencil)
			{
				m_stencilID = TMP_MaterialManager.GetStencilID(gameObject);
				m_ShouldRecalculateStencil = false;
			}
			if (m_stencilID > 0)
			{
				material = TMP_MaterialManager.GetStencilMaterial(baseMaterial, m_stencilID);
				if (m_MaskMaterial != null)
				{
					TMP_MaterialManager.ReleaseStencilMaterial(m_MaskMaterial);
				}
				m_MaskMaterial = material;
			}
			return material;
		}

		protected override void UpdateMaterial()
		{
			if (!(m_sharedMaterial == null))
			{
				if (m_canvasRenderer == null)
				{
					m_canvasRenderer = canvasRenderer;
				}
				m_canvasRenderer.materialCount = 1;
				m_canvasRenderer.SetMaterial(materialForRendering, 0);
			}
		}

		public override void RecalculateClipping()
		{
			base.RecalculateClipping();
		}

		public override void RecalculateMasking()
		{
			m_ShouldRecalculateStencil = true;
			SetMaterialDirty();
		}

		public override void Cull(Rect clipRect, bool validRect)
		{
			if (!m_ignoreRectMaskCulling)
			{
				base.Cull(clipRect, validRect);
			}
		}

		public override void UpdateMeshPadding()
		{
			m_padding = ShaderUtilities.GetPadding(m_sharedMaterial, m_enableExtraPadding, m_isUsingBold);
			m_isMaskingEnabled = ShaderUtilities.IsMaskingEnabled(m_sharedMaterial);
			m_havePropertiesChanged = true;
			checkPaddingRequired = false;
			if (m_textInfo != null)
			{
				for (int i = 1; i < m_textInfo.materialCount; i++)
				{
					m_subTextObjects[i].UpdateMeshPadding(m_enableExtraPadding, m_isUsingBold);
				}
			}
		}

		protected override void InternalCrossFadeColor(Color targetColor, float duration, bool ignoreTimeScale, bool useAlpha)
		{
			int materialCount = m_textInfo.materialCount;
			for (int i = 1; i < materialCount; i++)
			{
				m_subTextObjects[i].CrossFadeColor(targetColor, duration, ignoreTimeScale, useAlpha);
			}
		}

		protected override void InternalCrossFadeAlpha(float alpha, float duration, bool ignoreTimeScale)
		{
			int materialCount = m_textInfo.materialCount;
			for (int i = 1; i < materialCount; i++)
			{
				m_subTextObjects[i].CrossFadeAlpha(alpha, duration, ignoreTimeScale);
			}
		}

		public override void ForceMeshUpdate()
		{
			m_havePropertiesChanged = true;
			OnPreRenderCanvas();
		}

		public override void ForceMeshUpdate(bool ignoreInactive)
		{
			m_havePropertiesChanged = true;
			m_ignoreActiveState = true;
			OnPreRenderCanvas();
		}

		public override TMP_TextInfo GetTextInfo(string text)
		{
			StringToCharArray(text, ref m_char_buffer);
			SetArraySizes(m_char_buffer);
			m_renderMode = TextRenderFlags.DontRender;
			ComputeMarginSize();
			if (m_canvas == null)
			{
				m_canvas = canvas;
			}
			GenerateTextMesh();
			m_renderMode = TextRenderFlags.Render;
			return m_textInfo;
		}

		public override void ClearMesh()
		{
			m_canvasRenderer.SetMesh(null);
			for (int i = 1; i < m_subTextObjects.Length && m_subTextObjects[i] != null; i++)
			{
				m_subTextObjects[i].canvasRenderer.SetMesh(null);
			}
		}

		public override void UpdateGeometry(Mesh mesh, int index)
		{
			mesh.RecalculateBounds();
			if (index == 0)
			{
				m_canvasRenderer.SetMesh(mesh);
			}
			else
			{
				m_subTextObjects[index].canvasRenderer.SetMesh(mesh);
			}
		}

		public override void UpdateVertexData(TMP_VertexDataUpdateFlags flags)
		{
			int materialCount = m_textInfo.materialCount;
			for (int i = 0; i < materialCount; i++)
			{
				Mesh mesh = (i != 0) ? m_subTextObjects[i].mesh : m_mesh;
				if ((flags & TMP_VertexDataUpdateFlags.Vertices) == TMP_VertexDataUpdateFlags.Vertices)
				{
					mesh.vertices = m_textInfo.meshInfo[i].vertices;
				}
				if ((flags & TMP_VertexDataUpdateFlags.Uv0) == TMP_VertexDataUpdateFlags.Uv0)
				{
					mesh.uv = m_textInfo.meshInfo[i].uvs0;
				}
				if ((flags & TMP_VertexDataUpdateFlags.Uv2) == TMP_VertexDataUpdateFlags.Uv2)
				{
					mesh.uv2 = m_textInfo.meshInfo[i].uvs2;
				}
				if ((flags & TMP_VertexDataUpdateFlags.Colors32) == TMP_VertexDataUpdateFlags.Colors32)
				{
					mesh.colors32 = m_textInfo.meshInfo[i].colors32;
				}
				mesh.RecalculateBounds();
				if (i == 0)
				{
					m_canvasRenderer.SetMesh(mesh);
				}
				else
				{
					m_subTextObjects[i].canvasRenderer.SetMesh(mesh);
				}
			}
		}

		public override void UpdateVertexData()
		{
			int materialCount = m_textInfo.materialCount;
			for (int i = 0; i < materialCount; i++)
			{
				Mesh mesh;
				if (i == 0)
				{
					mesh = m_mesh;
				}
				else
				{
					m_textInfo.meshInfo[i].ClearUnusedVertices();
					mesh = m_subTextObjects[i].mesh;
				}
				mesh.vertices = m_textInfo.meshInfo[i].vertices;
				mesh.uv = m_textInfo.meshInfo[i].uvs0;
				mesh.uv2 = m_textInfo.meshInfo[i].uvs2;
				mesh.colors32 = m_textInfo.meshInfo[i].colors32;
				mesh.RecalculateBounds();
				if (i == 0)
				{
					m_canvasRenderer.SetMesh(mesh);
				}
				else
				{
					m_subTextObjects[i].canvasRenderer.SetMesh(mesh);
				}
			}
		}

		public void UpdateFontAsset()
		{
			LoadFontAsset();
		}

		protected override void Awake()
		{
			m_canvas = canvas;
			m_isOrthographic = true;
			m_rectTransform = gameObject.GetComponent<RectTransform>();
			if (m_rectTransform == null)
			{
				m_rectTransform = gameObject.AddComponent<RectTransform>();
			}
			m_canvasRenderer = GetComponent<CanvasRenderer>();
			if (m_canvasRenderer == null)
			{
				m_canvasRenderer = gameObject.AddComponent<CanvasRenderer>();
			}
			if (m_mesh == null)
			{
				m_mesh = new Mesh();
				m_mesh.hideFlags = HideFlags.HideAndDontSave;
			}
			LoadDefaultSettings();
			LoadFontAsset();
			TMP_StyleSheet.LoadDefaultStyleSheet();
			if (m_char_buffer == null)
			{
				m_char_buffer = new int[m_max_characters];
			}
			m_cached_TextElement = new TMP_Glyph();
			m_isFirstAllocation = true;
			if (m_textInfo == null)
			{
				m_textInfo = new TMP_TextInfo(this);
			}
			if (m_fontAsset == null)
			{
				Debug.LogWarning("Please assign a Font Asset to this " + transform.name + " gameobject.", this);
				return;
			}
			TMP_SubMeshUI[] subTextObjects = GetComponentsInChildren<TMP_SubMeshUI>();
			if (subTextObjects.Length > 0)
			{
				for (int i = 0; i < subTextObjects.Length; i++)
				{
					m_subTextObjects[i + 1] = subTextObjects[i];
				}
			}
			m_isInputParsingRequired = true;
			m_havePropertiesChanged = true;
			m_isCalculateSizeRequired = true;
			m_isAwake = true;
		}

		protected override void OnEnable()
		{
			if (!m_isRegisteredForEvents)
			{
				m_isRegisteredForEvents = true;
			}
			m_canvas = GetCanvas();
			SetActiveSubMeshes(true);
			GraphicRegistry.RegisterGraphicForCanvas(m_canvas, this);
			ComputeMarginSize();
			m_verticesAlreadyDirty = false;
			m_layoutAlreadyDirty = false;
			m_ShouldRecalculateStencil = true;
			m_isInputParsingRequired = true;
			SetAllDirty();
			RecalculateClipping();
		}

		protected override void OnDisable()
		{
			if (m_MaskMaterial != null)
			{
				TMP_MaterialManager.ReleaseStencilMaterial(m_MaskMaterial);
				m_MaskMaterial = null;
			}
			GraphicRegistry.UnregisterGraphicForCanvas(m_canvas, this);
			CanvasUpdateRegistry.UnRegisterCanvasElementForRebuild(this);
			if (m_canvasRenderer != null)
			{
				m_canvasRenderer.Clear();
			}
			SetActiveSubMeshes(false);
			LayoutRebuilder.MarkLayoutForRebuild(m_rectTransform);
			RecalculateClipping();
		}

		protected override void OnDestroy()
		{
			GraphicRegistry.UnregisterGraphicForCanvas(m_canvas, this);
			if (m_mesh != null)
			{
				UnityEngine.Object.DestroyImmediate(m_mesh);
			}
			if (m_MaskMaterial != null)
			{
				TMP_MaterialManager.ReleaseStencilMaterial(m_MaskMaterial);
				m_MaskMaterial = null;
			}
			m_isRegisteredForEvents = false;
		}

		protected override void LoadFontAsset()
		{
			ShaderUtilities.GetShaderPropertyIDs();
			if (m_fontAsset == null)
			{
				if (TMP_Settings.defaultFontAsset != null)
				{
					m_fontAsset = TMP_Settings.defaultFontAsset;
				}
				else
				{
					m_fontAsset = Resources.Load("Fonts & Materials/LiberationSans SDF", typeof(TMP_FontAsset)) as TMP_FontAsset;
				}
				if (m_fontAsset == null)
				{
					Debug.LogWarning("The LiberationSans SDF Font Asset was not found. There is no Font Asset assigned to " + gameObject.name + ".", this);
					return;
				}
				if (m_fontAsset.characterDictionary == null)
				{
					Debug.Log("Dictionary is Null!");
				}
				m_sharedMaterial = m_fontAsset.material;
			}
			else
			{
				if (m_fontAsset.characterDictionary == null)
				{
					m_fontAsset.ReadFontDefinition();
				}
				if (m_sharedMaterial == null && m_baseMaterial != null)
				{
					m_sharedMaterial = m_baseMaterial;
					m_baseMaterial = null;
				}
				if (m_sharedMaterial == null || m_sharedMaterial.GetTexture(ShaderUtilities.ID_MainTex) == null || m_fontAsset.atlas.GetInstanceID() != m_sharedMaterial.GetTexture(ShaderUtilities.ID_MainTex).GetInstanceID())
				{
					if (m_fontAsset.material == null)
					{
						Debug.LogWarning("The Font Atlas Texture of the Font Asset " + m_fontAsset.name + " assigned to " + gameObject.name + " is missing.", this);
					}
					else
					{
						m_sharedMaterial = m_fontAsset.material;
					}
				}
			}
			GetSpecialCharacters(m_fontAsset);
			m_padding = GetPaddingForMaterial();
			SetMaterialDirty();
		}

		private Canvas GetCanvas()
		{
			Canvas result = null;
			List<Canvas> list = TMP_ListPool<Canvas>.Get();
			gameObject.GetComponentsInParent(false, list);
			if (list.Count > 0)
			{
				for (int i = 0; i < list.Count; i++)
				{
					if (list[i].isActiveAndEnabled)
					{
						result = list[i];
						break;
					}
				}
			}
			TMP_ListPool<Canvas>.Release(list);
			return result;
		}

		private void UpdateEnvMapMatrix()
		{
			if (m_sharedMaterial.HasProperty(ShaderUtilities.ID_EnvMap) && !(m_sharedMaterial.GetTexture(ShaderUtilities.ID_EnvMap) == null))
			{
				Vector3 euler = m_sharedMaterial.GetVector(ShaderUtilities.ID_EnvMatrixRotation);
				m_EnvMapMatrix = Matrix4x4.TRS(Vector3.zero, Quaternion.Euler(euler), Vector3.one);
				m_sharedMaterial.SetMatrix(ShaderUtilities.ID_EnvMatrix, m_EnvMapMatrix);
			}
		}

		private void EnableMasking()
		{
			if (m_fontMaterial == null)
			{
				m_fontMaterial = CreateMaterialInstance(m_sharedMaterial);
				m_canvasRenderer.SetMaterial(m_fontMaterial, m_sharedMaterial.GetTexture(ShaderUtilities.ID_MainTex));
			}
			m_sharedMaterial = m_fontMaterial;
			if (m_sharedMaterial.HasProperty(ShaderUtilities.ID_ClipRect))
			{
				m_sharedMaterial.EnableKeyword(ShaderUtilities.Keyword_MASK_SOFT);
				m_sharedMaterial.DisableKeyword(ShaderUtilities.Keyword_MASK_HARD);
				m_sharedMaterial.DisableKeyword(ShaderUtilities.Keyword_MASK_TEX);
				UpdateMask();
			}
			m_isMaskingEnabled = true;
		}

		private void DisableMasking()
		{
			if (m_fontMaterial != null)
			{
				if (m_stencilID > 0)
				{
					m_sharedMaterial = m_MaskMaterial;
				}
				m_canvasRenderer.SetMaterial(m_sharedMaterial, m_sharedMaterial.GetTexture(ShaderUtilities.ID_MainTex));
				UnityEngine.Object.DestroyImmediate(m_fontMaterial);
			}
			m_isMaskingEnabled = false;
		}

		private void UpdateMask()
		{
			if (m_rectTransform != null)
			{
				if (!ShaderUtilities.isInitialized)
				{
					ShaderUtilities.GetShaderPropertyIDs();
				}
				m_isScrollRegionSet = true;
				float softX = Mathf.Min(Mathf.Min(m_margin.x, m_margin.z), m_sharedMaterial.GetFloat(ShaderUtilities.ID_MaskSoftnessX));
				float softY = Mathf.Min(Mathf.Min(m_margin.y, m_margin.w), m_sharedMaterial.GetFloat(ShaderUtilities.ID_MaskSoftnessY));
				softX = ((softX <= 0f) ? 0f : softX);
				softY = ((softY <= 0f) ? 0f : softY);
				float z = (m_rectTransform.rect.width - Mathf.Max(m_margin.x, 0f) - Mathf.Max(m_margin.z, 0f)) / 2f + softX;
				float w = (m_rectTransform.rect.height - Mathf.Max(m_margin.y, 0f) - Mathf.Max(m_margin.w, 0f)) / 2f + softY;
				Vector2 center = m_rectTransform.localPosition + new Vector3((0.5f - m_rectTransform.pivot.x) * m_rectTransform.rect.width + (Mathf.Max(m_margin.x, 0f) - Mathf.Max(m_margin.z, 0f)) / 2f, (0.5f - m_rectTransform.pivot.y) * m_rectTransform.rect.height + (0f - Mathf.Max(m_margin.y, 0f) + Mathf.Max(m_margin.w, 0f)) / 2f);
				Vector4 clipRect = new Vector4(center.x, center.y, z, w);
				m_sharedMaterial.SetVector(ShaderUtilities.ID_ClipRect, clipRect);
			}
		}

		protected override Material GetMaterial(Material mat)
		{
			ShaderUtilities.GetShaderPropertyIDs();
			if (m_fontMaterial == null || m_fontMaterial.GetInstanceID() != mat.GetInstanceID())
			{
				m_fontMaterial = CreateMaterialInstance(mat);
			}
			m_sharedMaterial = m_fontMaterial;
			m_padding = GetPaddingForMaterial();
			m_ShouldRecalculateStencil = true;
			SetVerticesDirty();
			SetMaterialDirty();
			return m_sharedMaterial;
		}

		protected override Material[] GetMaterials(Material[] mats)
		{
			int materialCount = m_textInfo.materialCount;
			if (m_fontMaterials == null)
			{
				m_fontMaterials = new Material[materialCount];
			}
			else if (m_fontMaterials.Length != materialCount)
			{
				TMP_TextInfo.Resize(ref m_fontMaterials, materialCount, false);
			}
			for (int i = 0; i < materialCount; i++)
			{
				if (i == 0)
				{
					m_fontMaterials[i] = fontMaterial;
				}
				else
				{
					m_fontMaterials[i] = m_subTextObjects[i].material;
				}
			}
			m_fontSharedMaterials = m_fontMaterials;
			return m_fontMaterials;
		}

		protected override void SetSharedMaterial(Material mat)
		{
			m_sharedMaterial = mat;
			m_padding = GetPaddingForMaterial();
			SetMaterialDirty();
		}

		protected override Material[] GetSharedMaterials()
		{
			int materialCount = m_textInfo.materialCount;
			if (m_fontSharedMaterials == null)
			{
				m_fontSharedMaterials = new Material[materialCount];
			}
			else if (m_fontSharedMaterials.Length != materialCount)
			{
				TMP_TextInfo.Resize(ref m_fontSharedMaterials, materialCount, false);
			}
			for (int i = 0; i < materialCount; i++)
			{
				if (i == 0)
				{
					m_fontSharedMaterials[i] = m_sharedMaterial;
				}
				else
				{
					m_fontSharedMaterials[i] = m_subTextObjects[i].sharedMaterial;
				}
			}
			return m_fontSharedMaterials;
		}

		protected override void SetSharedMaterials(Material[] materials)
		{
			int materialCount = m_textInfo.materialCount;
			if (m_fontSharedMaterials == null)
			{
				m_fontSharedMaterials = new Material[materialCount];
			}
			else if (m_fontSharedMaterials.Length != materialCount)
			{
				TMP_TextInfo.Resize(ref m_fontSharedMaterials, materialCount, false);
			}
			for (int i = 0; i < materialCount; i++)
			{
				if (i == 0)
				{
					if (!(materials[i].GetTexture(ShaderUtilities.ID_MainTex) == null) && materials[i].GetTexture(ShaderUtilities.ID_MainTex).GetInstanceID() == m_sharedMaterial.GetTexture(ShaderUtilities.ID_MainTex).GetInstanceID())
					{
						m_sharedMaterial = (m_fontSharedMaterials[i] = materials[i]);
						m_padding = GetPaddingForMaterial(m_sharedMaterial);
					}
				}
				else if (!(materials[i].GetTexture(ShaderUtilities.ID_MainTex) == null) && materials[i].GetTexture(ShaderUtilities.ID_MainTex).GetInstanceID() == m_subTextObjects[i].sharedMaterial.GetTexture(ShaderUtilities.ID_MainTex).GetInstanceID() && m_subTextObjects[i].isDefaultMaterial)
				{
					m_subTextObjects[i].sharedMaterial = (m_fontSharedMaterials[i] = materials[i]);
				}
			}
		}

		protected override void SetOutlineThickness(float thickness)
		{
			if (m_fontMaterial != null && m_sharedMaterial.GetInstanceID() != m_fontMaterial.GetInstanceID())
			{
				m_sharedMaterial = m_fontMaterial;
				m_canvasRenderer.SetMaterial(m_sharedMaterial, m_sharedMaterial.GetTexture(ShaderUtilities.ID_MainTex));
			}
			else if (m_fontMaterial == null)
			{
				m_fontMaterial = CreateMaterialInstance(m_sharedMaterial);
				m_sharedMaterial = m_fontMaterial;
				m_canvasRenderer.SetMaterial(m_sharedMaterial, m_sharedMaterial.GetTexture(ShaderUtilities.ID_MainTex));
			}
			thickness = Mathf.Clamp01(thickness);
			m_sharedMaterial.SetFloat(ShaderUtilities.ID_OutlineWidth, thickness);
			m_padding = GetPaddingForMaterial();
		}

		protected override void SetFaceColor(Color32 color)
		{
			if (m_fontMaterial == null)
			{
				m_fontMaterial = CreateMaterialInstance(m_sharedMaterial);
			}
			m_sharedMaterial = m_fontMaterial;
			m_padding = GetPaddingForMaterial();
			m_sharedMaterial.SetColor(ShaderUtilities.ID_FaceColor, color);
		}

		protected override void SetOutlineColor(Color32 color)
		{
			if (m_fontMaterial == null)
			{
				m_fontMaterial = CreateMaterialInstance(m_sharedMaterial);
			}
			m_sharedMaterial = m_fontMaterial;
			m_padding = GetPaddingForMaterial();
			m_sharedMaterial.SetColor(ShaderUtilities.ID_OutlineColor, color);
		}

		protected override void SetShaderDepth()
		{
			if (!(m_canvas == null) && !(m_sharedMaterial == null))
			{
				if (m_canvas.renderMode == RenderMode.ScreenSpaceOverlay || m_isOverlay)
				{
					m_sharedMaterial.SetFloat(ShaderUtilities.ShaderTag_ZTestMode, 0f);
				}
				else
				{
					m_sharedMaterial.SetFloat(ShaderUtilities.ShaderTag_ZTestMode, 4f);
				}
			}
		}

		protected override void SetCulling()
		{
			if (m_isCullingEnabled)
			{
				Material mat = materialForRendering;
				if (mat != null)
				{
					mat.SetFloat("_CullMode", 2f);
				}
				for (int i = 1; i < m_subTextObjects.Length && m_subTextObjects[i] != null; i++)
				{
					mat = m_subTextObjects[i].materialForRendering;
					if (mat != null)
					{
						mat.SetFloat(ShaderUtilities.ShaderTag_CullMode, 2f);
					}
				}
				return;
			}
			Material mat2 = materialForRendering;
			if (mat2 != null)
			{
				mat2.SetFloat("_CullMode", 0f);
			}
			for (int j = 1; j < m_subTextObjects.Length && m_subTextObjects[j] != null; j++)
			{
				mat2 = m_subTextObjects[j].materialForRendering;
				if (mat2 != null)
				{
					mat2.SetFloat(ShaderUtilities.ShaderTag_CullMode, 0f);
				}
			}
		}

		private void SetPerspectiveCorrection()
		{
			if (m_isOrthographic)
			{
				m_sharedMaterial.SetFloat(ShaderUtilities.ID_PerspectiveFilter, 0f);
			}
			else
			{
				m_sharedMaterial.SetFloat(ShaderUtilities.ID_PerspectiveFilter, 0.875f);
			}
		}

		protected override float GetPaddingForMaterial(Material mat)
		{
			m_padding = ShaderUtilities.GetPadding(mat, m_enableExtraPadding, m_isUsingBold);
			m_isMaskingEnabled = ShaderUtilities.IsMaskingEnabled(m_sharedMaterial);
			m_isSDFShader = mat.HasProperty(ShaderUtilities.ID_WeightNormal);
			return m_padding;
		}

		protected override float GetPaddingForMaterial()
		{
			ShaderUtilities.GetShaderPropertyIDs();
			m_padding = ShaderUtilities.GetPadding(m_sharedMaterial, m_enableExtraPadding, m_isUsingBold);
			m_isMaskingEnabled = ShaderUtilities.IsMaskingEnabled(m_sharedMaterial);
			m_isSDFShader = m_sharedMaterial.HasProperty(ShaderUtilities.ID_WeightNormal);
			return m_padding;
		}

		private void SetMeshArrays(int size)
		{
			m_textInfo.meshInfo[0].ResizeMeshInfo(size);
			m_canvasRenderer.SetMesh(m_textInfo.meshInfo[0].mesh);
		}

		protected override int SetArraySizes(int[] chars)
		{
			int endIndex = 0;
			int spriteCount = 0;
			m_totalCharacterCount = 0;
			m_isUsingBold = false;
			m_isParsingText = false;
			tag_NoParsing = false;
			m_style = m_fontStyle;
			m_fontWeightInternal = (((m_style & FontStyles.Bold) == FontStyles.Bold) ? 700 : m_fontWeight);
			m_fontWeightStack.SetDefault(m_fontWeightInternal);
			m_currentFontAsset = m_fontAsset;
			m_currentMaterial = m_sharedMaterial;
			m_currentMaterialIndex = 0;
			m_materialReferenceStack.SetDefault(new MaterialReference(m_currentMaterialIndex, m_currentFontAsset, null, m_currentMaterial, m_padding));
			m_materialReferenceIndexLookup.Clear();
			MaterialReference.AddMaterialReference(m_currentMaterial, m_currentFontAsset, m_materialReferences, m_materialReferenceIndexLookup);
			if (m_textInfo == null)
			{
				m_textInfo = new TMP_TextInfo();
			}
			m_textElementType = TMP_TextElementType.Character;
			if (m_linkedTextComponent != null)
			{
				m_linkedTextComponent.text = string.Empty;
				m_linkedTextComponent.ForceMeshUpdate();
			}
			for (int i = 0; i < chars.Length && chars[i] != 0; i++)
			{
				if (m_textInfo.characterInfo == null || m_totalCharacterCount >= m_textInfo.characterInfo.Length)
				{
					TMP_TextInfo.Resize(ref m_textInfo.characterInfo, m_totalCharacterCount + 1, true);
				}
				int num = chars[i];
				if (m_isRichText && num == 60)
				{
					int currentMaterialIndex = m_currentMaterialIndex;
					if (ValidateHtmlTag(chars, i + 1, out endIndex))
					{
						i = endIndex;
						if ((m_style & FontStyles.Bold) == FontStyles.Bold)
						{
							m_isUsingBold = true;
						}
						if (m_textElementType == TMP_TextElementType.Sprite)
						{
							m_materialReferences[m_currentMaterialIndex].referenceCount++;
							m_textInfo.characterInfo[m_totalCharacterCount].character = (char)(57344 + m_spriteIndex);
							m_textInfo.characterInfo[m_totalCharacterCount].spriteIndex = m_spriteIndex;
							m_textInfo.characterInfo[m_totalCharacterCount].fontAsset = m_currentFontAsset;
							m_textInfo.characterInfo[m_totalCharacterCount].spriteAsset = m_currentSpriteAsset;
							m_textInfo.characterInfo[m_totalCharacterCount].materialReferenceIndex = m_currentMaterialIndex;
							m_textInfo.characterInfo[m_totalCharacterCount].elementType = m_textElementType;
							m_textElementType = TMP_TextElementType.Character;
							m_currentMaterialIndex = currentMaterialIndex;
							spriteCount++;
							m_totalCharacterCount++;
						}
						continue;
					}
				}
				bool isUsingAlternateTypeface = false;
				bool isUsingFallback = false;
				TMP_FontAsset currentFontAsset = m_currentFontAsset;
				Material currentMaterial = m_currentMaterial;
				int currentMaterialIndex2 = m_currentMaterialIndex;
				if (m_textElementType == TMP_TextElementType.Character)
				{
					if ((m_style & FontStyles.UpperCase) == FontStyles.UpperCase)
					{
						if (char.IsLower((char)num))
						{
							num = char.ToUpper((char)num);
						}
					}
					else if ((m_style & FontStyles.LowerCase) == FontStyles.LowerCase)
					{
						if (char.IsUpper((char)num))
						{
							num = char.ToLower((char)num);
						}
					}
					else if (((m_fontStyle & FontStyles.SmallCaps) == FontStyles.SmallCaps || (m_style & FontStyles.SmallCaps) == FontStyles.SmallCaps) && char.IsLower((char)num))
					{
						num = char.ToUpper((char)num);
					}
				}
				TMP_FontAsset fontAssetForWeight = GetFontAssetForWeight(m_fontWeightInternal);
				if (fontAssetForWeight != null)
				{
					isUsingFallback = true;
					isUsingAlternateTypeface = true;
					m_currentFontAsset = fontAssetForWeight;
				}
				TMP_Glyph glyph;
				fontAssetForWeight = TMP_FontUtilities.SearchForGlyph(m_currentFontAsset, num, out glyph);
				if (glyph == null)
				{
					TMP_SpriteAsset spriteAsset = this.spriteAsset;
					if (spriteAsset != null)
					{
						int spriteIndex = -1;
						spriteAsset = TMP_SpriteAsset.SearchFallbackForSprite(spriteAsset, num, out spriteIndex);
						if (spriteIndex != -1)
						{
							m_textElementType = TMP_TextElementType.Sprite;
							m_textInfo.characterInfo[m_totalCharacterCount].elementType = m_textElementType;
							m_currentMaterialIndex = MaterialReference.AddMaterialReference(spriteAsset.material, spriteAsset, m_materialReferences, m_materialReferenceIndexLookup);
							m_materialReferences[m_currentMaterialIndex].referenceCount++;
							m_textInfo.characterInfo[m_totalCharacterCount].character = (char)num;
							m_textInfo.characterInfo[m_totalCharacterCount].spriteIndex = spriteIndex;
							m_textInfo.characterInfo[m_totalCharacterCount].fontAsset = m_currentFontAsset;
							m_textInfo.characterInfo[m_totalCharacterCount].spriteAsset = spriteAsset;
							m_textInfo.characterInfo[m_totalCharacterCount].materialReferenceIndex = m_currentMaterialIndex;
							m_textElementType = TMP_TextElementType.Character;
							m_currentMaterialIndex = currentMaterialIndex2;
							spriteCount++;
							m_totalCharacterCount++;
							continue;
						}
					}
				}
				if (glyph == null && TMP_Settings.fallbackFontAssets != null && TMP_Settings.fallbackFontAssets.Count > 0)
				{
					fontAssetForWeight = TMP_FontUtilities.SearchForGlyph(TMP_Settings.fallbackFontAssets, num, out glyph);
				}
				if (glyph == null && TMP_Settings.defaultFontAsset != null)
				{
					fontAssetForWeight = TMP_FontUtilities.SearchForGlyph(TMP_Settings.defaultFontAsset, num, out glyph);
				}
				if (glyph == null)
				{
					TMP_SpriteAsset defaultSpriteAsset = TMP_Settings.defaultSpriteAsset;
					if (defaultSpriteAsset != null)
					{
						int spriteIndex2 = -1;
						defaultSpriteAsset = TMP_SpriteAsset.SearchFallbackForSprite(defaultSpriteAsset, num, out spriteIndex2);
						if (spriteIndex2 != -1)
						{
							m_textElementType = TMP_TextElementType.Sprite;
							m_textInfo.characterInfo[m_totalCharacterCount].elementType = m_textElementType;
							m_currentMaterialIndex = MaterialReference.AddMaterialReference(defaultSpriteAsset.material, defaultSpriteAsset, m_materialReferences, m_materialReferenceIndexLookup);
							m_materialReferences[m_currentMaterialIndex].referenceCount++;
							m_textInfo.characterInfo[m_totalCharacterCount].character = (char)num;
							m_textInfo.characterInfo[m_totalCharacterCount].spriteIndex = spriteIndex2;
							m_textInfo.characterInfo[m_totalCharacterCount].fontAsset = m_currentFontAsset;
							m_textInfo.characterInfo[m_totalCharacterCount].spriteAsset = defaultSpriteAsset;
							m_textInfo.characterInfo[m_totalCharacterCount].materialReferenceIndex = m_currentMaterialIndex;
							m_textElementType = TMP_TextElementType.Character;
							m_currentMaterialIndex = currentMaterialIndex2;
							spriteCount++;
							m_totalCharacterCount++;
							continue;
						}
					}
				}
				if (glyph == null)
				{
					int num2 = num;
					num = (chars[i] = ((TMP_Settings.missingGlyphCharacter == 0) ? 9633 : TMP_Settings.missingGlyphCharacter));
					fontAssetForWeight = TMP_FontUtilities.SearchForGlyph(m_currentFontAsset, num, out glyph);
					if (glyph == null && TMP_Settings.fallbackFontAssets != null && TMP_Settings.fallbackFontAssets.Count > 0)
					{
						fontAssetForWeight = TMP_FontUtilities.SearchForGlyph(TMP_Settings.fallbackFontAssets, num, out glyph);
					}
					if (glyph == null && TMP_Settings.defaultFontAsset != null)
					{
						fontAssetForWeight = TMP_FontUtilities.SearchForGlyph(TMP_Settings.defaultFontAsset, num, out glyph);
					}
					if (glyph == null)
					{
						num = (chars[i] = 32);
						fontAssetForWeight = TMP_FontUtilities.SearchForGlyph(m_currentFontAsset, num, out glyph);
						if (!TMP_Settings.warningsDisabled)
						{
							Debug.LogWarning("Character with ASCII value of " + num2 + " was not found in the Font Asset Glyph Table. It was replaced by a space.", this);
						}
					}
				}
				if (fontAssetForWeight != null && fontAssetForWeight.GetInstanceID() != m_currentFontAsset.GetInstanceID())
				{
					isUsingFallback = true;
					isUsingAlternateTypeface = false;
					m_currentFontAsset = fontAssetForWeight;
				}
				m_textInfo.characterInfo[m_totalCharacterCount].elementType = TMP_TextElementType.Character;
				m_textInfo.characterInfo[m_totalCharacterCount].textElement = glyph;
				m_textInfo.characterInfo[m_totalCharacterCount].isUsingAlternateTypeface = isUsingAlternateTypeface;
				m_textInfo.characterInfo[m_totalCharacterCount].character = (char)num;
				m_textInfo.characterInfo[m_totalCharacterCount].fontAsset = m_currentFontAsset;
				if (isUsingFallback)
				{
					if (TMP_Settings.matchMaterialPreset)
					{
						m_currentMaterial = TMP_MaterialManager.GetFallbackMaterial(m_currentMaterial, m_currentFontAsset.material);
					}
					else
					{
						m_currentMaterial = m_currentFontAsset.material;
					}
					m_currentMaterialIndex = MaterialReference.AddMaterialReference(m_currentMaterial, m_currentFontAsset, m_materialReferences, m_materialReferenceIndexLookup);
				}
				if (!char.IsWhiteSpace((char)num) && num != 8203)
				{
					if (m_materialReferences[m_currentMaterialIndex].referenceCount < 16383)
					{
						m_materialReferences[m_currentMaterialIndex].referenceCount++;
					}
					else
					{
						m_currentMaterialIndex = MaterialReference.AddMaterialReference(new Material(m_currentMaterial), m_currentFontAsset, m_materialReferences, m_materialReferenceIndexLookup);
						m_materialReferences[m_currentMaterialIndex].referenceCount++;
					}
				}
				m_textInfo.characterInfo[m_totalCharacterCount].material = m_currentMaterial;
				m_textInfo.characterInfo[m_totalCharacterCount].materialReferenceIndex = m_currentMaterialIndex;
				m_materialReferences[m_currentMaterialIndex].isFallbackMaterial = isUsingFallback;
				if (isUsingFallback)
				{
					m_materialReferences[m_currentMaterialIndex].fallbackMaterial = currentMaterial;
					m_currentFontAsset = currentFontAsset;
					m_currentMaterial = currentMaterial;
					m_currentMaterialIndex = currentMaterialIndex2;
				}
				m_totalCharacterCount++;
			}
			if (m_isCalculatingPreferredValues)
			{
				m_isCalculatingPreferredValues = false;
				m_isInputParsingRequired = true;
				return m_totalCharacterCount;
			}
			m_textInfo.spriteCount = spriteCount;
			int num3 = (m_textInfo.materialCount = m_materialReferenceIndexLookup.Count);
			if (num3 > m_textInfo.meshInfo.Length)
			{
				TMP_TextInfo.Resize(ref m_textInfo.meshInfo, num3, false);
			}
			if (num3 > m_subTextObjects.Length)
			{
				TMP_TextInfo.Resize(ref m_subTextObjects, Mathf.NextPowerOfTwo(num3 + 1));
			}
			if (m_textInfo.characterInfo.Length - m_totalCharacterCount > 256)
			{
				TMP_TextInfo.Resize(ref m_textInfo.characterInfo, Mathf.Max(m_totalCharacterCount + 1, 256), true);
			}
			for (int j = 0; j < num3; j++)
			{
				if (j > 0)
				{
					if (m_subTextObjects[j] == null)
					{
						m_subTextObjects[j] = TMP_SubMeshUI.AddSubTextObject(this, m_materialReferences[j]);
						m_textInfo.meshInfo[j].vertices = null;
					}
					if (m_subTextObjects[j].sharedMaterial == null || m_subTextObjects[j].sharedMaterial.GetInstanceID() != m_materialReferences[j].material.GetInstanceID())
					{
						bool isDefaultMaterial = m_materialReferences[j].isDefaultMaterial;
						m_subTextObjects[j].isDefaultMaterial = isDefaultMaterial;
						if (!isDefaultMaterial || m_subTextObjects[j].sharedMaterial == null || m_subTextObjects[j].sharedMaterial.GetTexture(ShaderUtilities.ID_MainTex).GetInstanceID() != m_materialReferences[j].material.GetTexture(ShaderUtilities.ID_MainTex).GetInstanceID())
						{
							m_subTextObjects[j].sharedMaterial = m_materialReferences[j].material;
							m_subTextObjects[j].fontAsset = m_materialReferences[j].fontAsset;
							m_subTextObjects[j].spriteAsset = m_materialReferences[j].spriteAsset;
						}
					}
					if (m_materialReferences[j].isFallbackMaterial)
					{
						m_subTextObjects[j].fallbackMaterial = m_materialReferences[j].material;
						m_subTextObjects[j].fallbackSourceMaterial = m_materialReferences[j].fallbackMaterial;
					}
				}
				int referenceCount = m_materialReferences[j].referenceCount;
				if (m_textInfo.meshInfo[j].vertices == null || m_textInfo.meshInfo[j].vertices.Length < referenceCount * 4)
				{
					if (m_textInfo.meshInfo[j].vertices == null)
					{
						if (j == 0)
						{
							m_textInfo.meshInfo[j] = new TMP_MeshInfo(m_mesh, referenceCount + 1);
						}
						else
						{
							m_textInfo.meshInfo[j] = new TMP_MeshInfo(m_subTextObjects[j].mesh, referenceCount + 1);
						}
					}
					else
					{
						m_textInfo.meshInfo[j].ResizeMeshInfo((referenceCount <= 1024) ? Mathf.NextPowerOfTwo(referenceCount) : (referenceCount + 256));
					}
				}
				else if (m_textInfo.meshInfo[j].vertices.Length - referenceCount * 4 > 1024)
				{
					m_textInfo.meshInfo[j].ResizeMeshInfo((referenceCount <= 1024) ? Mathf.Max(Mathf.NextPowerOfTwo(referenceCount), 256) : (referenceCount + 256));
				}
			}
			for (int k = num3; k < m_subTextObjects.Length && m_subTextObjects[k] != null; k++)
			{
				if (k < m_textInfo.meshInfo.Length)
				{
					m_subTextObjects[k].canvasRenderer.SetMesh(null);
				}
			}
			return m_totalCharacterCount;
		}

		protected override void ComputeMarginSize()
		{
			if (rectTransform != null)
			{
				m_marginWidth = m_rectTransform.rect.width - m_margin.x - m_margin.z;
				m_marginHeight = m_rectTransform.rect.height - m_margin.y - m_margin.w;
				m_RectTransformCorners = GetTextContainerLocalCorners();
			}
		}

		protected override void OnDidApplyAnimationProperties()
		{
			m_havePropertiesChanged = true;
			SetVerticesDirty();
			SetLayoutDirty();
		}

		protected override void OnCanvasHierarchyChanged()
		{
			base.OnCanvasHierarchyChanged();
			m_canvas = canvas;
		}

		protected override void OnTransformParentChanged()
		{
			base.OnTransformParentChanged();
			m_canvas = canvas;
			ComputeMarginSize();
			m_havePropertiesChanged = true;
		}

		protected override void OnRectTransformDimensionsChange()
		{
			if (gameObject.activeInHierarchy)
			{
				ComputeMarginSize();
				UpdateSubObjectPivot();
				SetVerticesDirty();
				SetLayoutDirty();
			}
		}

		private void LateUpdate()
		{
			if (m_rectTransform.hasChanged)
			{
				float y = m_rectTransform.lossyScale.y;
				if (!m_havePropertiesChanged && y != m_previousLossyScaleY && m_text != string.Empty && m_text != null)
				{
					UpdateSDFScale(y);
					m_previousLossyScaleY = y;
				}
				m_rectTransform.hasChanged = false;
			}
			if (m_isUsingLegacyAnimationComponent)
			{
				m_havePropertiesChanged = true;
				OnPreRenderCanvas();
			}
		}

		private void OnPreRenderCanvas()
		{
			if (!m_isAwake || (!IsActive() && !m_ignoreActiveState))
			{
				return;
			}
			if (m_canvas == null)
			{
				m_canvas = canvas;
				if (m_canvas == null)
				{
					return;
				}
			}
			loopCountA = 0;
			if (m_havePropertiesChanged || m_isLayoutDirty)
			{
				if (checkPaddingRequired)
				{
					UpdateMeshPadding();
				}
				if (m_isInputParsingRequired || m_isTextTruncated)
				{
					ParseInputText();
				}
				if (m_enableAutoSizing)
				{
					m_fontSize = Mathf.Clamp(m_fontSizeBase, m_fontSizeMin, m_fontSizeMax);
				}
				m_maxFontSize = m_fontSizeMax;
				m_minFontSize = m_fontSizeMin;
				m_lineSpacingDelta = 0f;
				m_charWidthAdjDelta = 0f;
				m_isCharacterWrappingEnabled = false;
				m_isTextTruncated = false;
				m_havePropertiesChanged = false;
				m_isLayoutDirty = false;
				m_ignoreActiveState = false;
				GenerateTextMesh();
			}
		}

		protected override void GenerateTextMesh()
		{
			if (m_fontAsset == null || m_fontAsset.characterDictionary == null)
			{
				Debug.LogWarning("Can't Generate Mesh! No Font Asset has been assigned to Object ID: " + GetInstanceID());
				return;
			}
			if (m_textInfo != null)
			{
				m_textInfo.Clear();
			}
			if (m_char_buffer == null || m_char_buffer.Length == 0 || m_char_buffer[0] == 0)
			{
				ClearMesh();
				m_preferredWidth = 0f;
				m_preferredHeight = 0f;
				TMPro_EventManager.ON_TEXT_CHANGED(this);
				return;
			}
			m_currentFontAsset = m_fontAsset;
			m_currentMaterial = m_sharedMaterial;
			m_currentMaterialIndex = 0;
			m_materialReferenceStack.SetDefault(new MaterialReference(m_currentMaterialIndex, m_currentFontAsset, null, m_currentMaterial, m_padding));
			m_currentSpriteAsset = m_spriteAsset;
			if (m_spriteAnimator != null)
			{
				m_spriteAnimator.StopAllAnimations();
			}
			int totalCharacterCount = m_totalCharacterCount;
			m_fontScale = m_fontSize / m_currentFontAsset.fontInfo.PointSize * (m_isOrthographic ? 1f : 0.1f);
			float baseScale = m_fontSize / m_fontAsset.fontInfo.PointSize * m_fontAsset.fontInfo.Scale * (m_isOrthographic ? 1f : 0.1f);
			float currentElementScale = m_fontScale;
			m_fontScaleMultiplier = 1f;
			m_currentFontSize = m_fontSize;
			m_sizeStack.SetDefault(m_currentFontSize);
			int charCode = 0;
			m_style = m_fontStyle;
			m_fontWeightInternal = (((m_style & FontStyles.Bold) == FontStyles.Bold) ? 700 : m_fontWeight);
			m_fontWeightStack.SetDefault(m_fontWeightInternal);
			m_fontStyleStack.Clear();
			m_lineJustification = m_textAlignment;
			m_lineJustificationStack.SetDefault(m_lineJustification);
			float padding = 0f;
			float style_padding = 0f;
			float bold_xAdvance_multiplier = 1f;
			m_baselineOffset = 0f;
			m_baselineOffsetStack.Clear();
			bool beginUnderline = false;
			Vector3 underline_start = Vector3.zero;
			Vector3 underline_end = Vector3.zero;
			bool beginStrikethrough = false;
			Vector3 strikethrough_start = Vector3.zero;
			Vector3 strikethrough_end = Vector3.zero;
			bool beginHighlight = false;
			Vector3 highlight_start = Vector3.zero;
			Vector3 highlight_end = Vector3.zero;
			m_fontColor32 = m_fontColor;
			m_htmlColor = m_fontColor32;
			m_underlineColor = m_htmlColor;
			m_strikethroughColor = m_htmlColor;
			m_colorStack.SetDefault(m_htmlColor);
			m_underlineColorStack.SetDefault(m_htmlColor);
			m_strikethroughColorStack.SetDefault(m_htmlColor);
			m_highlightColorStack.SetDefault(m_htmlColor);
			m_colorGradientPreset = null;
			m_colorGradientStack.SetDefault(null);
			m_actionStack.Clear();
			m_isFXMatrixSet = false;
			m_lineOffset = 0f;
			m_lineHeight = -32767f;
			float lineGap = m_currentFontAsset.fontInfo.LineHeight - (m_currentFontAsset.fontInfo.Ascender - m_currentFontAsset.fontInfo.Descender);
			m_cSpacing = 0f;
			m_monoSpacing = 0f;
			float lineOffsetDelta = 0f;
			m_xAdvance = 0f;
			tag_LineIndent = 0f;
			tag_Indent = 0f;
			m_indentStack.SetDefault(0f);
			tag_NoParsing = false;
			m_characterCount = 0;
			m_firstCharacterOfLine = 0;
			m_lastCharacterOfLine = 0;
			m_firstVisibleCharacterOfLine = 0;
			m_lastVisibleCharacterOfLine = 0;
			m_maxLineAscender = k_LargeNegativeFloat;
			m_maxLineDescender = k_LargePositiveFloat;
			m_lineNumber = 0;
			m_lineVisibleCharacterCount = 0;
			bool isStartOfNewLine = true;
			m_firstOverflowCharacterIndex = -1;
			m_pageNumber = 0;
			int pageToDisplay = Mathf.Clamp(m_pageToDisplay - 1, 0, m_textInfo.pageInfo.Length - 1);
			int previousPageOverflowChar = 0;
			int ellipsisIndex = 0;
			Vector4 margins = m_margin;
			float marginWidth = m_marginWidth;
			float marginHeight = m_marginHeight;
			m_marginLeft = 0f;
			m_marginRight = 0f;
			m_width = -1f;
			float width = marginWidth + 0.0001f - m_marginLeft - m_marginRight;
			m_meshExtents.min = k_LargePositiveVector2;
			m_meshExtents.max = k_LargeNegativeVector2;
			m_textInfo.ClearLineInfo();
			m_maxCapHeight = 0f;
			m_maxAscender = 0f;
			m_maxDescender = 0f;
			float pageAscender = 0f;
			float maxVisibleDescender = 0f;
			bool isMaxVisibleDescenderSet = false;
			m_isNewPage = false;
			bool isFirstWord = true;
			m_isNonBreakingSpace = false;
			bool ignoreNonBreakingSpace = false;
			bool isLastBreakingChar = false;
			int wrappingIndex = 0;
			SaveWordWrappingState(ref m_SavedWordWrapState, -1, -1);
			SaveWordWrappingState(ref m_SavedLineState, -1, -1);
			loopCountA++;
			int endTagIndex = 0;
			for (int i = 0; i < m_char_buffer.Length && m_char_buffer[i] != 0; i++)
			{
				charCode = m_char_buffer[i];
				m_textElementType = m_textInfo.characterInfo[m_characterCount].elementType;
				m_currentMaterialIndex = m_textInfo.characterInfo[m_characterCount].materialReferenceIndex;
				m_currentFontAsset = m_materialReferences[m_currentMaterialIndex].fontAsset;
				int prev_MaterialIndex = m_currentMaterialIndex;
				if (m_isRichText && charCode == 60)
				{
					m_isParsingText = true;
					m_textElementType = TMP_TextElementType.Character;
					if (ValidateHtmlTag(m_char_buffer, i + 1, out endTagIndex))
					{
						i = endTagIndex;
						if (m_textElementType == TMP_TextElementType.Character)
						{
							continue;
						}
					}
				}
				m_isParsingText = false;
				if (m_characterCount < m_firstVisibleCharacter)
				{
					m_textInfo.characterInfo[m_characterCount].isVisible = false;
					m_textInfo.characterInfo[m_characterCount].character = '\u200b';
					m_characterCount++;
					continue;
				}
				bool isUsingAlternateTypeface = m_textInfo.characterInfo[m_characterCount].isUsingAlternateTypeface;
				float smallCapsMultiplier = 1f;
				if (m_textElementType == TMP_TextElementType.Character)
				{
					if ((m_style & FontStyles.UpperCase) == FontStyles.UpperCase)
					{
						if (char.IsLower((char)charCode))
						{
							charCode = char.ToUpper((char)charCode);
						}
					}
					else if ((m_style & FontStyles.LowerCase) == FontStyles.LowerCase)
					{
						if (char.IsUpper((char)charCode))
						{
							charCode = char.ToLower((char)charCode);
						}
					}
					else if (((m_fontStyle & FontStyles.SmallCaps) == FontStyles.SmallCaps || (m_style & FontStyles.SmallCaps) == FontStyles.SmallCaps) && char.IsLower((char)charCode))
					{
						smallCapsMultiplier = 0.8f;
						charCode = char.ToUpper((char)charCode);
					}
				}
				if (m_textElementType == TMP_TextElementType.Sprite)
				{
					m_currentSpriteAsset = m_textInfo.characterInfo[m_characterCount].spriteAsset;
					m_spriteIndex = m_textInfo.characterInfo[m_characterCount].spriteIndex;
					TMP_Sprite sprite = m_currentSpriteAsset.spriteInfoList[m_spriteIndex];
					if (sprite == null)
					{
						continue;
					}
					if (charCode == 60)
					{
						charCode = 57344 + m_spriteIndex;
					}
					else
					{
						m_spriteColor = s_colorWhite;
					}
					m_currentFontAsset = m_fontAsset;
					float spriteScale = m_currentFontSize / m_fontAsset.fontInfo.PointSize * m_fontAsset.fontInfo.Scale * (m_isOrthographic ? 1f : 0.1f);
					currentElementScale = m_fontAsset.fontInfo.Ascender / sprite.height * sprite.scale * spriteScale;
					m_cached_TextElement = sprite;
					m_textInfo.characterInfo[m_characterCount].elementType = TMP_TextElementType.Sprite;
					m_textInfo.characterInfo[m_characterCount].scale = spriteScale;
					m_textInfo.characterInfo[m_characterCount].spriteAsset = m_currentSpriteAsset;
					m_textInfo.characterInfo[m_characterCount].fontAsset = m_currentFontAsset;
					m_textInfo.characterInfo[m_characterCount].materialReferenceIndex = m_currentMaterialIndex;
					m_currentMaterialIndex = prev_MaterialIndex;
					padding = 0f;
				}
				else if (m_textElementType == TMP_TextElementType.Character)
				{
					m_cached_TextElement = m_textInfo.characterInfo[m_characterCount].textElement;
					if (m_cached_TextElement == null)
					{
						continue;
					}
					m_currentFontAsset = m_textInfo.characterInfo[m_characterCount].fontAsset;
					m_currentMaterial = m_textInfo.characterInfo[m_characterCount].material;
					m_currentMaterialIndex = m_textInfo.characterInfo[m_characterCount].materialReferenceIndex;
					m_fontScale = m_currentFontSize * smallCapsMultiplier / m_currentFontAsset.fontInfo.PointSize * m_currentFontAsset.fontInfo.Scale * (m_isOrthographic ? 1f : 0.1f);
					currentElementScale = m_fontScale * m_fontScaleMultiplier * m_cached_TextElement.scale;
					m_textInfo.characterInfo[m_characterCount].elementType = TMP_TextElementType.Character;
					m_textInfo.characterInfo[m_characterCount].scale = currentElementScale;
					padding = ((m_currentMaterialIndex != 0) ? m_subTextObjects[m_currentMaterialIndex].padding : m_padding);
				}
				float currentElementUnmodifiedScale = currentElementScale;
				if (charCode == 173)
				{
					currentElementScale = 0f;
				}
				if (m_isRightToLeft)
				{
					m_xAdvance -= ((m_cached_TextElement.xAdvance * bold_xAdvance_multiplier + m_characterSpacing + m_wordSpacing + m_currentFontAsset.normalSpacingOffset) * currentElementScale + m_cSpacing) * (1f - m_charWidthAdjDelta);
					if (char.IsWhiteSpace((char)charCode) || charCode == 8203)
					{
						m_xAdvance -= m_wordSpacing * currentElementScale;
					}
				}
				m_textInfo.characterInfo[m_characterCount].character = (char)charCode;
				m_textInfo.characterInfo[m_characterCount].pointSize = m_currentFontSize;
				m_textInfo.characterInfo[m_characterCount].color = m_htmlColor;
				m_textInfo.characterInfo[m_characterCount].underlineColor = m_underlineColor;
				m_textInfo.characterInfo[m_characterCount].strikethroughColor = m_strikethroughColor;
				m_textInfo.characterInfo[m_characterCount].highlightColor = m_highlightColor;
				m_textInfo.characterInfo[m_characterCount].style = m_style;
				m_textInfo.characterInfo[m_characterCount].index = i;
				if (m_enableKerning && m_characterCount >= 1)
				{
					int character = m_textInfo.characterInfo[m_characterCount - 1].character;
					KerningPairKey kerningPairKey = new KerningPairKey(character, charCode);
					KerningPair kerningPair;
					m_currentFontAsset.kerningDictionary.TryGetValue(kerningPairKey.key, out kerningPair);
					if (kerningPair != null)
					{
						m_xAdvance += kerningPair.XadvanceOffset * currentElementScale;
					}
				}
				float monoAdvance = 0f;
				if (m_monoSpacing != 0f)
				{
					monoAdvance = (m_monoSpacing / 2f - (m_cached_TextElement.width / 2f + m_cached_TextElement.xOffset) * currentElementScale) * (1f - m_charWidthAdjDelta);
					m_xAdvance += monoAdvance;
				}
				if (m_textElementType == TMP_TextElementType.Character && !isUsingAlternateTypeface && ((m_style & FontStyles.Bold) == FontStyles.Bold || (m_fontStyle & FontStyles.Bold) == FontStyles.Bold))
				{
					if (m_currentMaterial.HasProperty(ShaderUtilities.ID_GradientScale))
					{
						float gradientScale = m_currentMaterial.GetFloat(ShaderUtilities.ID_GradientScale);
						style_padding = m_currentFontAsset.boldStyle / 4f * gradientScale * m_currentMaterial.GetFloat(ShaderUtilities.ID_ScaleRatio_A);
						if (style_padding + padding > gradientScale)
						{
							padding = gradientScale - style_padding;
						}
					}
					else
					{
						style_padding = 0f;
					}
					bold_xAdvance_multiplier = 1f + m_currentFontAsset.boldSpacing * 0.01f;
				}
				else
				{
					if (m_currentMaterial.HasProperty(ShaderUtilities.ID_GradientScale))
					{
						float gradientScale2 = m_currentMaterial.GetFloat(ShaderUtilities.ID_GradientScale);
						style_padding = m_currentFontAsset.normalStyle / 4f * gradientScale2 * m_currentMaterial.GetFloat(ShaderUtilities.ID_ScaleRatio_A);
						if (style_padding + padding > gradientScale2)
						{
							padding = gradientScale2 - style_padding;
						}
					}
					else
					{
						style_padding = 0f;
					}
					bold_xAdvance_multiplier = 1f;
				}
				float fontBaseLineOffset = m_currentFontAsset.fontInfo.Baseline;
				Vector3 top_left;
				top_left.x = m_xAdvance + (m_cached_TextElement.xOffset - padding - style_padding) * currentElementScale * (1f - m_charWidthAdjDelta);
				top_left.y = (fontBaseLineOffset + m_cached_TextElement.yOffset + padding) * currentElementScale - m_lineOffset + m_baselineOffset;
				top_left.z = 0f;
				Vector3 bottom_left;
				bottom_left.x = top_left.x;
				bottom_left.y = top_left.y - (m_cached_TextElement.height + padding * 2f) * currentElementScale;
				bottom_left.z = 0f;
				Vector3 top_right;
				top_right.x = bottom_left.x + (m_cached_TextElement.width + padding * 2f + style_padding * 2f) * currentElementScale * (1f - m_charWidthAdjDelta);
				top_right.y = top_left.y;
				top_right.z = 0f;
				Vector3 bottom_right;
				bottom_right.x = top_right.x;
				bottom_right.y = bottom_left.y;
				bottom_right.z = 0f;
				if (m_textElementType == TMP_TextElementType.Character && !isUsingAlternateTypeface && ((m_style & FontStyles.Italic) == FontStyles.Italic || (m_fontStyle & FontStyles.Italic) == FontStyles.Italic))
				{
					float shear = (float)(int)m_currentFontAsset.italicStyle * 0.01f;
					Vector3 topShear = new Vector3(shear * ((m_cached_TextElement.yOffset + padding + style_padding) * currentElementScale), 0f, 0f);
					Vector3 bottomShear = new Vector3(shear * ((m_cached_TextElement.yOffset - m_cached_TextElement.height - padding - style_padding) * currentElementScale), 0f, 0f);
					top_left += topShear;
					bottom_left += bottomShear;
					top_right += topShear;
					bottom_right += bottomShear;
				}
				if (m_isFXMatrixSet)
				{
					Vector3 positionOffset = (top_right + bottom_left) / 2f;
					top_left = m_FXMatrix.MultiplyPoint3x4(top_left - positionOffset) + positionOffset;
					bottom_left = m_FXMatrix.MultiplyPoint3x4(bottom_left - positionOffset) + positionOffset;
					top_right = m_FXMatrix.MultiplyPoint3x4(top_right - positionOffset) + positionOffset;
					bottom_right = m_FXMatrix.MultiplyPoint3x4(bottom_right - positionOffset) + positionOffset;
				}
				m_textInfo.characterInfo[m_characterCount].bottomLeft = bottom_left;
				m_textInfo.characterInfo[m_characterCount].topLeft = top_left;
				m_textInfo.characterInfo[m_characterCount].topRight = top_right;
				m_textInfo.characterInfo[m_characterCount].bottomRight = bottom_right;
				m_textInfo.characterInfo[m_characterCount].origin = m_xAdvance;
				m_textInfo.characterInfo[m_characterCount].baseLine = 0f - m_lineOffset + m_baselineOffset;
				m_textInfo.characterInfo[m_characterCount].aspectRatio = (top_right.x - bottom_left.x) / (top_left.y - bottom_left.y);
				float elementAscender = m_currentFontAsset.fontInfo.Ascender * ((m_textElementType != TMP_TextElementType.Character) ? m_textInfo.characterInfo[m_characterCount].scale : (currentElementScale / smallCapsMultiplier)) + m_baselineOffset;
				m_textInfo.characterInfo[m_characterCount].ascender = elementAscender - m_lineOffset;
				m_maxLineAscender = ((elementAscender > m_maxLineAscender) ? elementAscender : m_maxLineAscender);
				float elementDescender = m_currentFontAsset.fontInfo.Descender * ((m_textElementType != TMP_TextElementType.Character) ? m_textInfo.characterInfo[m_characterCount].scale : (currentElementScale / smallCapsMultiplier)) + m_baselineOffset;
				float elementDescenderII = (m_textInfo.characterInfo[m_characterCount].descender = elementDescender - m_lineOffset);
				m_maxLineDescender = ((elementDescender < m_maxLineDescender) ? elementDescender : m_maxLineDescender);
				if ((m_style & FontStyles.Subscript) == FontStyles.Subscript || (m_style & FontStyles.Superscript) == FontStyles.Superscript)
				{
					float baseAscender = (elementAscender - m_baselineOffset) / m_currentFontAsset.fontInfo.SubSize;
					elementAscender = m_maxLineAscender;
					m_maxLineAscender = ((baseAscender > m_maxLineAscender) ? baseAscender : m_maxLineAscender);
					float baseDescender = (elementDescender - m_baselineOffset) / m_currentFontAsset.fontInfo.SubSize;
					elementDescender = m_maxLineDescender;
					m_maxLineDescender = ((baseDescender < m_maxLineDescender) ? baseDescender : m_maxLineDescender);
				}
				if (m_lineNumber == 0 || m_isNewPage)
				{
					m_maxAscender = ((m_maxAscender > elementAscender) ? m_maxAscender : elementAscender);
					m_maxCapHeight = Mathf.Max(m_maxCapHeight, m_currentFontAsset.fontInfo.CapHeight * currentElementScale / smallCapsMultiplier);
				}
				if (m_lineOffset == 0f)
				{
					pageAscender = ((pageAscender > elementAscender) ? pageAscender : elementAscender);
				}
				m_textInfo.characterInfo[m_characterCount].isVisible = false;
				if (charCode == 9 || (!char.IsWhiteSpace((char)charCode) && charCode != 8203) || m_textElementType == TMP_TextElementType.Sprite)
				{
					m_textInfo.characterInfo[m_characterCount].isVisible = true;
					width = ((m_width == -1f) ? (marginWidth + 0.0001f - m_marginLeft - m_marginRight) : Mathf.Min(marginWidth + 0.0001f - m_marginLeft - m_marginRight, m_width));
					m_textInfo.lineInfo[m_lineNumber].marginLeft = m_marginLeft;
					bool isJustifiedOrFlush = ((_HorizontalAlignmentOptions)m_lineJustification & _HorizontalAlignmentOptions.Flush) == _HorizontalAlignmentOptions.Flush || ((_HorizontalAlignmentOptions)m_lineJustification & _HorizontalAlignmentOptions.Justified) == _HorizontalAlignmentOptions.Justified;
					if (Mathf.Abs(m_xAdvance) + ((!m_isRightToLeft) ? m_cached_TextElement.xAdvance : 0f) * (1f - m_charWidthAdjDelta) * currentElementUnmodifiedScale > width * (isJustifiedOrFlush ? 1.05f : 1f))
					{
						ellipsisIndex = m_characterCount - 1;
						if (enableWordWrapping && m_characterCount != m_firstCharacterOfLine)
						{
							if (wrappingIndex == m_SavedWordWrapState.previous_WordBreak || isFirstWord)
							{
								if (m_enableAutoSizing && m_fontSize > m_fontSizeMin)
								{
									if (m_charWidthAdjDelta < m_charWidthMaxAdj / 100f)
									{
										loopCountA = 0;
										m_charWidthAdjDelta += 0.01f;
										GenerateTextMesh();
										return;
									}
									m_maxFontSize = m_fontSize;
									m_fontSize -= Mathf.Max((m_fontSize - m_minFontSize) / 2f, 0.05f);
									m_fontSize = (float)(int)(Mathf.Max(m_fontSize, m_fontSizeMin) * 20f + 0.5f) / 20f;
									if (loopCountA > 20)
									{
										return;
									}
									GenerateTextMesh();
									return;
								}
								if (!m_isCharacterWrappingEnabled)
								{
									if (!ignoreNonBreakingSpace)
									{
										ignoreNonBreakingSpace = true;
									}
									else
									{
										m_isCharacterWrappingEnabled = true;
									}
								}
								else
								{
									isLastBreakingChar = true;
								}
							}
							i = RestoreWordWrappingState(ref m_SavedWordWrapState);
							wrappingIndex = i;
							if (m_char_buffer[i] == 173)
							{
								m_isTextTruncated = true;
								m_char_buffer[i] = 45;
								GenerateTextMesh();
								return;
							}
							if (m_lineNumber > 0 && !TMP_Math.Approximately(m_maxLineAscender, m_startOfLineAscender) && m_lineHeight == -32767f && !m_isNewPage)
							{
								float offsetDelta = m_maxLineAscender - m_startOfLineAscender;
								AdjustLineOffset(m_firstCharacterOfLine, m_characterCount, offsetDelta);
								m_lineOffset += offsetDelta;
								m_SavedWordWrapState.lineOffset = m_lineOffset;
								m_SavedWordWrapState.previousLineAscender = m_maxLineAscender;
							}
							m_isNewPage = false;
							float lineAscender = m_maxLineAscender - m_lineOffset;
							float lineDescender = m_maxLineDescender - m_lineOffset;
							m_maxDescender = ((m_maxDescender < lineDescender) ? m_maxDescender : lineDescender);
							if (!isMaxVisibleDescenderSet)
							{
								maxVisibleDescender = m_maxDescender;
							}
							if (m_useMaxVisibleDescender && (m_characterCount >= m_maxVisibleCharacters || m_lineNumber >= m_maxVisibleLines))
							{
								isMaxVisibleDescenderSet = true;
							}
							m_textInfo.lineInfo[m_lineNumber].firstCharacterIndex = m_firstCharacterOfLine;
							m_textInfo.lineInfo[m_lineNumber].firstVisibleCharacterIndex = (m_firstVisibleCharacterOfLine = ((m_firstCharacterOfLine > m_firstVisibleCharacterOfLine) ? m_firstCharacterOfLine : m_firstVisibleCharacterOfLine));
							m_textInfo.lineInfo[m_lineNumber].lastCharacterIndex = (m_lastCharacterOfLine = ((m_characterCount - 1 > 0) ? (m_characterCount - 1) : 0));
							m_textInfo.lineInfo[m_lineNumber].lastVisibleCharacterIndex = (m_lastVisibleCharacterOfLine = ((m_lastVisibleCharacterOfLine < m_firstVisibleCharacterOfLine) ? m_firstVisibleCharacterOfLine : m_lastVisibleCharacterOfLine));
							m_textInfo.lineInfo[m_lineNumber].characterCount = m_textInfo.lineInfo[m_lineNumber].lastCharacterIndex - m_textInfo.lineInfo[m_lineNumber].firstCharacterIndex + 1;
							m_textInfo.lineInfo[m_lineNumber].visibleCharacterCount = m_lineVisibleCharacterCount;
							m_textInfo.lineInfo[m_lineNumber].lineExtents.min = new Vector2(m_textInfo.characterInfo[m_firstVisibleCharacterOfLine].bottomLeft.x, lineDescender);
							m_textInfo.lineInfo[m_lineNumber].lineExtents.max = new Vector2(m_textInfo.characterInfo[m_lastVisibleCharacterOfLine].topRight.x, lineAscender);
							m_textInfo.lineInfo[m_lineNumber].length = m_textInfo.lineInfo[m_lineNumber].lineExtents.max.x;
							m_textInfo.lineInfo[m_lineNumber].width = width;
							m_textInfo.lineInfo[m_lineNumber].maxAdvance = m_textInfo.characterInfo[m_lastVisibleCharacterOfLine].xAdvance - (m_characterSpacing + m_currentFontAsset.normalSpacingOffset) * currentElementScale - m_cSpacing;
							m_textInfo.lineInfo[m_lineNumber].baseline = 0f - m_lineOffset;
							m_textInfo.lineInfo[m_lineNumber].ascender = lineAscender;
							m_textInfo.lineInfo[m_lineNumber].descender = lineDescender;
							m_textInfo.lineInfo[m_lineNumber].lineHeight = lineAscender - lineDescender + lineGap * baseScale;
							m_firstCharacterOfLine = m_characterCount;
							m_lineVisibleCharacterCount = 0;
							SaveWordWrappingState(ref m_SavedLineState, i, m_characterCount - 1);
							m_lineNumber++;
							isStartOfNewLine = true;
							if (m_lineNumber >= m_textInfo.lineInfo.Length)
							{
								ResizeLineExtents(m_lineNumber);
							}
							if (m_lineHeight == -32767f)
							{
								float ascender = m_textInfo.characterInfo[m_characterCount].ascender - m_textInfo.characterInfo[m_characterCount].baseLine;
								lineOffsetDelta = 0f - m_maxLineDescender + ascender + (lineGap + m_lineSpacing + m_lineSpacingDelta) * baseScale;
								m_lineOffset += lineOffsetDelta;
								m_startOfLineAscender = ascender;
							}
							else
							{
								m_lineOffset += m_lineHeight + m_lineSpacing * baseScale;
							}
							m_maxLineAscender = k_LargeNegativeFloat;
							m_maxLineDescender = k_LargePositiveFloat;
							m_xAdvance = 0f + tag_Indent;
							continue;
						}
						if (m_enableAutoSizing && m_fontSize > m_fontSizeMin)
						{
							if (m_charWidthAdjDelta < m_charWidthMaxAdj / 100f)
							{
								loopCountA = 0;
								m_charWidthAdjDelta += 0.01f;
								GenerateTextMesh();
								return;
							}
							m_maxFontSize = m_fontSize;
							m_fontSize -= Mathf.Max((m_fontSize - m_minFontSize) / 2f, 0.05f);
							m_fontSize = (float)(int)(Mathf.Max(m_fontSize, m_fontSizeMin) * 20f + 0.5f) / 20f;
							if (loopCountA > 20)
							{
								return;
							}
							GenerateTextMesh();
							return;
						}
						switch (m_overflowMode)
						{
						case TextOverflowModes.Overflow:
							if (m_isMaskingEnabled)
							{
								DisableMasking();
							}
							break;
						case TextOverflowModes.Ellipsis:
							if (m_isMaskingEnabled)
							{
								DisableMasking();
							}
							m_isTextTruncated = true;
							if (m_characterCount < 1)
							{
								m_textInfo.characterInfo[m_characterCount].isVisible = false;
								break;
							}
							m_char_buffer[i - 1] = 8230;
							m_char_buffer[i] = 0;
							if (m_cached_Ellipsis_GlyphInfo != null)
							{
								m_textInfo.characterInfo[ellipsisIndex].character = '\u2026';
								m_textInfo.characterInfo[ellipsisIndex].textElement = m_cached_Ellipsis_GlyphInfo;
								m_textInfo.characterInfo[ellipsisIndex].fontAsset = m_materialReferences[0].fontAsset;
								m_textInfo.characterInfo[ellipsisIndex].material = m_materialReferences[0].material;
								m_textInfo.characterInfo[ellipsisIndex].materialReferenceIndex = 0;
							}
							else
							{
								Debug.LogWarning("Unable to use Ellipsis character since it wasn't found in the current Font Asset [" + m_fontAsset.name + "]. Consider regenerating this font asset to include the Ellipsis character (u+2026).\nNote: Warnings can be disabled in the TMP Settings file.", this);
							}
							m_totalCharacterCount = ellipsisIndex + 1;
							GenerateTextMesh();
							return;
						case TextOverflowModes.Masking:
							if (!m_isMaskingEnabled)
							{
								EnableMasking();
							}
							break;
						case TextOverflowModes.ScrollRect:
							if (!m_isMaskingEnabled)
							{
								EnableMasking();
							}
							break;
						case TextOverflowModes.Truncate:
							if (m_isMaskingEnabled)
							{
								DisableMasking();
							}
							m_textInfo.characterInfo[m_characterCount].isVisible = false;
							break;
						}
					}
					if (charCode == 9)
					{
						m_textInfo.characterInfo[m_characterCount].isVisible = false;
						m_lastVisibleCharacterOfLine = m_characterCount;
						m_textInfo.lineInfo[m_lineNumber].spaceCount++;
						m_textInfo.spaceCount++;
					}
					else
					{
						Color32 vertexColor = (m_overrideHtmlColors ? m_fontColor32 : m_htmlColor);
						if (m_textElementType == TMP_TextElementType.Character)
						{
							SaveGlyphVertexInfo(padding, style_padding, vertexColor);
						}
						else if (m_textElementType == TMP_TextElementType.Sprite)
						{
							SaveSpriteVertexInfo(vertexColor);
						}
					}
					if (m_textInfo.characterInfo[m_characterCount].isVisible && charCode != 173)
					{
						if (isStartOfNewLine)
						{
							isStartOfNewLine = false;
							m_firstVisibleCharacterOfLine = m_characterCount;
						}
						m_lineVisibleCharacterCount++;
						m_lastVisibleCharacterOfLine = m_characterCount;
					}
				}
				else if ((charCode == 10 || char.IsSeparator((char)charCode)) && charCode != 173 && charCode != 8203 && charCode != 8288)
				{
					m_textInfo.lineInfo[m_lineNumber].spaceCount++;
					m_textInfo.spaceCount++;
				}
				if (m_lineNumber > 0 && !TMP_Math.Approximately(m_maxLineAscender, m_startOfLineAscender) && m_lineHeight == -32767f && !m_isNewPage)
				{
					float offsetDelta2 = m_maxLineAscender - m_startOfLineAscender;
					AdjustLineOffset(m_firstCharacterOfLine, m_characterCount, offsetDelta2);
					elementDescenderII -= offsetDelta2;
					m_lineOffset += offsetDelta2;
					m_startOfLineAscender += offsetDelta2;
					m_SavedWordWrapState.lineOffset = m_lineOffset;
					m_SavedWordWrapState.previousLineAscender = m_startOfLineAscender;
				}
				m_textInfo.characterInfo[m_characterCount].lineNumber = m_lineNumber;
				m_textInfo.characterInfo[m_characterCount].pageNumber = m_pageNumber;
				if ((charCode != 10 && charCode != 13 && charCode != 8230) || m_textInfo.lineInfo[m_lineNumber].characterCount == 1)
				{
					m_textInfo.lineInfo[m_lineNumber].alignment = m_lineJustification;
				}
				if (m_maxAscender - elementDescenderII > marginHeight + 0.0001f)
				{
					if (m_enableAutoSizing && m_lineSpacingDelta > m_lineSpacingMax && m_lineNumber > 0)
					{
						loopCountA = 0;
						m_lineSpacingDelta -= 1f;
						GenerateTextMesh();
						return;
					}
					if (m_enableAutoSizing && m_fontSize > m_fontSizeMin)
					{
						m_maxFontSize = m_fontSize;
						m_fontSize -= Mathf.Max((m_fontSize - m_minFontSize) / 2f, 0.05f);
						m_fontSize = (float)(int)(Mathf.Max(m_fontSize, m_fontSizeMin) * 20f + 0.5f) / 20f;
						if (loopCountA > 20)
						{
							return;
						}
						GenerateTextMesh();
						return;
					}
					if (m_firstOverflowCharacterIndex == -1)
					{
						m_firstOverflowCharacterIndex = m_characterCount;
					}
					switch (m_overflowMode)
					{
					case TextOverflowModes.Overflow:
						if (m_isMaskingEnabled)
						{
							DisableMasking();
						}
						break;
					case TextOverflowModes.Ellipsis:
						if (m_isMaskingEnabled)
						{
							DisableMasking();
						}
						if (m_lineNumber > 0)
						{
							m_char_buffer[m_textInfo.characterInfo[ellipsisIndex].index] = 8230;
							m_char_buffer[m_textInfo.characterInfo[ellipsisIndex].index + 1] = 0;
							if (m_cached_Ellipsis_GlyphInfo != null)
							{
								m_textInfo.characterInfo[ellipsisIndex].character = '\u2026';
								m_textInfo.characterInfo[ellipsisIndex].textElement = m_cached_Ellipsis_GlyphInfo;
								m_textInfo.characterInfo[ellipsisIndex].fontAsset = m_materialReferences[0].fontAsset;
								m_textInfo.characterInfo[ellipsisIndex].material = m_materialReferences[0].material;
								m_textInfo.characterInfo[ellipsisIndex].materialReferenceIndex = 0;
							}
							else
							{
								Debug.LogWarning("Unable to use Ellipsis character since it wasn't found in the current Font Asset [" + m_fontAsset.name + "]. Consider regenerating this font asset to include the Ellipsis character (u+2026).\nNote: Warnings can be disabled in the TMP Settings file.", this);
							}
							m_totalCharacterCount = ellipsisIndex + 1;
							GenerateTextMesh();
							m_isTextTruncated = true;
						}
						else
						{
							ClearMesh();
						}
						return;
					case TextOverflowModes.Masking:
						if (!m_isMaskingEnabled)
						{
							EnableMasking();
						}
						break;
					case TextOverflowModes.ScrollRect:
						if (!m_isMaskingEnabled)
						{
							EnableMasking();
						}
						break;
					case TextOverflowModes.Truncate:
						if (m_isMaskingEnabled)
						{
							DisableMasking();
						}
						if (m_lineNumber > 0)
						{
							m_char_buffer[m_textInfo.characterInfo[ellipsisIndex].index + 1] = 0;
							m_totalCharacterCount = ellipsisIndex + 1;
							GenerateTextMesh();
							m_isTextTruncated = true;
						}
						else
						{
							ClearMesh();
						}
						return;
					case TextOverflowModes.Page:
						if (m_isMaskingEnabled)
						{
							DisableMasking();
						}
						if (charCode == 13 || charCode == 10)
						{
							break;
						}
						if (i == 0)
						{
							ClearMesh();
							return;
						}
						if (previousPageOverflowChar == i)
						{
							m_char_buffer[i] = 0;
							m_isTextTruncated = true;
						}
						previousPageOverflowChar = i;
						i = RestoreWordWrappingState(ref m_SavedLineState);
						m_isNewPage = true;
						m_xAdvance = 0f + tag_Indent;
						m_lineOffset = 0f;
						m_maxAscender = 0f;
						pageAscender = 0f;
						m_lineNumber++;
						m_pageNumber++;
						continue;
					case TextOverflowModes.Linked:
						if (m_linkedTextComponent != null)
						{
							m_linkedTextComponent.text = text;
							m_linkedTextComponent.firstVisibleCharacter = m_characterCount;
							m_linkedTextComponent.ForceMeshUpdate();
						}
						if (m_lineNumber > 0)
						{
							m_char_buffer[i] = 0;
							m_totalCharacterCount = m_characterCount;
							GenerateTextMesh();
							m_isTextTruncated = true;
						}
						else
						{
							ClearMesh();
						}
						return;
					}
				}
				if (charCode == 9)
				{
					float tabSize = m_currentFontAsset.fontInfo.TabWidth * currentElementScale;
					float tabs = (float)(int)(m_xAdvance / tabSize) * tabSize;
					m_xAdvance = ((tabs > m_xAdvance) ? tabs : (m_xAdvance + tabSize));
				}
				else if (m_monoSpacing != 0f)
				{
					m_xAdvance += (m_monoSpacing - monoAdvance + (m_characterSpacing + m_currentFontAsset.normalSpacingOffset) * currentElementScale + m_cSpacing) * (1f - m_charWidthAdjDelta);
					if (char.IsWhiteSpace((char)charCode) || charCode == 8203)
					{
						m_xAdvance += m_wordSpacing * currentElementScale;
					}
				}
				else if (!m_isRightToLeft)
				{
					float scaleFXMultiplier = 1f;
					if (m_isFXMatrixSet)
					{
						scaleFXMultiplier = m_FXMatrix.m00;
					}
					m_xAdvance += ((m_cached_TextElement.xAdvance * scaleFXMultiplier * bold_xAdvance_multiplier + m_characterSpacing + m_currentFontAsset.normalSpacingOffset) * currentElementScale + m_cSpacing) * (1f - m_charWidthAdjDelta);
					if (char.IsWhiteSpace((char)charCode) || charCode == 8203)
					{
						m_xAdvance += m_wordSpacing * currentElementScale;
					}
				}
				m_textInfo.characterInfo[m_characterCount].xAdvance = m_xAdvance;
				if (charCode == 13)
				{
					m_xAdvance = 0f + tag_Indent;
				}
				if (charCode == 10 || m_characterCount == totalCharacterCount - 1)
				{
					if (m_lineNumber > 0 && !TMP_Math.Approximately(m_maxLineAscender, m_startOfLineAscender) && m_lineHeight == -32767f && !m_isNewPage)
					{
						float offsetDelta3 = m_maxLineAscender - m_startOfLineAscender;
						AdjustLineOffset(m_firstCharacterOfLine, m_characterCount, offsetDelta3);
						m_lineOffset += offsetDelta3;
					}
					m_isNewPage = false;
					float lineAscender2 = m_maxLineAscender - m_lineOffset;
					float lineDescender2 = m_maxLineDescender - m_lineOffset;
					m_maxDescender = ((m_maxDescender < lineDescender2) ? m_maxDescender : lineDescender2);
					if (!isMaxVisibleDescenderSet)
					{
						maxVisibleDescender = m_maxDescender;
					}
					if (m_useMaxVisibleDescender && (m_characterCount >= m_maxVisibleCharacters || m_lineNumber >= m_maxVisibleLines))
					{
						isMaxVisibleDescenderSet = true;
					}
					m_textInfo.lineInfo[m_lineNumber].firstCharacterIndex = m_firstCharacterOfLine;
					m_textInfo.lineInfo[m_lineNumber].firstVisibleCharacterIndex = (m_firstVisibleCharacterOfLine = ((m_firstCharacterOfLine > m_firstVisibleCharacterOfLine) ? m_firstCharacterOfLine : m_firstVisibleCharacterOfLine));
					m_textInfo.lineInfo[m_lineNumber].lastCharacterIndex = (m_lastCharacterOfLine = m_characterCount);
					m_textInfo.lineInfo[m_lineNumber].lastVisibleCharacterIndex = (m_lastVisibleCharacterOfLine = ((m_lastVisibleCharacterOfLine < m_firstVisibleCharacterOfLine) ? m_firstVisibleCharacterOfLine : m_lastVisibleCharacterOfLine));
					m_textInfo.lineInfo[m_lineNumber].characterCount = m_textInfo.lineInfo[m_lineNumber].lastCharacterIndex - m_textInfo.lineInfo[m_lineNumber].firstCharacterIndex + 1;
					m_textInfo.lineInfo[m_lineNumber].visibleCharacterCount = m_lineVisibleCharacterCount;
					m_textInfo.lineInfo[m_lineNumber].lineExtents.min = new Vector2(m_textInfo.characterInfo[m_firstVisibleCharacterOfLine].bottomLeft.x, lineDescender2);
					m_textInfo.lineInfo[m_lineNumber].lineExtents.max = new Vector2(m_textInfo.characterInfo[m_lastVisibleCharacterOfLine].topRight.x, lineAscender2);
					m_textInfo.lineInfo[m_lineNumber].length = m_textInfo.lineInfo[m_lineNumber].lineExtents.max.x - padding * currentElementScale;
					m_textInfo.lineInfo[m_lineNumber].width = width;
					if (m_textInfo.lineInfo[m_lineNumber].characterCount == 1)
					{
						m_textInfo.lineInfo[m_lineNumber].alignment = m_lineJustification;
					}
					if (m_textInfo.characterInfo[m_lastVisibleCharacterOfLine].isVisible)
					{
						m_textInfo.lineInfo[m_lineNumber].maxAdvance = m_textInfo.characterInfo[m_lastVisibleCharacterOfLine].xAdvance - (m_characterSpacing + m_currentFontAsset.normalSpacingOffset) * currentElementScale - m_cSpacing;
					}
					else
					{
						m_textInfo.lineInfo[m_lineNumber].maxAdvance = m_textInfo.characterInfo[m_lastCharacterOfLine].xAdvance - (m_characterSpacing + m_currentFontAsset.normalSpacingOffset) * currentElementScale - m_cSpacing;
					}
					m_textInfo.lineInfo[m_lineNumber].baseline = 0f - m_lineOffset;
					m_textInfo.lineInfo[m_lineNumber].ascender = lineAscender2;
					m_textInfo.lineInfo[m_lineNumber].descender = lineDescender2;
					m_textInfo.lineInfo[m_lineNumber].lineHeight = lineAscender2 - lineDescender2 + lineGap * baseScale;
					m_firstCharacterOfLine = m_characterCount + 1;
					m_lineVisibleCharacterCount = 0;
					if (charCode == 10)
					{
						SaveWordWrappingState(ref m_SavedLineState, i, m_characterCount);
						SaveWordWrappingState(ref m_SavedWordWrapState, i, m_characterCount);
						m_lineNumber++;
						isStartOfNewLine = true;
						ignoreNonBreakingSpace = false;
						if (m_lineNumber >= m_textInfo.lineInfo.Length)
						{
							ResizeLineExtents(m_lineNumber);
						}
						if (m_lineHeight == -32767f)
						{
							lineOffsetDelta = 0f - m_maxLineDescender + elementAscender + (lineGap + m_lineSpacing + m_paragraphSpacing + m_lineSpacingDelta) * baseScale;
							m_lineOffset += lineOffsetDelta;
						}
						else
						{
							m_lineOffset += m_lineHeight + (m_lineSpacing + m_paragraphSpacing) * baseScale;
						}
						m_maxLineAscender = k_LargeNegativeFloat;
						m_maxLineDescender = k_LargePositiveFloat;
						m_startOfLineAscender = elementAscender;
						m_xAdvance = 0f + tag_LineIndent + tag_Indent;
						ellipsisIndex = m_characterCount - 1;
						m_characterCount++;
						continue;
					}
				}
				if (m_textInfo.characterInfo[m_characterCount].isVisible)
				{
					m_meshExtents.min.x = Mathf.Min(m_meshExtents.min.x, m_textInfo.characterInfo[m_characterCount].bottomLeft.x);
					m_meshExtents.min.y = Mathf.Min(m_meshExtents.min.y, m_textInfo.characterInfo[m_characterCount].bottomLeft.y);
					m_meshExtents.max.x = Mathf.Max(m_meshExtents.max.x, m_textInfo.characterInfo[m_characterCount].topRight.x);
					m_meshExtents.max.y = Mathf.Max(m_meshExtents.max.y, m_textInfo.characterInfo[m_characterCount].topRight.y);
				}
				if (m_overflowMode == TextOverflowModes.Page && charCode != 13 && charCode != 10)
				{
					if (m_pageNumber + 1 > m_textInfo.pageInfo.Length)
					{
						TMP_TextInfo.Resize(ref m_textInfo.pageInfo, m_pageNumber + 1, true);
					}
					m_textInfo.pageInfo[m_pageNumber].ascender = pageAscender;
					m_textInfo.pageInfo[m_pageNumber].descender = ((elementDescender < m_textInfo.pageInfo[m_pageNumber].descender) ? elementDescender : m_textInfo.pageInfo[m_pageNumber].descender);
					if (m_pageNumber == 0 && m_characterCount == 0)
					{
						m_textInfo.pageInfo[m_pageNumber].firstCharacterIndex = m_characterCount;
					}
					else if (m_characterCount > 0 && m_pageNumber != m_textInfo.characterInfo[m_characterCount - 1].pageNumber)
					{
						m_textInfo.pageInfo[m_pageNumber - 1].lastCharacterIndex = m_characterCount - 1;
						m_textInfo.pageInfo[m_pageNumber].firstCharacterIndex = m_characterCount;
					}
					else if (m_characterCount == totalCharacterCount - 1)
					{
						m_textInfo.pageInfo[m_pageNumber].lastCharacterIndex = m_characterCount;
					}
				}
				if (m_enableWordWrapping || m_overflowMode == TextOverflowModes.Truncate || m_overflowMode == TextOverflowModes.Ellipsis)
				{
					if ((char.IsWhiteSpace((char)charCode) || charCode == 8203 || charCode == 45 || charCode == 173) && (!m_isNonBreakingSpace || ignoreNonBreakingSpace) && charCode != 160 && charCode != 8209 && charCode != 8239 && charCode != 8288)
					{
						SaveWordWrappingState(ref m_SavedWordWrapState, i, m_characterCount);
						m_isCharacterWrappingEnabled = false;
						isFirstWord = false;
					}
					else if (((charCode > 4352 && charCode < 4607) || (charCode > 11904 && charCode < 40959) || (charCode > 43360 && charCode < 43391) || (charCode > 44032 && charCode < 55295) || (charCode > 63744 && charCode < 64255) || (charCode > 65072 && charCode < 65103) || (charCode > 65280 && charCode < 65519)) && !m_isNonBreakingSpace)
					{
						if (isFirstWord || isLastBreakingChar || (!TMP_Settings.linebreakingRules.leadingCharacters.ContainsKey(charCode) && m_characterCount < totalCharacterCount - 1 && !TMP_Settings.linebreakingRules.followingCharacters.ContainsKey(m_textInfo.characterInfo[m_characterCount + 1].character)))
						{
							SaveWordWrappingState(ref m_SavedWordWrapState, i, m_characterCount);
							m_isCharacterWrappingEnabled = false;
							isFirstWord = false;
						}
					}
					else if (isFirstWord || m_isCharacterWrappingEnabled || isLastBreakingChar)
					{
						SaveWordWrappingState(ref m_SavedWordWrapState, i, m_characterCount);
					}
				}
				m_characterCount++;
			}
			float fontSizeDelta = m_maxFontSize - m_minFontSize;
			if (!m_isCharacterWrappingEnabled && m_enableAutoSizing && fontSizeDelta > 0.051f && m_fontSize < m_fontSizeMax)
			{
				m_minFontSize = m_fontSize;
				m_fontSize += Mathf.Max((m_maxFontSize - m_fontSize) / 2f, 0.05f);
				m_fontSize = (float)(int)(Mathf.Min(m_fontSize, m_fontSizeMax) * 20f + 0.5f) / 20f;
				if (loopCountA > 20)
				{
					return;
				}
				GenerateTextMesh();
				return;
			}
			m_isCharacterWrappingEnabled = false;
			if (m_characterCount == 0)
			{
				ClearMesh();
				TMPro_EventManager.ON_TEXT_CHANGED(this);
				return;
			}
			int last_vert_index = m_materialReferences[0].referenceCount * 4;
			m_textInfo.meshInfo[0].Clear(false);
			Vector3 anchorOffset = Vector3.zero;
			Vector3[] corners = m_RectTransformCorners;
			switch (m_textAlignment)
			{
			case TextAlignmentOptions.TopLeft:
			case TextAlignmentOptions.Top:
			case TextAlignmentOptions.TopRight:
			case TextAlignmentOptions.TopJustified:
			case TextAlignmentOptions.TopFlush:
			case TextAlignmentOptions.TopGeoAligned:
				if (m_overflowMode != TextOverflowModes.Page)
				{
					anchorOffset = corners[1] + new Vector3(0f + margins.x, 0f - m_maxAscender - margins.y, 0f);
				}
				else
				{
					anchorOffset = corners[1] + new Vector3(0f + margins.x, 0f - m_textInfo.pageInfo[pageToDisplay].ascender - margins.y, 0f);
				}
				break;
			case TextAlignmentOptions.Left:
			case TextAlignmentOptions.Center:
			case TextAlignmentOptions.Right:
			case TextAlignmentOptions.Justified:
			case TextAlignmentOptions.Flush:
			case TextAlignmentOptions.CenterGeoAligned:
				if (m_overflowMode != TextOverflowModes.Page)
				{
					anchorOffset = (corners[0] + corners[1]) / 2f + new Vector3(0f + margins.x, 0f - (m_maxAscender + margins.y + maxVisibleDescender - margins.w) / 2f, 0f);
				}
				else
				{
					anchorOffset = (corners[0] + corners[1]) / 2f + new Vector3(0f + margins.x, 0f - (m_textInfo.pageInfo[pageToDisplay].ascender + margins.y + m_textInfo.pageInfo[pageToDisplay].descender - margins.w) / 2f, 0f);
				}
				break;
			case TextAlignmentOptions.BottomLeft:
			case TextAlignmentOptions.Bottom:
			case TextAlignmentOptions.BottomRight:
			case TextAlignmentOptions.BottomJustified:
			case TextAlignmentOptions.BottomFlush:
			case TextAlignmentOptions.BottomGeoAligned:
				if (m_overflowMode != TextOverflowModes.Page)
				{
					anchorOffset = corners[0] + new Vector3(0f + margins.x, 0f - maxVisibleDescender + margins.w, 0f);
				}
				else
				{
					anchorOffset = corners[0] + new Vector3(0f + margins.x, 0f - m_textInfo.pageInfo[pageToDisplay].descender + margins.w, 0f);
				}
				break;
			case TextAlignmentOptions.BaselineLeft:
			case TextAlignmentOptions.Baseline:
			case TextAlignmentOptions.BaselineRight:
			case TextAlignmentOptions.BaselineJustified:
			case TextAlignmentOptions.BaselineFlush:
			case TextAlignmentOptions.BaselineGeoAligned:
				anchorOffset = (corners[0] + corners[1]) / 2f + new Vector3(0f + margins.x, 0f, 0f);
				break;
			case TextAlignmentOptions.MidlineLeft:
			case TextAlignmentOptions.Midline:
			case TextAlignmentOptions.MidlineRight:
			case TextAlignmentOptions.MidlineJustified:
			case TextAlignmentOptions.MidlineFlush:
			case TextAlignmentOptions.MidlineGeoAligned:
				anchorOffset = (corners[0] + corners[1]) / 2f + new Vector3(0f + margins.x, 0f - (m_meshExtents.max.y + margins.y + m_meshExtents.min.y - margins.w) / 2f, 0f);
				break;
			case TextAlignmentOptions.CaplineLeft:
			case TextAlignmentOptions.Capline:
			case TextAlignmentOptions.CaplineRight:
			case TextAlignmentOptions.CaplineJustified:
			case TextAlignmentOptions.CaplineFlush:
			case TextAlignmentOptions.CaplineGeoAligned:
				anchorOffset = (corners[0] + corners[1]) / 2f + new Vector3(0f + margins.x, 0f - (m_maxCapHeight - margins.y - margins.w) / 2f, 0f);
				break;
			}
			Vector3 justificationOffset = Vector3.zero;
			Vector3 offset = Vector3.zero;
			int vert_index_X4 = 0;
			int sprite_index_X4 = 0;
			int wordCount = 0;
			int lineCount = 0;
			int lastLine = 0;
			bool isFirstSeperator = false;
			bool isStartOfWord = false;
			int wordFirstChar = 0;
			int wordLastChar = 0;
			bool isCameraAssigned = !(m_canvas.worldCamera == null);
			float lossyScale = (m_previousLossyScaleY = transform.lossyScale.y);
			RenderMode canvasRenderMode = m_canvas.renderMode;
			float canvasScaleFactor = m_canvas.scaleFactor;
			Color32 underlineColor = Color.white;
			Color32 strikethroughColor = Color.white;
			Color32 highlightColor = new Color32(byte.MaxValue, byte.MaxValue, 0, 64);
			float xScale = 0f;
			float underlineStartScale = 0f;
			float underlineEndScale = 0f;
			float underlineMaxScale = 0f;
			float underlineBaseLine = k_LargePositiveFloat;
			int lastPage = 0;
			float strikethroughPointSize = 0f;
			float strikethroughScale = 0f;
			float strikethroughBaseline = 0f;
			TMP_CharacterInfo[] characterInfos = m_textInfo.characterInfo;
			for (int j = 0; j < m_characterCount; j++)
			{
				TMP_FontAsset currentFontAsset = characterInfos[j].fontAsset;
				char currentCharacter = characterInfos[j].character;
				int currentLine = characterInfos[j].lineNumber;
				TMP_LineInfo lineInfo = m_textInfo.lineInfo[currentLine];
				lineCount = currentLine + 1;
				TextAlignmentOptions lineAlignment = lineInfo.alignment;
				switch (lineAlignment)
				{
				case TextAlignmentOptions.TopLeft:
				case TextAlignmentOptions.Left:
				case TextAlignmentOptions.BottomLeft:
				case TextAlignmentOptions.BaselineLeft:
				case TextAlignmentOptions.MidlineLeft:
				case TextAlignmentOptions.CaplineLeft:
					if (!m_isRightToLeft)
					{
						justificationOffset = new Vector3(0f + lineInfo.marginLeft, 0f, 0f);
					}
					else
					{
						justificationOffset = new Vector3(0f - lineInfo.maxAdvance, 0f, 0f);
					}
					break;
				case TextAlignmentOptions.Top:
				case TextAlignmentOptions.Center:
				case TextAlignmentOptions.Bottom:
				case TextAlignmentOptions.Baseline:
				case TextAlignmentOptions.Midline:
				case TextAlignmentOptions.Capline:
					justificationOffset = new Vector3(lineInfo.marginLeft + lineInfo.width / 2f - lineInfo.maxAdvance / 2f, 0f, 0f);
					break;
				case TextAlignmentOptions.TopGeoAligned:
				case TextAlignmentOptions.CenterGeoAligned:
				case TextAlignmentOptions.BottomGeoAligned:
				case TextAlignmentOptions.BaselineGeoAligned:
				case TextAlignmentOptions.MidlineGeoAligned:
				case TextAlignmentOptions.CaplineGeoAligned:
					justificationOffset = new Vector3(lineInfo.marginLeft + lineInfo.width / 2f - (lineInfo.lineExtents.min.x + lineInfo.lineExtents.max.x) / 2f, 0f, 0f);
					break;
				case TextAlignmentOptions.TopRight:
				case TextAlignmentOptions.Right:
				case TextAlignmentOptions.BottomRight:
				case TextAlignmentOptions.BaselineRight:
				case TextAlignmentOptions.MidlineRight:
				case TextAlignmentOptions.CaplineRight:
					if (!m_isRightToLeft)
					{
						justificationOffset = new Vector3(lineInfo.marginLeft + lineInfo.width - lineInfo.maxAdvance, 0f, 0f);
					}
					else
					{
						justificationOffset = new Vector3(lineInfo.marginLeft + lineInfo.width, 0f, 0f);
					}
					break;
				case TextAlignmentOptions.TopJustified:
				case TextAlignmentOptions.TopFlush:
				case TextAlignmentOptions.Justified:
				case TextAlignmentOptions.Flush:
				case TextAlignmentOptions.BottomJustified:
				case TextAlignmentOptions.BottomFlush:
				case TextAlignmentOptions.BaselineJustified:
				case TextAlignmentOptions.BaselineFlush:
				case TextAlignmentOptions.MidlineJustified:
				case TextAlignmentOptions.MidlineFlush:
				case TextAlignmentOptions.CaplineJustified:
				case TextAlignmentOptions.CaplineFlush:
				{
					if (currentCharacter == '\u00ad' || currentCharacter == '\u200b' || currentCharacter == '\u2060')
					{
						break;
					}
					char lastCharOfCurrentLine = characterInfos[lineInfo.lastCharacterIndex].character;
					bool isFlush = ((_HorizontalAlignmentOptions)lineAlignment & _HorizontalAlignmentOptions.Flush) == _HorizontalAlignmentOptions.Flush;
					if ((!char.IsControl(lastCharOfCurrentLine) && currentLine < m_lineNumber) || isFlush || lineInfo.maxAdvance > lineInfo.width)
					{
						if (currentLine != lastLine || j == 0 || j == m_firstVisibleCharacter)
						{
							if (!m_isRightToLeft)
							{
								justificationOffset = new Vector3(lineInfo.marginLeft, 0f, 0f);
							}
							else
							{
								justificationOffset = new Vector3(lineInfo.marginLeft + lineInfo.width, 0f, 0f);
							}
							isFirstSeperator = char.IsSeparator(currentCharacter);
							break;
						}
						float gap = ((!m_isRightToLeft) ? (lineInfo.width - lineInfo.maxAdvance) : (lineInfo.width + lineInfo.maxAdvance));
						int visibleCount = lineInfo.visibleCharacterCount - 1 + (isFirstSeperator ? 1 : 0);
						int spaces = (characterInfos[lineInfo.lastCharacterIndex].isVisible ? 1 : 0) + lineInfo.spaceCount - (isFirstSeperator ? 1 : 0) - 1;
						float ratio = ((spaces <= 0) ? 1f : m_wordWrappingRatios);
						if (spaces < 1)
						{
							spaces = 1;
						}
						if (currentCharacter == '\t' || char.IsSeparator(currentCharacter))
						{
							if (!m_isRightToLeft)
							{
								justificationOffset += new Vector3(gap * (1f - ratio) / (float)spaces, 0f, 0f);
							}
							else
							{
								justificationOffset -= new Vector3(gap * (1f - ratio) / (float)spaces, 0f, 0f);
							}
						}
						else if (!m_isRightToLeft)
						{
							justificationOffset += new Vector3(gap * ratio / (float)visibleCount, 0f, 0f);
						}
						else
						{
							justificationOffset -= new Vector3(gap * ratio / (float)visibleCount, 0f, 0f);
						}
					}
					else if (!m_isRightToLeft)
					{
						justificationOffset = new Vector3(lineInfo.marginLeft, 0f, 0f);
					}
					else
					{
						justificationOffset = new Vector3(lineInfo.marginLeft + lineInfo.width, 0f, 0f);
					}
					break;
				}
				}
				offset = anchorOffset + justificationOffset;
				bool isCharacterVisible = characterInfos[j].isVisible;
				if (isCharacterVisible)
				{
					TMP_TextElementType elementType = characterInfos[j].elementType;
					if (elementType == TMP_TextElementType.Character)
					{
						Extents lineExtents = lineInfo.lineExtents;
						float uvOffset = m_uvLineOffset * (float)currentLine % 1f;
						switch (m_horizontalMapping)
						{
						case TextureMappingOptions.Character:
							characterInfos[j].vertex_BL.uv2.x = 0f;
							characterInfos[j].vertex_TL.uv2.x = 0f;
							characterInfos[j].vertex_TR.uv2.x = 1f;
							characterInfos[j].vertex_BR.uv2.x = 1f;
							break;
						case TextureMappingOptions.Line:
							if (m_textAlignment != TextAlignmentOptions.Justified)
							{
								characterInfos[j].vertex_BL.uv2.x = (characterInfos[j].vertex_BL.position.x - lineExtents.min.x) / (lineExtents.max.x - lineExtents.min.x) + uvOffset;
								characterInfos[j].vertex_TL.uv2.x = (characterInfos[j].vertex_TL.position.x - lineExtents.min.x) / (lineExtents.max.x - lineExtents.min.x) + uvOffset;
								characterInfos[j].vertex_TR.uv2.x = (characterInfos[j].vertex_TR.position.x - lineExtents.min.x) / (lineExtents.max.x - lineExtents.min.x) + uvOffset;
								characterInfos[j].vertex_BR.uv2.x = (characterInfos[j].vertex_BR.position.x - lineExtents.min.x) / (lineExtents.max.x - lineExtents.min.x) + uvOffset;
							}
							else
							{
								characterInfos[j].vertex_BL.uv2.x = (characterInfos[j].vertex_BL.position.x + justificationOffset.x - m_meshExtents.min.x) / (m_meshExtents.max.x - m_meshExtents.min.x) + uvOffset;
								characterInfos[j].vertex_TL.uv2.x = (characterInfos[j].vertex_TL.position.x + justificationOffset.x - m_meshExtents.min.x) / (m_meshExtents.max.x - m_meshExtents.min.x) + uvOffset;
								characterInfos[j].vertex_TR.uv2.x = (characterInfos[j].vertex_TR.position.x + justificationOffset.x - m_meshExtents.min.x) / (m_meshExtents.max.x - m_meshExtents.min.x) + uvOffset;
								characterInfos[j].vertex_BR.uv2.x = (characterInfos[j].vertex_BR.position.x + justificationOffset.x - m_meshExtents.min.x) / (m_meshExtents.max.x - m_meshExtents.min.x) + uvOffset;
							}
							break;
						case TextureMappingOptions.Paragraph:
							characterInfos[j].vertex_BL.uv2.x = (characterInfos[j].vertex_BL.position.x + justificationOffset.x - m_meshExtents.min.x) / (m_meshExtents.max.x - m_meshExtents.min.x) + uvOffset;
							characterInfos[j].vertex_TL.uv2.x = (characterInfos[j].vertex_TL.position.x + justificationOffset.x - m_meshExtents.min.x) / (m_meshExtents.max.x - m_meshExtents.min.x) + uvOffset;
							characterInfos[j].vertex_TR.uv2.x = (characterInfos[j].vertex_TR.position.x + justificationOffset.x - m_meshExtents.min.x) / (m_meshExtents.max.x - m_meshExtents.min.x) + uvOffset;
							characterInfos[j].vertex_BR.uv2.x = (characterInfos[j].vertex_BR.position.x + justificationOffset.x - m_meshExtents.min.x) / (m_meshExtents.max.x - m_meshExtents.min.x) + uvOffset;
							break;
						case TextureMappingOptions.MatchAspect:
						{
							switch (m_verticalMapping)
							{
							case TextureMappingOptions.Character:
								characterInfos[j].vertex_BL.uv2.y = 0f;
								characterInfos[j].vertex_TL.uv2.y = 1f;
								characterInfos[j].vertex_TR.uv2.y = 0f;
								characterInfos[j].vertex_BR.uv2.y = 1f;
								break;
							case TextureMappingOptions.Line:
								characterInfos[j].vertex_BL.uv2.y = (characterInfos[j].vertex_BL.position.y - lineExtents.min.y) / (lineExtents.max.y - lineExtents.min.y) + uvOffset;
								characterInfos[j].vertex_TL.uv2.y = (characterInfos[j].vertex_TL.position.y - lineExtents.min.y) / (lineExtents.max.y - lineExtents.min.y) + uvOffset;
								characterInfos[j].vertex_TR.uv2.y = characterInfos[j].vertex_BL.uv2.y;
								characterInfos[j].vertex_BR.uv2.y = characterInfos[j].vertex_TL.uv2.y;
								break;
							case TextureMappingOptions.Paragraph:
								characterInfos[j].vertex_BL.uv2.y = (characterInfos[j].vertex_BL.position.y - m_meshExtents.min.y) / (m_meshExtents.max.y - m_meshExtents.min.y) + uvOffset;
								characterInfos[j].vertex_TL.uv2.y = (characterInfos[j].vertex_TL.position.y - m_meshExtents.min.y) / (m_meshExtents.max.y - m_meshExtents.min.y) + uvOffset;
								characterInfos[j].vertex_TR.uv2.y = characterInfos[j].vertex_BL.uv2.y;
								characterInfos[j].vertex_BR.uv2.y = characterInfos[j].vertex_TL.uv2.y;
								break;
							case TextureMappingOptions.MatchAspect:
								Debug.Log("ERROR: Cannot Match both Vertical & Horizontal.");
								break;
							}
							float xDelta = (1f - (characterInfos[j].vertex_BL.uv2.y + characterInfos[j].vertex_TL.uv2.y) * characterInfos[j].aspectRatio) / 2f;
							characterInfos[j].vertex_BL.uv2.x = characterInfos[j].vertex_BL.uv2.y * characterInfos[j].aspectRatio + xDelta + uvOffset;
							characterInfos[j].vertex_TL.uv2.x = characterInfos[j].vertex_BL.uv2.x;
							characterInfos[j].vertex_TR.uv2.x = characterInfos[j].vertex_TL.uv2.y * characterInfos[j].aspectRatio + xDelta + uvOffset;
							characterInfos[j].vertex_BR.uv2.x = characterInfos[j].vertex_TR.uv2.x;
							break;
						}
						}
						switch (m_verticalMapping)
						{
						case TextureMappingOptions.Character:
							characterInfos[j].vertex_BL.uv2.y = 0f;
							characterInfos[j].vertex_TL.uv2.y = 1f;
							characterInfos[j].vertex_TR.uv2.y = 1f;
							characterInfos[j].vertex_BR.uv2.y = 0f;
							break;
						case TextureMappingOptions.Line:
							characterInfos[j].vertex_BL.uv2.y = (characterInfos[j].vertex_BL.position.y - lineInfo.descender) / (lineInfo.ascender - lineInfo.descender);
							characterInfos[j].vertex_TL.uv2.y = (characterInfos[j].vertex_TL.position.y - lineInfo.descender) / (lineInfo.ascender - lineInfo.descender);
							characterInfos[j].vertex_TR.uv2.y = characterInfos[j].vertex_TL.uv2.y;
							characterInfos[j].vertex_BR.uv2.y = characterInfos[j].vertex_BL.uv2.y;
							break;
						case TextureMappingOptions.Paragraph:
							characterInfos[j].vertex_BL.uv2.y = (characterInfos[j].vertex_BL.position.y - m_meshExtents.min.y) / (m_meshExtents.max.y - m_meshExtents.min.y);
							characterInfos[j].vertex_TL.uv2.y = (characterInfos[j].vertex_TL.position.y - m_meshExtents.min.y) / (m_meshExtents.max.y - m_meshExtents.min.y);
							characterInfos[j].vertex_TR.uv2.y = characterInfos[j].vertex_TL.uv2.y;
							characterInfos[j].vertex_BR.uv2.y = characterInfos[j].vertex_BL.uv2.y;
							break;
						case TextureMappingOptions.MatchAspect:
						{
							float yDelta = (1f - (characterInfos[j].vertex_BL.uv2.x + characterInfos[j].vertex_TR.uv2.x) / characterInfos[j].aspectRatio) / 2f;
							characterInfos[j].vertex_BL.uv2.y = yDelta + characterInfos[j].vertex_BL.uv2.x / characterInfos[j].aspectRatio;
							characterInfos[j].vertex_TL.uv2.y = yDelta + characterInfos[j].vertex_TR.uv2.x / characterInfos[j].aspectRatio;
							characterInfos[j].vertex_BR.uv2.y = characterInfos[j].vertex_BL.uv2.y;
							characterInfos[j].vertex_TR.uv2.y = characterInfos[j].vertex_TL.uv2.y;
							break;
						}
						}
						xScale = characterInfos[j].scale * (1f - m_charWidthAdjDelta);
						if (!characterInfos[j].isUsingAlternateTypeface && (characterInfos[j].style & FontStyles.Bold) == FontStyles.Bold)
						{
							xScale *= -1f;
						}
						switch (canvasRenderMode)
						{
						case RenderMode.ScreenSpaceOverlay:
							xScale *= lossyScale / canvasScaleFactor;
							break;
						case RenderMode.ScreenSpaceCamera:
							xScale *= (isCameraAssigned ? lossyScale : 1f);
							break;
						case RenderMode.WorldSpace:
							xScale *= lossyScale;
							break;
						}
						float x0 = characterInfos[j].vertex_BL.uv2.x;
						float y0 = characterInfos[j].vertex_BL.uv2.y;
						float x1 = characterInfos[j].vertex_TR.uv2.x;
						float y1 = characterInfos[j].vertex_TR.uv2.y;
						float dx = (int)x0;
						float dy = (int)y0;
						x0 -= dx;
						x1 -= dx;
						y0 -= dy;
						y1 -= dy;
						characterInfos[j].vertex_BL.uv2.x = PackUV(x0, y0);
						characterInfos[j].vertex_BL.uv2.y = xScale;
						characterInfos[j].vertex_TL.uv2.x = PackUV(x0, y1);
						characterInfos[j].vertex_TL.uv2.y = xScale;
						characterInfos[j].vertex_TR.uv2.x = PackUV(x1, y1);
						characterInfos[j].vertex_TR.uv2.y = xScale;
						characterInfos[j].vertex_BR.uv2.x = PackUV(x1, y0);
						characterInfos[j].vertex_BR.uv2.y = xScale;
					}
					if (j < m_maxVisibleCharacters && wordCount < m_maxVisibleWords && currentLine < m_maxVisibleLines && m_overflowMode != TextOverflowModes.Page)
					{
						characterInfos[j].vertex_BL.position += offset;
						characterInfos[j].vertex_TL.position += offset;
						characterInfos[j].vertex_TR.position += offset;
						characterInfos[j].vertex_BR.position += offset;
					}
					else if (j < m_maxVisibleCharacters && wordCount < m_maxVisibleWords && currentLine < m_maxVisibleLines && m_overflowMode == TextOverflowModes.Page && characterInfos[j].pageNumber == pageToDisplay)
					{
						characterInfos[j].vertex_BL.position += offset;
						characterInfos[j].vertex_TL.position += offset;
						characterInfos[j].vertex_TR.position += offset;
						characterInfos[j].vertex_BR.position += offset;
					}
					else
					{
						characterInfos[j].vertex_BL.position = Vector3.zero;
						characterInfos[j].vertex_TL.position = Vector3.zero;
						characterInfos[j].vertex_TR.position = Vector3.zero;
						characterInfos[j].vertex_BR.position = Vector3.zero;
						characterInfos[j].isVisible = false;
					}
					if (elementType == TMP_TextElementType.Character)
					{
						FillCharacterVertexBuffers(j, vert_index_X4);
					}
					else if (elementType == TMP_TextElementType.Sprite)
					{
						FillSpriteVertexBuffers(j, sprite_index_X4);
					}
				}
				m_textInfo.characterInfo[j].bottomLeft += offset;
				m_textInfo.characterInfo[j].topLeft += offset;
				m_textInfo.characterInfo[j].topRight += offset;
				m_textInfo.characterInfo[j].bottomRight += offset;
				m_textInfo.characterInfo[j].origin += offset.x;
				m_textInfo.characterInfo[j].xAdvance += offset.x;
				m_textInfo.characterInfo[j].ascender += offset.y;
				m_textInfo.characterInfo[j].descender += offset.y;
				m_textInfo.characterInfo[j].baseLine += offset.y;
				if (currentLine != lastLine || j == m_characterCount - 1)
				{
					if (currentLine != lastLine)
					{
						m_textInfo.lineInfo[lastLine].baseline += offset.y;
						m_textInfo.lineInfo[lastLine].ascender += offset.y;
						m_textInfo.lineInfo[lastLine].descender += offset.y;
						m_textInfo.lineInfo[lastLine].lineExtents.min = new Vector2(m_textInfo.characterInfo[m_textInfo.lineInfo[lastLine].firstCharacterIndex].bottomLeft.x, m_textInfo.lineInfo[lastLine].descender);
						m_textInfo.lineInfo[lastLine].lineExtents.max = new Vector2(m_textInfo.characterInfo[m_textInfo.lineInfo[lastLine].lastVisibleCharacterIndex].topRight.x, m_textInfo.lineInfo[lastLine].ascender);
					}
					if (j == m_characterCount - 1)
					{
						m_textInfo.lineInfo[currentLine].baseline += offset.y;
						m_textInfo.lineInfo[currentLine].ascender += offset.y;
						m_textInfo.lineInfo[currentLine].descender += offset.y;
						m_textInfo.lineInfo[currentLine].lineExtents.min = new Vector2(m_textInfo.characterInfo[m_textInfo.lineInfo[currentLine].firstCharacterIndex].bottomLeft.x, m_textInfo.lineInfo[currentLine].descender);
						m_textInfo.lineInfo[currentLine].lineExtents.max = new Vector2(m_textInfo.characterInfo[m_textInfo.lineInfo[currentLine].lastVisibleCharacterIndex].topRight.x, m_textInfo.lineInfo[currentLine].ascender);
					}
				}
				if (char.IsLetterOrDigit(currentCharacter) || currentCharacter == '-' || currentCharacter == '\u00ad' || currentCharacter == '\u2010' || currentCharacter == '\u2011')
				{
					if (!isStartOfWord)
					{
						isStartOfWord = true;
						wordFirstChar = j;
					}
					if (isStartOfWord && j == m_characterCount - 1)
					{
						int size = m_textInfo.wordInfo.Length;
						int index = m_textInfo.wordCount;
						if (m_textInfo.wordCount + 1 > size)
						{
							TMP_TextInfo.Resize(ref m_textInfo.wordInfo, size + 1);
						}
						wordLastChar = j;
						m_textInfo.wordInfo[index].firstCharacterIndex = wordFirstChar;
						m_textInfo.wordInfo[index].lastCharacterIndex = wordLastChar;
						m_textInfo.wordInfo[index].characterCount = wordLastChar - wordFirstChar + 1;
						m_textInfo.wordInfo[index].textComponent = this;
						wordCount++;
						m_textInfo.wordCount++;
						m_textInfo.lineInfo[currentLine].wordCount++;
					}
				}
				else if ((isStartOfWord || (j == 0 && (!char.IsPunctuation(currentCharacter) || char.IsWhiteSpace(currentCharacter) || currentCharacter == '\u200b' || j == m_characterCount - 1))) && (j <= 0 || j >= characterInfos.Length - 1 || j >= m_characterCount || (currentCharacter != '\'' && currentCharacter != '\u2019') || !char.IsLetterOrDigit(characterInfos[j - 1].character) || !char.IsLetterOrDigit(characterInfos[j + 1].character)))
				{
					wordLastChar = ((j != m_characterCount - 1 || !char.IsLetterOrDigit(currentCharacter)) ? (j - 1) : j);
					isStartOfWord = false;
					int size2 = m_textInfo.wordInfo.Length;
					int index2 = m_textInfo.wordCount;
					if (m_textInfo.wordCount + 1 > size2)
					{
						TMP_TextInfo.Resize(ref m_textInfo.wordInfo, size2 + 1);
					}
					m_textInfo.wordInfo[index2].firstCharacterIndex = wordFirstChar;
					m_textInfo.wordInfo[index2].lastCharacterIndex = wordLastChar;
					m_textInfo.wordInfo[index2].characterCount = wordLastChar - wordFirstChar + 1;
					m_textInfo.wordInfo[index2].textComponent = this;
					wordCount++;
					m_textInfo.wordCount++;
					m_textInfo.lineInfo[currentLine].wordCount++;
				}
				if ((m_textInfo.characterInfo[j].style & FontStyles.Underline) == FontStyles.Underline)
				{
					bool isUnderlineVisible = true;
					int currentPage = m_textInfo.characterInfo[j].pageNumber;
					if (j > m_maxVisibleCharacters || currentLine > m_maxVisibleLines || (m_overflowMode == TextOverflowModes.Page && currentPage + 1 != m_pageToDisplay))
					{
						isUnderlineVisible = false;
					}
					if (!char.IsWhiteSpace(currentCharacter) && currentCharacter != '\u200b')
					{
						underlineMaxScale = Mathf.Max(underlineMaxScale, m_textInfo.characterInfo[j].scale);
						underlineBaseLine = Mathf.Min((currentPage != lastPage) ? k_LargePositiveFloat : underlineBaseLine, m_textInfo.characterInfo[j].baseLine + font.fontInfo.Underline * underlineMaxScale);
						lastPage = currentPage;
					}
					if (!beginUnderline && isUnderlineVisible && j <= lineInfo.lastVisibleCharacterIndex && currentCharacter != '\n' && currentCharacter != '\r' && (j != lineInfo.lastVisibleCharacterIndex || !char.IsSeparator(currentCharacter)))
					{
						beginUnderline = true;
						underlineStartScale = m_textInfo.characterInfo[j].scale;
						if (underlineMaxScale == 0f)
						{
							underlineMaxScale = underlineStartScale;
						}
						underline_start = new Vector3(m_textInfo.characterInfo[j].bottomLeft.x, underlineBaseLine, 0f);
						underlineColor = m_textInfo.characterInfo[j].underlineColor;
					}
					if (beginUnderline && m_characterCount == 1)
					{
						beginUnderline = false;
						underline_end = new Vector3(m_textInfo.characterInfo[j].topRight.x, underlineBaseLine, 0f);
						underlineEndScale = m_textInfo.characterInfo[j].scale;
						DrawUnderlineMesh(underline_start, underline_end, ref last_vert_index, underlineStartScale, underlineEndScale, underlineMaxScale, xScale, underlineColor);
						underlineMaxScale = 0f;
						underlineBaseLine = k_LargePositiveFloat;
					}
					else if (beginUnderline && (j == lineInfo.lastCharacterIndex || j >= lineInfo.lastVisibleCharacterIndex))
					{
						if (char.IsWhiteSpace(currentCharacter) || currentCharacter == '\u200b')
						{
							int lastVisibleCharacterIndex = lineInfo.lastVisibleCharacterIndex;
							underline_end = new Vector3(m_textInfo.characterInfo[lastVisibleCharacterIndex].topRight.x, underlineBaseLine, 0f);
							underlineEndScale = m_textInfo.characterInfo[lastVisibleCharacterIndex].scale;
						}
						else
						{
							underline_end = new Vector3(m_textInfo.characterInfo[j].topRight.x, underlineBaseLine, 0f);
							underlineEndScale = m_textInfo.characterInfo[j].scale;
						}
						beginUnderline = false;
						DrawUnderlineMesh(underline_start, underline_end, ref last_vert_index, underlineStartScale, underlineEndScale, underlineMaxScale, xScale, underlineColor);
						underlineMaxScale = 0f;
						underlineBaseLine = k_LargePositiveFloat;
					}
					else if (beginUnderline && !isUnderlineVisible)
					{
						beginUnderline = false;
						underline_end = new Vector3(m_textInfo.characterInfo[j - 1].topRight.x, underlineBaseLine, 0f);
						underlineEndScale = m_textInfo.characterInfo[j - 1].scale;
						DrawUnderlineMesh(underline_start, underline_end, ref last_vert_index, underlineStartScale, underlineEndScale, underlineMaxScale, xScale, underlineColor);
						underlineMaxScale = 0f;
						underlineBaseLine = k_LargePositiveFloat;
					}
					else if (beginUnderline && j < m_characterCount - 1 && !underlineColor.Compare(m_textInfo.characterInfo[j + 1].underlineColor))
					{
						beginUnderline = false;
						underline_end = new Vector3(m_textInfo.characterInfo[j].topRight.x, underlineBaseLine, 0f);
						underlineEndScale = m_textInfo.characterInfo[j].scale;
						DrawUnderlineMesh(underline_start, underline_end, ref last_vert_index, underlineStartScale, underlineEndScale, underlineMaxScale, xScale, underlineColor);
						underlineMaxScale = 0f;
						underlineBaseLine = k_LargePositiveFloat;
					}
				}
				else if (beginUnderline)
				{
					beginUnderline = false;
					underline_end = new Vector3(m_textInfo.characterInfo[j - 1].topRight.x, underlineBaseLine, 0f);
					underlineEndScale = m_textInfo.characterInfo[j - 1].scale;
					DrawUnderlineMesh(underline_start, underline_end, ref last_vert_index, underlineStartScale, underlineEndScale, underlineMaxScale, xScale, underlineColor);
					underlineMaxScale = 0f;
					underlineBaseLine = k_LargePositiveFloat;
				}
				bool isStrikethrough = (m_textInfo.characterInfo[j].style & FontStyles.Strikethrough) == FontStyles.Strikethrough;
				float strikethroughOffset = currentFontAsset.fontInfo.strikethrough;
				if (isStrikethrough)
				{
					bool isStrikeThroughVisible = true;
					if (j > m_maxVisibleCharacters || currentLine > m_maxVisibleLines || (m_overflowMode == TextOverflowModes.Page && m_textInfo.characterInfo[j].pageNumber + 1 != m_pageToDisplay))
					{
						isStrikeThroughVisible = false;
					}
					if (!beginStrikethrough && isStrikeThroughVisible && j <= lineInfo.lastVisibleCharacterIndex && currentCharacter != '\n' && currentCharacter != '\r' && (j != lineInfo.lastVisibleCharacterIndex || !char.IsSeparator(currentCharacter)))
					{
						beginStrikethrough = true;
						strikethroughPointSize = m_textInfo.characterInfo[j].pointSize;
						strikethroughScale = m_textInfo.characterInfo[j].scale;
						strikethrough_start = new Vector3(m_textInfo.characterInfo[j].bottomLeft.x, m_textInfo.characterInfo[j].baseLine + strikethroughOffset * strikethroughScale, 0f);
						strikethroughColor = m_textInfo.characterInfo[j].strikethroughColor;
						strikethroughBaseline = m_textInfo.characterInfo[j].baseLine;
					}
					if (beginStrikethrough && m_characterCount == 1)
					{
						beginStrikethrough = false;
						strikethrough_end = new Vector3(m_textInfo.characterInfo[j].topRight.x, m_textInfo.characterInfo[j].baseLine + strikethroughOffset * strikethroughScale, 0f);
						DrawUnderlineMesh(strikethrough_start, strikethrough_end, ref last_vert_index, strikethroughScale, strikethroughScale, strikethroughScale, xScale, strikethroughColor);
					}
					else if (beginStrikethrough && j == lineInfo.lastCharacterIndex)
					{
						if (char.IsWhiteSpace(currentCharacter) || currentCharacter == '\u200b')
						{
							int lastVisibleCharacterIndex2 = lineInfo.lastVisibleCharacterIndex;
							strikethrough_end = new Vector3(m_textInfo.characterInfo[lastVisibleCharacterIndex2].topRight.x, m_textInfo.characterInfo[lastVisibleCharacterIndex2].baseLine + strikethroughOffset * strikethroughScale, 0f);
						}
						else
						{
							strikethrough_end = new Vector3(m_textInfo.characterInfo[j].topRight.x, m_textInfo.characterInfo[j].baseLine + strikethroughOffset * strikethroughScale, 0f);
						}
						beginStrikethrough = false;
						DrawUnderlineMesh(strikethrough_start, strikethrough_end, ref last_vert_index, strikethroughScale, strikethroughScale, strikethroughScale, xScale, strikethroughColor);
					}
					else if (beginStrikethrough && j < m_characterCount && (m_textInfo.characterInfo[j + 1].pointSize != strikethroughPointSize || !TMP_Math.Approximately(m_textInfo.characterInfo[j + 1].baseLine + offset.y, strikethroughBaseline)))
					{
						beginStrikethrough = false;
						int lastVisibleCharacterIndex3 = lineInfo.lastVisibleCharacterIndex;
						if (j > lastVisibleCharacterIndex3)
						{
							strikethrough_end = new Vector3(m_textInfo.characterInfo[lastVisibleCharacterIndex3].topRight.x, m_textInfo.characterInfo[lastVisibleCharacterIndex3].baseLine + strikethroughOffset * strikethroughScale, 0f);
						}
						else
						{
							strikethrough_end = new Vector3(m_textInfo.characterInfo[j].topRight.x, m_textInfo.characterInfo[j].baseLine + strikethroughOffset * strikethroughScale, 0f);
						}
						DrawUnderlineMesh(strikethrough_start, strikethrough_end, ref last_vert_index, strikethroughScale, strikethroughScale, strikethroughScale, xScale, strikethroughColor);
					}
					else if (beginStrikethrough && j < m_characterCount && currentFontAsset.GetInstanceID() != characterInfos[j + 1].fontAsset.GetInstanceID())
					{
						beginStrikethrough = false;
						strikethrough_end = new Vector3(m_textInfo.characterInfo[j].topRight.x, m_textInfo.characterInfo[j].baseLine + strikethroughOffset * strikethroughScale, 0f);
						DrawUnderlineMesh(strikethrough_start, strikethrough_end, ref last_vert_index, strikethroughScale, strikethroughScale, strikethroughScale, xScale, strikethroughColor);
					}
					else if (beginStrikethrough && !isStrikeThroughVisible)
					{
						beginStrikethrough = false;
						strikethrough_end = new Vector3(m_textInfo.characterInfo[j - 1].topRight.x, m_textInfo.characterInfo[j - 1].baseLine + strikethroughOffset * strikethroughScale, 0f);
						DrawUnderlineMesh(strikethrough_start, strikethrough_end, ref last_vert_index, strikethroughScale, strikethroughScale, strikethroughScale, xScale, strikethroughColor);
					}
				}
				else if (beginStrikethrough)
				{
					beginStrikethrough = false;
					strikethrough_end = new Vector3(m_textInfo.characterInfo[j - 1].topRight.x, m_textInfo.characterInfo[j - 1].baseLine + strikethroughOffset * strikethroughScale, 0f);
					DrawUnderlineMesh(strikethrough_start, strikethrough_end, ref last_vert_index, strikethroughScale, strikethroughScale, strikethroughScale, xScale, strikethroughColor);
				}
				if ((m_textInfo.characterInfo[j].style & FontStyles.Highlight) == FontStyles.Highlight)
				{
					bool isHighlightVisible = true;
					int pageNumber = m_textInfo.characterInfo[j].pageNumber;
					if (j > m_maxVisibleCharacters || currentLine > m_maxVisibleLines || (m_overflowMode == TextOverflowModes.Page && pageNumber + 1 != m_pageToDisplay))
					{
						isHighlightVisible = false;
					}
					if (!beginHighlight && isHighlightVisible && j <= lineInfo.lastVisibleCharacterIndex && currentCharacter != '\n' && currentCharacter != '\r' && (j != lineInfo.lastVisibleCharacterIndex || !char.IsSeparator(currentCharacter)))
					{
						beginHighlight = true;
						highlight_start = k_LargePositiveVector2;
						highlight_end = k_LargeNegativeVector2;
						highlightColor = m_textInfo.characterInfo[j].highlightColor;
					}
					if (beginHighlight)
					{
						Color32 currentHighlightColor = m_textInfo.characterInfo[j].highlightColor;
						bool isColorTransition = false;
						if (!highlightColor.Compare(currentHighlightColor))
						{
							highlight_end.x = (highlight_end.x + m_textInfo.characterInfo[j].bottomLeft.x) / 2f;
							highlight_start.y = Mathf.Min(highlight_start.y, m_textInfo.characterInfo[j].descender);
							highlight_end.y = Mathf.Max(highlight_end.y, m_textInfo.characterInfo[j].ascender);
							DrawTextHighlight(highlight_start, highlight_end, ref last_vert_index, highlightColor);
							beginHighlight = true;
							highlight_start = highlight_end;
							highlight_end = new Vector3(m_textInfo.characterInfo[j].topRight.x, m_textInfo.characterInfo[j].descender, 0f);
							highlightColor = m_textInfo.characterInfo[j].highlightColor;
							isColorTransition = true;
						}
						if (!isColorTransition)
						{
							highlight_start.x = Mathf.Min(highlight_start.x, m_textInfo.characterInfo[j].bottomLeft.x);
							highlight_start.y = Mathf.Min(highlight_start.y, m_textInfo.characterInfo[j].descender);
							highlight_end.x = Mathf.Max(highlight_end.x, m_textInfo.characterInfo[j].topRight.x);
							highlight_end.y = Mathf.Max(highlight_end.y, m_textInfo.characterInfo[j].ascender);
						}
					}
					if (beginHighlight && m_characterCount == 1)
					{
						beginHighlight = false;
						DrawTextHighlight(highlight_start, highlight_end, ref last_vert_index, highlightColor);
					}
					else if (beginHighlight && (j == lineInfo.lastCharacterIndex || j >= lineInfo.lastVisibleCharacterIndex))
					{
						beginHighlight = false;
						DrawTextHighlight(highlight_start, highlight_end, ref last_vert_index, highlightColor);
					}
					else if (beginHighlight && !isHighlightVisible)
					{
						beginHighlight = false;
						DrawTextHighlight(highlight_start, highlight_end, ref last_vert_index, highlightColor);
					}
				}
				else if (beginHighlight)
				{
					beginHighlight = false;
					DrawTextHighlight(highlight_start, highlight_end, ref last_vert_index, highlightColor);
				}
				lastLine = currentLine;
			}
			m_textInfo.characterCount = m_characterCount;
			m_textInfo.spriteCount = m_spriteCount;
			m_textInfo.lineCount = lineCount;
			m_textInfo.wordCount = ((wordCount == 0 || m_characterCount <= 0) ? 1 : wordCount);
			m_textInfo.pageCount = m_pageNumber + 1;
			if (m_renderMode == TextRenderFlags.Render)
			{
				if (m_geometrySortingOrder != VertexSortingOrder.Normal)
				{
					m_textInfo.meshInfo[0].SortGeometry(VertexSortingOrder.Reverse);
				}
				m_mesh.MarkDynamic();
				m_mesh.vertices = m_textInfo.meshInfo[0].vertices;
				m_mesh.uv = m_textInfo.meshInfo[0].uvs0;
				m_mesh.uv2 = m_textInfo.meshInfo[0].uvs2;
				m_mesh.colors32 = m_textInfo.meshInfo[0].colors32;
				m_mesh.RecalculateBounds();
				m_canvasRenderer.SetMesh(m_mesh);
				Color parentBaseColor = m_canvasRenderer.GetColor();
				for (int k = 1; k < m_textInfo.materialCount; k++)
				{
					m_textInfo.meshInfo[k].ClearUnusedVertices();
					if (!(m_subTextObjects[k] == null))
					{
						if (m_geometrySortingOrder != VertexSortingOrder.Normal)
						{
							m_textInfo.meshInfo[k].SortGeometry(VertexSortingOrder.Reverse);
						}
						m_subTextObjects[k].mesh.vertices = m_textInfo.meshInfo[k].vertices;
						m_subTextObjects[k].mesh.uv = m_textInfo.meshInfo[k].uvs0;
						m_subTextObjects[k].mesh.uv2 = m_textInfo.meshInfo[k].uvs2;
						m_subTextObjects[k].mesh.colors32 = m_textInfo.meshInfo[k].colors32;
						m_subTextObjects[k].mesh.RecalculateBounds();
						m_subTextObjects[k].canvasRenderer.SetMesh(m_subTextObjects[k].mesh);
						m_subTextObjects[k].canvasRenderer.SetColor(parentBaseColor);
					}
				}
			}
			TMPro_EventManager.ON_TEXT_CHANGED(this);
		}

		protected override Vector3[] GetTextContainerLocalCorners()
		{
			if (m_rectTransform == null)
			{
				m_rectTransform = rectTransform;
			}
			m_rectTransform.GetLocalCorners(m_RectTransformCorners);
			return m_RectTransformCorners;
		}

		protected override void SetActiveSubMeshes(bool state)
		{
			for (int i = 1; i < m_subTextObjects.Length && m_subTextObjects[i] != null; i++)
			{
				if (m_subTextObjects[i].enabled != state)
				{
					m_subTextObjects[i].enabled = state;
				}
			}
		}

		protected override Bounds GetCompoundBounds()
		{
			Bounds bounds = m_mesh.bounds;
			Vector3 min = bounds.min;
			Vector3 max = bounds.max;
			for (int i = 1; i < m_subTextObjects.Length && m_subTextObjects[i] != null; i++)
			{
				Bounds bounds2 = m_subTextObjects[i].mesh.bounds;
				min.x = ((min.x >= bounds2.min.x) ? bounds2.min.x : min.x);
				min.y = ((min.y >= bounds2.min.y) ? bounds2.min.y : min.y);
				max.x = ((max.x <= bounds2.max.x) ? bounds2.max.x : max.x);
				max.y = ((max.y <= bounds2.max.y) ? bounds2.max.y : max.y);
			}
			Vector3 center = (min + max) / 2f;
			Vector2 v = max - min;
			return new Bounds(center, v);
		}

		private void UpdateSDFScale(float lossyScale)
		{
			if (m_canvas == null)
			{
				m_canvas = GetCanvas();
				if (m_canvas == null)
				{
					return;
				}
			}
			lossyScale = ((lossyScale != 0f) ? lossyScale : 1f);
			float xScale = 0f;
			float scaleFactor = m_canvas.scaleFactor;
			if (m_canvas.renderMode == RenderMode.ScreenSpaceOverlay)
			{
				xScale = lossyScale / scaleFactor;
			}
			else if (m_canvas.renderMode == RenderMode.ScreenSpaceCamera)
			{
				xScale = ((!(m_canvas.worldCamera != null)) ? 1f : lossyScale);
			}
			else
			{
				xScale = lossyScale;
			}
			for (int i = 0; i < m_textInfo.characterCount; i++)
			{
				if (m_textInfo.characterInfo[i].isVisible && m_textInfo.characterInfo[i].elementType == TMP_TextElementType.Character)
				{
					float num = xScale * m_textInfo.characterInfo[i].scale * (1f - m_charWidthAdjDelta);
					if (!m_textInfo.characterInfo[i].isUsingAlternateTypeface && (m_textInfo.characterInfo[i].style & FontStyles.Bold) == FontStyles.Bold)
					{
						num *= -1f;
					}
					int materialReferenceIndex = m_textInfo.characterInfo[i].materialReferenceIndex;
					int vertexIndex = m_textInfo.characterInfo[i].vertexIndex;
					m_textInfo.meshInfo[materialReferenceIndex].uvs2[vertexIndex].y = num;
					m_textInfo.meshInfo[materialReferenceIndex].uvs2[vertexIndex + 1].y = num;
					m_textInfo.meshInfo[materialReferenceIndex].uvs2[vertexIndex + 2].y = num;
					m_textInfo.meshInfo[materialReferenceIndex].uvs2[vertexIndex + 3].y = num;
				}
			}
			for (int j = 0; j < m_textInfo.materialCount; j++)
			{
				if (j == 0)
				{
					m_mesh.uv2 = m_textInfo.meshInfo[0].uvs2;
					m_canvasRenderer.SetMesh(m_mesh);
				}
				else
				{
					m_subTextObjects[j].mesh.uv2 = m_textInfo.meshInfo[j].uvs2;
					m_subTextObjects[j].canvasRenderer.SetMesh(m_subTextObjects[j].mesh);
				}
			}
		}

		protected override void AdjustLineOffset(int startIndex, int endIndex, float offset)
		{
			Vector3 vector = new Vector3(0f, offset, 0f);
			for (int i = startIndex; i <= endIndex; i++)
			{
				m_textInfo.characterInfo[i].bottomLeft -= vector;
				m_textInfo.characterInfo[i].topLeft -= vector;
				m_textInfo.characterInfo[i].topRight -= vector;
				m_textInfo.characterInfo[i].bottomRight -= vector;
				m_textInfo.characterInfo[i].ascender -= vector.y;
				m_textInfo.characterInfo[i].baseLine -= vector.y;
				m_textInfo.characterInfo[i].descender -= vector.y;
				if (m_textInfo.characterInfo[i].isVisible)
				{
					m_textInfo.characterInfo[i].vertex_BL.position -= vector;
					m_textInfo.characterInfo[i].vertex_TL.position -= vector;
					m_textInfo.characterInfo[i].vertex_TR.position -= vector;
					m_textInfo.characterInfo[i].vertex_BR.position -= vector;
				}
			}
		}
	}
}

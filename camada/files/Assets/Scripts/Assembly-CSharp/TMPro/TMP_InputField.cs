using System;
using System.Collections;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace TMPro
{
	public class TMP_InputField : Selectable, IUpdateSelectedHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler, ISubmitHandler, ICanvasElement, IScrollHandler, IEventSystemHandler
	{
		public enum ContentType
		{
			Standard = 0,
			Autocorrected = 1,
			IntegerNumber = 2,
			DecimalNumber = 3,
			Alphanumeric = 4,
			Name = 5,
			EmailAddress = 6,
			Password = 7,
			Pin = 8,
			Custom = 9
		}

		public enum InputType
		{
			Standard = 0,
			AutoCorrect = 1,
			Password = 2
		}

		public enum CharacterValidation
		{
			None = 0,
			Digit = 1,
			Integer = 2,
			Decimal = 3,
			Alphanumeric = 4,
			Name = 5,
			Regex = 6,
			EmailAddress = 7,
			CustomValidator = 8
		}

		public enum LineType
		{
			SingleLine = 0,
			MultiLineSubmit = 1,
			MultiLineNewline = 2
		}

		public delegate char OnValidateInput(string text, int charIndex, char addedChar);

		[Serializable]
		public class SubmitEvent : UnityEvent<string>
		{
		}

		[Serializable]
		public class OnChangeEvent : UnityEvent<string>
		{
		}

		[Serializable]
		public class SelectionEvent : UnityEvent<string>
		{
		}

		[Serializable]
		public class TextSelectionEvent : UnityEvent<string, int, int>
		{
		}

		protected enum EditState
		{
			Continue = 0,
			Finish = 1
		}

		protected TouchScreenKeyboard m_Keyboard;

		private static readonly char[] kSeparators;

		[SerializeField]
		protected RectTransform m_TextViewport;

		[SerializeField]
		protected TMP_Text m_TextComponent;

		protected RectTransform m_TextComponentRectTransform;

		[SerializeField]
		protected Graphic m_Placeholder;

		[SerializeField]
		protected Scrollbar m_VerticalScrollbar;

		[SerializeField]
		protected TMP_ScrollbarEventHandler m_VerticalScrollbarEventHandler;

		private float m_ScrollPosition;

		[SerializeField]
		protected float m_ScrollSensitivity;

		[SerializeField]
		private ContentType m_ContentType;

		[SerializeField]
		private InputType m_InputType;

		[SerializeField]
		private char m_AsteriskChar;

		[SerializeField]
		private TouchScreenKeyboardType m_KeyboardType;

		[SerializeField]
		private LineType m_LineType;

		[SerializeField]
		private bool m_HideMobileInput;

		[SerializeField]
		private CharacterValidation m_CharacterValidation;

		[SerializeField]
		private string m_RegexValue;

		[SerializeField]
		private float m_GlobalPointSize;

		[SerializeField]
		private int m_CharacterLimit;

		[SerializeField]
		private SubmitEvent m_OnEndEdit;

		[SerializeField]
		private SubmitEvent m_OnSubmit;

		[SerializeField]
		private SelectionEvent m_OnSelect;

		[SerializeField]
		private SelectionEvent m_OnDeselect;

		[SerializeField]
		private TextSelectionEvent m_OnTextSelection;

		[SerializeField]
		private TextSelectionEvent m_OnEndTextSelection;

		[SerializeField]
		private OnChangeEvent m_OnValueChanged;

		[SerializeField]
		private OnValidateInput m_OnValidateInput;

		[SerializeField]
		private Color m_CaretColor;

		[SerializeField]
		private bool m_CustomCaretColor;

		[SerializeField]
		private Color m_SelectionColor;

		[SerializeField]
		protected string m_Text;

		[SerializeField]
		private float m_CaretBlinkRate;

		[SerializeField]
		private int m_CaretWidth;

		[SerializeField]
		private bool m_ReadOnly;

		[SerializeField]
		private bool m_RichText;

		protected int m_StringPosition;

		protected int m_StringSelectPosition;

		protected int m_CaretPosition;

		protected int m_CaretSelectPosition;

		private RectTransform caretRectTrans;

		protected UIVertex[] m_CursorVerts;

		private CanvasRenderer m_CachedInputRenderer;

		private Vector2 m_DefaultTransformPosition;

		private Vector2 m_LastPosition;

		[NonSerialized]
		protected Mesh m_Mesh;

		private bool m_AllowInput;

		private bool m_ShouldActivateNextUpdate;

		private bool m_UpdateDrag;

		private bool m_DragPositionOutOfBounds;

		private const float kHScrollSpeed = 0.05f;

		private const float kVScrollSpeed = 0.1f;

		protected bool m_CaretVisible;

		private Coroutine m_BlinkCoroutine;

		private float m_BlinkStartTime;

		private Coroutine m_DragCoroutine;

		private string m_OriginalText;

		private bool m_WasCanceled;

		private bool m_HasDoneFocusTransition;

		private bool m_IsScrollbarUpdateRequired;

		private bool m_IsUpdatingScrollbarValues;

		private bool m_isLastKeyBackspace;

		private float m_ClickStartTime;

		private float m_DoubleClickDelay;

		private const string kEmailSpecialCharacters = "!#$%&'*+-/=?^_`{|}~";

		[SerializeField]
		protected TMP_FontAsset m_GlobalFontAsset;

		[SerializeField]
		protected bool m_OnFocusSelectAll;

		protected bool m_isSelectAll;

		[SerializeField]
		protected bool m_ResetOnDeActivation;

		[SerializeField]
		private bool m_RestoreOriginalTextOnEscape;

		[SerializeField]
		protected bool m_isRichTextEditingAllowed;

		[SerializeField]
		protected TMP_InputValidator m_InputValidator;

		private bool m_isSelected;

		private bool isStringPositionDirty;

		private bool m_forceRectTransformAdjustment;

		private Event m_ProcessingEvent;

		protected Mesh mesh
		{
			get
			{
				return null;
			}
		}

		public bool shouldHideMobileInput
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public string text
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool isFocused
		{
			get
			{
				return false;
			}
		}

		public float caretBlinkRate
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public int caretWidth
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public RectTransform textViewport
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public TMP_Text textComponent
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Graphic placeholder
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Scrollbar verticalScrollbar
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public float scrollSensitivity
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public Color caretColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public bool customCaretColor
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public Color selectionColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public SubmitEvent onEndEdit
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public SubmitEvent onSubmit
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public SelectionEvent onSelect
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public SelectionEvent onDeselect
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public TextSelectionEvent onTextSelection
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public TextSelectionEvent onEndTextSelection
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public OnChangeEvent onValueChanged
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public OnValidateInput onValidateInput
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public int characterLimit
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public float pointSize
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public TMP_FontAsset fontAsset
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool onFocusSelectAll
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool resetOnDeActivation
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool restoreOriginalTextOnEscape
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool isRichTextEditingAllowed
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public ContentType contentType
		{
			get
			{
				return ContentType.Standard;
			}
			set
			{
			}
		}

		public LineType lineType
		{
			get
			{
				return LineType.SingleLine;
			}
			set
			{
			}
		}

		public InputType inputType
		{
			get
			{
				return InputType.Standard;
			}
			set
			{
			}
		}

		public TouchScreenKeyboardType keyboardType
		{
			get
			{
				return TouchScreenKeyboardType.Default;
			}
			set
			{
			}
		}

		public CharacterValidation characterValidation
		{
			get
			{
				return CharacterValidation.None;
			}
			set
			{
			}
		}

		public TMP_InputValidator inputValidator
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool readOnly
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool richText
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool multiLine
		{
			get
			{
				return false;
			}
		}

		public char asteriskChar
		{
			get
			{
				return '\0';
			}
			set
			{
			}
		}

		public bool wasCanceled
		{
			get
			{
				return false;
			}
		}

		protected int caretPositionInternal
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		protected int stringPositionInternal
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		protected int caretSelectPositionInternal
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		protected int stringSelectPositionInternal
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		private bool hasSelection
		{
			get
			{
				return false;
			}
		}

		public int caretPosition
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int selectionAnchorPosition
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int selectionFocusPosition
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int stringPosition
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int selectionStringAnchorPosition
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int selectionStringFocusPosition
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		private static string clipboard
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		Transform ICanvasElement.transform
		{
			get
			{
				return null;
			}
		}

		protected TMP_InputField()
		{
		}

		protected void ClampStringPos(ref int pos)
		{
		}

		protected void ClampCaretPos(ref int pos)
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		private void ON_TEXT_CHANGED(UnityEngine.Object obj)
		{
		}

		[DebuggerHidden]
		private IEnumerator CaretBlink()
		{
			return null;
		}

		private void SetCaretVisible()
		{
		}

		private void SetCaretActive()
		{
		}

		protected void OnFocus()
		{
		}

		protected void SelectAll()
		{
		}

		public void MoveTextEnd(bool shift)
		{
		}

		public void MoveTextStart(bool shift)
		{
		}

		public void MoveToEndOfLine(bool shift, bool ctrl)
		{
		}

		public void MoveToStartOfLine(bool shift, bool ctrl)
		{
		}

		private bool InPlaceEditing()
		{
			return false;
		}

		protected virtual void LateUpdate()
		{
		}

		private bool MayDrag(PointerEventData eventData)
		{
			return false;
		}

		public virtual void OnBeginDrag(PointerEventData eventData)
		{
		}

		public virtual void OnDrag(PointerEventData eventData)
		{
		}

		[DebuggerHidden]
		private IEnumerator MouseDragOutsideRect(PointerEventData eventData)
		{
			return null;
		}

		public virtual void OnEndDrag(PointerEventData eventData)
		{
		}

		public override void OnPointerDown(PointerEventData eventData)
		{
		}

		protected EditState KeyPressed(Event evt)
		{
			return EditState.Continue;
		}

		private bool IsValidChar(char c)
		{
			return false;
		}

		public void ProcessEvent(Event e)
		{
		}

		public virtual void OnUpdateSelected(BaseEventData eventData)
		{
		}

		public virtual void OnScroll(PointerEventData eventData)
		{
		}

		private string GetSelectedString()
		{
			return null;
		}

		private int FindtNextWordBegin()
		{
			return 0;
		}

		private void MoveRight(bool shift, bool ctrl)
		{
		}

		private int FindtPrevWordBegin()
		{
			return 0;
		}

		private void MoveLeft(bool shift, bool ctrl)
		{
		}

		private int LineUpCharacterPosition(int originalPos, bool goToFirstChar)
		{
			return 0;
		}

		private int LineDownCharacterPosition(int originalPos, bool goToLastChar)
		{
			return 0;
		}

		private int PageUpCharacterPosition(int originalPos, bool goToFirstChar)
		{
			return 0;
		}

		private int PageDownCharacterPosition(int originalPos, bool goToLastChar)
		{
			return 0;
		}

		private void MoveDown(bool shift)
		{
		}

		private void MoveDown(bool shift, bool goToLastChar)
		{
		}

		private void MoveUp(bool shift)
		{
		}

		private void MoveUp(bool shift, bool goToFirstChar)
		{
		}

		private void MovePageUp(bool shift)
		{
		}

		private void MovePageUp(bool shift, bool goToFirstChar)
		{
		}

		private void MovePageDown(bool shift)
		{
		}

		private void MovePageDown(bool shift, bool goToLastChar)
		{
		}

		private void Delete()
		{
		}

		private void ForwardSpace()
		{
		}

		private void Backspace()
		{
		}

		protected virtual void Append(string input)
		{
		}

		protected virtual void Append(char input)
		{
		}

		private void Insert(char c)
		{
		}

		private void SendOnValueChangedAndUpdateLabel()
		{
		}

		private void SendOnValueChanged()
		{
		}

		protected void SendOnEndEdit()
		{
		}

		protected void SendOnSubmit()
		{
		}

		protected void SendOnFocus()
		{
		}

		protected void SendOnFocusLost()
		{
		}

		protected void SendOnTextSelection()
		{
		}

		protected void SendOnEndTextSelection()
		{
		}

		protected void UpdateLabel()
		{
		}

		private void UpdateScrollbar()
		{
		}

		private void OnScrollbarValueChange(float value)
		{
		}

		private void AdjustTextPositionRelativeToViewport(float relativePosition)
		{
		}

		private int GetCaretPositionFromStringIndex(int stringIndex)
		{
			return 0;
		}

		private int GetStringIndexFromCaretPosition(int caretPosition)
		{
			return 0;
		}

		public void ForceLabelUpdate()
		{
		}

		private void MarkGeometryAsDirty()
		{
		}

		public virtual void Rebuild(CanvasUpdate update)
		{
		}

		public virtual void LayoutComplete()
		{
		}

		public virtual void GraphicUpdateComplete()
		{
		}

		private void UpdateGeometry()
		{
		}

		private void AssignPositioningIfNeeded()
		{
		}

		private void OnFillVBO(Mesh vbo)
		{
		}

		private void GenerateCaret(VertexHelper vbo, Vector2 roundingOffset)
		{
		}

		private void CreateCursorVerts()
		{
		}

		private void GenerateHightlight(VertexHelper vbo, Vector2 roundingOffset)
		{
		}

		private void AdjustRectTransformRelativeToViewport(Vector2 startPosition, float height, bool isCharVisible)
		{
		}

		protected char Validate(string text, int pos, char ch)
		{
			return '\0';
		}

		public void ActivateInputField()
		{
		}

		private void ActivateInputFieldInternal()
		{
		}

		public override void OnSelect(BaseEventData eventData)
		{
		}

		public virtual void OnPointerClick(PointerEventData eventData)
		{
		}

		public void OnControlClick()
		{
		}

		public void DeactivateInputField()
		{
		}

		public override void OnDeselect(BaseEventData eventData)
		{
		}

		public virtual void OnSubmit(BaseEventData eventData)
		{
		}

		private void EnforceContentType()
		{
		}

		private void SetTextComponentWrapMode()
		{
		}

		private void SetTextComponentRichTextMode()
		{
		}

		private void SetToCustomIfContentTypeIsNot(params ContentType[] allowedContentTypes)
		{
		}

		private void SetToCustom()
		{
		}

		private void SetToCustom(CharacterValidation characterValidation)
		{
		}

		protected override void DoStateTransition(SelectionState state, bool instant)
		{
		}

		public void SetGlobalPointSize(float pointSize)
		{
		}

		public void SetGlobalFontAsset(TMP_FontAsset fontAsset)
		{
		}

		bool ICanvasElement.IsDestroyed()
		{
			return false;
		}
	}
}

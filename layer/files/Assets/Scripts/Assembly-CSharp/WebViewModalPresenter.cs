using UnityEngine;
using UnityEngine.UI;

public class WebViewModalPresenter : MonoBehaviour
{
	[SerializeField]
	private RectTransform _webViewReference;

	[SerializeField]
	private Button _closeButton;

	[SerializeField]
	private Text _headerText;

	[SerializeField]
	private GameObject _loader;

	private UniWebView _webView;

	private void Awake()
	{
		_closeButton.onClick.AddListener(OnCloseButtonClicked);
	}

	public void Activate()
	{
		GetComponent<Canvas>().enabled = true;
	}

	private void CheckForWebview()
	{
		if (_webView == null)
		{
			_webView = base.gameObject.AddComponent<UniWebView>();
			_webView.SetShowToolbar(false, false, true, false);
			_webView.ReferenceRectTransform = _webViewReference;
		}
		else
		{
			_webView = GetComponent<UniWebView>();
		}
	}

	public void TermsOfUseClicked()
	{
		_headerText.text = "TERMS OF USE";
		Activate();
		CheckForWebview();
		if (true || Application.internetReachability == NetworkReachability.NotReachable) // Port-only: never load the publisher's site; show the bundled text
		{
			Debug.Log("load cached terms");
			_webView.ReferenceRectTransform = _webViewReference;
			_webView.OnPageFinished += OnLoadComplete;
			_webView.OnShouldClose += OnClose;
			_webView.LoadHTMLString(MonoSingleton<CNPopup>.Instance.termsHTML, "https://www.cartoonnetwork.com/");
		}
		else
		{
			Debug.Log("load online terms");
			_webView.ReferenceRectTransform = _webViewReference;
			_webView.OnPageFinished += OnLoadComplete;
			_webView.OnShouldClose += OnClose;
			_webView.Load("https://www.cartoonnetwork.com/legal/priv_tou.html#textBox_tou_a");
		}
	}

	public void PrivacyClicked()
	{
		_headerText.text = "PRIVACY POLICY";
		Activate();
		CheckForWebview();
		if (true || Application.internetReachability == NetworkReachability.NotReachable) // Port-only: never load the publisher's site; show the bundled text
		{
			Debug.Log("load cached privacy");
			_webView.ReferenceRectTransform = _webViewReference;
			_webView.OnPageFinished += OnLoadComplete;
			_webView.OnShouldClose += OnClose;
			_webView.LoadHTMLString(MonoSingleton<CNPopup>.Instance.privacyHTML, "https://www.cartoonnetwork.com");
		}
		else
		{
			Debug.Log("load online privacy");
			_webView.ReferenceRectTransform = _webViewReference;
			_webView.OnPageFinished += OnLoadComplete;
			_webView.OnShouldClose += OnClose;
			_webView.Load("https://www.cartoonnetwork.com/legal/priv_tou.html#textBox_priv_a");
		}
	}

	private void OnLoadComplete(UniWebView webView, int statusCode, string errorMessage)
	{
		Debug.Log("WebViewModalPresenter OnLoadComplete " + statusCode + " " + _webView.Url);
		_webView.OnPageFinished -= OnLoadComplete;
		if (statusCode >= 200 && statusCode < 300)
		{
			_webView.Show(true, UniWebViewTransitionEdge.None, 0.1f, GoToAnchor);
		}
		else
		{
			Debug.LogError("Something wrong in web view loading: " + errorMessage);
		}
	}

	private void GoToAnchor()
	{
		string url = _webView.Url;
		if (url.Contains('#'.ToString()))
		{
			string[] array = url.Split('#');
			string js = string.Format("window.location.href = '#{0}'", array[array.Length - 1]);
			_webView.EvaluateJavaScript(js, null);
		}
	}

	private bool OnClose(UniWebView webView)
	{
		_webView.OnShouldClose -= OnClose;
		GetComponent<Canvas>().enabled = false;
		Object.Destroy(_webView);
		_webView = null;
		return true;
	}

	public void OnCloseButtonClicked()
	{
		GetComponent<Canvas>().enabled = false;
		Object.Destroy(_webView);
		_webView = null;
	}
}

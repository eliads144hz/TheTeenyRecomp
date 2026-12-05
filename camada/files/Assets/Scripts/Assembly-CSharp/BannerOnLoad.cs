using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Start translated from decompiled/BannerOnLoad._Start_c__Iterator0.c; the rest is still empty.
public class BannerOnLoad : MonoBehaviour
{
	public string NextScene;

	public Image backgroundImage;

	// not translated
	private void Awake()
	{
	}

	private IEnumerator Start()
	{
		backgroundImage.color = Color.black;
		yield return new WaitForSeconds(0.5f);
		float elapsed = 0f;
		while (elapsed < 0.5f)
		{
			elapsed += Time.deltaTime;
			backgroundImage.color = Color.Lerp(Color.black, Color.white, elapsed * 2f);
			yield return null;
		}
		// The original shows a 5 s ad banner here when DFP has one; the PC port has no ads.
		Debug.Log("Skipping banner");
		SceneManager.LoadScene(NextScene);
	}

	// not translated
	public void StartWaiting()
	{
	}

	// not translated
	private void OnDisable()
	{
	}

	// not translated (ad banner, unused in the PC port)
	private IEnumerator WaitFiveSecsForBanner()
	{
		yield break;
	}
}

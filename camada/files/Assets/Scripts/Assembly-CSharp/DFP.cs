using System;
using System.Collections.Generic;
using GoogleMobileAds.Api;
using UnityEngine;

public class DFP
{
	public string debugString;

	public bool isPhone;

	private List<string> timesPlayedKeyNames;

	private List<string> timeSpentKeyNames;

	private List<string> moneySpentKeyNames;

	private BannerView bannerView;

	private InterstitialAd interstitial;

	public bool bannerLoaded;

	private Texture2D mainImageTexture;

	private string headline;

	private GameObject adObject;

	private bool initialized;

	private static DFP instance;

	private DFPGameConfiguration dfpGameConfig;

	private BannerAdRequest queuedBannerAd;

	private InterstitialAdRequest queuedInterstitialAd;

	public DFPKeyValues keyValues;

	public DFPGameConfiguration DFPGameConfig
	{
		get
		{
			return null;
		}
	}

	public bool Initialized
	{
		get
		{
			return false;
		}
	}

	public static DFP Instance
	{
		get
		{
			return null;
		}
	}

	public void Initialize(DFPGameConfiguration gameConfig)
	{
	}

	public void RequestBanner()
	{
	}

	public void DestroyBanner()
	{
	}

	public void GetKeyValues()
	{
	}

	public void RequestInterstitial(DFPKeyValues keyValues)
	{
	}

	public void DestroyInterstitial()
	{
	}

	public void LoadCustomNativeTemplateAd(GameObject go, string adUnitId, List<string> templateIds)
	{
	}

	private void HandleOnBannerLoaded(object sender, EventArgs args)
	{
	}

	public bool ShowBanner()
	{
		return false;
	}

	public void HideBanner()
	{
	}

	public void ShowInterstitial()
	{
	}

	private void HandleOnInterstitialLoaded(object sender, EventArgs args)
	{
	}

	private void HandleOnAdFailedToLoad(object sender, AdFailedToLoadEventArgs args)
	{
	}

	private void HandleCustomNativeAdLoaded(object sender, CustomNativeEventArgs args)
	{
	}

	private void HandleCustomNativeAdFailedToLoad(object sender, AdFailedToLoadEventArgs args)
	{
	}

	private void HandleCustomNativeAdClicked(CustomNativeTemplateAd customNativeTemplateAd, string assetName)
	{
	}

	private void ApplyAdTexture(CustomNativeTemplateAd nativeAd)
	{
	}

	private void SendQueuedAds()
	{
	}

	private List<string> TrimForMaxAppInstalls(List<string> installedApps)
	{
		return null;
	}

	private List<string> GetInstalledAndroidApps()
	{
		return null;
	}
}

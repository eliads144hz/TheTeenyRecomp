using System;
using System.Collections.Generic;
using GoogleMobileAds.Api.Mediation;

namespace GoogleMobileAds.Api
{
	public class AdRequest
	{
		public class Builder
		{
			internal List<string> TestDevices { get; private set; }

			internal HashSet<string> Keywords { get; private set; }

			internal DateTime? Birthday { get; private set; }

			internal Gender? Gender { get; private set; }

			internal bool? ChildDirectedTreatmentTag { get; private set; }

			internal Dictionary<string, string> Extras { get; private set; }

			internal List<MediationExtras> MediationExtras { get; private set; }

			public Builder AddKeyword(string keyword)
			{
				return null;
			}

			public Builder AddTestDevice(string deviceId)
			{
				return null;
			}

			public AdRequest Build()
			{
				return null;
			}

			public Builder SetBirthday(DateTime birthday)
			{
				return null;
			}

			public Builder SetGender(Gender gender)
			{
				return null;
			}

			public Builder AddMediationExtras(MediationExtras extras)
			{
				return null;
			}

			public Builder TagForChildDirectedTreatment(bool tagForChildDirectedTreatment)
			{
				return null;
			}

			public Builder AddExtra(string key, string value)
			{
				return null;
			}
		}

		public const string Version = "3.6.3";

		public const string TestDeviceSimulator = "SIMULATOR";

		public List<string> TestDevices { get; private set; }

		public HashSet<string> Keywords { get; private set; }

		public DateTime? Birthday { get; private set; }

		public Gender? Gender { get; private set; }

		public bool? TagForChildDirectedTreatment { get; private set; }

		public Dictionary<string, string> Extras { get; private set; }

		public List<MediationExtras> MediationExtras { get; private set; }

		private AdRequest(Builder builder)
		{
		}
	}
}

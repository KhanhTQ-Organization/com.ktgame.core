using System.Collections.Generic;

namespace com.ktgame.core.editor
{
	public struct DefineSymbolName
	{
		public const string DS_FIREBASE_INSTALLED = "FIREBASE";

		public const string DS_GMA_INSTALLED = "GMA";
		
		public const string DS_GMA_GREATER_9_6_0_INSTALLED = "DS_GMA_GREATER_9_6_0";

		public const string DS_MAX_INSTALLED = "MAX_APPLOVIN";

		public const string DS_IRONSOURCE_INSTALLED = "IRONSOURCE";
		
		public const string DS_APPSFLYER_INSTALLED = "APPSFLYER";
		
		public const string DS_ADVERTY_INSTALLED = "ADVERTY";
		
		public const string DS_SPINE_INSTALLED = "DS_SPINE_INSTALLED";

		public const string DS_PUBLISHER_ABI = "PUBLISHER_ABI";
		
		public const string DS_PUBLISHER_HIGAME = "PUBLISHER_HIGAME";
		
		public const string DS_PUBLISHER_INHOUSE = "PUBLISHER_INHOUSE";

		public const string DS_PUBLISHER_IKAME = "PUBLISHER_IKAME";

		public const string DS_PUBLISHER_ROCKET = "PUBLISHER_ROCKET";
		
		public static readonly IReadOnlyDictionary<PublisherType, string> PublisherSymbols =
			new Dictionary<PublisherType, string>
			{
				{ PublisherType.ABI, DS_PUBLISHER_ABI },
				{ PublisherType.INHOUSE, DS_PUBLISHER_INHOUSE },
				{ PublisherType.IKAME, DS_PUBLISHER_IKAME },
				{ PublisherType.ROCKET, DS_PUBLISHER_ROCKET },
			};
	}
}
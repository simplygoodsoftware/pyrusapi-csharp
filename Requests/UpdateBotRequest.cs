using Newtonsoft.Json;
using Pyrus.ApiClient.Enums;

namespace Pyrus.ApiClient.Requests
{
	public class UpdateBotRequest
	{
		[JsonProperty(PropertyName = "name")]
		public string Name { get; set; }

		[JsonProperty(PropertyName = "hook_url")]
		public string HookUrl { get; set; }

		[JsonProperty("add_supervisors")]
		public int[] AddSupervisors { get; set; }

		[JsonProperty("remove_supervisors")]
		public int[] RemoveSupervisors { get; set; }

		[JsonProperty(PropertyName = "is_enabled")]
		public bool? IsEnabled { get; set; }

		[JsonProperty(PropertyName = "bot_settings")]
		public string BotSettings { get; set; }

		[JsonProperty(PropertyName = "description")]
		public string BotDescription { get; set; }

		[JsonProperty(PropertyName = "rights")]
		public PersonRights? Rights { get; set; }

		[JsonProperty("send_only_last_comment")]
		public bool? SendOnlyLastComment { get; set; }

		[JsonProperty("locale")]
		public string Locale { get; set; }

		[JsonProperty("time_zone_offset")]
		public int? TimeZoneOffset { get; set; }

		[JsonProperty("prompt", NullValueHandling = NullValueHandling.Ignore)]
		public string Prompt { get; set; }

		[JsonProperty("execution_delay_seconds", NullValueHandling = NullValueHandling.Ignore)]
		public int? ExecutionDelaySeconds { get; set; }

		[JsonProperty("allow_write_to_external_channels", NullValueHandling = NullValueHandling.Ignore)]
		public bool? AllowWriteToExternalChannels { get; set; }
	}
}

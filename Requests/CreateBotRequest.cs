using Newtonsoft.Json;

namespace Pyrus.ApiClient.Requests
{
	public class CreateBotRequest
	{
		[JsonProperty(PropertyName = "name")]
		public string Name { get; set; }

		[JsonProperty(PropertyName = "hook_url")]
		public string HookUrl { get; set; }

		[JsonProperty("add_supervisors")]
		public int[] AddSupervisors { get; set; }

		[JsonProperty(PropertyName = "external_id")]
		public string ExternalId { get; set; }

		/// <summary>The bot type is webhook by default. Set it to ai to create an AI bot.</summary>
		[JsonProperty("type", NullValueHandling = NullValueHandling.Ignore)]
		public string Type { get; set; }

		[JsonProperty("prompt", NullValueHandling = NullValueHandling.Ignore)]
		public string Prompt { get; set; }

		[JsonProperty("execution_delay_seconds", NullValueHandling = NullValueHandling.Ignore)]
		public int? ExecutionDelaySeconds { get; set; }

		[JsonProperty("allow_write_to_external_channels", NullValueHandling = NullValueHandling.Ignore)]
		public bool? AllowWriteToExternalChannels { get; set; }
	}
}

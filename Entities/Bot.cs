using System.Collections.Generic;
using Newtonsoft.Json;
using Pyrus.ApiClient.Enums;

namespace PyrusApiClient
{
	public class Bot
	{
		public Bot()
		{
		}

		public Bot(int id)
		{
			Id = id;
		}

		public Bot(string name)
		{
			Name = name;
		}

		[JsonProperty("id")]
		public int? Id { get; set; }

		[JsonProperty("name")]
		public string Name { get; set; }

		[JsonProperty("supervisors")]
		public List<int> Supervisors { get; set; }

		[JsonProperty("is_enabled")]
		public bool? IsEnabled { get; set; }

		[JsonProperty("fired")]
		public bool Fired { get; set; }

		[JsonProperty("hook_url")]
		public string HookUrl { get; set; }

		[JsonProperty("external_id")]
		public string ExternalId { get; set; }

		[JsonProperty("description")]
		public string BotDescription { get; set; }

		[JsonProperty("bot_settings")]
		public string BotSettings { get; set; }

		[JsonProperty("avatar_id")]
		public int? AvatarId { get; set; }

		[JsonProperty("external_avatar_id")]
		public int? ExternalAvatarId { get; set; }

		[JsonProperty("version")]
		public string BotVersion { get; set; }

		[JsonProperty("login")]
		public string Login { get; set; }

		[JsonProperty("rights")]
		public PersonRights? Rights { get; set; }

		[JsonProperty("send_only_last_comment")]
		public bool? SendOnlyLastComment { get; set; }

		[JsonProperty("locale")]
		public string Locale { get; set; }

		[JsonProperty("time_zone_offset")]
		public int? TimeZoneOffset { get; set; }

		/// <summary>The bot type is webhook, ai, or script.</summary>
		[JsonProperty("type", NullValueHandling = NullValueHandling.Ignore)]
		public string Type { get; set; }

		[JsonProperty("prompt", NullValueHandling = NullValueHandling.Ignore)]
		public string Prompt { get; set; }

		[JsonProperty("execution_delay_seconds", NullValueHandling = NullValueHandling.Ignore)]
		public int? ExecutionDelaySeconds { get; set; }

		[JsonProperty("allow_write_to_external_channels", NullValueHandling = NullValueHandling.Ignore)]
		public bool? AllowWriteToExternalChannels { get; set; }

		public override string ToString() => Id?.ToString() ?? Name;
	}
}

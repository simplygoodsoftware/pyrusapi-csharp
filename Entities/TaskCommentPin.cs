using Newtonsoft.Json;

namespace PyrusApiClient
{
	public class TaskCommentPin
	{
		[JsonProperty("comment_id")]
		public long CommentId { get; set; }

		[JsonProperty("is_pinned", DefaultValueHandling = DefaultValueHandling.Include)]
		public bool IsPinned { get; set; }
	}
}

using Newtonsoft.Json;
using PyrusApiClient;

namespace Pyrus.ApiClient.Requests
{
    /// <summary>
    /// Изменение к задаче
    /// </summary>
    public class CommentDescription
    {
        /// <summary>
        /// Идентификатор задачи
        /// </summary>
        [JsonProperty("task_id")]
        public int TaskId { get; set; }
        
        /// <summary>
        /// The last known comment ID. Use 0 to skip the task version check.
        /// </summary>
        [JsonProperty("previous_note_id", DefaultValueHandling = DefaultValueHandling.Ignore)]
        public long PreviousNoteId { get; set; }
        
        /// <summary>
        /// Изменение
        /// </summary>
        [JsonProperty("comment")]
        public TaskCommentRequest Comment { get; set; }
    }
}
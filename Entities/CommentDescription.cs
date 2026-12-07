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
        /// Идентификатор последнего известного изменения. Значение 0 пропускает проверку версии задачи.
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
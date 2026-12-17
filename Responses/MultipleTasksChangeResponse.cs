using Newtonsoft.Json;
using PyrusApiClient;
using Pyrus.ApiClient.JsonConverters;

namespace Pyrus.ApiClient.Requests
{
    /// <summary>
    /// Результат выполнения запроса на изменение нескольких задач
    /// </summary>
    public class MultipleTasksChangeResponse : ResponseBase
    {
        /// <summary>
        /// Задачи после изменения
        /// </summary>
        /// <remarks>Returned tasks are deserialized as TaskWithComments.</remarks>
        [JsonProperty("tasks", ItemConverterType = typeof(TaskWithCommentsJsonConverter))]
        public Task[] Tasks { get; set; }
    }
}
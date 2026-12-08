using System;
using Newtonsoft.Json.Converters;
using PyrusApiClient;

namespace Pyrus.ApiClient.JsonConverters
{
	internal class TaskWithCommentsJsonConverter : CustomCreationConverter<Task>
	{
		public override Task Create(Type objectType) => new TaskWithComments();
	}
}

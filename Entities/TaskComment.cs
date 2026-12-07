using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Pyrus.ApiClient.JsonConverters;

namespace PyrusApiClient
{
	public class TaskComment
	{
		[JsonProperty("id")]
		public long Id { get; set; }

		[JsonProperty("pin", NullValueHandling = NullValueHandling.Ignore)]
		public TaskCommentPin Pin { get; set; }

		[JsonProperty("is_pinned", NullValueHandling = NullValueHandling.Ignore)]
		public bool? IsPinned { get; set; }

		[JsonProperty("merged_comments", NullValueHandling = NullValueHandling.Ignore)]
		public List<TaskComment> MergedComments { get; set; }

		[JsonProperty("text")]
		public string Text { get; set; }

		[JsonProperty("formatted_text")]
		public string FormattedText { get; set; }

		[JsonProperty("mentions")]
		public List<int> Mentions { get; set; } = new List<int>();

		[JsonProperty("subject")]
		public string Subject { get; set; }

		[JsonProperty("create_date")]
		public DateTime CreateDate { get; set; }

		[JsonProperty("author")]
		public Person Author { get; set; }

		[JsonProperty("reassigned_to")]
		public Person ReassignedPerson { get; set; }

		[JsonProperty("field_updates")]
		public List<FormField> FieldUpdates { get; set; } = new List<FormField>();

		[JsonProperty("approval_choice")]
		public ApprovalChoice? ApprovalChoice { get; set; }

		[JsonProperty("reset_to_step")]
		public int? ResetToStep { get; set; }

		[JsonProperty("reply_note_id")]
		public long? ReplyNoteId { get; set; }

		[JsonProperty("approvals_added")]
		public List<List<Approval>> ApprovalsAdded { get; set; } = new List<List<Approval>>();

		[JsonProperty("approvals_removed")]
		public List<List<Approval>> ApprovalsRemoved { get; set; } = new List<List<Approval>>();

		[JsonProperty("approvals_rerequested")]
		public List<List<Approval>> ApprovalsRerequested { get; set; } = new List<List<Approval>>();

		[JsonProperty("subscribers_added")]
		public List<Person> SubscribersAdded { get; set; } = new List<Person>();

		[JsonProperty("subscribers_removed")]
		public List<Person> SubscribersRemoved { get; set; } = new List<Person>();

		[JsonProperty("subscribers_rerequested")]
		public List<Person> SubscribersRerequested { get; set; } = new List<Person>();

		[JsonProperty("participants_added")]
		public List<Person> ParticipantsAdded { get; set; } = new List<Person>();

		[JsonProperty("participants_removed")]
		public List<Person> ParticipantsRemoved { get; set; } = new List<Person>();

		[JsonProperty("due_date")]
		[JsonConverter(typeof(DateTimeJsonConverter), Constants.DateFormat)]
		public DateTime? DueDate { get; set; }

		[JsonProperty("due")]
		[JsonConverter(typeof(DateTimeJsonConverter), Constants.DateTimeFormat)]
		public DateTime? Due { get; set; }

		[JsonProperty("scheduled_date")]
		[JsonConverter(typeof(DateTimeJsonConverter), Constants.DateFormat)]
		public DateTime? ScheduledDate { get; set; }

		[JsonProperty("scheduled_datetime_utc")]
		[JsonConverter(typeof(DateTimeJsonConverter), Constants.DateTimeFormat)]
		public DateTime? ScheduledDateTimeUtc { get; set; }

		[JsonProperty("cancel_schedule")]
		public bool? CancelSchedule { get; set; }

		[JsonProperty("duration")]
		public int? Duration { get; set; }

		[JsonProperty("attachments")]
		public List<File> Attachments { get; set; } = new List<File>();

		[JsonProperty("action")]
		public ActivityAction? Action { get; set; }

		[JsonProperty("added_list_ids")]
		public List<int> AddedListIds { get; set; } = new List<int>();

		[JsonProperty("removed_list_ids")]
		public List<int> RemovedListIds { get; set; } = new List<int>();

		[JsonProperty("approval_step")]
		public int? ApprovalStep { get; set; }

		[JsonProperty("comment_as_roles")]
		public List<Role> CommentAsRoles { get; set; }

		[JsonProperty("changed_step")]
		public int? ChangedStep { get; set; }

		[JsonProperty("channel")]
		public Channel Channel { get; set; }

		[JsonProperty("edit_comment_id")]
		public long? EditCommentId { get; set; }

		[JsonProperty("removed_attachment_ids")]
		public List<int> RemovedAttachmentIds { get; set; }

		[JsonProperty("delete_comment_id")]
		public long? DeleteCommentId { get; set; }

		[JsonProperty("spent_minutes")]
		public int? SpentMinutes { get; set; }

		[JsonProperty("skip_satisfaction")]
		public bool? SkipSatisfactionRequest { get; set; }

		[JsonProperty("sms_info")]
		public SmsInfo SmsInfo { get; set; }

		/// <summary>
		/// Nodes the BPMN tokens moved to as a result of this comment.
		/// </summary>
		[JsonProperty("bpmn_transitions")]
		public List<BpmnTransition> BpmnTransitions { get; set; }

		[JsonIgnore]
		public List<FormField> FlatFieldUpdates => FieldHelper.GetFlatFieldsListByTask(FieldUpdates);
	}
}

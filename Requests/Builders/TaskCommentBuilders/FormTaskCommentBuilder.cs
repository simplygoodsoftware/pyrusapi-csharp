using System;
using System.Collections.Generic;
using System.Linq;

namespace PyrusApiClient.Builders
{
	public class FormTaskCommentBuilder : TaskCommentBuilderBase<FormTaskCommentBuilder>
	{
		public int TaskId { get; }

		internal FormTaskCommentBuilder(TaskCommentRequest comment) : base(comment)
		{
		}

		internal FormTaskCommentBuilder(TaskCommentRequest comment, int taskId) : base(comment)
		{
			TaskId = taskId;
		}

		public FormTaskCommentBuilder AddApprovals(IEnumerable<IEnumerable<Approval>> approvals)
		{
			foreach (var approval in approvals.SelectMany(a => a))
				AddApproval(approval);

			return this;
		}

		public FormTaskCommentBuilder AddApproval(int personId, int step = 1)
		{
			var approval = new Approval { Step = step, Person = new Person { Id = personId } };
			return AddApproval(approval);
		}

		public FormTaskCommentBuilder AddApproval(string email, int step = 1)
		{
			var approval = new Approval { Step = step, Person = new Person { Email = email } };
			return AddApproval(approval);
		}

		public FormTaskCommentBuilder AddApproval(Person person, int step = 1)
		{
			var approval = new Approval { Step = step, Person = person };
			return AddApproval(approval);
		}

		public FormTaskCommentBuilder AddApproval(Approval approval)
		{
			if (!approval.Step.HasValue || approval.Step < 1)
				throw new ArgumentException("Step should start from 1");

			ApprovalsAdded.Add(approval);
			return this;
		}

		public FormTaskCommentBuilder RemoveApprovals(IEnumerable<IEnumerable<Approval>> approvals)
		{
			foreach (var approval in approvals.SelectMany(a => a))
				RemoveApproval(approval);

			return this;
		}

		public FormTaskCommentBuilder RemoveApproval(int personId, int step = 1)
		{
			var approval = new Approval { Step = step, Person = new Person { Id = personId } };
			return RemoveApproval(approval);
		}

		public FormTaskCommentBuilder RemoveApproval(string email, int step = 1)
		{
			var approval = new Approval { Step = step, Person = new Person { Email = email } };
			return RemoveApproval(approval);
		}

		public FormTaskCommentBuilder RemoveApproval(Person person, int step = 1)
		{
			var approval = new Approval { Step = step, Person = person };
			return RemoveApproval(approval);
		}

		public FormTaskCommentBuilder RemoveApproval(Approval approval)
		{
			if (!approval.Step.HasValue || approval.Step < 1)
				throw new ArgumentException("Step should start from 1");

			ApprovalsRemoved.Add(approval);
			return this;
		}

		public FormTaskCommentBuilder RerequestApprovals(IEnumerable<IEnumerable<Approval>> approvals)
		{
			foreach (var approval in approvals.SelectMany(a => a))
				RerequestApproval(approval);

			return this;
		}

		public FormTaskCommentBuilder RerequestApproval(int personId, int step = 1)
		{
			var approval = new Approval { Step = step, Person = new Person { Id = personId } };
			return RerequestApproval(approval);
		}

		public FormTaskCommentBuilder RerequestApproval(string email, int step = 1)
		{
			var approval = new Approval { Step = step, Person = new Person { Email = email } };
			return RerequestApproval(approval);
		}

		public FormTaskCommentBuilder RerequestApproval(Person person, int step = 1)
		{
			var approval = new Approval { Step = step, Person = person };
			return RerequestApproval(approval);
		}

		public FormTaskCommentBuilder RerequestApproval(Approval approval)
		{
			if (!approval.Step.HasValue || approval.Step < 1)
				throw new ArgumentException("Step should start from 1");

			ApprovalsRerequested.Add(approval);
			return this;
		}

		public FormTaskCommentBuilder OnStep(int step)
		{
			Comment.ApprovalSteps.Add(step);
			return this;
		}

		public FormTaskCommentBuilder OnSteps(params int[] steps)
		{
			Comment.ApprovalSteps.AddRange(steps);
			return this;
		}

		public FormTaskCommentBuilder OnSteps(IEnumerable<int> steps)
		{
			Comment.ApprovalSteps.AddRange(steps);
			return this;
		}
		
		/// <summary>
		/// Specifies the BPMN node on which the approval is made. Needed when several tokens in the task
		/// wait for an action of the same assignee.
		/// </summary>
		/// <remarks>
		/// Works only together with Approve/Reject/Acknowledge/Revoke. The client does not check this; otherwise the server returns a validation error.
		/// </remarks>
		public FormTaskCommentBuilder OnBpmnNode(int nodeId)
		{
			Comment.BpmnNodeId = nodeId;
			return this;
		}

		/// <summary>
		/// Resumes processing of the suspended BPMN tokens of the task.
		/// </summary>
		/// <remarks>
		/// Cannot be combined in one comment with an approval, MoveBpmnToken and WithAction(Finished/Reopened).
		/// The client does not check this; otherwise the server returns a validation error.
		/// </remarks>
		public FormTaskCommentBuilder ResumeBpmnProcessing()
		{
			Comment.BpmnResumeProcessing = true;
			return this;
		}

		/// <summary>
		/// Manually moves a BPMN token to the given node.
		/// </summary>
		/// <remarks>
		/// Cannot be combined in one comment with an approval, ResumeBpmnProcessing and WithAction(Finished/Reopened).
		/// The client does not check this; otherwise the server returns a validation error.
		/// </remarks>
		public FormTaskCommentBuilder MoveBpmnToken(int tokenId, int nodeId)
		{
			Comment.BpmnTokenMoves.Add(new BpmnTokenMove { TokenId = tokenId, NodeId = nodeId });
			return this;
		}

		public FormTaskCommentBuilder SendToEmailChannel(string fromEmail = null)
		{
			Comment.Channel = new Channel
			{
				Type = ChannelType.Email,
				From = fromEmail != null ? new ChannelUser { Email = fromEmail } : null
			};
			return this;
		}

		public FormTaskCommentBuilder SendToPrivateChannel()
		{
			Comment.Channel = new Channel
			{
				Type = ChannelType.PrivateChannel
			};
			return this;
		}

		public FormTaskCommentBuilder SendToCustomChannel()
		{
			Comment.Channel = new Channel
			{
				Type = ChannelType.Custom
			};
			return this;
		}

		public FormTaskCommentBuilder SendToCustomChannel(int integrationId)
		{
			Comment.Channel = new Channel
			{
				Type = ChannelType.Custom,
				IntegrationId = integrationId
			};
			return this;
		}

		public FormTaskCommentBuilder SendToSmsChannel(string phone)
		{
			Comment.Channel = new Channel
			{
				Phone = phone,
				Type = ChannelType.Sms
			};
			return this;
		}

		public FormTaskCommentBuilder SendToMobileApp()
		{
			Comment.Channel = new Channel
			{
				Type = ChannelType.MobileApp
			};

			return this;
		}

		public FormTaskCommentBuilder SendToMaxMessengerChannel()
		{
			Comment.Channel = new Channel
			{
				Type = ChannelType.MaxMessenger
			};

			return this;
		}

		public FormTaskCommentBuilder SendToHeadHunterChannel()
		{
			Comment.Channel = new Channel
			{
				Type = ChannelType.HeadHunter
			};

			return this;
		}

		public FormTaskCommentBuilder EditExistingComment(long commentId)
		{
			Comment.EditCommentId = commentId;
			return this;
		}

		public FormTaskCommentBuilder WithDueDate(DateTime date)
		{
			if (Comment.Due.HasValue)
				throw new ArgumentException("Cannot set both DueDate and Due");

			Comment.DueDate = date;

			return this;
		}

		public FormTaskCommentBuilder WithDue(DateTime dateTime, int? duration = null)
		{
			if (Comment.DueDate.HasValue)
				throw new ArgumentException("Cannot set both DueDate and Due");

			Comment.Due = dateTime;
			Comment.Duration = duration;
			return this;
		}

		public FormTaskCommentBuilder CancelDue()
		{
			Comment.Due = null;
			Comment.Duration = null;
			Comment.DueDate = null;
			Comment.CancelDue = true;
			return this;
		}

		public FieldUpdatesBuilder FieldUpdates => new FieldUpdatesBuilder(this, TaskId);

		public class FieldUpdatesBuilder
		{
			private readonly FormTaskCommentBuilder _formTaskCommentBuilder;
			public int TaskId { get; }

			public FieldUpdatesBuilder(FormTaskCommentBuilder formTaskCommentBuilder, int taskId)
			{
				_formTaskCommentBuilder = formTaskCommentBuilder;
				TaskId = taskId;
			}

			public FieldUpdatesBuilder Add(FormField field)
			{
				_formTaskCommentBuilder.Comment.FieldUpdates.Add(field);
				return this;
			}

			public FormTaskCommentBuilder BuildFieldUpdates()
			{
				return _formTaskCommentBuilder;
			}

			public static implicit operator FormTaskCommentBuilder(FieldUpdatesBuilder builder)
			{
				return builder._formTaskCommentBuilder;
			}

			public static implicit operator TaskCommentRequest(FieldUpdatesBuilder builder)
			{
				return builder._formTaskCommentBuilder;
			}
		}
	}
}

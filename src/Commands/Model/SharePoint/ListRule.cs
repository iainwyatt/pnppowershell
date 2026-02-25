using System;
using System.Text.Json.Serialization;

namespace PnP.PowerShell.Commands.Model.SharePoint
{
	/// <summary>
	/// Represents a SharePoint list or library rule
	/// </summary>
	public class ListRule
	{
		/// <summary>
		/// The unique identifier of the rule
		/// </summary>
		[JsonPropertyName("ID")]
		public Guid RuleId { get; set; }

		/// <summary>
		/// The title/name of the rule
		/// </summary>
		[JsonPropertyName("title")]
		public string Title { get; set; }

		/// <summary>
		/// The TriggerType of the rule
		/// </summary>
		[JsonPropertyName("triggerType")]
		public Enums.ListRuleTriggerType TriggerType { get; set; }

		/// <summary>
		/// The ActionType of the rule
		/// </summary>
		[JsonPropertyName("actionType")]
		public Enums.ListRuleActionType ActionType { get; set; }

		/// <summary>
		/// Whether the rule is enabled or disabled
		/// </summary>
		[JsonPropertyName("isActive")]
		public bool IsActive { get; set; }

		/// <summary>
		/// The trigger conditions for the rule
		/// </summary>
		[JsonPropertyName("triggerCondition")]
		public ListRuleTrigger TriggerCondition { get; set; }

		/// <summary>
		/// The actions to execute when the rule is triggered
		/// </summary>
		[JsonPropertyName("actionParameters")]
		public ListRuleAction ActionParameters { get; set; }

		/// <summary>
		/// The creation date of the rule
		/// </summary>
		[JsonPropertyName("createDate")]
		public DateTime? CreatedDate { get; set; }

		/// <summary>
		/// The last modified date of the rule
		/// </summary>
		[JsonPropertyName("lastModifiedDate")]
		public DateTime? LastModifiedDate { get; set; }

		/// <summary>
		/// The user who created the rule
		/// </summary>
		[JsonPropertyName("createdBy")]
		public string CreatedBy { get; set; }

		/// <summary>
		/// The user who last modified the rule
		/// </summary>
		[JsonPropertyName("modifiedBy")]
		public string ModifiedBy { get; set; }
	}
}

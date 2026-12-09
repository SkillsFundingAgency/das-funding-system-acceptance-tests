using System.Collections.Generic;

namespace SFA.DAS.CommitmentsV2.Messages.Events
{
    /// <summary>
    /// Local copy of the Approvals event sent when the employer approves a change to approved learning.
    /// It lives in a newer SFA.DAS.CommitmentsV2.Types package than this project references, so (as with
    /// ApprenticeshipCreatedEvent) it is defined here with the same full name so that Learning deserialises it.
    /// </summary>
    public abstract class LearningChangeEvent
    {
        public Guid LearningKey { get; set; }
        public long ApprenticeshipId { get; set; }
        public List<Change> Changes { get; set; } = new();
        public List<Price>? Prices { get; set; }

        public class Change
        {
            public string ChangeType { get; set; } = null!;
            public ChangeData Data { get; set; } = new();
        }

        public class ChangeData
        {
            public string? Old { get; set; }
            public string? New { get; set; }
        }

        public class Price
        {
            public decimal? TrainingPrice { get; set; }
            public decimal? AssessmentPrice { get; set; }
            /// <summary>yyyy-MM-dd</summary>
            public string EffectiveFrom { get; set; } = null!;
        }
    }

    public class LearningChangeApprovedEvent : LearningChangeEvent
    {
    }
}

# Campaign Session Record

Represents one scheduled or executed table session within a campaign. Stable identity, campaign identity, sequence, title, lifecycle status, optional UTC start/end timestamps, summary, GM notes, and created/updated timestamps are stored separately.

Statuses are Planned, Prepared, InProgress, Completed, and Cancelled. A session record captures what happened; it does not collapse preparation notes, participant declarations, or accepted world canon into one state.

Related domain: `CampaignRecord`, `AdventureRecord`, participant actions, and canonical world events in `StoryWorkspace`.
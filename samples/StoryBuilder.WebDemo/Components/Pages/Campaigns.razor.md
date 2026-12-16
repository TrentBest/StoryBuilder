# Campaign Room page

The Campaign Room exposes the append-only actual-play journal inside each session card, plus separate GM workflows for participant-action adjudication and GM-initiated intervention. A journal entry records attributed observation provenance; it does not create a canonical `StoryEvent`.

Participant actions retain their original proposal identity and text. The status lifecycle control labelled “Mark accepted (status only)” remains a status-only operation. The separate GM adjudication form records a decision kind, GM attribution, private rationale, optional participant-visible summary, affected-record references, and (for acceptance only) an existing `StoryEvent` with accepted canon status already included in the campaign. Later decisions explicitly supersede the current adjudication rather than editing history.

The GM intervention form records an independent intervention kind, attribution, private rationale, optional participant-visible summary, and optional active-session association. Core validation rejects cross-campaign session links and invalid affected-record/event references. Binary format 11 persists adjudications and interventions after the format-10 journal payload. The workbench remains a local authoring surface; it does not calculate SURPS outcomes or imply a multi-user hosted authorization model.

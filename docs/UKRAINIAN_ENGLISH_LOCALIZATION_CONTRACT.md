# Ukrainian and English Localization Contract

## Purpose

The Ukraine historical archive and its StoryBuilder/MyVR presentations must be usable in both Ukrainian and English from the first public prototype. Ukrainian is not a later translation target: it is a first-class working language for contributors, editorial review, public-facing material, and the experience itself.

This contract defines a language-neutral content model and a bilingual publication workflow. It does not claim that any Ukrainian institution or individual has reviewed or endorsed the project.

## Language policy

- Initial supported locales: `uk-UA` (Ukrainian) and `en` (English).
- Ukrainian and English are peer locales. Neither is treated as the canonical language for every record.
- Preserve a source's original language and original artifact. A translation is a separately identified derivative, never a replacement for the source.
- Allow records to have only one available language while clearly showing which translation is missing or under review. Do not fabricate a translation to make a page appear complete.
- Keep stable IDs, dates, coordinates, source identifiers, event relationships, and other machine-readable facts independent of translated labels.
- Keep names in their source form where appropriate. Transliteration is a display/search aid, not a replacement for the original spelling or a stable identifier.
- Ukrainian is written left-to-right. The presentation layer must support Unicode text and locale-aware formatting without assuming English word order or text length.

## Content model

Every translatable field should be represented as a locale-keyed value or a typed translation record. Do not duplicate an event, place, source, or person merely because it has two translations.

A translation record should carry, at minimum:

- stable parent record ID and field/key;
- BCP 47 locale tag;
- translated value;
- translation status: `machine-draft`, `human-draft`, `reviewed`, or `published`;
- source-language and source-text reference (or exact source revision/hash);
- translator/reviewer attribution when consent and disclosure permit;
- created/updated timestamps and revision identity;
- notes about ambiguity, contested terminology, or untranslatable terms.

The parent record retains its factual provenance, confidence, and correction history. Translation provenance is additional metadata; it must not overwrite or collapse factual-source provenance.

## Source material and testimony

- Store the original submitted document, recording, caption, or testimony unchanged where lawful and consent permits.
- Record the language of the source and distinguish original, transcript, translation, summary, and editorial annotation.
- Preserve original spelling, punctuation, speaker wording, and uncertainty in the source layer. Corrections to transcripts or translations create new revisions with an audit trail.
- Never silently translate testimony, quotes, names, place names, or legal terminology and present the result as the original.
- Do not publish private witness identities, contact details, sensitive personal data, or identifying media merely because a translation exists. Consent, safety review, rights, and publication scope remain separate gates.
- For disputed or context-sensitive terminology, preserve the source wording and attach an editorial note rather than forcing a false one-to-one equivalence.

## Editorial and translation workflow

1. Capture the original source and its language, rights, consent, and provenance metadata.
2. Create a transcription or translation as a linked derivative; record whether it is machine-generated, human-produced, or human-reviewed.
3. Mark machine output as a draft. It is not publication-ready evidence or an authoritative translation.
4. Have a qualified human reviewer check meaning, names, dates, geography, terminology, tone, and omissions before marking a translation reviewed.
5. Where appropriate, invite Ukrainian-language editorial review and correction. Do not imply participation or approval until a person or institution has explicitly agreed.
6. Publish each locale independently with a visible language selector and clear availability state. A correction to one language must not silently rewrite another.
7. Retain revision history and allow corrections to be traced back to the exact source and translation revision.

For high-stakes legal, historical, or testimonial material, machine translation may assist discovery but must not be the sole basis for a published translation.

## Interface and experience requirements

- Provide an explicit Ukrainian / English language selector in public-facing archive and StoryBuilder/MyVR experiences.
- Remember a visitor's selected locale where the host permits, but always provide a visible way to change it.
- Localize navigation, controls, instructions, captions, map legends, timelines, accessibility text, contributor guidance, error messages, and publication metadata—not only headings.
- Format dates, times, numbers, and units using locale-aware APIs and explicit time-zone metadata. Preserve the source's precision; do not imply a more precise event time through formatting.
- Use Unicode-capable fonts and test Ukrainian Cyrillic glyph coverage, punctuation, apostrophes, ґ/є/і/ї, line wrapping, text scaling, keyboard navigation, and screen-reader labels.
- Avoid embedding user-facing English strings in code. Use stable message keys and locale resources.
- If a translation is unavailable, fall back visibly and predictably; identify the displayed fallback language rather than mixing languages without notice.
- Stable routes, IDs, data exports, and API contracts must not depend on translated strings.

## Repository and documentation practice

- Public project overview, contributor guide, privacy/consent explanation, source submission instructions, and initial outreach/concept note should be maintained in Ukrainian and English.
- Code identifiers and machine-facing schema names remain stable and language-neutral; explanatory comments and documentation may be bilingual where useful.
- Keep Ukrainian and English versions adjacent or linked so reviewers can compare them. Record which revision of one translation corresponds to which source revision.
- Translation changes receive the same review, test, and documentation discipline as other changes.
- Do not claim native-speaker validation unless an identified, consenting reviewer has actually completed it.

## Validation checklist

- [ ] Both `uk-UA` and `en` can be selected without changing underlying record identity.
- [ ] Original-language artifacts remain retrievable and are not overwritten by translations.
- [ ] Translation status and provenance are visible to editors and, where appropriate, readers.
- [ ] Machine drafts cannot be mistaken for reviewed or published translations.
- [ ] Missing translations are handled explicitly and consistently.
- [ ] Ukrainian Cyrillic, punctuation, text expansion, date/number formatting, and accessibility labels are tested.
- [ ] Corrections preserve prior revisions and identify the affected source/translation.
- [ ] Consent, licensing, privacy, and safety checks apply equally across both locales.

## Ownership boundary

The proposed source archive owns original artifacts, source provenance, translation records, rights/consent metadata, and correction history. StoryBuilder consumes reviewed, locale-aware event/place/content projections and presents them as timelines and editions. MyVR consumes versioned snapshots and presents the selected locale. Rendering and localization must never change the underlying historical assertion or its uncertainty.

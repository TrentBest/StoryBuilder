# Composition Manifest Import

`CompositionManifestImporter` turns the source-driven JSON manifest into the existing `StoryWorkspace` model. It is deliberately an importer, not a second project format.

## Contract

- The manifest's source path and Git blob SHA become a `SourceRecord` and a durable `CompositionManifestProvenance` record.
- The dedication, 33 numbered story pages, and closing page become 35 ordered `ManuscriptSection` records.
- The manifest must declare `schemaVersion: 1`; missing or unsupported versions fail closed before any workspace records are created.
- Page numbers must be contiguous and ordered from 1 through 33. Missing, empty, or out-of-order pages fail closed.
- Cast records represent only identities and story roles supported by the manuscript. Appearance remains unspecified; generated designs are explicitly provisional.
- Beach and underwater locations become `PlaceRecord` records.
- Character, environment, and page-illustration targets become `VisualAssetRecord` records linked to their character, section, and source where applicable.
- The durable provenance record retains the exact source path, Git blob SHA-1, manuscript ID, and complete source-ID-to-section-ID map. Workspace binary format 7 persists this record; readers of formats 4–6 restore without it.
- The importer does not create image bytes, approve artwork, publish an edition, or deploy a reader.

## Usage

```csharp
var session = CompositionManifestImporter.Import(File.ReadAllText(manifestPath));
var workspace = session.Workspace;
```

The imported workspace can then be saved through the existing persistence adapter. The manifest remains the canonical source for transcription and page order; the workspace preserves its exact source identity map across save and restore. After restoration, publication export can resolve that durable map directly without retaining the transient import result:

```csharp
var snapshot = PublicationSnapshotExporter.Export(session, manuscriptId);
```

For a frozen publication edition, the corresponding overload also resolves the same durable provenance and verifies that the current manuscript still matches the immutable edition:

```csharp
var edition = session.PublishManuscript(manuscriptId);
var editionSnapshot = PublicationSnapshotExporter.Export(session, edition);
```

Both overloads fail closed when the manuscript has no stored composition-manifest provenance. The edition overload additionally enforces the existing frozen-edition content and section-identity checks. The current importer still creates a fresh `StoryBuilderSession`; importing into an already-open workspace is a separate, not-yet-implemented operation. Duplicate source identities and conflicting provenance are rejected when provenance is attached.

## Lenny pilot

The Lenny manifest in `TheSingularityWorkshop.Experiences/experiences/Lenny/CompositionManifest.json` is the first consumer. It is kept with the Experience's source material rather than copied into StoryBuilder. The importer expects exactly 33 story pages for this pilot so truncation or a malformed source cannot quietly produce a partial book.

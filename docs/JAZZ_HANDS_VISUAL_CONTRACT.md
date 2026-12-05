# Jazz Hands Visual Contract

The Jazz Hands signature is the shared visual handshake across The Singularity Workshop's repository experiences.

## Required presence

- Every published HTML page must visibly render the signature, not merely mention it in source metadata.
- Multi-page sites must stamp every HTML document during Pages artifact assembly and validate that the marker exists.
- Single-page applications must keep the signature present across every route and state.
- The signature links back to the StoryBuilder experience so visitors can discover the connected repository story.

## Shared treatment

- Use the open-hands mark (👐) beside the words **JAZZ HANDS**.
- Keep the treatment recognizable: warm gold outline, dark translucent surface, compact monospaced label, and a subtle living motion.
- Keep it responsive and above page content without covering the primary navigation or controls.
- Respect `prefers-reduced-motion`; the mark remains visible when animation is disabled.

## Evidence and safety

- The presence of the signature is a design contract, not proof that the repository's domain capabilities work.
- Pages builds must verify the marker in the assembled artifact.
- Build provenance remains separate and must identify the exact source commit.
- Publication remains manually authorized. A successful build must never imply permission to deploy.

## Repository ownership

Each repository may adapt placement and surrounding presentation to its own visual world, but must preserve the shared mark, accessible label, StoryBuilder connection, reduced-motion behavior, and per-page presence check.

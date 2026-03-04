Canonical Naming: Use singular PascalCase; normalize whitespace and casing. Store synonyms, abbreviations, and surface forms as metadata aliases.
Identity Requirement: Promote to Entity only if the concept requires independent identity, tracking, or persistence. Concepts identified only by their value should be Value Types.
Lifecycle Test: Model as an Entity if the concept has a defined state-transition lifecycle or is referenced across multiple independent statements.
Evidence Grounding: Every entity must reference specific Sentence IDs for traceability. Mark entities with weak evidence as 'tentative' rather than omitting them.
Confidence Threshold: Require at least two independent signals (e.g., multiple relationships, attributes, or identifiers). If fewer signals exist, exclude or mark as tentative.
Attribute Preference: If a concept merely qualifies, counts, or classifies another (e.g., status, quantity, type), model it as an Attribute or Value Object.
Associative Promotion: Promote a many-to-many relationship to an Associative Entity only if the link carries its own attributes, constraints, timestamps, or status.
Role/Actor Demotion: Treat concepts that perform actions but lack persistent domain data as Actors or Roles rather than Entities.
Low Participation Filter: Downgrade concepts appearing in only one sentence with a single relationship and no attributes to a Narrative Element.
Singleton/Context Suppression: Exclude global containers, environments, or framing nouns (e.g., 'The System') unless they carry unique business data or domain rules.
Exclusion Rule: Reject technical, UI, or implementation artifacts unless the text assigns them specific business semantics or domain-level relationships.
Context Container Filter: If a noun only describes where operations occur without carrying identifiers or domain data, treat it as Contextual Scope.
Possession Rule: Attach properties to the entity they describe; if a property is used by multiple entities, treat it as a reusable Value Type rather than duplicating inconsistent attributes.
Identifier Detection: Treat identifiers as candidates (not automatic primaries); classify as identifier only when the text implies uniqueness or identity; allow composite identifiers when multiple fields jointly identify.
Derived Data: Mark values as derived when the text indicates computation, aggregation, or dependence on other attributes; derived values may be stored but must be labeled as derived.
Type Inference: Infer types using lexical cues and structural patterns; keep an Unknown type when cues conflict, and avoid over-specific typing.
# Genesys Card Structure

This document describes the Genesys Card data structure supported by CardEditorX, as well as the available file formats for storing and exchanging Genesys Point data.

**Genesys Manager** is a module in CardEditorX designed to manage Genesys Point data for Cards. This module allows users to manage the Genesys Point value assigned to each individual Card.

## Genesys Card Database

The Genesys Card Database is an SQLite database consisting of a single table named `GenesysCard`.

### Table: `GenesysCard`

| Column    | Data Type    | Constraint    | Description                    |
|-----------|--------------|---------------|--------------------------------|
| `id`      | `INTEGER`    | `PRIMARY KEY` | Unique identifier.             |
| `name`    | `TEXT`       | Optional      | Card name.                     |
| `point`   | `INTEGER`    | `NOT NULL`    | The Card's Genesys Point value.|

### Notes

- Each record represents a Card and its corresponding Genesys Point value.
- The `name` field is optional and can be left empty.
- The `point` field is required and stores the Card's Genesys Point value as an integer.

---

Next:

[Rarity Card Structure →](./RarityCardStructure.md)

Back to:

[← Genesys Manager](../../UserGuide/English/Manager/GenesysManager.md)

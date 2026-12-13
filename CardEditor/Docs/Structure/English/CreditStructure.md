# Credit Database Structure

The Credit Database is a database that stores reusable Credit entries for the Credit Management feature.

The Credit Database is stored in a separate file created inside the CardEditor directory.

## Credit Entry

Each Credit entry represents a contribution acknowledgment that can be applied to the `Desc` section of Cards.

A Credit entry consists of the following data fields:

| Field               | Description           |
|---------------------|----------------------|
| **ID**              | A unique identifier for the Credit entry. |
| **Credit Name**     | The name used to identify the Credit entry. |
| **Credit Header**   | Content marking the beginning of the applied Credit section. |
| **Credit Footer**   | Optional content marking the end of the applied Credit section. |
| **Credit Desc**     | The contribution acknowledgment content inserted into the Credit section. |

## Credit Fields

### Credit Header

Content marking the beginning of a Credit section in `Card Desc`.

The application uses **Credit Header** to locate and identify an applied Credit section.

### Credit Footer

Optional content marking the end of a Credit section in `Card Desc`.

When specified, Credit Footer defines the ending boundary of the Credit section.

When omitted, the Credit section extends from Credit Header to the end of `Card Desc`.

### Credit Desc

The contribution acknowledgment content inserted between `Credit Header` and `Credit Footer` (if specified) when the Credit is applied.

## Credit Structure

A Credit is applied to `Card Desc` using the following structure:

When **Credit Footer** is specified:

```text
[Credit Header]
Credit Desc
[Credit Footer]
```

When **Credit Footer** is omitted:

```text
[Credit Header]
Credit Desc
```

**Credit Header** and **Credit Footer** serve as markers that allow the application to identify the Credit content section.

## Credit Constraints

The following rules and constraints apply to the Credit Database:

- Each Credit must have a unique ID.
- **Credit Header** is used to identify a Credit in `Card Desc`.
- **Credit Footer** is an optional field.
- When **Credit Footer** is omitted, the Credit section is considered to extend to the end of `Card Desc`.
- Each Card can contain only one applied Credit at a time.

---

Back to:

[← Item Editor](../../UserGuide/English/Data/ItemEditor/ItemEditor.md)

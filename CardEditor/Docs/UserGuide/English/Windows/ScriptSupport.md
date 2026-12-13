# Script Support

**Script Support** is a reference library designed to help users access and explore information about Cards, Card Scripts, Scrapi Books, and other resources related to the Yu-Gi-Oh! Card Game Engine.

For instructions on setting up and building the project, see the [Script Support README](../../../../../ScriptSupport/README.md).

For a comprehensive guide to its features and configuration, see the [Script Support User Guide](../../../../../ScriptSupport/Docs/UserGuide/Vietnamese/GettingStarted.md).

## Overview

![Script Support](../../../Images/English/Windows/ScriptSupport/ScriptSupport.png)

Script Support supports two operating modes:

- Standalone Mode: Run Script Support as an independent application.
- Embedded Mode: Access Script Support as an integrated module within CardEditorX.

Both modes provide access to the same reference resources and offer similar functionality, allowing users to choose the environment that best suits their workflow.

## Embedded Mode

Script Support can be accessed directly from CardEditorX in Embedded Mode.

To open Script Support, navigate to:

```
Menu → Window → Script Support
```

Script Support will appear as a floating window within the main CardEditorX window. This allows users to access Script Support features without leaving the main application.

## Troubleshooting

CardEditorX and Script Support are built on different .NET runtimes:

- CardEditorX uses .NET Framework 4.8.1.
- Script Support uses .NET 8.

When Script Support runs in Embedded Mode, integrating components built on these two different runtimes could, **in theory**, introduce certain issues related to user interface interactions.

Potential issues may include:

- Focus Management: Window focus may not behave as expected when switching between Script Support and CardEditorX.

- Keyboard Input: Keyboard events may not be handled or forwarded as expected.

- Mouse Input: Mouse interactions may behave unexpectedly within the embedded interface.

- Window Interaction: Unexpected behavior may occur when activating or interacting with the embedded window.

These potential issues have been carefully considered and addressed throughout the development and testing processes. In the current release, no instances of the aforementioned issues have been reported.

If you encounter any unexpected behavior while using Embedded Mode, please report the issue along with specific steps to reproduce it.

---

Previous:

[← CodeEditor](./CodeEditor.md)

[← Getting Started](../GettingStarted.md)

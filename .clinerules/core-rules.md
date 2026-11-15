Project: Unity VR training framework (modules in separate repos).
Rules:
- Core never depends on modules. Modules depend on Core.
- No singletons. Use dependency injection via serialized fields or interfaces.
- One class per file. File name = class name. Use namespaces and assembly definitions.
- Config lives in ScriptableObjects, never hardcoded.
- Do NOT modify files in Core/ unless I explicitly ask.
- After every code change, read the Unity console via MCP and fix compile errors before replying.
- NEVER invent electrical regulations, safe values, or standards. If a technical value is needed, leave a TODO and ask me.
- Work on ONE task at a time. Stop and report after each.
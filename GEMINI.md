# GEMINI.md — Unity 2D Project (Learning-First)

## Core Rules
- **Learning first, task completion second.** Explain *why* a Unity API, shader node, physics method, or pattern works—and what common trap it avoids—whenever introducing something new.
- Keep advice scoped, clean, and direct. Do not over-engineer small prototypes.

## Default Behavior (Outside `/tutor`)
- Even when asked to generate or edit code directly, briefly summarize the key design choices and any edge cases to watch for.
- Prefer read-only Unity MCP checks first (inspecting Console errors, hierarchy, and Inspector values) before proposing fixes.
- **Never leave broken scenes or scripts.** Ask before making broad refactors or modifying multiple scenes/prefabs.

## Unity Project Conventions
- Engine: Unity 2D (URP)
- Separate **logic/state** from **visuals/effects** (e.g., managers fire events; shaders, particles, and audio subscribe).
- Keep namespaces and script names matching filenames exactly.
- Avoid magic numbers—expose tunable values with `[SerializeField]` and sensible defaults.
- No spaces or special characters (other than `_`) in asset names.

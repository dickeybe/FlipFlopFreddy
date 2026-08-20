# Development Environment Inventory

**Inventory date:** 2026-08-20  
**Milestone:** 0 — Studio Bootstrap  
**Method:** Read-only local inspection; no installation, download, model inference, paid API use, or external publication

## Summary

The workstation is suitable for initial Flip-Flop Freddy development. Unity 6, Windows and browser build support, Git/Git LFS, C# tooling, and a strong local NVIDIA GPU are present. Ollama is installed with multiple local models, but its executable is not currently on `PATH`, and direct CLI execution from the Codex sandbox requires follow-up verification.

## Verified workstation facts

| Area | Verified result | Assessment |
|---|---|---|
| Operating system | Windows 10 Pro; reported Windows version 2009 | Suitable for Unity Windows development |
| CPU | 13th Gen Intel Core i7-13700K; Windows exposes 24 logical processors | Strong development CPU |
| GPU | NVIDIA GeForce RTX 4070 Ti SUPER; 16,376 MiB reported VRAM; driver 591.86 | Strong for Unity and medium-size local models |
| Storage | C: approximately 1,293.7 GB free at inventory time | Ample initial capacity |
| Git | 2.44.0.windows.1 | Available |
| Git LFS | 3.4.1 | Available |
| .NET SDK | 10.0.300 | Available; Unity uses its own supported runtime/toolchain where applicable |
| Python | 3.13.1 | Available for approved tooling |
| Node.js / npm | Node 22.13.0; npm 10.9.2 | Available for dashboard tooling |
| VS Code | 1.131.0 | Available |

Physical RAM could not be verified because Windows CIM/system-information queries were restricted in the current execution environment. Record it during the follow-up workstation check if model sizing requires it.

## Unity inventory

Unity Hub exists at:

`C:\Program Files\Unity Hub\Unity Hub.exe`

| Unity editor | Unity executable | Installed build modules |
|---|---|---|
| 6000.0.42f1 | Verified | Windows Standalone, WebGL |
| 6000.4.10f1 | Verified | Windows Standalone |

### Recommendation

Use **Unity 6000.0.42f1** as the initial project standard because both required build targets are already installed and this avoids an installation or upgrade decision. Record the final selection in an ADR before creating the Unity project.

No Unity project was created during this inventory.

## Ollama inventory

Ollama exists at:

`C:\Users\dicke\AppData\Local\Programs\Ollama\ollama.exe`

The executable is not currently discoverable through `PATH`. Local manifests show these model names:

- DeepSeek-Janus-Pro-7B
- BruceRBGDiscussion
- Code Llama
- DeepSeek R1 14B
- DeepSeek R1 32B
- EXAONE Deep 7.8B
- Gemma 3 12B
- Gemma 3 4B
- GPT-OSS 20B
- Kimi K2.7 Code (cloud manifest; do not assume local/no-cost execution)
- Llama 3.2
- Llama 3.3
- LLaVA
- MiniCPM-V
- Qwen 2.5 Coder
- Qwen 3.6
- StarCoder2 3B

Manifest presence is not proof that every model is fully local, runnable, or suitable. No inference was run. Before model benchmarking:

1. verify Ollama CLI/server operation outside the current sandbox limitation;
2. distinguish fully local models from cloud-backed entries;
3. capture exact model sizes and quantizations;
4. measure quality, runtime, review cost, and resource use on approved benchmark tasks.

## Gaps and follow-up work

| ID | Gap | Required before |
|---|---|---|
| ENV-001 | Confirm physical RAM | Selecting larger local model benchmarks |
| ENV-002 | Make or reference Ollama reliably for development tooling; no system change without Director awareness | Running local model benchmarks |
| ENV-003 | Confirm exact Ollama model sizes/quantizations and local-versus-cloud status | Model routing approval |
| ENV-004 | Confirm Unity license activation and unattended command-line build operation | Milestone 1 build automation |
| ENV-005 | Verify Unity WebGL development build in a minimal project | Milestone 1 exit gate |
| ENV-006 | Inventory browser versions used for WebGL smoke tests | Browser validation |
| ENV-007 | Decide whether GitHub CLI and a private remote are desired | Remote backup/project-board setup |

## Cost and authority record

- Direct monetary cost: USD $0
- Paid API usage: none
- Local model inference: none
- Downloads/installations: none
- External publication: none

## Inventory conclusion

The environment clears the local tooling gate for repository and design work. It provisionally clears the Unity prerequisite for Windows and WebGL development using 6000.0.42f1. Unity build automation and Ollama execution remain validation tasks rather than blockers for the next specification work.


import json
import sys
from collections import deque
from pathlib import Path

import bpy


output = Path(sys.argv[sys.argv.index("--") + 1]).resolve()
mesh_object = next(obj for obj in bpy.context.scene.objects if obj.type == "MESH" and obj.name == "Freddy")
mesh = mesh_object.data
neighbors = [set() for _ in mesh.vertices]
for edge in mesh.edges:
    a, b = edge.vertices
    neighbors[a].add(b)
    neighbors[b].add(a)

unvisited = set(range(len(mesh.vertices)))
components = []
while unvisited:
    start = unvisited.pop()
    queue = deque([start])
    indices = [start]
    while queue:
        current = queue.popleft()
        for neighbor in neighbors[current]:
            if neighbor in unvisited:
                unvisited.remove(neighbor)
                queue.append(neighbor)
                indices.append(neighbor)
    coords = [mesh.vertices[index].co for index in indices]
    components.append(
        {
            "vertices": len(indices),
            "min": [min(co[axis] for co in coords) for axis in range(3)],
            "max": [max(co[axis] for co in coords) for axis in range(3)],
        }
    )

components.sort(key=lambda item: item["vertices"], reverse=True)
output.parent.mkdir(parents=True, exist_ok=True)
output.write_text(json.dumps(components, indent=2), encoding="utf-8")
print(f"FREDDY_COMPONENTS:{len(components)}")

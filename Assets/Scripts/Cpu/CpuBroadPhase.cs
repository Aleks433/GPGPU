using UnityEngine;
using System;
using System.Collections.Generic;
using Core;

namespace Cpu
{
    /// <summary>
    /// Broad phase CPU: grid spatial uniform construit prin counting sort.
    /// Gaseste perechi de corpuri aflate in celule vecine
    /// </summary>
    public class CpuBroadPhase
    {
        int[] cellOf = new int[0];
        int[] cellItems = new int[0];
        int[] cellStart = new int[1];
        int[] cellFill = new int[1];
        int nx, ny, nz;
        Vector3 invCell;
        Vector3 boxMin;

        public void Build(List<PhysicsBody> bodies, Vector3 boxMin, Vector3 boxMax)
        {
            this.boxMin = boxMin;
            int n = bodies.Count;
            if (n == 0) return;

            float maxHalf = 0.01f;
            for (int i = 0; i < n; i++)
            {
                Vector3 h = bodies[i].Half;
                maxHalf = Mathf.Max(maxHalf, Mathf.Max(h.x, Mathf.Max(h.y, h.z)));
            }
            float cellSize = 2f * maxHalf; // celula >= diametrul celui mai mare obiect

            Vector3 size = boxMax - boxMin;
            nx = Mathf.Max(1, Mathf.FloorToInt(size.x / cellSize));
            ny = Mathf.Max(1, Mathf.FloorToInt(size.y / cellSize));
            nz = Mathf.Max(1, Mathf.FloorToInt(size.z / cellSize));
            invCell = new Vector3(nx / size.x, ny / size.y, nz / size.z);

            int cells = nx * ny * nz;
            if (cellStart.Length != cells + 1)
            {
                cellStart = new int[cells + 1];
                cellFill = new int[cells + 1];
            }
            if (cellOf.Length < n)
            {
                cellOf = new int[n * 2];
                cellItems = new int[n * 2];
            }

            Array.Clear(cellStart, 0, cells + 1);
            for (int i = 0; i < n; i++)
            {
                int c = CellIndex(bodies[i].Pos);
                cellOf[i] = c;
                cellStart[c + 1]++;
            }
            for (int c = 0; c < cells; c++) cellStart[c + 1] += cellStart[c];
            Array.Copy(cellStart, cellFill, cells + 1);
            for (int i = 0; i < n; i++) cellItems[cellFill[cellOf[i]]++] = i;
        }

        int CellIndex(Vector3 p)
        {
            int x = Mathf.Clamp((int)((p.x - boxMin.x) * invCell.x), 0, nx - 1);
            int y = Mathf.Clamp((int)((p.y - boxMin.y) * invCell.y), 0, ny - 1);
            int z = Mathf.Clamp((int)((p.z - boxMin.z) * invCell.z), 0, nz - 1);
            return (z * ny + y) * nx + x;
        }

        /// <summary>Invoca onPair(i, j) o singura data pentru fiecare pereche de indici candidati (j > i).</summary>
        public void ForEachPair(List<PhysicsBody> bodies, Action<int, int> onPair)
        {
            int n = bodies.Count;
            for (int i = 0; i < n; i++)
            {
                int c = cellOf[i];
                int cx = c % nx;
                int cy = (c / nx) % ny;
                int cz = c / (nx * ny);

                for (int dz = -1; dz <= 1; dz++)
                {
                    int z = cz + dz; if (z < 0 || z >= nz) continue;
                    for (int dy = -1; dy <= 1; dy++)
                    {
                        int y = cy + dy; if (y < 0 || y >= ny) continue;
                        for (int dx = -1; dx <= 1; dx++)
                        {
                            int x = cx + dx; if (x < 0 || x >= nx) continue;
                            int nc = (z * ny + y) * nx + x;
                            for (int k = cellStart[nc]; k < cellStart[nc + 1]; k++)
                            {
                                int j = cellItems[k];
                                if (j <= i) continue; // fiecare pereche o singura data
                                onPair(i, j);
                            }
                        }
                    }
                }
            }
        }
    }
}

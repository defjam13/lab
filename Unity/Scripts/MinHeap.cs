using System.Collections.Generic;
using UnityEngine;
public class MinHeap {
    private List<Unit> heap = new List<Unit>();

    public int Count => heap.Count;

    public void Push(Unit unit) {
        heap.Add(unit);
        BubbleUp(heap.Count - 1);
    }

    public Unit Pop() {
        if (heap.Count == 0)return null;
        Unit root = heap[0];
        heap[0] = heap[heap.Count - 1];
        heap.RemoveAt(heap.Count - 1);
        BubbleDown(0);
        return root;
    }

    public Unit Peek() {
        return heap.Count > 0 ? heap[0] : null;
    }

    private void BubbleUp(int i) {
        while (i > 0) {
            int parent = (i - 1) / 2;
            if (heap[i].nextActionTime >= heap[parent].nextActionTime)break;
            Swap(i, parent);
            i = parent;
        }
    }

    private void BubbleDown(int i) {
        int last = heap.Count - 1;
        while (true) {
            int left = 2 * i + 1;
            int right = 2 * i + 2;
            int smallest = i;

            if (left <= last && heap[left].nextActionTime < heap[smallest].nextActionTime)
                smallest = left;
            if (right <= last && heap[right].nextActionTime < heap[smallest].nextActionTime)
                smallest = right;

            if (smallest == i)break;
            Swap(i, smallest);
            i = smallest;
        }
    }

    private void Swap(int a, int b) {
        Unit temp = heap[a];
        heap[a] = heap[b];
        heap[b] = temp;
    }
}